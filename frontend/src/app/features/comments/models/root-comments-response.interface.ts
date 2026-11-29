export interface RootCommentItem {
  id: number;
  userName: string;
  email: string;
  createdAt: string;
  text: string;
  attachmentIds: string[];
}

export interface RootCommentsPage {
  items: RootCommentItem[];
  hasNextPage: boolean;
}

export interface RootCommentsResponse {
  data?: {
    rootComments: RootCommentsPage | null;
  };
  errors?: { message: string }[];
}
