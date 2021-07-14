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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdGFicy9keGMtdGFiL2R4Yy10YWIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBRUwsU0FBUyxFQUdULE1BQU0sRUFDTixZQUFZLEVBQ1osaUJBQWlCLEVBQ2xCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUUzQztJQWtCRSx5QkFBc0IsS0FBd0I7UUFBeEIsVUFBSyxHQUFMLEtBQUssQ0FBbUI7UUFYckMsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUV4QixhQUFRLEdBQVksS0FBSyxDQUFDO1FBRXpCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVDLHFCQUFnQixHQUFZLEtBQUssQ0FBQztJQU9sQyxDQUFDOzs7O0lBRU0scUNBQVc7OztJQUFsQjtRQUNFLElBQUksQ0FBQyxhQUFhLEVBQUUsQ0FBQztRQUNyQixJQUFJLElBQUksQ0FBQyxNQUFNLEVBQUU7WUFDZixJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDO1lBQ3JDLElBQUksQ0FBQyxLQUFLLENBQUMsYUFBYSxFQUFFLENBQUM7U0FDNUI7SUFDSCxDQUFDOzs7O0lBRU0seUNBQWU7OztJQUF0QjtRQUNFLElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxHQUFHLElBQUksQ0FBQyxRQUFRLENBQUM7SUFDdkMsQ0FBQzs7OztJQUVNLHdDQUFjOzs7SUFBckI7UUFDRSxJQUFJLENBQUMsT0FBTyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsRUFBRSxDQUFDLENBQUM7SUFDN0IsQ0FBQzs7OztJQUdELHVDQUFhOzs7SUFBYjtRQUNFLElBQUksSUFBSSxDQUFDLE9BQU8sSUFBSSxJQUFJLENBQUMsS0FBSyxFQUFFO1lBQzlCLElBQUksQ0FBQyxVQUFVLEdBQUcsV0FBVyxDQUFDO1NBQy9CO2FBQU0sSUFBSSxDQUFDLElBQUksQ0FBQyxPQUFPLEVBQUU7WUFDeEIsSUFBSSxDQUFDLFVBQVUsR0FBRyxXQUFXLENBQUM7U0FDL0I7YUFBTTtZQUNMLElBQUksQ0FBQyxVQUFVLEdBQUcsV0FBVyxDQUFDO1NBQy9CO0lBQ0gsQ0FBQzs7Z0JBL0NGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsU0FBUztvQkFDbkIsd1hBQXVDO2lCQUN4Qzs7OztnQkFQQyxpQkFBaUI7Ozt3QkFVaEIsS0FBSzt3QkFDTCxLQUFLOzBCQUNMLEtBQUs7MkJBQ0wsS0FBSztxQkFDTCxLQUFLOzBCQUNMLE1BQU07eUJBSU4sU0FBUyxTQUFDLE1BQU0sRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7O0lBaUN0QyxzQkFBQztDQUFBLEFBaERELElBZ0RDO1NBNUNZLGVBQWU7OztJQUUxQixnQ0FBdUI7O0lBQ3ZCLGdDQUFpQzs7SUFDakMsa0NBQXlCOztJQUN6QixtQ0FBbUM7O0lBQ25DLDZCQUFvQjs7SUFDcEIsa0NBQTRDOztJQUU1QywyQ0FBa0M7O0lBQ2xDLHFDQUFtQjs7SUFDbkIsaUNBQ3NCOzs7OztJQUVSLGdDQUFnQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBWaWV3Q2hpbGQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgU2ltcGxlQ2hhbmdlLFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWZcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBNYXRUYWIgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWxcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10YWJcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10YWIuY29tcG9uZW50Lmh0bWxcIlxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGFiQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICAvL0RlZmF1bHQgdmFsdWVzXHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGlkOiBudW1iZXI7XHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgc2hvd0RvdEluZGljYXRvcjogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIGxhYmVsQ2xhc3M6IHN0cmluZztcclxuICBAVmlld0NoaWxkKE1hdFRhYiwgeyBzdGF0aWM6IGZhbHNlIH0pXHJcbiAgcHVibGljIG1hdFRhYjogTWF0VGFiO1xyXG5cclxuICBjb25zdHJ1Y3RvciggIHByaXZhdGUgY2RSZWY6IENoYW5nZURldGVjdG9yUmVmKSB7XHJcblxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKCk6IHZvaWQge1xyXG4gICAgdGhpcy5nZXRMYWJlbENsYXNzKCk7XHJcbiAgICBpZiAodGhpcy5tYXRUYWIpIHtcclxuICAgICAgdGhpcy5tYXRUYWIuZGlzYWJsZWQgPSB0aGlzLmRpc2FibGVkO1xyXG4gICAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLm1hdFRhYi5kaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZXIoKTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCh0aGlzLmlkKTtcclxuICB9XHJcblxyXG5cclxuICBnZXRMYWJlbENsYXNzKCkge1xyXG4gICAgaWYgKHRoaXMuaWNvblNyYyAmJiB0aGlzLmxhYmVsKSB7XHJcbiAgICAgIHRoaXMubGFiZWxDbGFzcyA9IFwiaWNvbi10ZXh0XCI7XHJcbiAgICB9IGVsc2UgaWYgKCF0aGlzLmljb25TcmMpIHtcclxuICAgICAgdGhpcy5sYWJlbENsYXNzID0gXCJvbmx5LXRleHRcIjtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMubGFiZWxDbGFzcyA9IFwib25seS1pY29uXCI7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==