import { HttpClient, HttpEventType, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { exhaustMap, switchMap, takeWhile, timer, type Observable, EMPTY, map, of } from 'rxjs';
import { AttachmentJobStatus, AttachmentMetadata, AttachmentUploadResponse } from '../models';

type AttachmentUploadEvent =
  | { kind: 'upload'; loaded: number; total: number | null }
  | { kind: 'job'; job: AttachmentJobStatus; draftToken: string };

@Injectable({providedIn: 'root'})
export class AttachmentService {
  private readonly http = inject(HttpClient);

  uploadAndWatch(file: File): Observable<AttachmentUploadEvent> {
    const form = new FormData();
    form.append('file', file);

    return this.http.post<AttachmentUploadResponse>('/api/attachments', form, {
      headers: {'X-Requested-With': 'XMLHttpRequest'},
      observe: 'events',
      reportProgress: true,
    }).pipe(
      switchMap((event): Observable<AttachmentUploadEvent> => {
        if (event.type === HttpEventType.UploadProgress) {
          return of({
            kind: 'upload',
            loaded: event.loaded,
            total: event.total ?? null,
          });
        }

        if (event.type !== HttpEventType.Response) {
          return EMPTY;
        }

        const result = event.body;

        if (!result?.jobId || !result.draftToken) {
          throw new Error('The server did not return the attachment job ID and token.');
        }

        return timer(0, 1000).pipe(
          exhaustMap(() => this.http.get<AttachmentJobStatus>(
            `/api/attachments/jobs/${result.jobId}`,
          )),
          takeWhile(job => job.status !== 'Ready' && job.status !== 'Failed', true),
          map(job => ({kind: 'job' as const, job, draftToken: result.draftToken})),
        );
      }),
    );
  }

  deleteDraft(attachmentId: string, draftToken: string): Observable<void> {
    return this.http.delete<void>(`/api/attachments/${attachmentId}`, {
      headers: { 'X-Attachment-Draft-Token': draftToken },
    });
  }

  getMetadata(ids: readonly string[]): Observable<AttachmentMetadata[]> {
    const params = new HttpParams().appendAll({ ids });

    return this.http.get<AttachmentMetadata[]>('/api/attachments/metadata',{ params });
  }
}
