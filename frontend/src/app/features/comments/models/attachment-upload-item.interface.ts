import type { AttachmentJobStatus } from './attachment-job.interface';

export interface AttachmentUploadItem {
  key: string;
  fileName: string;
  uploadPercent: number | null;
  job: AttachmentJobStatus | null;
  error: string;
  draftToken: string | null;
}
