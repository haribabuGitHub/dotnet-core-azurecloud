/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-date/dxc-mask.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Directive, ElementRef, Input } from "@angular/core";
import * as textMask from "vanilla-text-mask/dist/vanillaTextMask.js";
export class DXCMaskDirective {
    /**
     * @param {?} element
     */
    constructor(element) {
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
    ngOnInit() {
        this.createRegExFromFormat();
        this.maskedInputController = textMask.maskInput(Object.assign({ inputElement: this.element.nativeElement }, this.maskConfig));
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this.maskedInputController.destroy();
    }
    /**
     * @return {?}
     */
    ngOnChanges() {
        if (this.maskedInputController && this.element.nativeElement.value) {
            this.maskedInputController.textMaskInputElement.update(this.element.nativeElement.value);
        }
    }
    /**
     * @private
     * @return {?}
     */
    createRegExFromFormat() {
        this.maskConfig.showMask = this.dxcMask.showMask || false;
        for (let i = 0; i < this.dxcMask.format.length; i++) {
            if (this.dxcMask.format[i].toUpperCase() === this.dxcMask.format[i].toLowerCase()) {
                this.maskConfig.mask.push(this.dxcMask.format[i]);
            }
            else {
                this.maskConfig.mask.push(new RegExp("\\d"));
            }
        }
    }
}
DXCMaskDirective.decorators = [
    { type: Directive, args: [{
                selector: `[dxcMask]`
            },] }
];
/** @nocollapse */
DXCMaskDirective.ctorParameters = () => [
    { type: ElementRef }
];
DXCMaskDirective.propDecorators = {
    dxcMask: [{ type: Input }]
};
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLW1hc2suZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1kYXRlL2R4Yy1tYXNrLmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsVUFBVSxFQUNWLEtBQUssRUFJTixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEtBQUssUUFBUSxNQUFNLDJDQUEyQyxDQUFDO0FBS3RFLE1BQU0sT0FBTyxnQkFBZ0I7Ozs7SUFVM0IsWUFBb0IsT0FBbUI7UUFBbkIsWUFBTyxHQUFQLE9BQU8sQ0FBWTtRQVAvQixlQUFVLEdBQUc7WUFDbkIsSUFBSSxFQUFFLEVBQUU7WUFDUixRQUFRLEVBQUUsS0FBSztZQUNmLEtBQUssRUFBRSxJQUFJO1lBQ1gsZUFBZSxFQUFFLEdBQUc7U0FDckIsQ0FBQztJQUV3QyxDQUFDOzs7O0lBRTNDLFFBQVE7UUFDTixJQUFJLENBQUMscUJBQXFCLEVBQUUsQ0FBQztRQUM3QixJQUFJLENBQUMscUJBQXFCLEdBQUcsUUFBUSxDQUFDLFNBQVMsaUJBQzdDLFlBQVksRUFBRSxJQUFJLENBQUMsT0FBTyxDQUFDLGFBQWEsSUFDckMsSUFBSSxDQUFDLFVBQVUsRUFDbEIsQ0FBQztJQUNMLENBQUM7Ozs7SUFFRCxXQUFXO1FBQ1QsSUFBSSxDQUFDLHFCQUFxQixDQUFDLE9BQU8sRUFBRSxDQUFDO0lBQ3ZDLENBQUM7Ozs7SUFFRCxXQUFXO1FBQ1QsSUFBSSxJQUFJLENBQUMscUJBQXFCLElBQUksSUFBSSxDQUFDLE9BQU8sQ0FBQyxhQUFhLENBQUMsS0FBSyxFQUFFO1lBQ2xFLElBQUksQ0FBQyxxQkFBcUIsQ0FBQyxvQkFBb0IsQ0FBQyxNQUFNLENBQ3BELElBQUksQ0FBQyxPQUFPLENBQUMsYUFBYSxDQUFDLEtBQUssQ0FDakMsQ0FBQztTQUNIO0lBQ0gsQ0FBQzs7Ozs7SUFFTyxxQkFBcUI7UUFDM0IsSUFBSSxDQUFDLFVBQVUsQ0FBQyxRQUFRLEdBQUcsSUFBSSxDQUFDLE9BQU8sQ0FBQyxRQUFRLElBQUksS0FBSyxDQUFDO1FBQzFELEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7WUFDbkQsSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLENBQUMsQ0FBQyxXQUFXLEVBQUUsS0FBSyxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxDQUFDLENBQUMsQ0FBQyxXQUFXLEVBQUUsRUFBRTtnQkFDakYsSUFBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUM7YUFDbkQ7aUJBQU07Z0JBQ0wsSUFBSSxDQUFDLFVBQVUsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUM7YUFDOUM7U0FDRjtJQUNILENBQUM7OztZQTVDRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLFdBQVc7YUFDdEI7Ozs7WUFWQyxVQUFVOzs7c0JBWVQsS0FBSzs7OztJQUFOLG1DQUFzQjs7Ozs7SUFFdEIsc0NBS0U7O0lBQ0YsaURBQTJCOzs7OztJQUNmLG1DQUEyQiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgRGlyZWN0aXZlLFxyXG4gIEVsZW1lbnRSZWYsXHJcbiAgSW5wdXQsXHJcbiAgT25EZXN0cm95LFxyXG4gIE9uSW5pdCxcclxuICBPbkNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgKiBhcyB0ZXh0TWFzayBmcm9tIFwidmFuaWxsYS10ZXh0LW1hc2svZGlzdC92YW5pbGxhVGV4dE1hc2suanNcIjtcclxuXHJcbkBEaXJlY3RpdmUoe1xyXG4gIHNlbGVjdG9yOiBgW2R4Y01hc2tdYFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRFhDTWFza0RpcmVjdGl2ZSBpbXBsZW1lbnRzIE9uSW5pdCwgT25EZXN0cm95LCBPbkNoYW5nZXMge1xyXG4gIEBJbnB1dCgpIGR4Y01hc2s6IGFueTtcclxuXHJcbiAgcHJpdmF0ZSBtYXNrQ29uZmlnID0ge1xyXG4gICAgbWFzazogW10sXHJcbiAgICBzaG93TWFzazogZmFsc2UsXHJcbiAgICBndWlkZTogdHJ1ZSxcclxuICAgIHBsYWNlaG9sZGVyQ2hhcjogXCJfXCJcclxuICB9O1xyXG4gIG1hc2tlZElucHV0Q29udHJvbGxlcjogYW55O1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZWxlbWVudDogRWxlbWVudFJlZikge31cclxuXHJcbiAgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNyZWF0ZVJlZ0V4RnJvbUZvcm1hdCgpO1xyXG4gICAgdGhpcy5tYXNrZWRJbnB1dENvbnRyb2xsZXIgPSB0ZXh0TWFzay5tYXNrSW5wdXQoe1xyXG4gICAgICBpbnB1dEVsZW1lbnQ6IHRoaXMuZWxlbWVudC5uYXRpdmVFbGVtZW50LFxyXG4gICAgICAuLi50aGlzLm1hc2tDb25maWdcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLm1hc2tlZElucHV0Q29udHJvbGxlci5kZXN0cm95KCk7XHJcbiAgfVxyXG5cclxuICBuZ09uQ2hhbmdlcygpIHtcclxuICAgIGlmICh0aGlzLm1hc2tlZElucHV0Q29udHJvbGxlciAmJiB0aGlzLmVsZW1lbnQubmF0aXZlRWxlbWVudC52YWx1ZSkge1xyXG4gICAgICB0aGlzLm1hc2tlZElucHV0Q29udHJvbGxlci50ZXh0TWFza0lucHV0RWxlbWVudC51cGRhdGUoXHJcbiAgICAgICAgdGhpcy5lbGVtZW50Lm5hdGl2ZUVsZW1lbnQudmFsdWVcclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgY3JlYXRlUmVnRXhGcm9tRm9ybWF0KCk6IHZvaWQge1xyXG4gICAgdGhpcy5tYXNrQ29uZmlnLnNob3dNYXNrID0gdGhpcy5keGNNYXNrLnNob3dNYXNrIHx8IGZhbHNlO1xyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCB0aGlzLmR4Y01hc2suZm9ybWF0Lmxlbmd0aDsgaSsrKSB7XHJcbiAgICAgIGlmICh0aGlzLmR4Y01hc2suZm9ybWF0W2ldLnRvVXBwZXJDYXNlKCkgPT09IHRoaXMuZHhjTWFzay5mb3JtYXRbaV0udG9Mb3dlckNhc2UoKSkge1xyXG4gICAgICAgIHRoaXMubWFza0NvbmZpZy5tYXNrLnB1c2godGhpcy5keGNNYXNrLmZvcm1hdFtpXSk7XHJcbiAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgdGhpcy5tYXNrQ29uZmlnLm1hc2sucHVzaChuZXcgUmVnRXhwKFwiXFxcXGRcIikpO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==