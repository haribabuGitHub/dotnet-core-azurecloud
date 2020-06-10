/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabs/dxc-tab/dxc-tab.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, ViewChild, Output, EventEmitter, ChangeDetectorRef } from "@angular/core";
import { MatTab } from "@angular/material";
var DxcTabComponent = /** @class */ (function () {
    function DxcTabComponent(cdRef) {
        this.cdRef = cdRef;
        this.theme = "light";
        this.disabled = false;
        this.onClick = new EventEmitter();
        this.showDotIndicator = false;
    }
    /**
     * @return {?}
     */
    DxcTabComponent.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () {
        this.getLabelClass();
        if (this.matTab) {
            this.matTab.disabled = this.disabled;
            this.cdRef.detectChanges();
        }
    };
    /**
     * @return {?}
     */
    DxcTabComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        this.matTab.disabled = this.disabled;
    };
    /**
     * @return {?}
     */
    DxcTabComponent.prototype.onClickHandler = /**
     * @return {?}
     */
    function () {
        this.onClick.emit(this.id);
    };
    /**
     * @return {?}
     */
    DxcTabComponent.prototype.getLabelClass = /**
     * @return {?}
     */
    function () {
        if (this.iconSrc && this.label) {
            this.labelClass = "icon-text";
        }
        else if (!this.iconSrc) {
            this.labelClass = "only-text";
        }
        else {
            this.labelClass = "only-icon";
        }
    };
    DxcTabComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-tab",
                    template: "<mat-tab [disabled]=\"disabled\">\r\n  <ng-template mat-tab-label>\r\n    <div [ngClass]=\"labelClass\" (click)=\"onClickHandler()\">\r\n      <img *ngIf=\"iconSrc\" src=\"{{ iconSrc }}\" />\r\n      <div class=\"dxc-tab-label\">\r\n        <span>{{ label }}</span>\r\n      </div>\r\n    </div>\r\n  </ng-template>\r\n  <ng-content></ng-content>\r\n</mat-tab>\r\n"
                }] }
    ];
    /** @nocollapse */
    DxcTabComponent.ctorParameters = function () { return [
        { type: ChangeDetectorRef }
    ]; };
    DxcTabComponent.propDecorators = {
        label: [{ type: Input }],
        theme: [{ type: Input }],
        iconSrc: [{ type: Input }],
        disabled: [{ type: Input }],
        id: [{ type: Input }],
        onClick: [{ type: Output }],
        matTab: [{ type: ViewChild, args: [MatTab, { static: false },] }]
    };
    return DxcTabComponent;
}());
export { DxcTabComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhYnMvZHhjLXRhYi9keGMtdGFiLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUVMLFNBQVMsRUFHVCxNQUFNLEVBQ04sWUFBWSxFQUNaLGlCQUFpQixFQUNsQixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFFM0M7SUFtQkUseUJBQXNCLEtBQXdCO1FBQXhCLFVBQUssR0FBTCxLQUFLLENBQW1CO1FBWnJDLFVBQUssR0FBVyxPQUFPLENBQUM7UUFFeEIsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUV6QixZQUFPLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUc1QyxxQkFBZ0IsR0FBWSxLQUFLLENBQUM7SUFPbEMsQ0FBQzs7OztJQUVNLHFDQUFXOzs7SUFBbEI7UUFDRSxJQUFJLENBQUMsYUFBYSxFQUFFLENBQUM7UUFDckIsSUFBSSxJQUFJLENBQUMsTUFBTSxFQUFFO1lBQ2YsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQztZQUNyQyxJQUFJLENBQUMsS0FBSyxDQUFDLGFBQWEsRUFBRSxDQUFDO1NBRTVCO0lBQ0gsQ0FBQzs7OztJQUVNLHlDQUFlOzs7SUFBdEI7UUFDRSxJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDO0lBQ3ZDLENBQUM7Ozs7SUFFTSx3Q0FBYzs7O0lBQXJCO1FBQ0UsSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7SUFHRCx1Q0FBYTs7O0lBQWI7UUFDRSxJQUFJLElBQUksQ0FBQyxPQUFPLElBQUksSUFBSSxDQUFDLEtBQUssRUFBRTtZQUM5QixJQUFJLENBQUMsVUFBVSxHQUFHLFdBQVcsQ0FBQztTQUMvQjthQUFNLElBQUksQ0FBQyxJQUFJLENBQUMsT0FBTyxFQUFFO1lBQ3hCLElBQUksQ0FBQyxVQUFVLEdBQUcsV0FBVyxDQUFDO1NBQy9CO2FBQU07WUFDTCxJQUFJLENBQUMsVUFBVSxHQUFHLFdBQVcsQ0FBQztTQUMvQjtJQUNILENBQUM7O2dCQWpERixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLFNBQVM7b0JBQ25CLHdYQUF1QztpQkFDeEM7Ozs7Z0JBUEMsaUJBQWlCOzs7d0JBVWhCLEtBQUs7d0JBQ0wsS0FBSzswQkFDTCxLQUFLOzJCQUNMLEtBQUs7cUJBQ0wsS0FBSzswQkFDTCxNQUFNO3lCQUtOLFNBQVMsU0FBQyxNQUFNLEVBQUUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFOztJQWtDdEMsc0JBQUM7Q0FBQSxBQWxERCxJQWtEQztTQTlDWSxlQUFlOzs7SUFFMUIsZ0NBQXVCOztJQUN2QixnQ0FBaUM7O0lBQ2pDLGtDQUF5Qjs7SUFDekIsbUNBQW1DOztJQUNuQyw2QkFBb0I7O0lBQ3BCLGtDQUE0Qzs7SUFHNUMsMkNBQWtDOztJQUNsQyxxQ0FBbUI7O0lBQ25CLGlDQUNzQjs7Ozs7SUFFUixnQ0FBZ0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPbkNoYW5nZXMsXHJcbiAgVmlld0NoaWxkLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFNpbXBsZUNoYW5nZSxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIENoYW5nZURldGVjdG9yUmVmXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgTWF0VGFiIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdGFiXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtdGFiLmNvbXBvbmVudC5odG1sXCJcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RhYkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgLy9EZWZhdWx0IHZhbHVlc1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBpZDogbnVtYmVyO1xyXG4gIEBPdXRwdXQoKSBvbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG5cclxuICBzaG93RG90SW5kaWNhdG9yOiBib29sZWFuID0gZmFsc2U7XHJcbiAgbGFiZWxDbGFzczogc3RyaW5nO1xyXG4gIEBWaWV3Q2hpbGQoTWF0VGFiLCB7IHN0YXRpYzogZmFsc2UgfSlcclxuICBwdWJsaWMgbWF0VGFiOiBNYXRUYWI7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCAgcHJpdmF0ZSBjZFJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHtcclxuXHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7XHJcbiAgICB0aGlzLmdldExhYmVsQ2xhc3MoKTtcclxuICAgIGlmICh0aGlzLm1hdFRhYikge1xyXG4gICAgICB0aGlzLm1hdFRhYi5kaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgICAgIHRoaXMuY2RSZWYuZGV0ZWN0Q2hhbmdlcygpO1xyXG5cclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLm1hdFRhYi5kaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZXIoKTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCh0aGlzLmlkKTtcclxuICB9XHJcblxyXG5cclxuICBnZXRMYWJlbENsYXNzKCkge1xyXG4gICAgaWYgKHRoaXMuaWNvblNyYyAmJiB0aGlzLmxhYmVsKSB7XHJcbiAgICAgIHRoaXMubGFiZWxDbGFzcyA9IFwiaWNvbi10ZXh0XCI7XHJcbiAgICB9IGVsc2UgaWYgKCF0aGlzLmljb25TcmMpIHtcclxuICAgICAgdGhpcy5sYWJlbENsYXNzID0gXCJvbmx5LXRleHRcIjtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMubGFiZWxDbGFzcyA9IFwib25seS1pY29uXCI7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==