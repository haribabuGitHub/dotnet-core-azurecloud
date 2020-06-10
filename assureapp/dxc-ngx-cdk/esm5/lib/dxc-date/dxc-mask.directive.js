/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-mask.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Directive, ElementRef, Input } from "@angular/core";
import * as textMask from "vanilla-text-mask/dist/vanillaTextMask.js";
var DXCMaskDirective = /** @class */ (function () {
    function DXCMaskDirective(element) {
        this.element = element;
        this.maskConfig = {
            mask: [],
            showMask: false,
            guide: true,
            placeholderChar: "_"
        };
    }
    /**
     * @return {?}
     */
    DXCMaskDirective.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.createRegExFromFormat();
        this.maskedInputController = textMask.maskInput(tslib_1.__assign({ inputElement: this.element.nativeElement }, this.maskConfig));
    };
    /**
     * @return {?}
     */
    DXCMaskDirective.prototype.ngOnDestroy = /**
     * @return {?}
     */
    function () {
        this.maskedInputController.destroy();
    };
    /**
     * @return {?}
     */
    DXCMaskDirective.prototype.ngOnChanges = /**
     * @return {?}
     */
    function () {
        if (this.maskedInputController && this.element.nativeElement.value) {
            this.maskedInputController.textMaskInputElement.update(this.element.nativeElement.value);
        }
    };
    /**
     * @private
     * @return {?}
     */
    DXCMaskDirective.prototype.createRegExFromFormat = /**
     * @private
     * @return {?}
     */
    function () {
        this.maskConfig.showMask = this.dxcMask.showMask || false;
        for (var i = 0; i < this.dxcMask.format.length; i++) {
            if (this.dxcMask.format[i].toUpperCase() === this.dxcMask.format[i].toLowerCase()) {
                this.maskConfig.mask.push(this.dxcMask.format[i]);
            }
            else {
                this.maskConfig.mask.push(new RegExp("\\d"));
            }
        }
    };
    DXCMaskDirective.decorators = [
        { type: Directive, args: [{
                    selector: "[dxcMask]"
                },] }
    ];
    /** @nocollapse */
    DXCMaskDirective.ctorParameters = function () { return [
        { type: ElementRef }
    ]; };
    DXCMaskDirective.propDecorators = {
        dxcMask: [{ type: Input }]
    };
    return DXCMaskDirective;
}());
export { DXCMaskDirective };
if (false) {
    /** @type {?} */
    DXCMaskDirective.prototype.dxcMask;
    /**
     * @type {?}
     * @private
     */
    DXCMaskDirective.prototype.maskConfig;
    /** @type {?} */
    DXCMaskDirective.prototype.maskedInputController;
    /**
     * @type {?}
     * @private
     */
    DXCMaskDirective.prototype.element;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLW1hc2suZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kYXRlL2R4Yy1tYXNrLmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULFVBQVUsRUFDVixLQUFLLEVBSU4sTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxLQUFLLFFBQVEsTUFBTSwyQ0FBMkMsQ0FBQztBQUV0RTtJQWFFLDBCQUFvQixPQUFtQjtRQUFuQixZQUFPLEdBQVAsT0FBTyxDQUFZO1FBUC9CLGVBQVUsR0FBRztZQUNuQixJQUFJLEVBQUUsRUFBRTtZQUNSLFFBQVEsRUFBRSxLQUFLO1lBQ2YsS0FBSyxFQUFFLElBQUk7WUFDWCxlQUFlLEVBQUUsR0FBRztTQUNyQixDQUFDO0lBRXdDLENBQUM7Ozs7SUFFM0MsbUNBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLHFCQUFxQixFQUFFLENBQUM7UUFDN0IsSUFBSSxDQUFDLHFCQUFxQixHQUFHLFFBQVEsQ0FBQyxTQUFTLG9CQUM3QyxZQUFZLEVBQUUsSUFBSSxDQUFDLE9BQU8sQ0FBQyxhQUFhLElBQ3JDLElBQUksQ0FBQyxVQUFVLEVBQ2xCLENBQUM7SUFDTCxDQUFDOzs7O0lBRUQsc0NBQVc7OztJQUFYO1FBQ0UsSUFBSSxDQUFDLHFCQUFxQixDQUFDLE9BQU8sRUFBRSxDQUFDO0lBQ3ZDLENBQUM7Ozs7SUFFRCxzQ0FBVzs7O0lBQVg7UUFDRSxJQUFJLElBQUksQ0FBQyxxQkFBcUIsSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLGFBQWEsQ0FBQyxLQUFLLEVBQUU7WUFDbEUsSUFBSSxDQUFDLHFCQUFxQixDQUFDLG9CQUFvQixDQUFDLE1BQU0sQ0FDcEQsSUFBSSxDQUFDLE9BQU8sQ0FBQyxhQUFhLENBQUMsS0FBSyxDQUNqQyxDQUFDO1NBQ0g7SUFDSCxDQUFDOzs7OztJQUVPLGdEQUFxQjs7OztJQUE3QjtRQUNFLElBQUksQ0FBQyxVQUFVLENBQUMsUUFBUSxHQUFHLElBQUksQ0FBQyxPQUFPLENBQUMsUUFBUSxJQUFJLEtBQUssQ0FBQztRQUMxRCxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRSxFQUFFO1lBQ25ELElBQUksSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLENBQUMsV0FBVyxFQUFFLEtBQUssSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLENBQUMsV0FBVyxFQUFFLEVBQUU7Z0JBQ2pGLElBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDO2FBQ25EO2lCQUFNO2dCQUNMLElBQUksQ0FBQyxVQUFVLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxJQUFJLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQyxDQUFDO2FBQzlDO1NBQ0Y7SUFDSCxDQUFDOztnQkE1Q0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxXQUFXO2lCQUN0Qjs7OztnQkFWQyxVQUFVOzs7MEJBWVQsS0FBSzs7SUF5Q1IsdUJBQUM7Q0FBQSxBQTdDRCxJQTZDQztTQTFDWSxnQkFBZ0I7OztJQUMzQixtQ0FBc0I7Ozs7O0lBRXRCLHNDQUtFOztJQUNGLGlEQUEyQjs7Ozs7SUFDZixtQ0FBMkIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIERpcmVjdGl2ZSxcclxuICBFbGVtZW50UmVmLFxyXG4gIElucHV0LFxyXG4gIE9uRGVzdHJveSxcclxuICBPbkluaXQsXHJcbiAgT25DaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0ICogYXMgdGV4dE1hc2sgZnJvbSBcInZhbmlsbGEtdGV4dC1tYXNrL2Rpc3QvdmFuaWxsYVRleHRNYXNrLmpzXCI7XHJcblxyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogYFtkeGNNYXNrXWBcclxufSlcclxuZXhwb3J0IGNsYXNzIERYQ01hc2tEaXJlY3RpdmUgaW1wbGVtZW50cyBPbkluaXQsIE9uRGVzdHJveSwgT25DaGFuZ2VzIHtcclxuICBASW5wdXQoKSBkeGNNYXNrOiBhbnk7XHJcblxyXG4gIHByaXZhdGUgbWFza0NvbmZpZyA9IHtcclxuICAgIG1hc2s6IFtdLFxyXG4gICAgc2hvd01hc2s6IGZhbHNlLFxyXG4gICAgZ3VpZGU6IHRydWUsXHJcbiAgICBwbGFjZWhvbGRlckNoYXI6IFwiX1wiXHJcbiAgfTtcclxuICBtYXNrZWRJbnB1dENvbnRyb2xsZXI6IGFueTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGVsZW1lbnQ6IEVsZW1lbnRSZWYpIHt9XHJcblxyXG4gIG5nT25Jbml0KCk6IHZvaWQge1xyXG4gICAgdGhpcy5jcmVhdGVSZWdFeEZyb21Gb3JtYXQoKTtcclxuICAgIHRoaXMubWFza2VkSW5wdXRDb250cm9sbGVyID0gdGV4dE1hc2subWFza0lucHV0KHtcclxuICAgICAgaW5wdXRFbGVtZW50OiB0aGlzLmVsZW1lbnQubmF0aXZlRWxlbWVudCxcclxuICAgICAgLi4udGhpcy5tYXNrQ29uZmlnXHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIG5nT25EZXN0cm95KCkge1xyXG4gICAgdGhpcy5tYXNrZWRJbnB1dENvbnRyb2xsZXIuZGVzdHJveSgpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoKSB7XHJcbiAgICBpZiAodGhpcy5tYXNrZWRJbnB1dENvbnRyb2xsZXIgJiYgdGhpcy5lbGVtZW50Lm5hdGl2ZUVsZW1lbnQudmFsdWUpIHtcclxuICAgICAgdGhpcy5tYXNrZWRJbnB1dENvbnRyb2xsZXIudGV4dE1hc2tJbnB1dEVsZW1lbnQudXBkYXRlKFxyXG4gICAgICAgIHRoaXMuZWxlbWVudC5uYXRpdmVFbGVtZW50LnZhbHVlXHJcbiAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNyZWF0ZVJlZ0V4RnJvbUZvcm1hdCgpOiB2b2lkIHtcclxuICAgIHRoaXMubWFza0NvbmZpZy5zaG93TWFzayA9IHRoaXMuZHhjTWFzay5zaG93TWFzayB8fCBmYWxzZTtcclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgdGhpcy5keGNNYXNrLmZvcm1hdC5sZW5ndGg7IGkrKykge1xyXG4gICAgICBpZiAodGhpcy5keGNNYXNrLmZvcm1hdFtpXS50b1VwcGVyQ2FzZSgpID09PSB0aGlzLmR4Y01hc2suZm9ybWF0W2ldLnRvTG93ZXJDYXNlKCkpIHtcclxuICAgICAgICB0aGlzLm1hc2tDb25maWcubWFzay5wdXNoKHRoaXMuZHhjTWFzay5mb3JtYXRbaV0pO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHRoaXMubWFza0NvbmZpZy5tYXNrLnB1c2gobmV3IFJlZ0V4cChcIlxcXFxkXCIpKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=