import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import {
  CaptchaChallenge,
  CommentFormValueInterface,
  CommentSort,
  CreateCommentResponseInterface, PreviewCommentResponse,
  RepliesPage,
  RepliesResponse,
  RootCommentsPage,
  RootCommentsResponse
} from '../models';
import { CommentNotificationsService } from './comment-notifications.service';

@Injectable({providedIn: 'root'})
export class CommentService {
  private readonly http = inject(HttpClient);
  private readonly notifications = inject(CommentNotificationsService);

  createComment(value: CommentFormValueInterface, parentId: number | null = null): Observable<string> {
    return this.http.post<CreateCommentResponseInterface>('/graphql', {
      query: `
        mutation Publish($input: CreateCommentInput!) {
          createComment(input: $input) {
            id
            parentId
            userName
            text
          }
        }
      `,
      variables: {
        input: {
          ...value,
          parentId,
          homePage: value.homePage.trim() || null,
          originConnectionId: this.notifications.connectionId,
        },
      },
    }).pipe(
      map(response => {
        const comment = response.data?.createComment;

        if (response.errors?.length || !comment) {
          throw new Error(
            response.errors?.[0]?.message ?? 'Could not publish the comment.',
          );
        }

        return comment.userName;
      }),
    );
  }

  getRootComments(page: number, sort: CommentSort): Observable<RootCommentsPage> {
    return this.http.post<RootCommentsResponse>('/graphql', {
      query: `
      query RootComments($page: Int!, $sort: CommentSort!) {
        rootComments(page: $page, sort: $sort) {
          items { id userName email createdAt text attachmentIds }
          hasNextPage
        }
      }
    `,
      variables: { page, sort },
    }).pipe(
      map(response => {
        const result = response.data?.rootComments;

        if (response.errors?.length || !result) {
          throw new Error(
            response.errors?.[0]?.message ?? 'Could not load comments.',
          );
        }

        return result;
      }),
    );
  }

  getReplies(parentId: number, page = 1): Observable<RepliesPage> {
    return this.http.post<RepliesResponse>('/graphql', {
      query: `
      query Replies($parentId: Long!, $page: Int!) {
        replies(parentId: $parentId, page: $page) {
          items { id userName email createdAt text attachmentIds }
          hasNextPage
        }
      }
    `,
      variables: { parentId, page },
    }).pipe(
      map(response => {
        const result = response.data?.replies;

        if (response.errors?.length || !result) {
          throw new Error(
            response.errors?.[0]?.message ?? 'Could not load replies.',
          );
        }

        return result;
      }),
    );
  }

  getCaptcha(): Observable<CaptchaChallenge> {
    return this.http.post<CaptchaChallenge>('/api/captcha', null);
  }

  previewComment(text: string): Observable<string> {
    return this.http.post<PreviewCommentResponse>('/graphql', {
      query: `
      query PreviewComment($text: String!) {
        previewComment(text: $text)
      }
    `,
      variables: { text },
    }).pipe(
      map(response => {
        const html = response.data?.previewComment;

        if (response.errors?.length || html == null) {
          throw new Error(
            response.errors?.[0]?.message ?? 'Could not preview the comment.',
          );
        }

        return html;
      }),
    );
  }
}
