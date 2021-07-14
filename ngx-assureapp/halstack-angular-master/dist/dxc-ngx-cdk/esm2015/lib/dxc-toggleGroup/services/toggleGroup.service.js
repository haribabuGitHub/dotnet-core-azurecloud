import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import * as i0 from "@angular/core";
export class ToggleGroupService {
    constructor() {
        this.selected = new BehaviorSubject(null);
        this.values = new BehaviorSubject(null);
        this.tabIndexValue = new BehaviorSubject(0);
    }
    setValues(newValues) {
        this.values.next(newValues);
    }
    setSelected(selected) {
        this.selected.next(selected);
    }
    setTabIndexValue(tabindex) {
        this.tabIndexValue.next(tabindex);
    }
}
ToggleGroupService.ɵprov = i0.ɵɵdefineInjectable({ factory: function ToggleGroupService_Factory() { return new ToggleGroupService(); }, token: ToggleGroupService, providedIn: "root" });
ToggleGroupService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
ToggleGroupService.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidG9nZ2xlR3JvdXAuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXRvZ2dsZUdyb3VwL3NlcnZpY2VzL3RvZ2dsZUdyb3VwLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzQyxPQUFPLEVBQUUsZUFBZSxFQUFjLE1BQU0sTUFBTSxDQUFDOztBQUtuRCxNQUFNLE9BQU8sa0JBQWtCO0lBRTdCO1FBRU8sYUFBUSxHQUF5QixJQUFJLGVBQWUsQ0FBQyxJQUFJLENBQUMsQ0FBQztRQUMzRCxXQUFNLEdBQWdDLElBQUksZUFBZSxDQUFDLElBQUksQ0FBQyxDQUFDO1FBQ2hFLGtCQUFhLEdBQXlCLElBQUksZUFBZSxDQUFDLENBQUMsQ0FBQyxDQUFDO0lBSnBELENBQUM7SUFNVixTQUFTLENBQUMsU0FBUztRQUN4QixJQUFJLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQztJQUM5QixDQUFDO0lBRU0sV0FBVyxDQUFDLFFBQVE7UUFDekIsSUFBSSxDQUFDLFFBQVEsQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLENBQUM7SUFDL0IsQ0FBQztJQUVNLGdCQUFnQixDQUFDLFFBQVE7UUFDOUIsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLENBQUM7SUFDcEMsQ0FBQzs7OztZQXJCRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCwgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgVG9nZ2xlR3JvdXBTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgcHVibGljIHNlbGVjdGVkOiBCZWhhdmlvclN1YmplY3Q8YW55PiA9IG5ldyBCZWhhdmlvclN1YmplY3QobnVsbCk7XHJcbiAgcHVibGljIHZhbHVlczogQmVoYXZpb3JTdWJqZWN0PEFycmF5PGFueT4+ID0gbmV3IEJlaGF2aW9yU3ViamVjdChudWxsKTtcclxuICBwdWJsaWMgdGFiSW5kZXhWYWx1ZTogQmVoYXZpb3JTdWJqZWN0PGFueT4gPSBuZXcgQmVoYXZpb3JTdWJqZWN0KDApO1xyXG5cclxuICBwdWJsaWMgc2V0VmFsdWVzKG5ld1ZhbHVlcyk6IHZvaWQge1xyXG4gICAgdGhpcy52YWx1ZXMubmV4dChuZXdWYWx1ZXMpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHNldFNlbGVjdGVkKHNlbGVjdGVkKTogdm9pZCB7XHJcbiAgICB0aGlzLnNlbGVjdGVkLm5leHQoc2VsZWN0ZWQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHNldFRhYkluZGV4VmFsdWUodGFiaW5kZXgpOiB2b2lkIHtcclxuICAgIHRoaXMudGFiSW5kZXhWYWx1ZS5uZXh0KHRhYmluZGV4KTtcclxuICB9XHJcbn1cclxuIl19