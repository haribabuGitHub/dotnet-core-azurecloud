import { OnDestroy } from '@angular/core';
import { Observable } from 'rxjs';
/**
 * Provides a service
 */
export declare class StorageEventService implements OnDestroy {
    private readonly _eventStream;
    private readonly subscriptions;
    /**
     * Create e new instance.
     */
    constructor();
    /**
     * Gets a stream of storage events.
     */
    get stream(): Observable<StorageEvent>;
    /**
     * OnDestroy lifecycle hook. Clears the subscription.
     */
    ngOnDestroy(): void;
}
