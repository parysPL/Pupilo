import { InjectionToken } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { environment } from '../../environments/environment';

/** Factory of connections to /hubs/pet; a token so that tests can use a fake. */
export const PET_HUB = new InjectionToken<() => HubConnection>('PET_HUB', {
  providedIn: 'root',
  factory: () => () =>
    new HubConnectionBuilder()
      .withUrl(`${environment.apiUrl}/hubs/pet`)
      // never give up: retry after 0, 2, 4... at most 10 s
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: (c) => Math.min(c.previousRetryCount * 2000, 10000),
      })
      .build(),
});
