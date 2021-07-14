import { Injectable } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import * as i0 from "@angular/core";
export class WizardService {
    constructor() {
        this.steps = undefined;
        this.innerCurrentStep = new BehaviorSubject(undefined);
        this.newCurrentStep = new BehaviorSubject(undefined);
        this.mode = new BehaviorSubject(undefined);
        this.tabIndexValue = new BehaviorSubject(0);
        this.innerCurrentStep.subscribe((newCurrent) => {
            if (this.steps && (newCurrent || newCurrent === 0)) {
                this.steps.forEach((element, index) => {
                    element.setIsCurrent(index === newCurrent, newCurrent);
                });
            }
        });
    }
    setSteps(steps) {
        this.steps = steps;
        if (this.steps) {
            this.steps.forEach((element, index) => {
                element.isFirst = index === 0;
                element.setIsLast(index === this.steps.length - 1);
                element.position = index;
                element.setIsCurrent(index === this.innerCurrentStep.value, this.innerCurrentStep.value);
            });
        }
    }
}
WizardService.ɵprov = i0.ɵɵdefineInjectable({ factory: function WizardService_Factory() { return new WizardService(); }, token: WizardService, providedIn: "root" });
WizardService.decorators = [
    { type: Injectable, args: [{
                providedIn: "root",
            },] }
];
WizardService.ctorParameters = () => [];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoid2l6YXJkLnNlcnZpY2UuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy13aXphcmQvc2VydmljZXMvd2l6YXJkLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFVBQVUsRUFBYSxNQUFNLGVBQWUsQ0FBQztBQUN0RCxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDOztBQU12QyxNQUFNLE9BQU8sYUFBYTtJQVd4QjtRQVZPLFVBQUssR0FBc0MsU0FBUyxDQUFDO1FBQ3JELHFCQUFnQixHQUE0QixJQUFJLGVBQWUsQ0FDcEUsU0FBUyxDQUNWLENBQUM7UUFDSyxtQkFBYyxHQUE0QixJQUFJLGVBQWUsQ0FDbEUsU0FBUyxDQUNWLENBQUM7UUFDSyxTQUFJLEdBQTRCLElBQUksZUFBZSxDQUFDLFNBQVMsQ0FBQyxDQUFDO1FBQy9ELGtCQUFhLEdBQTRCLElBQUksZUFBZSxDQUFDLENBQUMsQ0FBQyxDQUFDO1FBR3JFLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxTQUFTLENBQUMsQ0FBQyxVQUFVLEVBQUUsRUFBRTtZQUM3QyxJQUFJLElBQUksQ0FBQyxLQUFLLElBQUksQ0FBQyxVQUFVLElBQUksVUFBVSxLQUFLLENBQUMsQ0FBQyxFQUFFO2dCQUNsRCxJQUFJLENBQUMsS0FBSyxDQUFDLE9BQU8sQ0FBQyxDQUFDLE9BQU8sRUFBRSxLQUFLLEVBQUUsRUFBRTtvQkFDcEMsT0FBTyxDQUFDLFlBQVksQ0FBQyxLQUFLLEtBQUssVUFBVSxFQUFFLFVBQVUsQ0FBQyxDQUFDO2dCQUN6RCxDQUFDLENBQUMsQ0FBQzthQUNKO1FBQ0gsQ0FBQyxDQUFDLENBQUM7SUFDTCxDQUFDO0lBRU0sUUFBUSxDQUFDLEtBQXdDO1FBQ3RELElBQUksQ0FBQyxLQUFLLEdBQUcsS0FBSyxDQUFDO1FBQ25CLElBQUksSUFBSSxDQUFDLEtBQUssRUFBRTtZQUNkLElBQUksQ0FBQyxLQUFLLENBQUMsT0FBTyxDQUFDLENBQUMsT0FBTyxFQUFFLEtBQUssRUFBRSxFQUFFO2dCQUNwQyxPQUFPLENBQUMsT0FBTyxHQUFHLEtBQUssS0FBSyxDQUFDLENBQUM7Z0JBQzlCLE9BQU8sQ0FBQyxTQUFTLENBQUMsS0FBSyxLQUFLLElBQUksQ0FBQyxLQUFLLENBQUMsTUFBTSxHQUFHLENBQUMsQ0FBQyxDQUFDO2dCQUNuRCxPQUFPLENBQUMsUUFBUSxHQUFHLEtBQUssQ0FBQztnQkFDekIsT0FBTyxDQUFDLFlBQVksQ0FBQyxLQUFLLEtBQUssSUFBSSxDQUFDLGdCQUFnQixDQUFDLEtBQUssRUFBRSxJQUFJLENBQUMsZ0JBQWdCLENBQUMsS0FBSyxDQUFDLENBQUM7WUFDM0YsQ0FBQyxDQUFDLENBQUM7U0FDSjtJQUNILENBQUM7Ozs7WUFsQ0YsVUFBVSxTQUFDO2dCQUNWLFVBQVUsRUFBRSxNQUFNO2FBQ25CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgSW5qZWN0YWJsZSwgUXVlcnlMaXN0IH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgRHhjV2l6YXJkU3RlcENvbXBvbmVudCB9IGZyb20gXCIuLi9keGMtd2l6YXJkLXN0ZXAvZHhjLXdpemFyZC1zdGVwLmNvbXBvbmVudFwiO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46IFwicm9vdFwiLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgV2l6YXJkU2VydmljZSB7XHJcbiAgcHVibGljIHN0ZXBzOiBRdWVyeUxpc3Q8RHhjV2l6YXJkU3RlcENvbXBvbmVudD4gPSB1bmRlZmluZWQ7XHJcbiAgcHVibGljIGlubmVyQ3VycmVudFN0ZXA6IEJlaGF2aW9yU3ViamVjdDxudW1iZXI+ID0gbmV3IEJlaGF2aW9yU3ViamVjdChcclxuICAgIHVuZGVmaW5lZFxyXG4gICk7XHJcbiAgcHVibGljIG5ld0N1cnJlbnRTdGVwOiBCZWhhdmlvclN1YmplY3Q8bnVtYmVyPiA9IG5ldyBCZWhhdmlvclN1YmplY3QoXHJcbiAgICB1bmRlZmluZWRcclxuICApO1xyXG4gIHB1YmxpYyBtb2RlOiBCZWhhdmlvclN1YmplY3Q8c3RyaW5nPiA9IG5ldyBCZWhhdmlvclN1YmplY3QodW5kZWZpbmVkKTtcclxuICBwdWJsaWMgdGFiSW5kZXhWYWx1ZTogQmVoYXZpb3JTdWJqZWN0PG51bWJlcj4gPSBuZXcgQmVoYXZpb3JTdWJqZWN0KDApO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHtcclxuICAgIHRoaXMuaW5uZXJDdXJyZW50U3RlcC5zdWJzY3JpYmUoKG5ld0N1cnJlbnQpID0+IHtcclxuICAgICAgaWYgKHRoaXMuc3RlcHMgJiYgKG5ld0N1cnJlbnQgfHwgbmV3Q3VycmVudCA9PT0gMCkpIHtcclxuICAgICAgICB0aGlzLnN0ZXBzLmZvckVhY2goKGVsZW1lbnQsIGluZGV4KSA9PiB7XHJcbiAgICAgICAgICBlbGVtZW50LnNldElzQ3VycmVudChpbmRleCA9PT0gbmV3Q3VycmVudCwgbmV3Q3VycmVudCk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHNldFN0ZXBzKHN0ZXBzOiBRdWVyeUxpc3Q8RHhjV2l6YXJkU3RlcENvbXBvbmVudD4pOiB2b2lkIHtcclxuICAgIHRoaXMuc3RlcHMgPSBzdGVwcztcclxuICAgIGlmICh0aGlzLnN0ZXBzKSB7XHJcbiAgICAgIHRoaXMuc3RlcHMuZm9yRWFjaCgoZWxlbWVudCwgaW5kZXgpID0+IHtcclxuICAgICAgICBlbGVtZW50LmlzRmlyc3QgPSBpbmRleCA9PT0gMDtcclxuICAgICAgICBlbGVtZW50LnNldElzTGFzdChpbmRleCA9PT0gdGhpcy5zdGVwcy5sZW5ndGggLSAxKTtcclxuICAgICAgICBlbGVtZW50LnBvc2l0aW9uID0gaW5kZXg7XHJcbiAgICAgICAgZWxlbWVudC5zZXRJc0N1cnJlbnQoaW5kZXggPT09IHRoaXMuaW5uZXJDdXJyZW50U3RlcC52YWx1ZSwgdGhpcy5pbm5lckN1cnJlbnRTdGVwLnZhbHVlKTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==