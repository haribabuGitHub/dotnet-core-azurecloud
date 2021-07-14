import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import * as i0 from "@angular/core";
export class SidenavService {
    constructor() {
        this._isShown = new BehaviorSubject(true);
        this.isMenuShown = this._isShown.asObservable();
        this._isPushMode = new BehaviorSubject(true);
        this.isPushMode = this._isPushMode.asObservable();
    }
    showMenu(state) {
        this._isShown.next(state);
    }
    setPushMode(isPushMode) {
        this._isPushMode.next(isPushMode);
    }
}
SidenavService.ɵprov = i0.ɵɵdefineInjectable({ factory: function SidenavService_Factory() { return new SidenavService(); }, token: SidenavService, providedIn: "root" });
SidenavService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
SidenavService.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2lkZW5hdi5zZXJ2aWNlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtYXBwbGljYXRpb24tbGF5b3V0L2R4Yy1hcHBsaWNhdGlvbi1sYXlvdXQtc2lkZW5hdi9zZXJ2aWNlcy9zaWRlbmF2LnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzQyxPQUFPLEVBQUUsZUFBZSxFQUFjLE1BQU0sTUFBTSxDQUFDOztBQUtuRCxNQUFNLE9BQU8sY0FBYztJQUV6QjtRQUVRLGFBQVEsR0FBNkIsSUFBSSxlQUFlLENBQUMsSUFBSSxDQUFDLENBQUM7UUFDaEUsZ0JBQVcsR0FBd0IsSUFBSSxDQUFDLFFBQVEsQ0FBQyxZQUFZLEVBQUUsQ0FBQztRQUUvRCxnQkFBVyxHQUE2QixJQUFJLGVBQWUsQ0FBQyxJQUFJLENBQUMsQ0FBQztRQUNuRSxlQUFVLEdBQXdCLElBQUksQ0FBQyxXQUFXLENBQUMsWUFBWSxFQUFFLENBQUM7SUFOekQsQ0FBQztJQVFWLFFBQVEsQ0FBQyxLQUFjO1FBQzVCLElBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQzVCLENBQUM7SUFFTSxXQUFXLENBQUMsVUFBVTtRQUMzQixJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxVQUFVLENBQUMsQ0FBQztJQUNwQyxDQUFDOzs7O1lBbkJGLFVBQVUsU0FBQztnQkFDVixVQUFVLEVBQUUsTUFBTTthQUNuQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0LCBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTaWRlbmF2U2VydmljZSB7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIHByaXZhdGUgX2lzU2hvd246IEJlaGF2aW9yU3ViamVjdDxib29sZWFuPiA9IG5ldyBCZWhhdmlvclN1YmplY3QodHJ1ZSk7XHJcbiAgcHVibGljIGlzTWVudVNob3duOiBPYnNlcnZhYmxlPGJvb2xlYW4+ID0gdGhpcy5faXNTaG93bi5hc09ic2VydmFibGUoKTtcclxuXHJcbiAgcHJpdmF0ZSBfaXNQdXNoTW9kZTogQmVoYXZpb3JTdWJqZWN0PGJvb2xlYW4+ID0gbmV3IEJlaGF2aW9yU3ViamVjdCh0cnVlKTtcclxuICBwdWJsaWMgaXNQdXNoTW9kZTogT2JzZXJ2YWJsZTxib29sZWFuPiA9IHRoaXMuX2lzUHVzaE1vZGUuYXNPYnNlcnZhYmxlKCk7XHJcblxyXG4gIHB1YmxpYyBzaG93TWVudShzdGF0ZTogYm9vbGVhbik6IHZvaWQge1xyXG4gICAgdGhpcy5faXNTaG93bi5uZXh0KHN0YXRlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBzZXRQdXNoTW9kZShpc1B1c2hNb2RlKTogdm9pZCB7XHJcbiAgICB0aGlzLl9pc1B1c2hNb2RlLm5leHQoaXNQdXNoTW9kZSk7XHJcbiAgfVxyXG59XHJcbiJdfQ==