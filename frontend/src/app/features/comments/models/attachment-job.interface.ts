export interface AttachmentUploadResponse {
  jobId: string;
  draftToken: string;
}

export interface AttachmentJobStatus {
  status: 'Queued' | 'Processing' | 'Ready' | 'Failed';
  stage: string | null;
  completedSteps: number;
  totalSteps: number | null;
  attachmentId: string | null;
  error: string | null;
}
