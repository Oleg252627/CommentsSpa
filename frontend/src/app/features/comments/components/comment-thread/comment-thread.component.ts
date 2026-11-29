import { Component, DestroyRef, inject, input, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter, finalize, Subscription } from 'rxjs';
import { CommentFormComponent } from '../comment-form/comment-form.component';
import { CommentNotificationsService, CommentService } from '../../services';
import { CommentFormValueInterface, ReplyCommentItem } from '../../models';
import { CommentAttachmentsComponent } from '../comment-attachments/comment-attachments.component';

@Component({
  selector: 'app-comment-thread',
  imports: [CommentFormComponent, CommentAttachmentsComponent],
  templateUrl: './comment-thread.component.html',
  styleUrls: ['./comment-thread.component.css'],
})
export class CommentThreadComponent implements OnInit {
  private readonly replyForm = viewChild(CommentFormComponent);

  readonly parentId = input.required<number>();

  readonly replies = signal<ReplyCommentItem[]>([]);
  readonly expandedReplyId = signal<number | null>(null);
  readonly showForm = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);
  readonly loadError = signal('');
  readonly saveError = signal('');
  readonly published = signal(false);
  readonly page = signal(1);
  readonly hasNextPage = signal(false);

  private readonly commentService = inject(CommentService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly commentNotifications = inject(CommentNotificationsService);
  private repliesRequest?: Subscription;
  private requestedPage = 1;

  ngOnInit(): void {
    this.loadReplies(1);

    this.commentNotifications.commentCreated$.pipe(
      filter(message => message.parentId === this.parentId()),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe({
      next: () => this.loadReplies(this.requestedPage),
      error: (error: unknown) => {
        console.error('SignalR connection failed.', error);
      },
    });
  }

  toggleReplies(replyId: number): void {
    this.expandedReplyId.update(current => current === replyId ? null : replyId);
  }

  loadReplies(page: number): void {
    if (page < 1) {
      return;
    }

    this.repliesRequest?.unsubscribe();
    this.requestedPage = page;
    this.loading.set(true);
    this.loadError.set('');

    this.repliesRequest = this.commentService.getReplies(this.parentId(), page).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.loading.set(false)),
    ).subscribe({
      next: result => {
        this.replies.set(result.items);
        this.page.set(page);
        this.hasNextPage.set(result.hasNextPage);
      },
      error: () => this.loadError.set('Could not load replies.'),
    });
  }

  publishReply(value: CommentFormValueInterface): void {
    if (this.saving() || this.loading()) {
      return;
    }

    this.saving.set(true);
    this.saveError.set('');
    this.published.set(false);

    this.commentService.createComment(value, this.parentId()).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.saving.set(false)),
    ).subscribe({
      next: () => {
        this.showForm.set(false);
        this.published.set(true);
        this.loadReplies(this.page());
      },
      error: (error: unknown) => {
        this.saveError.set(
          error instanceof Error ? error.message : 'Could not publish the reply.',
        );
        this.replyForm()?.refreshCaptcha();
      },
    });
  }
}
