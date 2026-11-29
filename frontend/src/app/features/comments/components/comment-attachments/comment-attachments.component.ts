import { AsyncPipe } from '@angular/common';
import { Component, inject, input, signal } from '@angular/core';
import { toObservable } from '@angular/core/rxjs-interop';
import { catchError, map, of, startWith, switchMap } from 'rxjs';
import { AttachmentService } from '../../services';
import { AttachmentMetadata } from '../../models';

@Component({
  selector: 'app-comment-attachments',
  imports: [AsyncPipe],
  templateUrl: './comment-attachments.component.html',
  styleUrls: ['./comment-attachments.component.css'],
})
export class CommentAttachmentsComponent {
  readonly attachmentIds = input<readonly string[]>([]);

  readonly selected = signal<AttachmentMetadata | null>(null);

  private readonly attachmentService = inject(AttachmentService);

  readonly files$ = toObservable(this.attachmentIds).pipe(
    switchMap(ids => {
      if (ids.length === 0) {
        return of({ items: [], loading: false, error: '' });
      }

      return this.attachmentService.getMetadata(ids).pipe(
        map(files => {
          const byId = new Map(files.map(file => [file.id, file]));
          const items = ids
            .map(id => byId.get(id))
            .filter((file): file is AttachmentMetadata => file !== undefined);

          return { items, loading: false, error: '' };
        }),
        startWith({ items: [], loading: true, error: '' }),
        catchError(() => of({
          items: [],
          loading: false,
          error: 'Could not load attachments.',
        })),
      );
    }),
  );

  openImage(file: AttachmentMetadata, dialog: HTMLDialogElement): void {
    this.selected.set(file);
    dialog.showModal();
  }
}
