import { Component, DestroyRef, inject, OnInit, signal, viewChild } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter, finalize, Subscription } from 'rxjs';
import { CommentFormValueInterface, CommentSort, RootCommentItem } from './features/comments/models';
import { CommentNotificationsService, CommentService } from './features/comments/services';
import { CommentFormComponent } from './features/comments/components/comment-form/comment-form.component';
import { CommentTableComponent } from './features/comments/components/comment-table/comment-table.component';

@Component({
  selector: 'app-root',
  imports: [CommentFormComponent, CommentTableComponent],
  templateUrl: './app.html',
  styleUrls: ['./app.css'],
})
export class App implements OnInit {
  readonly commentForm = viewChild(CommentFormComponent);

  readonly saving = signal(false);
  readonly error = signal('');
  readonly publishedBy = signal('');

  readonly comments = signal<RootCommentItem[]>([]);
  readonly listError = signal('');

  readonly sort = signal<CommentSort>('CREATED_AT_DESCENDING');

  readonly page = signal(1);
  readonly hasNextPage = signal(false);
  readonly loadingComments = signal(false);

  private readonly destroyRef = inject(DestroyRef);
  private readonly commentService = inject(CommentService);
  private readonly commentNotifications = inject(CommentNotificationsService);

  private commentsRequest?: Subscription;

  ngOnInit(): void {
    this.loadComments();

    this.commentNotifications.commentCreated$.pipe(
      filter(message => message.parentId == null),
      takeUntilDestroyed(this.destroyRef),
    ).subscribe({
      next: () => this.loadComments(),
      error: (error: unknown) => {
        console.error('SignalR connection failed.', error);
      },
    });
  }

  changePage(page: number): void {
    if (page < 1 || this.loadingComments()) {
      return;
    }

    this.loadComments(page);
  }

  changeSort(sort: CommentSort): void {
    this.sort.set(sort);
    this.loadComments(1);
  }

   publish(value: CommentFormValueInterface): void {
    if (this.saving()) {
      return;
    }

    this.saving.set(true);
    this.error.set('');
    this.publishedBy.set('');

    this.commentService.createComment(value).pipe(
      takeUntilDestroyed(this.destroyRef),
      finalize(() => this.saving.set(false)),
    ).subscribe({
      next: userName => {
        this.publishedBy.set(userName);
        this.commentForm()?.resetAfterPublish();
        this.loadComments(1);
      },
      error: (error: unknown) => {
        this.error.set(
          error instanceof Error ? error.message : 'Could not publish the comment.',
        );
        this.commentForm()?.refreshCaptcha();
      },
    });
  }

  private loadComments(page = this.page()): void {
    this.commentsRequest?.unsubscribe();
    this.loadingComments.set(true);
    this.listError.set('');

    this.commentsRequest = this.commentService
      .getRootComments(page, this.sort())
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loadingComments.set(false)),
      )
      .subscribe({
        next: result => {
          this.comments.set(result.items);
          this.hasNextPage.set(result.hasNextPage);
          this.page.set(page);
        },
        error: (error: unknown) => {
          this.listError.set(
            error instanceof Error ? error.message : 'Could not load comments.',
          );
        },
      });
  }
}
