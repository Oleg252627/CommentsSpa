import { Component, computed, DestroyRef, inject, input, OnInit, output, signal } from '@angular/core';
import type {
  AttachmentUploadItem,
  CaptchaChallenge,
  CommentFormValueInterface
} from '../../models';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { AttachmentService, CommentService } from '../../services';
import { catchError, EMPTY, finalize, from, mergeMap, tap } from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-comment-form',
  imports: [ReactiveFormsModule],
  templateUrl: './comment-form.component.html',
  styleUrls: ['./comment-form.component.css'],
})
export class CommentFormComponent implements OnInit {
  readonly idPrefix = input('new-comment');
  readonly canCancel = input(false);
  readonly submitting = input(false);
  readonly publishError = input('');

  readonly cancelled = output<void>();
  readonly submitted = output<CommentFormValueInterface>();

  readonly captcha = signal<CaptchaChallenge | null>(null);
  readonly captchaLoading = signal(false);
  readonly captchaError = signal('');

  readonly preview = signal<{ source: string; html: string } | null>(null);
  readonly previewLoading = signal(false);
  readonly previewError = signal('');

  readonly linkOpen = signal(false);
  readonly linkError = signal('');

  readonly attachments = signal<AttachmentUploadItem[]>([]);

  readonly hasUnreadyAttachments = computed(() =>
    this.attachments().some(item => item.job?.status !== 'Ready'),
  );

  readonly removingAttachment = signal(false);
  readonly removeError = signal('');

