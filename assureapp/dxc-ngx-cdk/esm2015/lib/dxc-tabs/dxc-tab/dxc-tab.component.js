/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabs/dxc-tab/dxc-tab.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, ViewChild, Output, EventEmitter, ChangeDetectorRef } from "@angular/core";
import { MatTab } from "@angular/material";
export class DxcTabComponent {
    /**
     * @param {?} cdRef
     */
    constructor(cdRef) {
        this.cdRef = cdRef;
        this.theme = "light";
        this.disabled = false;
        this.onClick = new EventEmitter();
        this.showDotIndicator = false;
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        this.getLabelClass();
        if (this.matTab) {
            this.matTab.disabled = this.disabled;
            this.cdRef.detectChanges();
        }
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.matTab.disabled = this.disabled;
    }
    /**
     * @return {?}
     */
    onClickHandler() {
        this.onClick.emit(this.id);
    }
    /**
     * @return {?}
     */
    getLabelClass() {
        if (this.iconSrc && this.label) {
            this.labelClass = "icon-text";
        }
        else if (!this.iconSrc) {
            this.labelClass = "only-text";
        }
        else {
            this.labelClass = "only-icon";
        }
    }
}
DxcTabComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-tab",
                template: "<mat-tab [disabled]=\"disabled\">\r\n  <ng-template mat-tab-label>\r\n    <div [ngClass]=\"labelClass\" (click)=\"onClickHandler()\">\r\n      <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n      <div class=\"dxc-tab-label\">\r\n        <span>{{ label }}</span>\r\n      </div>\r\n    </div>\r\n  </ng-template>\r\n  <ng-content></ng-content>\r\n</mat-tab>\r\n"
            }] }
];
/** @nocollapse */
DxcTabComponent.ctorParameters = () => [
    { type: ChangeDetectorRef }
];
DxcTabComponent.propDecorators = {
    label: [{ type: Input }],
    theme: [{ type: Input }],
    iconSrc: [{ type: Input }],
    disabled: [{ type: Input }],
    id: [{ type: Input }],
    onClick: [{ type: Output }],
    matTab: [{ type: ViewChild, args: [MatTab, { static: false },] }]
};
if (false) {
    /** @type {?} */
    DxcTabComponent.prototype.label;
    /** @type {?} */
    DxcTabComponent.prototype.theme;
    /** @type {?} */
    DxcTabComponent.prototype.iconSrc;
    /** @type {?} */
    DxcTabComponent.prototype.disabled;
    /** @type {?} */
    DxcTabComponent.prototype.id;
    /** @type {?} */
    DxcTabComponent.prototype.onClick;
    /** @type {?} */
    DxcTabComponent.prototype.showDotIndicator;
    /** @type {?} */
    DxcTabComponent.prototype.labelClass;
    /** @type {?} */
    DxcTabComponent.prototype.matTab;
    /**
     * @type {?}
     * @private
     */
    DxcTabComponent.prototype.cdRef;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhYnMvZHhjLXRhYi9keGMtdGFiLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUVMLFNBQVMsRUFHVCxNQUFNLEVBQ04sWUFBWSxFQUNaLGlCQUFpQixFQUNsQixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFNM0MsTUFBTSxPQUFPLGVBQWU7Ozs7SUFjMUIsWUFBc0IsS0FBd0I7UUFBeEIsVUFBSyxHQUFMLEtBQUssQ0FBbUI7UUFYckMsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUV4QixhQUFRLEdBQVksS0FBSyxDQUFDO1FBRXpCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVDLHFCQUFnQixHQUFZLEtBQUssQ0FBQztJQU9sQyxDQUFDOzs7O0lBRU0sV0FBVztRQUNoQixJQUFJLENBQUMsYUFBYSxFQUFFLENBQUM7UUFDckIsSUFBSSxJQUFJLENBQUMsTUFBTSxFQUFFO1lBQ2YsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQztZQUNyQyxJQUFJLENBQUMsS0FBSyxDQUFDLGFBQWEsRUFBRSxDQUFDO1NBQzVCO0lBQ0gsQ0FBQzs7OztJQUVNLGVBQWU7UUFDcEIsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQztJQUN2QyxDQUFDOzs7O0lBRU0sY0FBYztRQUNuQixJQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsRUFBRSxDQUFDLENBQUM7SUFDN0IsQ0FBQzs7OztJQUdELGFBQWE7UUFDWCxJQUFJLElBQUksQ0FBQyxPQUFPLElBQUksSUFBSSxDQUFDLEtBQUssRUFBRTtZQUM5QixJQUFJLENBQUMsVUFBVSxHQUFHLFdBQVcsQ0FBQztTQUMvQjthQUFNLElBQUksQ0FBQyxJQUFJLENBQUMsT0FBTyxFQUFFO1lBQ3hCLElBQUksQ0FBQyxVQUFVLEdBQUcsV0FBVyxDQUFDO1NBQy9CO2FBQU07WUFDTCxJQUFJLENBQUMsVUFBVSxHQUFHLFdBQVcsQ0FBQztTQUMvQjtJQUNILENBQUM7OztZQS9DRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLFNBQVM7Z0JBQ25CLHdYQUF1QzthQUN4Qzs7OztZQVBDLGlCQUFpQjs7O29CQVVoQixLQUFLO29CQUNMLEtBQUs7c0JBQ0wsS0FBSzt1QkFDTCxLQUFLO2lCQUNMLEtBQUs7c0JBQ0wsTUFBTTtxQkFJTixTQUFTLFNBQUMsTUFBTSxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTs7OztJQVRwQyxnQ0FBdUI7O0lBQ3ZCLGdDQUFpQzs7SUFDakMsa0NBQXlCOztJQUN6QixtQ0FBbUM7O0lBQ25DLDZCQUFvQjs7SUFDcEIsa0NBQTRDOztJQUU1QywyQ0FBa0M7O0lBQ2xDLHFDQUFtQjs7SUFDbkIsaUNBQ3NCOzs7OztJQUVSLGdDQUFnQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBWaWV3Q2hpbGQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgU2ltcGxlQ2hhbmdlLFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBNYXRUYWIgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWxcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10YWJcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10YWIuY29tcG9uZW50Lmh0bWxcIlxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGFiQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICAvL0RlZmF1bHQgdmFsdWVzXHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlkOiBudW1iZXI7XHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgc2hvd0RvdEluZGljYXRvcjogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGxhYmVsQ2xhc3M6IHN0cmluZztcclxuICBAVmlld0NoaWxkKE1hdFRhYiwgeyBzdGF0aWM6IGZhbHNlIH0pXHJcbiAgcHVibGljIG1hdFRhYjogTWF0VGFiO1xyXG5cclxuICBjb25zdHJ1Y3RvciggIHByaXZhdGUgY2RSZWY6IENoYW5nZURldGVjdG9yUmVmKSB7XHJcblxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5nZXRMYWJlbENsYXNzKCk7XHJcbiAgICBpZiAodGhpcy5tYXRUYWIpIHtcclxuICAgICAgdGhpcy5tYXRUYWIuZGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLm1hdFRhYi5kaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZXIoKTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCh0aGlzLmlkKTtcclxuICB9XHJcblxyXG5cclxuICBnZXRMYWJlbENsYXNzKCkge1xyXG4gICAgaWYgKHRoaXMuaWNvblNyYyAmJiB0aGlzLmxhYmVsKSB7XHJcbiAgICAgIHRoaXMubGFiZWxDbGFzcyA9IFwiaWNvbi10ZXh0XCI7XHJcbiAgICB9IGVsc2UgaWYgKCF0aGlzLmljb25TcmMpIHtcclxuICAgICAgdGhpcy5sYWJlbENsYXNzID0gXCJvbmx5LXRleHRcIjtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMubGFiZWxDbGFzcyA9IFwib25seS1pY29uXCI7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==