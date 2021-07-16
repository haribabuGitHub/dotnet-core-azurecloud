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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdGFicy9keGMtdGFiL2R4Yy10YWIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBRUwsU0FBUyxFQUdULE1BQU0sRUFDTixZQUFZLEVBQ1osaUJBQWlCLEVBQ2xCLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQU0zQyxNQUFNLE9BQU8sZUFBZTs7OztJQWMxQixZQUFzQixLQUF3QjtRQUF4QixVQUFLLEdBQUwsS0FBSyxDQUFtQjtRQVhyQyxVQUFLLEdBQVcsT0FBTyxDQUFDO1FBRXhCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFFekIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFFNUMscUJBQWdCLEdBQVksS0FBSyxDQUFDO0lBT2xDLENBQUM7Ozs7SUFFTSxXQUFXO1FBQ2hCLElBQUksQ0FBQyxhQUFhLEVBQUUsQ0FBQztRQUNyQixJQUFJLElBQUksQ0FBQyxNQUFNLEVBQUU7WUFDZixJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDO1lBQ3JDLElBQUksQ0FBQyxLQUFLLENBQUMsYUFBYSxFQUFFLENBQUM7U0FDNUI7SUFDSCxDQUFDOzs7O0lBRU0sZUFBZTtRQUNwQixJQUFJLENBQUMsTUFBTSxDQUFDLFFBQVEsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDO0lBQ3ZDLENBQUM7Ozs7SUFFTSxjQUFjO1FBQ25CLElBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUM3QixDQUFDOzs7O0lBR0QsYUFBYTtRQUNYLElBQUksSUFBSSxDQUFDLE9BQU8sSUFBSSxJQUFJLENBQUMsS0FBSyxFQUFFO1lBQzlCLElBQUksQ0FBQyxVQUFVLEdBQUcsV0FBVyxDQUFDO1NBQy9CO2FBQU0sSUFBSSxDQUFDLElBQUksQ0FBQyxPQUFPLEVBQUU7WUFDeEIsSUFBSSxDQUFDLFVBQVUsR0FBRyxXQUFXLENBQUM7U0FDL0I7YUFBTTtZQUNMLElBQUksQ0FBQyxVQUFVLEdBQUcsV0FBVyxDQUFDO1NBQy9CO0lBQ0gsQ0FBQzs7O1lBL0NGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsU0FBUztnQkFDbkIsd1hBQXVDO2FBQ3hDOzs7O1lBUEMsaUJBQWlCOzs7b0JBVWhCLEtBQUs7b0JBQ0wsS0FBSztzQkFDTCxLQUFLO3VCQUNMLEtBQUs7aUJBQ0wsS0FBSztzQkFDTCxNQUFNO3FCQUlOLFNBQVMsU0FBQyxNQUFNLEVBQUUsRUFBRSxNQUFNLEVBQUUsS0FBSyxFQUFFOzs7O0lBVHBDLGdDQUF1Qjs7SUFDdkIsZ0NBQWlDOztJQUNqQyxrQ0FBeUI7O0lBQ3pCLG1DQUFtQzs7SUFDbkMsNkJBQW9COztJQUNwQixrQ0FBNEM7O0lBRTVDLDJDQUFrQzs7SUFDbEMscUNBQW1COztJQUNuQixpQ0FDc0I7Ozs7O0lBRVIsZ0NBQWdDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFZpZXdDaGlsZCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2UsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBDaGFuZ2VEZXRlY3RvclJlZlxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IE1hdFRhYiB9IGZyb20gXCJAYW5ndWxhci9tYXRlcmlhbFwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXRhYlwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXRhYi5jb21wb25lbnQuaHRtbFwiXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUYWJDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIC8vRGVmYXVsdCB2YWx1ZXNcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmcgPSBcImxpZ2h0XCI7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgaWQ6IG51bWJlcjtcclxuICBAT3V0cHV0KCkgb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBzaG93RG90SW5kaWNhdG9yOiBib29sZWFuID0gZmFsc2U7XHJcbiAgbGFiZWxDbGFzczogc3RyaW5nO1xyXG4gIEBWaWV3Q2hpbGQoTWF0VGFiLCB7IHN0YXRpYzogZmFsc2UgfSlcclxuICBwdWJsaWMgbWF0VGFiOiBNYXRUYWI7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCAgcHJpdmF0ZSBjZFJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHtcclxuXHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoKTogdm9pZCB7XHJcbiAgICB0aGlzLmdldExhYmVsQ2xhc3MoKTtcclxuICAgIGlmICh0aGlzLm1hdFRhYikge1xyXG4gICAgICB0aGlzLm1hdFRhYi5kaXNhYmxlZCA9IHRoaXMuZGlzYWJsZWQ7XHJcbiAgICAgIHRoaXMuY2RSZWYuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMubWF0VGFiLmRpc2FibGVkID0gdGhpcy5kaXNhYmxlZDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGljay5lbWl0KHRoaXMuaWQpO1xyXG4gIH1cclxuXHJcblxyXG4gIGdldExhYmVsQ2xhc3MoKSB7XHJcbiAgICBpZiAodGhpcy5pY29uU3JjICYmIHRoaXMubGFiZWwpIHtcclxuICAgICAgdGhpcy5sYWJlbENsYXNzID0gXCJpY29uLXRleHRcIjtcclxuICAgIH0gZWxzZSBpZiAoIXRoaXMuaWNvblNyYykge1xyXG4gICAgICB0aGlzLmxhYmVsQ2xhc3MgPSBcIm9ubHktdGV4dFwiO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5sYWJlbENsYXNzID0gXCJvbmx5LWljb25cIjtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19