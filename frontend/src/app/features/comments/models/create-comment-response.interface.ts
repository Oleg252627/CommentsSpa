export interface CreateCommentResponseInterface {
  data?: {
    createComment: {
      id: number;
      parentId: number | null;
      userName: string;
      text: string;
    } | null;
  };
  errors?: { message: string }[];
}
