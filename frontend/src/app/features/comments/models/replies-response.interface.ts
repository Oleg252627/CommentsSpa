export interface ReplyCommentItem {
  id: number;
  userName: string;
  email: string;
  createdAt: string;
  text: string;
  attachmentIds: string[];
}

export interface RepliesPage {
  items: ReplyCommentItem[];
  hasNextPage: boolean;
}

export interface RepliesResponse {
  data?: {
    replies: RepliesPage | null;
  };
  errors?: { message: string }[];
}
