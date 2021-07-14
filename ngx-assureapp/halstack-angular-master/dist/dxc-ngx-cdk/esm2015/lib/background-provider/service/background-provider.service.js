import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs/internal/BehaviorSubject';
import * as i0 from "@angular/core";
export class BackgroundProviderService {
    constructor() {
        this.$changeColor = new BehaviorSubject('');
    }
    changeBackgroundColor(color) {
        this.$changeColor.next(color);
    }
}
BackgroundProviderService.ɵprov = i0.ɵɵdefineInjectable({ factory: function BackgroundProviderService_Factory() { return new BackgroundProviderService(); }, token: BackgroundProviderService, providedIn: "root" });
BackgroundProviderService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
BackgroundProviderService.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiYmFja2dyb3VuZC1wcm92aWRlci5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9iYWNrZ3JvdW5kLXByb3ZpZGVyL3NlcnZpY2UvYmFja2dyb3VuZC1wcm92aWRlci5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0MsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLCtCQUErQixDQUFDOztBQU9oRSxNQUFNLE9BQU8seUJBQXlCO0lBSXBDO1FBRkEsaUJBQVksR0FBRyxJQUFJLGVBQWUsQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUV4QixDQUFDO0lBRWhCLHFCQUFxQixDQUFDLEtBQUs7UUFDekIsSUFBSSxDQUFDLFlBQVksQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDaEMsQ0FBQzs7OztZQWJGLFVBQVUsU0FDVDtnQkFDRSxVQUFVLEVBQUUsTUFBTTthQUNuQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcy9pbnRlcm5hbC9CZWhhdmlvclN1YmplY3QnO1xyXG5cclxuQEluamVjdGFibGUoXHJcbiAge1xyXG4gICAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbiAgfVxyXG4pXHJcbmV4cG9ydCBjbGFzcyBCYWNrZ3JvdW5kUHJvdmlkZXJTZXJ2aWNlIHtcclxuXHJcbiAgJGNoYW5nZUNvbG9yID0gbmV3IEJlaGF2aW9yU3ViamVjdCgnJyk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkge31cclxuXHJcbiAgY2hhbmdlQmFja2dyb3VuZENvbG9yKGNvbG9yKSB7XHJcbiAgICB0aGlzLiRjaGFuZ2VDb2xvci5uZXh0KGNvbG9yKTtcclxuICB9XHJcbn1cclxuIl19