  private readonly formBuilder = inject(FormBuilder).nonNullable;
  private readonly commentService = inject(CommentService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly attachmentService = inject(AttachmentService);

  readonly linkUrl = new FormControl('', {nonNullable: true});

  readonly form = this.formBuilder.group({
    userName: ['', [Validators.required, Validators.pattern(/^[A-Za-z0-9]+$/)]],
    email: ['', [Validators.required, Validators.email]],
    homePage: ['', Validators.pattern(/^https?:\/\/\S+$/i)],
    text: ['', [Validators.required, Validators.pattern(/\S/)]],
    captchaAnswer: ['', [Validators.required, Validators.pattern(/^[A-Za-z0-9]{6}$/)]],
  });

  ngOnInit(): void {
    this.refreshCaptcha();
  }

  refreshCaptcha(): void {
    if (this.captchaLoading()) {
      return;
    }

    this.captcha.set(null);
    this.captchaError.set('');
    this.captchaLoading.set(true);
    this.form.controls.captchaAnswer.reset();

    this.commentService.getCaptcha().pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.captchaLoading.set(false)),
    ).subscribe({
      next: challenge => this.captcha.set(challenge),
      error: () => this.captchaError.set('Could not load CAPTCHA. Try again.'),
    });
  }

  showPreview(): void {
    const source = this.form.controls.text.value;

    if (!source.trim() || this.previewLoading()) {
      return;
    }

    this.preview.set(null);
    this.previewError.set('');
    this.previewLoading.set(true);

    this.commentService.previewComment(source).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.previewLoading.set(false)),
    ).subscribe({
      next: html => this.preview.set({source, html}),
      error: (error: unknown) => {
        this.previewError.set(
          error instanceof Error ? error.message : 'Could not preview the comment.',
        );
      },
    });
  }

  wrapSelection(editor: HTMLTextAreaElement, tag: 'i' | 'strong' | 'code'): void {
    const selected = editor.value.slice(editor.selectionStart, editor.selectionEnd);
    const content = tag === 'code' ? this.escapeXml(selected) : selected;

    this.replaceSelection(editor, `<${tag}>`, content, `</${tag}>`);
  }

  insertLink(editor: HTMLTextAreaElement): void {
    const href = this.linkUrl.value.trim();
    let url: URL;

    try {
      url = new URL(href);
    } catch {
      this.linkError.set('Enter a valid URL.');
      return;
    }

    if (url.protocol !== 'http:' && url.protocol !== 'https:') {
      this.linkError.set('Use an HTTP or HTTPS URL.');
      return;
    }

    const selected = editor.value.slice(editor.selectionStart, editor.selectionEnd);

    this.replaceSelection(
      editor,
      `<a href="${this.escapeXml(url.href)}">`,
      selected || this.escapeXml(href),
      '</a>',
    );

    this.closeLink();
  }

  closeLink(): void {
    this.linkOpen.set(false);
    this.linkError.set('');
    this.linkUrl.reset();
  }

  uploadAttachments(input: HTMLInputElement): void {
    const files = Array.from(input.files ?? []);

    if (files.length === 0) {
      return;
    }

    const uploads = files.map(file => ({
      key: crypto.randomUUID(),
      file,
    }));

    this.attachments.update(items => [
      ...items,
      ...uploads.map(({key, file}) => ({
        key,
        fileName: file.name,
        uploadPercent: null,
        job: null,
        draftToken: null,
        error: '',
      })),
    ]);

    input.value = '';

    from(uploads).pipe(
      mergeMap(({key, file}) =>
          this.attachmentService.uploadAndWatch(file).pipe(
            tap(event => {
              if (event.kind === 'upload') {
                this.updateAttachment(key, {
                  uploadPercent: event.total
                    ? Math.round((event.loaded / event.total) * 100)
                    : null,
                });
                return;
              }

              this.updateAttachment(key, {
                job: event.job,
                draftToken: event.draftToken,
                error: event.job.status === 'Failed'
                  ? event.job.error ?? 'Could not process the file.'
                  : '',
              });
            }),
            catchError(() => {
              this.updateAttachment(key, {
                error: 'Could not upload the file or read its status.',
              });
              return EMPTY;
            }),
          ),
        2,
      ),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe();
  }

  removeAttachment(key: string): void {
    const item = this.attachments().find(attachment => attachment.key === key);

    if (!item || this.removingAttachment() || this.submitting()) {
      return;
    }

    this.removeError.set('');

    const attachmentId = item.job?.attachmentId;

    if (!attachmentId || !item.draftToken) {
      this.attachments.update(items => items.filter(attachment => attachment.key !== key));
      return;
    }

    this.removingAttachment.set(true);

    this.attachmentService.deleteDraft(attachmentId, item.draftToken).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.removingAttachment.set(false)),
    ).subscribe({
      next: () => {
        this.attachments.update(items => items.filter(attachment => attachment.key !== key));
      },
      error: () => this.removeError.set('Could not remove this attachment.'),
    });
  }

  resetAfterPublish(): void {
    this.form.reset();
    this.attachments.set([]);
    this.preview.set(null);
    this.previewError.set('');
    this.removeError.set('');
    this.closeLink();
    this.refreshCaptcha();
  }

  submit(): void {
    const captcha = this.captcha();

    if (this.form.invalid || !captcha || this.submitting() || this.removingAttachment() || this.hasUnreadyAttachments()) {
      this.form.markAllAsTouched();
      return;
    }

    const attachmentDrafts = this.attachments().flatMap(item => {
      const attachmentId = item.job?.attachmentId;

      return attachmentId && item.draftToken
        ? [{attachmentId, draftToken: item.draftToken}]
        : [];
    });

    this.submitted.emit({
      ...this.form.getRawValue(),
      captchaId: captcha.id,
      attachmentDrafts,
    });
  }

  private updateAttachment(
    key: string,
    patch: Partial<AttachmentUploadItem>,
  ): void {
    this.attachments.update(items =>
      items.map(item => item.key === key ? {...item, ...patch} : item),
    );
  }

  private replaceSelection(editor: HTMLTextAreaElement, openingTag: string, content: string, closingTag: string): void {
    const {selectionStart, selectionEnd, value} = editor;

    this.form.controls.text.setValue(
      value.slice(0, selectionStart) +
      openingTag + content + closingTag +
      value.slice(selectionEnd),
    );
    this.form.controls.text.markAsDirty();
    this.previewError.set('');

    editor.focus();
    const contentStart = selectionStart + openingTag.length;
    editor.setSelectionRange(contentStart, contentStart + content.length);
  }

  private escapeXml(value: string): string {
    return value
      .replaceAll('&', '&amp;')
      .replaceAll('<', '&lt;')
      .replaceAll('>', '&gt;')
      .replaceAll('"', '&quot;');
  }
}
