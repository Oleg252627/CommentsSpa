export interface CommentFormValueInterface {
  userName: string;
  email: string;
  homePage: string;
  text: string;
  captchaId: string;
  captchaAnswer: string;
  attachmentDrafts: { attachmentId: string; draftToken: string }[];
}
