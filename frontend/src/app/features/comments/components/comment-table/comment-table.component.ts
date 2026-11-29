import { DatePipe } from '@angular/common';
import { Component, input, output, signal } from '@angular/core';
import { CommentSort, RootCommentItem } from '../../models';
import { CommentThreadComponent } from '../comment-thread/comment-thread.component';
import { CommentAttachmentsComponent } from '../comment-attachments/comment-attachments.component';

@Component({
  selector: 'app-comment-table',
  imports: [DatePipe, CommentThreadComponent, CommentAttachmentsComponent],
  templateUrl: './comment-table.component.html',
  styleUrls: ['./comment-table.component.css'],
})
export class CommentTableComponent {
  readonly comments = input.required<RootCommentItem[]>();
  readonly sort = input.required<CommentSort>();
  readonly sortChanged = output<CommentSort>();

  readonly expandedCommentId = signal<number | null>(null);

  readonly columns = [
    { label: 'User Name', asc: 'USER_NAME_ASCENDING', desc: 'USER_NAME_DESCENDING' },
    { label: 'E-mail', asc: 'EMAIL_ASCENDING', desc: 'EMAIL_DESCENDING' },
    { label: 'Date', asc: 'CREATED_AT_ASCENDING', desc: 'CREATED_AT_DESCENDING' },
  ] as const;

  toggleThread(commentId: number): void {
    this.expandedCommentId.update(current => current === commentId ? null : commentId);
  }
}
