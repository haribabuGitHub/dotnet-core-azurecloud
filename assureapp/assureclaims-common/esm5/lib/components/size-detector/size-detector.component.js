/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/size-detector/size-detector.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ElementRef, HostListener } from '@angular/core';
import { ResizeService } from '../size-detector.service';
import { SCREEN_SIZE } from '../size-detector.enum';
var SizeDetectorComponent = /** @class */ (function () {
    function SizeDetectorComponent(elementRef, resizeSvc) {
        this.elementRef = elementRef;
        this.resizeSvc = resizeSvc;
        this.prefix = 'is-';
        this.sizes = [
            {
                id: SCREEN_SIZE.XS, name: 'xs',
                css: "d-block d-sm-none"
            },
            {
                id: SCREEN_SIZE.SM, name: 'sm',
                css: "d-none d-sm-block d-md-none"
            },
            {
                id: SCREEN_SIZE.MD, name: 'md',
                css: "d-none d-md-block d-lg-none"
            },
            {
                id: SCREEN_SIZE.LG, name: 'lg',
                css: "d-none d-lg-block d-xl-none"
            },
            {
                id: SCREEN_SIZE.XL, name: 'xl',
                css: "d-none d-xl-block"
            },
        ];
    }
    /**
     * @return {?}
     */
    SizeDetectorComponent.prototype.onResize = /**
     * @return {?}
     */
    function () {
        this.detectScreenSize();
    };
    /**
     * @return {?}
     */
    SizeDetectorComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        this.detectScreenSize();
    };
    /**
     * @private
     * @return {?}
     */
    SizeDetectorComponent.prototype.detectScreenSize = /**
     * @private
     * @return {?}
     */
    function () {
        var _this = this;
        /** @type {?} */
        var currentSize = this.sizes.find((/**
         * @param {?} x
         * @return {?}
         */
        function (x) {
            /** @type {?} */
            var el = _this.elementRef.nativeElement.querySelector("." + _this.prefix + x.id);
            /** @type {?} */
            var isVisible = window.getComputedStyle(el).display != 'none';
            return isVisible;
        }));
        this.resizeSvc.onResize(currentSize.id);
    };
    SizeDetectorComponent.decorators = [
        { type: Component, args: [{
                    selector: 'app-size-detector',
                    template: "<div style=\"display: none;\" *ngFor=\"let s of sizes\" class=\"{{s.css + ' ' + (prefix + s.id) }}\">{{s.name}}</div>\r\n",
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    SizeDetectorComponent.ctorParameters = function () { return [
        { type: ElementRef },
        { type: ResizeService }
    ]; };
    SizeDetectorComponent.propDecorators = {
        onResize: [{ type: HostListener, args: ["window:resize", [],] }]
    };
    return SizeDetectorComponent;
}());
export { SizeDetectorComponent };
if (false) {
    /** @type {?} */
    SizeDetectorComponent.prototype.prefix;
    /** @type {?} */
    SizeDetectorComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    SizeDetectorComponent.prototype.elementRef;
    /**
     * @type {?}
     * @private
     */
    SizeDetectorComponent.prototype.resizeSvc;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvc2l6ZS1kZXRlY3Rvci9zaXplLWRldGVjdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQWEsVUFBVSxFQUFpQixZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDOUYsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUVwRDtJQThCRSwrQkFBb0IsVUFBc0IsRUFDaEMsU0FBd0I7UUFEZCxlQUFVLEdBQVYsVUFBVSxDQUFZO1FBQ2hDLGNBQVMsR0FBVCxTQUFTLENBQWU7UUF6QmxDLFdBQU0sR0FBRyxLQUFLLENBQUM7UUFDZixVQUFLLEdBQUc7WUFDTjtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLG1CQUFtQjthQUN6QjtZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsNkJBQTZCO2FBQ25DO1lBQ0Q7Z0JBQ0UsRUFBRSxFQUFFLFdBQVcsQ0FBQyxFQUFFLEVBQUUsSUFBSSxFQUFFLElBQUk7Z0JBQzlCLEdBQUcsRUFBRSw2QkFBNkI7YUFDbkM7WUFDRDtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLDZCQUE2QjthQUNuQztZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsbUJBQW1CO2FBQ3pCO1NBQ0YsQ0FBQztJQUdvQyxDQUFDOzs7O0lBR3hDLHdDQUFROzs7SUFEUDtRQUVFLElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO0lBQzFCLENBQUM7Ozs7SUFFRCwrQ0FBZTs7O0lBQWY7UUFDRSxJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztJQUMxQixDQUFDOzs7OztJQUVPLGdEQUFnQjs7OztJQUF4QjtRQUFBLGlCQVNDOztZQVJPLFdBQVcsR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFDLElBQUk7Ozs7UUFBQyxVQUFBLENBQUM7O2dCQUM3QixFQUFFLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLE1BQUksS0FBSSxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUMsRUFBSSxDQUFDOztnQkFDMUUsU0FBUyxHQUFHLE1BQU0sQ0FBQyxnQkFBZ0IsQ0FBQyxFQUFFLENBQUMsQ0FBQyxPQUFPLElBQUksTUFBTTtZQUUvRCxPQUFPLFNBQVMsQ0FBQztRQUNuQixDQUFDLEVBQUM7UUFFRixJQUFJLENBQUMsU0FBUyxDQUFDLFFBQVEsQ0FBQyxXQUFXLENBQUMsRUFBRSxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7Z0JBbkRGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsbUJBQW1CO29CQUM3QixxSUFBNkM7O2lCQUU5Qzs7OztnQkFSOEIsVUFBVTtnQkFDaEMsYUFBYTs7OzJCQW9DbkIsWUFBWSxTQUFDLGVBQWUsRUFBRSxFQUFFOztJQW9CbkMsNEJBQUM7Q0FBQSxBQXJERCxJQXFEQztTQWhEWSxxQkFBcUI7OztJQUNoQyx1Q0FBZTs7SUFDZixzQ0FxQkU7Ozs7O0lBRVUsMkNBQThCOzs7OztJQUN4QywwQ0FBZ0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIFZpZXdDaGlsZCwgRWxlbWVudFJlZiwgQWZ0ZXJWaWV3SW5pdCwgSG9zdExpc3RlbmVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFJlc2l6ZVNlcnZpY2UgfSBmcm9tICcuLi9zaXplLWRldGVjdG9yLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBTQ1JFRU5fU0laRSB9IGZyb20gJy4uL3NpemUtZGV0ZWN0b3IuZW51bSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2FwcC1zaXplLWRldGVjdG9yJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vc2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vc2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTaXplRGV0ZWN0b3JDb21wb25lbnQgaW1wbGVtZW50cyBBZnRlclZpZXdJbml0IHtcclxuICBwcmVmaXggPSAnaXMtJztcclxuICBzaXplcyA9IFtcclxuICAgIHtcclxuICAgICAgaWQ6IFNDUkVFTl9TSVpFLlhTLCBuYW1lOiAneHMnLFxyXG4gICAgICBjc3M6IGBkLWJsb2NrIGQtc20tbm9uZWBcclxuICAgIH0sXHJcbiAgICB7XHJcbiAgICAgIGlkOiBTQ1JFRU5fU0laRS5TTSwgbmFtZTogJ3NtJyxcclxuICAgICAgY3NzOiBgZC1ub25lIGQtc20tYmxvY2sgZC1tZC1ub25lYFxyXG4gICAgfSxcclxuICAgIHtcclxuICAgICAgaWQ6IFNDUkVFTl9TSVpFLk1ELCBuYW1lOiAnbWQnLFxyXG4gICAgICBjc3M6IGBkLW5vbmUgZC1tZC1ibG9jayBkLWxnLW5vbmVgXHJcbiAgICB9LFxyXG4gICAge1xyXG4gICAgICBpZDogU0NSRUVOX1NJWkUuTEcsIG5hbWU6ICdsZycsXHJcbiAgICAgIGNzczogYGQtbm9uZSBkLWxnLWJsb2NrIGQteGwtbm9uZWBcclxuICAgIH0sXHJcbiAgICB7XHJcbiAgICAgIGlkOiBTQ1JFRU5fU0laRS5YTCwgbmFtZTogJ3hsJyxcclxuICAgICAgY3NzOiBgZC1ub25lIGQteGwtYmxvY2tgXHJcbiAgICB9LFxyXG4gIF07XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZWxlbWVudFJlZjogRWxlbWVudFJlZixcclxuICAgIHByaXZhdGUgcmVzaXplU3ZjOiBSZXNpemVTZXJ2aWNlKSB7IH1cclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcIndpbmRvdzpyZXNpemVcIiwgW10pXHJcbiBvblJlc2l6ZSgpIHtcclxuICAgIHRoaXMuZGV0ZWN0U2NyZWVuU2l6ZSgpO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCkge1xyXG4gICAgdGhpcy5kZXRlY3RTY3JlZW5TaXplKCk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGRldGVjdFNjcmVlblNpemUoKSB7XHJcbiAgICBjb25zdCBjdXJyZW50U2l6ZSA9IHRoaXMuc2l6ZXMuZmluZCh4ID0+IHtcclxuICAgICAgY29uc3QgZWwgPSB0aGlzLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKGAuJHt0aGlzLnByZWZpeH0ke3guaWR9YCk7XHJcbiAgICAgIGNvbnN0IGlzVmlzaWJsZSA9IHdpbmRvdy5nZXRDb21wdXRlZFN0eWxlKGVsKS5kaXNwbGF5ICE9ICdub25lJztcclxuXHJcbiAgICAgIHJldHVybiBpc1Zpc2libGU7XHJcbiAgICB9KTtcclxuXHJcbiAgICB0aGlzLnJlc2l6ZVN2Yy5vblJlc2l6ZShjdXJyZW50U2l6ZS5pZCk7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=