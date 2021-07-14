import { Component, Input, HostBinding, Injector } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceBooleanProperty } from '@angular/cdk/coercion';
import { LoaderService } from './../services/spinner/loader.service';
export class DxcSpinnerComponent {
    constructor(utils, injector) {
        this.utils = utils;
        this.injector = injector;
        this.type = "indeterminate";
        this.alwaysShow = true;
        this._showValue = false;
        this.mode = "large";
        this.isOverlayed = false;
        this.isSmall = false;
        this.isLarge = true;
        this.defaultInputs = new BehaviorSubject({
            showValue: false,
            mode: "large"
        });
        this.show = false;
        this.loaderService = this.injector.get(LoaderService);
    }
    get showValue() {
        return this._showValue;
    }
    set showValue(value) {
        this._showValue = coerceBooleanProperty(value);
    }
    ngOnChanges(changes) {
        if (this.value || this.value === 0) {
            if (this.value <= 100 && this.value >= 0) {
                this.type = "determinate";
            }
            else {
                if (this.value > 100) {
                    this.type = "determinate";
                    this.value = 100;
                }
                else if (this.value < 0) {
                    this.type = "determinate";
                    this.value = 0;
                }
                else {
                    this.value = undefined;
                    this.type = "indeterminate";
                }
            }
        }
        else {
            this.type = "indeterminate";
        }
        if (this.mode === "overlay") {
            this.isOverlayed = true;
            this.isLarge = false;
            this.isSmall = false;
        }
        else if (this.mode === "small") {
            this.isOverlayed = false;
            this.isLarge = false;
            this.isSmall = true;
        }
        else if (this.mode === "large") {
            this.isOverlayed = false;
            this.isLarge = true;
            this.isSmall = false;
        }
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.value) {
            this.type = "determinate";
        }
        this.subscription = this.loaderService.loaderState
            .subscribe((state) => {
            this.show = state.show;
        });
    }
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
    `;
    }
}
DxcSpinnerComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-spinner",
                template: "<div class=\"spinnerContainer\" [hidden]=\"!(show || alwaysShow)\" [ngClass]=\"{\r\n    overlayed: mode === 'overlay',\r\n    smaller: mode === 'small',\r\n    larger: mode === 'large'\r\n  }\">\r\n  <div class=\"backOverlay\" *ngIf=\"mode === 'overlay'\"></div>\r\n  <mat-progress-spinner class=\"backCircle\" value=\"100\"></mat-progress-spinner>\r\n  <mat-progress-spinner value=\"{{ value }}\" mode=\"{{ type }}\" class=\"spinner\">\r\n  </mat-progress-spinner>\r\n  <div *ngIf=\"mode !== 'small'\" [ngClass]=\"{ notOverlayed: mode !== 'overlay' }\" class=\"labelsContainer\">\r\n    <p class=\"label\">{{ label }}</p>\r\n    <p class=\"value\" *ngIf=\"(value || value === 0) && showValue\">\r\n      {{ value }}%\r\n    </p>\r\n  </div>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host{display:inline-block}:host.large{height:140px;width:140px}:host.small{height:30px;width:30px}:host.overlay{height:100vh;left:0;position:fixed;top:0;width:100vw;z-index:1000}:host.overlay,:host .spinnerContainer{align-items:center;display:flex;justify-content:center}:host .spinnerContainer{height:inherit;position:relative;width:inherit}:host .spinnerContainer .backOverlay{height:100vh;left:0;opacity:1;position:fixed;top:0;transition:opacity 225ms cubic-bezier(.4,0,.2,1) 0ms;width:100vw}:host .spinnerContainer.overlayed{height:140px;width:140px}:host .spinnerContainer.notOverlayed{height:auto;left:0;position:fixed;top:0;width:auto;z-index:1}:host .spinnerContainer .mat-progress-spinner ::ng-deep,:host .spinnerContainer .mat-progress-spinner ::ng-deep svg,:host .spinnerContainer .mat-spinner ::ng-deep,:host .spinnerContainer .mat-spinner ::ng-deep svg{height:inherit!important;width:inherit!important}:host .spinnerContainer .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer .mat-spinner ::ng-deep circle{stroke-width:6px!important}:host .spinnerContainer.smaller .mat-progress-spinner ::ng-deep circle,:host .spinnerContainer.smaller .mat-spinner ::ng-deep circle{stroke-width:16px!important}:host .spinnerContainer .labelsContainer{display:block;font-family:var(--fontFamily);font-size:12px;margin:0 auto;position:absolute;width:110px}:host .spinnerContainer .labelsContainer p{margin:0}:host .spinnerContainer .labelsContainer p.label,:host .spinnerContainer .labelsContainer p.value{overflow:hidden;text-align:center;text-overflow:ellipsis;text-transform:uppercase;white-space:nowrap;width:100%}:host .mat-progress-spinner ::ng-deep,:host .mat-spinner ::ng-deep{position:absolute}:host .spinnerContainer .backOverlay{background-color:var(--spinner-overlayColor);opacity:.8}:host .spinnerContainer .labelsContainer{color:#fff}:host .spinnerContainer .labelsContainer.notOverlayed{color:var(--spinner-fontColor)}:host .mat-progress-spinner.backCircle ::ng-deep circle{stroke:var(--spinner-totalCircleColor)}:host .mat-progress-spinner.spinner ::ng-deep circle,:host .mat-spinner.spinner ::ng-deep circle{stroke:var(--spinner-trackCircleColor)}"]
            },] }
];
DxcSpinnerComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: Injector }
];
DxcSpinnerComponent.propDecorators = {
    value: [{ type: Input }],
    label: [{ type: Input }],
    alwaysShow: [{ type: Input }],
    showValue: [{ type: Input }],
    mode: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isOverlayed: [{ type: HostBinding, args: ["class.overlay",] }],
    isSmall: [{ type: HostBinding, args: ["class.small",] }],
    isLarge: [{ type: HostBinding, args: ["class.large",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNwaW5uZXIuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtc3Bpbm5lci9keGMtc3Bpbm5lci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsV0FBVyxFQUVYLFFBQVEsRUFDVCxNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQWdCLE1BQU0sTUFBTSxDQUFDO0FBQ3JELE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLHFCQUFxQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDOUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLHNDQUFzQyxDQUFDO0FBUXJFLE1BQU0sT0FBTyxtQkFBbUI7SUFnQzlCLFlBQW9CLEtBQWUsRUFBVSxRQUFrQjtRQUEzQyxVQUFLLEdBQUwsS0FBSyxDQUFVO1FBQVUsYUFBUSxHQUFSLFFBQVEsQ0FBVTtRQS9CL0QsU0FBSSxHQUFXLGVBQWUsQ0FBQztRQUd0QixlQUFVLEdBQUcsSUFBSSxDQUFDO1FBUW5CLGVBQVUsR0FBRyxLQUFLLENBQUM7UUFDbEIsU0FBSSxHQUFXLE9BQU8sQ0FBQztRQUtGLGdCQUFXLEdBQVksS0FBSyxDQUFDO1FBQy9CLFlBQU8sR0FBWSxLQUFLLENBQUM7UUFDekIsWUFBTyxHQUFZLElBQUksQ0FBQztRQUlwRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFNBQVMsRUFBRSxLQUFLO1lBQ2hCLElBQUksRUFBRSxPQUFPO1NBQ2QsQ0FBQyxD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QUUsQ0FBQyxFQUFFLENBQUM7UUFDMUUsSUFBSSxJQUFJLENBQUMsS0FBSyxFQUFFO1lBQ2QsSUFBSSxDQUFDLElBQUksR0FBRyxhQUFhLENBQUM7U0FDM0I7UUFDRCxJQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsV0FBVzthQUMvQyxTQUFTLENBQUMsQ0FBQyxLQUFrQixFQUFFLEVBQUU7WUFDaEMsSUFBSSxDQUFDLElBQUksR0FBRyxLQUFLLENBQUMsSUFBSSxDQUFDO1FBQ3pCLENBQUMsQ0FBQyxDQUFDO0lBQ1AsQ0FBQztJQUVELGVBQWUsQ0FBQyxNQUFNO1FBQ3BCLE9BQU8sR0FBRyxDQUFBO1FBQ04sSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQztLQUN2QyxDQUFDO0lBQ0osQ0FBQzs7O1lBakdGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsYUFBYTtnQkFDdkIsK3ZCQUEyQztnQkFFM0MsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOzthQUN0Qjs7O1lBVFEsUUFBUTtZQUpmLFFBQVE7OztvQkFnQlAsS0FBSztvQkFDTCxLQUFLO3lCQUNMLEtBQUs7d0JBQ0wsS0FBSzttQkFRTCxLQUFLO3FCQUNMLEtBQUs7d0JBRUwsV0FBVyxTQUFDLE9BQU87MEJBRW5CLFdBQVcsU0FBQyxlQUFlO3NCQUMzQixXQUFXLFNBQUMsYUFBYTtzQkFDekIsV0FBVyxTQUFDLGFBQWEiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBJbmplY3RvclxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCwgU3Vic2NyaXB0aW9uIH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuaW1wb3J0IHsgTG9hZGVyU2VydmljZSB9IGZyb20gJy4vLi4vc2VydmljZXMvc3Bpbm5lci9sb2FkZXIuc2VydmljZSc7XHJcbmltcG9ydCB7IExvYWRlclN0YXRlIH0gZnJvbSAnLi9keGMtc3Bpbm5lci5pbnRlcmZhY2UnO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtc3Bpbm5lclwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXNwaW5uZXIuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXNwaW5uZXIuY29tcG9uZW50LnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU3Bpbm5lckNvbXBvbmVudCB7XHJcbiAgdHlwZTogc3RyaW5nID0gXCJpbmRldGVybWluYXRlXCI7XHJcbiAgQElucHV0KCkgdmFsdWU6IG51bWJlcjtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGFsd2F5c1Nob3cgPSB0cnVlO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHNob3dWYWx1ZSgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9zaG93VmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzaG93VmFsdWUodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX3Nob3dWYWx1ZSA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3Nob3dWYWx1ZSA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZyA9IFwibGFyZ2VcIjtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5vdmVybGF5XCIpIGlzT3ZlcmxheWVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3Muc21hbGxcIikgaXNTbWFsbDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxhcmdlXCIpIGlzTGFyZ2U6IGJvb2xlYW4gPSB0cnVlO1xyXG5cclxuICBwcml2YXRlIGxvYWRlclNlcnZpY2U7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgc2hvd1ZhbHVlOiBmYWxzZSxcclxuICAgIG1vZGU6IFwibGFyZ2VcIlxyXG4gIH0pO1xyXG5cclxuICBwcml2YXRlIHN1YnNjcmlwdGlvbjogU3Vic2NyaXB0aW9uO1xyXG4gIHNob3cgPSBmYWxzZTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsIHByaXZhdGUgaW5qZWN0b3I6IEluamVjdG9yLCkge1xyXG4gICAgdGhpcy5sb2FkZXJTZXJ2aWNlID0gdGhpcy5pbmplY3Rvci5nZXQoTG9hZGVyU2VydmljZSk7XHJcbiAgIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnZhbHVlIHx8IHRoaXMudmFsdWUgPT09IDApIHtcclxuICAgICAgaWYgKHRoaXMudmFsdWUgPD0gMTAwICYmIHRoaXMudmFsdWUgPj0gMCkge1xyXG4gICAgICAgIHRoaXMudHlwZSA9IFwiZGV0ZXJtaW5hdGVcIjtcclxuICAgICAgfSBlbHNlIHtcclxuICAgICAgICBpZiAodGhpcy52YWx1ZSA+IDEwMCkge1xyXG4gICAgICAgICAgdGhpcy50eXBlID0gXCJkZXRlcm1pbmF0ZVwiO1xyXG4gICAgICAgICAgdGhpcy52YWx1ZSA9IDEwMDtcclxuICAgICAgICB9IGVsc2UgaWYgKHRoaXMudmFsdWUgPCAwKSB7XHJcbiAgICAgICAgICB0aGlzLnR5cGUgPSBcImRldGVybWluYXRlXCI7XHJcbiAgICAgICAgICB0aGlzLnZhbHVlID0gMDtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy52YWx1ZSA9IHVuZGVmaW5lZDtcclxuICAgICAgICAgIHRoaXMudHlwZSA9IFwiaW5kZXRlcm1pbmF0ZVwiO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy50eXBlID0gXCJpbmRldGVybWluYXRlXCI7XHJcbiAgICB9XHJcbiAgICBpZiAodGhpcy5tb2RlID09PSBcIm92ZXJsYXlcIikge1xyXG4gICAgICB0aGlzLmlzT3ZlcmxheWVkID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0xhcmdlID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNTbWFsbCA9IGZhbHNlO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLm1vZGUgPT09IFwic21hbGxcIikge1xyXG4gICAgICB0aGlzLmlzT3ZlcmxheWVkID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNMYXJnZSA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzU21hbGwgPSB0cnVlO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLm1vZGUgPT09IFwibGFyZ2VcIikge1xyXG4gICAgICB0aGlzLmlzT3ZlcmxheWVkID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNMYXJnZSA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNTbWFsbCA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCk6IHZvaWQge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnZhbHVlKSB7XHJcbiAgICAgIHRoaXMudHlwZSA9IFwiZGV0ZXJtaW5hdGVcIjtcclxuICAgIH1cclxuICAgIHRoaXMuc3Vic2NyaXB0aW9uID0gdGhpcy5sb2FkZXJTZXJ2aWNlLmxvYWRlclN0YXRlXHJcbiAgICAgIC5zdWJzY3JpYmUoKHN0YXRlOiBMb2FkZXJTdGF0ZSkgPT4ge1xyXG4gICAgICAgIHRoaXMuc2hvdyA9IHN0YXRlLnNob3c7XHJcbiAgICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=