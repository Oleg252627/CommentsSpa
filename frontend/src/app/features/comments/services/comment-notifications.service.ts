import { Injectable } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { Observable, share } from 'rxjs';
import { CommentCreatedEvent } from '../models';

@Injectable({ providedIn: 'root' })
export class CommentNotificationsService {
  private connection: HubConnection | null = null;

  get connectionId(): string | null {
    return this.connection?.connectionId ?? null;
  }

  readonly commentCreated$ = new Observable<CommentCreatedEvent>(subscriber => {
    const connection = new HubConnectionBuilder()
      .withUrl('/hubs/comments')
      .withAutomaticReconnect()
      .build();

    this.connection = connection;

    const onCommentCreated = (message: CommentCreatedEvent): void => {
      subscriber.next(message);
    };

    connection.on('CommentCreated', onCommentCreated);
    connection.onclose(error => {
      if (error) {
        subscriber.error(error);
      } else {
        subscriber.complete();
      }
    });

    void connection.start().catch(error => subscriber.error(error));

    return () => {
      if (this.connection === connection) {
        this.connection = null;
      }
      connection.off('CommentCreated', onCommentCreated);
      void connection.stop().catch(() => {});
    };
  }).pipe(share());
}
