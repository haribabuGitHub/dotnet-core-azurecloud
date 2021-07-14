import { Injectable } from '@angular/core';
import { fromEvent as observableFromEvent, BehaviorSubject, Subscription } from 'rxjs';
import { share, filter } from 'rxjs/operators';
import * as i0 from "@angular/core";
/**
 * Provides a service
 */
export class StorageEventService {
    /**
     * Create e new instance.
     */
    constructor() {
        this._eventStream = new BehaviorSubject(null);
        this.subscriptions = new Subscription();
        this.subscriptions.add(observableFromEvent(window, 'storage')
            .subscribe((ev) => this._eventStream.next(ev)));
    }
    /**
     * Gets a stream of storage events.
     */
    get stream() {
        return this._eventStream
            .asObservable().pipe(filter(ev => !!ev), share());
    }
    /**
     * OnDestroy lifecycle hook. Clears the subscription.
     */
    ngOnDestroy() {
        this.subscriptions.unsubscribe();
    }
}
StorageEventService.ɵprov = i0.ɵɵdefineInjectable({ factory: function StorageEventService_Factory() { return new StorageEventService(); }, token: StorageEventService, providedIn: "root" });
StorageEventService.decorators = [
    { type: Injectable, args: [{ providedIn: 'root' },] }
];
StorageEventService.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic3RvcmFnZS1ldmVudC5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9zZXJ2aWNlcy9sb2NhbHN0b3JhZ2Uvc3RvcmFnZS1ldmVudC5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQWEsTUFBTSxlQUFlLENBQUM7QUFDdEQsT0FBTyxFQUFFLFNBQVMsSUFBSSxtQkFBbUIsRUFBRSxlQUFlLEVBQWMsWUFBWSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ25HLE9BQU8sRUFBRSxLQUFLLEVBQUUsTUFBTSxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7O0FBRS9DOztHQUVHO0FBRUgsTUFBTSxPQUFPLG1CQUFtQjtJQUs5Qjs7T0FFRztJQUNIO1FBTmlCLGlCQUFZLEdBQWtDLElBQUksZUFBZSxDQUFlLElBQUksQ0FBQyxDQUFDO1FBQ3RGLGtCQUFhLEdBQUcsSUFBSSxZQUFZLEVBQUUsQ0FBQztRQU1sRCxJQUFJLENBQUMsYUFBYSxDQUFDLEdBQUcsQ0FDcEIsbUJBQW1CLENBQWUsTUFBTSxFQUFFLFNBQVMsQ0FBQzthQUNqRCxTQUFTLENBQUMsQ0FBQyxFQUFnQixFQUFFLEVBQUUsQ0FBQyxJQUFJLENBQUMsWUFBWSxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUMvRCxDQUFDO0lBQ0osQ0FBQztJQUVEOztPQUVHO0lBQ0gsSUFBVyxNQUFNO1FBQ2YsT0FBTyxJQUFJLENBQUMsWUFBWTthQUNyQixZQUFZLEVBQUUsQ0FBQyxJQUFJLENBQ2xCLE1BQU0sQ0FBQyxFQUFFLENBQUMsRUFBRSxDQUFDLENBQUMsQ0FBQyxFQUFFLENBQUMsRUFDbEIsS0FBSyxFQUFFLENBQ1IsQ0FBQztJQUNOLENBQUM7SUFFRDs7T0FFRztJQUNJLFdBQVc7UUFDaEIsSUFBSSxDQUFDLGFBQWEsQ0FBQyxXQUFXLEVBQUUsQ0FBQztJQUNuQyxDQUFDOzs7O1lBaENGLFVBQVUsU0FBQyxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlLCBPbkRlc3Ryb3kgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgZnJvbUV2ZW50IGFzIG9ic2VydmFibGVGcm9tRXZlbnQsIEJlaGF2aW9yU3ViamVjdCwgT2JzZXJ2YWJsZSwgU3Vic2NyaXB0aW9uIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IHNoYXJlLCBmaWx0ZXIgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcblxyXG4vKipcclxuICogUHJvdmlkZXMgYSBzZXJ2aWNlXHJcbiAqL1xyXG5ASW5qZWN0YWJsZSh7IHByb3ZpZGVkSW46ICdyb290JyB9KVxyXG5leHBvcnQgY2xhc3MgU3RvcmFnZUV2ZW50U2VydmljZSBpbXBsZW1lbnRzIE9uRGVzdHJveSB7XHJcblxyXG4gIHByaXZhdGUgcmVhZG9ubHkgX2V2ZW50U3RyZWFtOiBCZWhhdmlvclN1YmplY3Q8U3RvcmFnZUV2ZW50PiA9IG5ldyBCZWhhdmlvclN1YmplY3Q8U3RvcmFnZUV2ZW50PihudWxsKTtcclxuICBwcml2YXRlIHJlYWRvbmx5IHN1YnNjcmlwdGlvbnMgPSBuZXcgU3Vic2NyaXB0aW9uKCk7XHJcblxyXG4gIC8qKlxyXG4gICAqIENyZWF0ZSBlIG5ldyBpbnN0YW5jZS5cclxuICAgKi9cclxuICBjb25zdHJ1Y3RvcigpIHtcclxuICAgIHRoaXMuc3Vic2NyaXB0aW9ucy5hZGQoXHJcbiAgICAgIG9ic2VydmFibGVGcm9tRXZlbnQ8U3RvcmFnZUV2ZW50Pih3aW5kb3csICdzdG9yYWdlJylcclxuICAgICAgICAuc3Vic2NyaWJlKChldjogU3RvcmFnZUV2ZW50KSA9PiB0aGlzLl9ldmVudFN0cmVhbS5uZXh0KGV2KSlcclxuICAgICk7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKiBHZXRzIGEgc3RyZWFtIG9mIHN0b3JhZ2UgZXZlbnRzLlxyXG4gICAqL1xyXG4gIHB1YmxpYyBnZXQgc3RyZWFtKCk6IE9ic2VydmFibGU8U3RvcmFnZUV2ZW50PiB7XHJcbiAgICByZXR1cm4gdGhpcy5fZXZlbnRTdHJlYW1cclxuICAgICAgLmFzT2JzZXJ2YWJsZSgpLnBpcGUoXHJcbiAgICAgICAgZmlsdGVyKGV2ID0+ICEhZXYpLFxyXG4gICAgICAgIHNoYXJlKClcclxuICAgICAgKTtcclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIE9uRGVzdHJveSBsaWZlY3ljbGUgaG9vay4gQ2xlYXJzIHRoZSBzdWJzY3JpcHRpb24uXHJcbiAgICovXHJcbiAgcHVibGljIG5nT25EZXN0cm95KCk6IHZvaWQge1xyXG4gICAgdGhpcy5zdWJzY3JpcHRpb25zLnVuc3Vic2NyaWJlKCk7XHJcbiAgfVxyXG59XHJcbiJdfQ==