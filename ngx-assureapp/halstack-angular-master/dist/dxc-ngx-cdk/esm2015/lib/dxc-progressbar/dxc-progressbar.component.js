import { Component, Input, HostBinding } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceBooleanProperty } from '@angular/cdk/coercion';
export class DxcProgressbarComponent {
    constructor(utils) {
        this.utils = utils;
        this.mode = "indeterminate";
        this._overlay = false;
        this.isAbsolute = false;
        this.defaultInputs = new BehaviorSubject({
            showValue: false,
            mode: "large",
            overlay: false,
        });
    }
    get showValue() {
        return this._showValue;
    }
    set showValue(value) {
        this._showValue = coerceBooleanProperty(value);
    }
    get overlay() {
        return this._overlay;
    }
    set overlay(value) {
        this._overlay = coerceBooleanProperty(value);
    }
    ngOnChanges(changes) {
        if (this.value || this.value === 0) {
            if (this.value <= 100 && this.value >= 0) {
                this.mode = "determinate";
            }
            else {
                if (this.value > 100) {
                    this.mode = "determinate";
                    this.value = 100;
                }
                else if (this.value < 0) {
                    this.mode = "determinate";
                    this.value = 0;
                }
                else {
                    this.value = undefined;
                    this.mode = "indeterminate";
                }
            }
        }
        else {
            this.mode = "indeterminate";
        }
        if (this.overlay === true) {
            this.isAbsolute = true;
        }
        else {
            this.isAbsolute = false;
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
            this.mode = "determinate";
        }
    }
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      .backOverlay {
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        position: fixed;
        opacity: 1;
        ${inputs.overlay
            ? css `
              background-color: rgba(0, 0, 0, 0.7);
            `
            : css `
              background-color: transparent;
            `}
        transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
      }
    `;
    }
}
DxcProgressbarComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-progressbar",
                template: "<div class=\"progressContainer\" [ngClass]=\"[overlay ? 'overlayed' : '']\">\r\n  <div class=\"backOverlay\" *ngIf=\"overlay\"></div>\r\n  <div class=\"labelContainer\" [ngClass]=\"[overlay ? '' : 'notOverlayed']\">\r\n    <span class=\"label\" *ngIf=\"label\">{{ label }}</span>\r\n    <span class=\"value\" *ngIf=\"(value || value === 0) && showValue\"\r\n      >{{ value }}%</span\r\n    >\r\n  </div>\r\n  <mat-progress-bar value=\"{{ value }}\" mode=\"{{ mode }}\"></mat-progress-bar>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host{display:block;height:auto;max-width:80%;min-width:685px}:host .progressContainer{width:100%}:host.absolute{height:100%;margin:0;max-width:100%;position:absolute;width:100%}:host.absolute .labelContainer,:host.absolute ::ng-deep mat-progress-bar{width:80%}:host .backOverlay{background-color:var(--progressBar-overlayColor);bottom:0;left:0;opacity:.8;position:fixed;right:0;top:0;transition:opacity 225ms cubic-bezier(.4,0,.2,1) 0ms}:host .overlayed{align-items:center;display:flex;flex-direction:column;height:100%;justify-content:center;left:0;position:fixed;top:0;z-index:3120}:host ::ng-deep mat-progress-bar{border-radius:50px;height:9px;max-width:100%;min-width:685px;width:auto;z-index:1}:host ::ng-deep mat-progress-bar .mat-progress-bar-fill:after{background-color:var(--progressBar-trackLine)}:host ::ng-deep mat-progress-bar .mat-progress-bar-background{fill:transparent}:host .labelContainer{color:#fff;display:flex;font-family:var(--fontFamily);font-size:12px;margin-bottom:8px;max-width:100%;min-width:685px;z-index:1}:host .labelContainer .label{display:block;overflow:hidden;text-align:left;text-overflow:ellipsis;text-transform:uppercase;white-space:nowrap;width:95%}:host .labelContainer .value{display:inline-flex;justify-content:flex-end;width:5%}:host .notOverlayed{color:var(--progressBar-fontColor)}:host mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:var(--progressBar-totalLine)}"]
            },] }
];
DxcProgressbarComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcProgressbarComponent.propDecorators = {
    value: [{ type: Input }],
    label: [{ type: Input }],
    showValue: [{ type: Input }],
    overlay: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isAbsolute: [{ type: HostBinding, args: ["class.absolute",] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXByb2dyZXNzYmFyLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLXByb2dyZXNzYmFyL2R4Yy1wcm9ncmVzc2Jhci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsV0FBVyxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUM3RSxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUscUJBQXFCLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQVE5RCxNQUFNLE9BQU8sdUJBQXVCO0lBK0JsQyxZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQTlCbkMsU0FBSSxHQUFXLGVBQWUsQ0FBQztRQWtCdkIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUlNLGVBQVUsR0FBWSxLQUFLLENBQUM7UUFFM0Qsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxTQUFTLEVBQUUsS0FBSztZQUNoQixJQUFJLEVBQUUsT0FBTztZQUNiLE9BQU8sRUFBRSxLQUFLO1NBQ2YsQ0FBQyxDQUFDO0lBRW1DLENBQUM7SUEzQnZDLElBQ0ksU0FBUztRQUNYLE9BQU8sSUFBSSxDQUFDLFVBQVUsQ0FBQztJQUN6QixDQUFDO0lBQ0QsSUFBSSxTQUFTLENBQUMsS0FBYztRQUMxQixJQUFJLENBQUMsVUFBVSxHQUFHLHFCQUFxQixDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ2pELENBQUM7SUFFRCxJQUNJLE9BQU87UUFDVCxPQUFPLElBQUksQ0FBQyxRQUFRLENBQUM7SUFDdkIsQ0FBQztJQUNELElBQUksT0FBTyxDQUFDLEtBQWM7UUFDeEIsSUFBSSxDQUFDLFFBQVEsR0FBRyxxQkFBcUIsQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUMvQyxDQUFDO0lBZU0sV0FBVyxDQUFDLE9BQXNCO1FBQ3ZDLElBQUksSUFBSSxDQUFDLEtBQUssSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLENBQUMsRUFBRTtZQUNsQyxJQUFJLElBQUksQ0FBQyxLQUFLLElBQUksR0FBRyxJQUFJLElBQUksQ0FBQyxLQUFLLElBQUksQ0FBQyxFQUFFO2dCQUN4QyxJQUFJLENBQUMsSUFBSSxHQUFHLGFBQWEsQ0FBQzthQUMzQjtpQkFBTTtnQkFDTCxJQUFJLElBQUksQ0FBQyxLQUFLLEdBQUcsR0FBRyxFQUFFO29CQUNwQixJQUFJLENBQUMsSUFBSSxHQUFHLGFBQWEsQ0FBQztvQkFDMUIsSUFBSSxDQUFDLEtBQUssR0FBRyxHQUFHLENBQUM7aUJBQ2xCO3FCQUFNLElBQUksSUFBSSxDQUFDLEtBQUssR0FBRyxDQUFDLEVBQUU7b0JBQ3pCLElBQUksQ0FBQyxJQUFJLEdBQUcsYUFBYSxDQUFDO29CQUMxQixJQUFJLENBQUMsS0FBSyxHQUFHLENBQUMsQ0FBQztpQkFDaEI7cUJBQU07b0JBQ0wsSUFBSSxDQUFDLEtBQUssR0FBRyxTQUFTLENBQUM7b0JBQ3ZCLElBQUksQ0FBQyxJQUFJLEdBQUcsZUFBZSxDQUFDO2lCQUM3QjthQUNGO1NBQ0Y7YUFBTTtZQUNMLElBQUksQ0FBQyxJQUFJLEdBQUcsZUFBZSxDQUFDO1NBQzdCO1FBQ0QsSUFBSSxJQUFJLENBQUMsT0FBTyxLQUFLLElBQUksRUFBRTtZQUN6QixJQUFJLENBQUMsVUFBVSxHQUFHLElBQUksQ0FBQztTQUN4QjthQUFNO1lBQ0wsSUFBSSxDQUFDLFVBQVUsR0FBRyxLQUFLLENBQUM7U0FDekI7UUFDRCxNQUFNLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sRUFBRSxJQUFJLEVBQUUsRUFBRTtZQUMxRCxNQUFNLENBQUMsSUFBSSxDQUFDLEdBQUcsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDLFlBQVksQ0FBQztZQUMxQyxPQUFPLE1BQU0sQ0FBQztRQUNoQixDQUFDLEVBQUUsRUFBRSxDQUFDLENBQUM7UUFDUCxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksaUNBQU0sSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsR0FBSyxNQUFNLEVBQUcsQ0FBQztRQUN6RSxJQUFJLENBQUMsU0FBUyxHQUFHLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztJQUM1RSxDQUFDO0lBRU0sUUFBUTtRQUNiLElBQUksQ0FBQyxTQUFTLEdBQUcsR0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsRUFBRSxDQUFDO1FBRTFFLElBQUksSUFBSSxDQUFDLEtBQUssRUFBRTtZQUNkLElBQUksQ0FBQyxJQUFJLEdBQUcsYUFBYSxDQUFDO1NBQzNCO0lBQ0gsQ0FBQztJQUNELGVBQWUsQ0FBQyxNQUFNO1FBQ3BCLE9BQU8sR0FBRyxDQUFBO1FBQ04sSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQzs7Ozs7Ozs7VUFRbEMsTUFBTSxDQUFDLE9BQU87WUFDZCxDQUFDLENBQUMsR0FBRyxDQUFBOzthQUVGO1lBQ0gsQ0FBQyxDQUFDLEdBQUcsQ0FBQTs7YUFFRjs7O0tBR1IsQ0FBQztJQUNKLENBQUM7OztZQWxHRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGlCQUFpQjtnQkFDM0IsbWdCQUErQztnQkFFL0MsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOzthQUN0Qjs7O1lBUlEsUUFBUTs7O29CQVdkLEtBQUs7b0JBQ0wsS0FBSzt3QkFDTCxLQUFLO3NCQVFMLEtBQUs7cUJBUUwsS0FBSzt3QkFFTCxXQUFXLFNBQUMsT0FBTzt5QkFDbkIsV0FBVyxTQUFDLGdCQUFnQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgSW5wdXQsIEhvc3RCaW5kaW5nLCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1wcm9ncmVzc2JhclwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXByb2dyZXNzYmFyLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1wcm9ncmVzc2Jhci5jb21wb25lbnQuc2Nzc1wiXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc10sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNQcm9ncmVzc2JhckNvbXBvbmVudCB7XHJcbiAgbW9kZTogc3RyaW5nID0gXCJpbmRldGVybWluYXRlXCI7XHJcbiAgQElucHV0KCkgdmFsdWU6IG51bWJlcjtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHNob3dWYWx1ZSgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9zaG93VmFsdWU7XHJcbiAgfVxyXG4gIHNldCBzaG93VmFsdWUodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX3Nob3dWYWx1ZSA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3Nob3dWYWx1ZTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBvdmVybGF5KCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuX292ZXJsYXk7XHJcbiAgfVxyXG4gIHNldCBvdmVybGF5KHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9vdmVybGF5ID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfb3ZlcmxheSA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuYWJzb2x1dGVcIikgaXNBYnNvbHV0ZTogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHNob3dWYWx1ZTogZmFsc2UsXHJcbiAgICBtb2RlOiBcImxhcmdlXCIsXHJcbiAgICBvdmVybGF5OiBmYWxzZSxcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy52YWx1ZSB8fCB0aGlzLnZhbHVlID09PSAwKSB7XHJcbiAgICAgIGlmICh0aGlzLnZhbHVlIDw9IDEwMCAmJiB0aGlzLnZhbHVlID49IDApIHtcclxuICAgICAgICB0aGlzLm1vZGUgPSBcImRldGVybWluYXRlXCI7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgaWYgKHRoaXMudmFsdWUgPiAxMDApIHtcclxuICAgICAgICAgIHRoaXMubW9kZSA9IFwiZGV0ZXJtaW5hdGVcIjtcclxuICAgICAgICAgIHRoaXMudmFsdWUgPSAxMDA7XHJcbiAgICAgICAgfSBlbHNlIGlmICh0aGlzLnZhbHVlIDwgMCkge1xyXG4gICAgICAgICAgdGhpcy5tb2RlID0gXCJkZXRlcm1pbmF0ZVwiO1xyXG4gICAgICAgICAgdGhpcy52YWx1ZSA9IDA7XHJcbiAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgIHRoaXMudmFsdWUgPSB1bmRlZmluZWQ7XHJcbiAgICAgICAgICB0aGlzLm1vZGUgPSBcImluZGV0ZXJtaW5hdGVcIjtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMubW9kZSA9IFwiaW5kZXRlcm1pbmF0ZVwiO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMub3ZlcmxheSA9PT0gdHJ1ZSkge1xyXG4gICAgICB0aGlzLmlzQWJzb2x1dGUgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0Fic29sdXRlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG5cclxuICAgIGlmICh0aGlzLnZhbHVlKSB7XHJcbiAgICAgIHRoaXMubW9kZSA9IFwiZGV0ZXJtaW5hdGVcIjtcclxuICAgIH1cclxuICB9XHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIC5iYWNrT3ZlcmxheSB7XHJcbiAgICAgICAgdG9wOiAwO1xyXG4gICAgICAgIGxlZnQ6IDA7XHJcbiAgICAgICAgcmlnaHQ6IDA7XHJcbiAgICAgICAgYm90dG9tOiAwO1xyXG4gICAgICAgIHBvc2l0aW9uOiBmaXhlZDtcclxuICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgICR7aW5wdXRzLm92ZXJsYXlcclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHJnYmEoMCwgMCwgMCwgMC43KTtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgICAgOiBjc3NgXHJcbiAgICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdHJhbnNwYXJlbnQ7XHJcbiAgICAgICAgICAgIGB9XHJcbiAgICAgICAgdHJhbnNpdGlvbjogb3BhY2l0eSAyMjVtcyBjdWJpYy1iZXppZXIoMC40LCAwLCAwLjIsIDEpIDBtcztcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19