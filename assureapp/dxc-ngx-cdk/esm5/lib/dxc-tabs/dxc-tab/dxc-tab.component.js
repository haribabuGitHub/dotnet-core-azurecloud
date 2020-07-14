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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhYnMvZHhjLXRhYi9keGMtdGFiLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUVMLFNBQVMsRUFHVCxNQUFNLEVBQ04sWUFBWSxFQUNaLGlCQUFpQixFQUNsQixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFFM0M7SUFrQkUseUJBQXNCLEtBQXdCO1FBQXhCLFVBQUssR0FBTCxLQUFLLENBQW1CO1FBWHJDLFVBQUssR0FBVyxPQUFPLENBQUM7UUFFeEIsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUV6QixZQUFPLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUU1QyxxQkFBZ0IsR0FBWSxLQUFLLENBQUM7SUFPbEMsQ0FBQzs7OztJQUVNLHFDQUFXOzs7SUFBbEI7UUFDRSxJQUFJLENBQUMsYUFBYSxFQUFFLENBQUM7UUFDckIsSUFBSSxJQUFJLENBQUMsTUFBTSxFQUFFO1lBQ2YsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQztZQUNyQyxJQUFJLENBQUMsS0FBSyxDQUFDLGFBQWEsRUFBRSxDQUFDO1NBQzVCO0lBQ0gsQ0FBQzs7OztJQUVNLHlDQUFlOzs7SUFBdEI7UUFDRSxJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDO0lBQ3ZDLENBQUM7Ozs7SUFFTSx3Q0FBYzs7O0lBQXJCO1FBQ0UsSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLEVBQUUsQ0FBQyxDQUFDO0lBQzdCLENBQUM7Ozs7SUFHRCx1Q0FBYTs7O0lBQWI7UUFDRSxJQUFJLElBQUksQ0FBQyxPQUFPLElBQUksSUFBSSxDQUFDLEtBQUssRUFBRTtZQUM5QixJQUFJLENBQUMsVUFBVSxHQUFHLFdBQVcsQ0FBQztTQUMvQjthQUFNLElBQUksQ0FBQyxJQUFJLENBQUMsT0FBTyxFQUFFO1lBQ3hCLElBQUksQ0FBQyxVQUFVLEdBQUcsV0FBVyxDQUFDO1NBQy9CO2FBQU07WUFDTCxJQUFJLENBQUMsVUFBVSxHQUFHLFdBQVcsQ0FBQztTQUMvQjtJQUNILENBQUM7O2dCQS9DRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLFNBQVM7b0JBQ25CLHdYQUF1QztpQkFDeEM7Ozs7Z0JBUEMsaUJBQWlCOzs7d0JBVWhCLEtBQUs7d0JBQ0wsS0FBSzswQkFDTCxLQUFLOzJCQUNMLEtBQUs7cUJBQ0wsS0FBSzswQkFDTCxNQUFNO3lCQUlOLFNBQVMsU0FBQyxNQUFNLEVBQUUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFOztJQWlDdEMsc0JBQUM7Q0FBQSxBQWhERCxJQWdEQztTQTVDWSxlQUFlOzs7SUFFMUIsZ0NBQXVCOztJQUN2QixnQ0FBaUM7O0lBQ2pDLGtDQUF5Qjs7SUFDekIsbUNBQW1DOztJQUNuQyw2QkFBb0I7O0lBQ3BCLGtDQUE0Qzs7SUFFNUMsMkNBQWtDOztJQUNsQyxxQ0FBbUI7O0lBQ25CLGlDQUNzQjs7Ozs7SUFFUixnQ0FBZ0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPbkNoYW5nZXMsXHJcbiAgVmlld0NoaWxkLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFNpbXBsZUNoYW5nZSxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIENoYW5nZURldGVjdG9yUmVmXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgTWF0VGFiIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdGFiXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtdGFiLmNvbXBvbmVudC5odG1sXCJcclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RhYkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgLy9EZWZhdWx0IHZhbHVlc1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBpZDogbnVtYmVyO1xyXG4gIEBPdXRwdXQoKSBvbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHNob3dEb3RJbmRpY2F0b3I6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBsYWJlbENsYXNzOiBzdHJpbmc7XHJcbiAgQFZpZXdDaGlsZChNYXRUYWIsIHsgc3RhdGljOiBmYWxzZSB9KVxyXG4gIHB1YmxpYyBtYXRUYWI6IE1hdFRhYjtcclxuXHJcbiAgY29uc3RydWN0b3IoICBwcml2YXRlIGNkUmVmOiBDaGFuZ2VEZXRlY3RvclJlZikge1xyXG5cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcygpOiB2b2lkIHtcclxuICAgIHRoaXMuZ2V0TGFiZWxDbGFzcygpO1xyXG4gICAgaWYgKHRoaXMubWF0VGFiKSB7XHJcbiAgICAgIHRoaXMubWF0VGFiLmRpc2FibGVkID0gdGhpcy5kaXNhYmxlZDtcclxuICAgICAgdGhpcy5jZFJlZi5kZXRlY3RDaGFuZ2VzKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdBZnRlclZpZXdJbml0KCkge1xyXG4gICAgdGhpcy5tYXRUYWIuZGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGVyKCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQodGhpcy5pZCk7XHJcbiAgfVxyXG5cclxuXHJcbiAgZ2V0TGFiZWxDbGFzcygpIHtcclxuICAgIGlmICh0aGlzLmljb25TcmMgJiYgdGhpcy5sYWJlbCkge1xyXG4gICAgICB0aGlzLmxhYmVsQ2xhc3MgPSBcImljb24tdGV4dFwiO1xyXG4gICAgfSBlbHNlIGlmICghdGhpcy5pY29uU3JjKSB7XHJcbiAgICAgIHRoaXMubGFiZWxDbGFzcyA9IFwib25seS10ZXh0XCI7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmxhYmVsQ2xhc3MgPSBcIm9ubHktaWNvblwiO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=