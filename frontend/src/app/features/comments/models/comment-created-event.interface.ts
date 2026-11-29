export interface CommentCreatedEvent {
  commentId: number;
  parentId: number | null;
  createdAt: string;
}
