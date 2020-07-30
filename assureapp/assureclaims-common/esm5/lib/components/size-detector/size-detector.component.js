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
                    template: "<div *ngFor=\"let s of sizes\" class=\"{{s.css + ' ' + (prefix + s.id) }}\">{{s.name}}</div>\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvc2l6ZS1kZXRlY3Rvci9zaXplLWRldGVjdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQWEsVUFBVSxFQUFpQixZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDOUYsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUVwRDtJQThCRSwrQkFBb0IsVUFBc0IsRUFDaEMsU0FBd0I7UUFEZCxlQUFVLEdBQVYsVUFBVSxDQUFZO1FBQ2hDLGNBQVMsR0FBVCxTQUFTLENBQWU7UUF6QmxDLFdBQU0sR0FBRyxLQUFLLENBQUM7UUFDZixVQUFLLEdBQUc7WUFDTjtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLG1CQUFtQjthQUN6QjtZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsNkJBQTZCO2FBQ25DO1lBQ0Q7Z0JBQ0UsRUFBRSxFQUFFLFdBQVcsQ0FBQyxFQUFFLEVBQUUsSUFBSSxFQUFFLElBQUk7Z0JBQzlCLEdBQUcsRUFBRSw2QkFBNkI7YUFDbkM7WUFDRDtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLDZCQUE2QjthQUNuQztZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsbUJBQW1CO2FBQ3pCO1NBQ0YsQ0FBQztJQUdvQyxDQUFDOzs7O0lBR3hDLHdDQUFROzs7SUFEUDtRQUVFLElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO0lBQzFCLENBQUM7Ozs7SUFFRCwrQ0FBZTs7O0lBQWY7UUFDRSxJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztJQUMxQixDQUFDOzs7OztJQUVPLGdEQUFnQjs7OztJQUF4QjtRQUFBLGlCQVNDOztZQVJPLFdBQVcsR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFDLElBQUk7Ozs7UUFBQyxVQUFBLENBQUM7O2dCQUM3QixFQUFFLEdBQUcsS0FBSSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLE1BQUksS0FBSSxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUMsRUFBSSxDQUFDOztnQkFDMUUsU0FBUyxHQUFHLE1BQU0sQ0FBQyxnQkFBZ0IsQ0FBQyxFQUFFLENBQUMsQ0FBQyxPQUFPLElBQUksTUFBTTtZQUUvRCxPQUFPLFNBQVMsQ0FBQztRQUNuQixDQUFDLEVBQUM7UUFFRixJQUFJLENBQUMsU0FBUyxDQUFDLFFBQVEsQ0FBQyxXQUFXLENBQUMsRUFBRSxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7Z0JBbkRGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsbUJBQW1CO29CQUM3QiwwR0FBNkM7O2lCQUU5Qzs7OztnQkFSOEIsVUFBVTtnQkFDaEMsYUFBYTs7OzJCQW9DbkIsWUFBWSxTQUFDLGVBQWUsRUFBRSxFQUFFOztJQW9CbkMsNEJBQUM7Q0FBQSxBQXJERCxJQXFEQztTQWhEWSxxQkFBcUI7OztJQUNoQyx1Q0FBZTs7SUFDZixzQ0FxQkU7Ozs7O0lBRVUsMkNBQThCOzs7OztJQUN4QywwQ0FBZ0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIFZpZXdDaGlsZCwgRWxlbWVudFJlZiwgQWZ0ZXJWaWV3SW5pdCwgSG9zdExpc3RlbmVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5pbXBvcnQgeyBSZXNpemVTZXJ2aWNlIH0gZnJvbSAnLi4vc2l6ZS1kZXRlY3Rvci5zZXJ2aWNlJztcbmltcG9ydCB7IFNDUkVFTl9TSVpFIH0gZnJvbSAnLi4vc2l6ZS1kZXRlY3Rvci5lbnVtJztcblxuQENvbXBvbmVudCh7XG4gIHNlbGVjdG9yOiAnYXBwLXNpemUtZGV0ZWN0b3InLFxuICB0ZW1wbGF0ZVVybDogJy4vc2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuaHRtbCcsXG4gIHN0eWxlVXJsczogWycuL3NpemUtZGV0ZWN0b3IuY29tcG9uZW50LnNjc3MnXVxufSlcbmV4cG9ydCBjbGFzcyBTaXplRGV0ZWN0b3JDb21wb25lbnQgaW1wbGVtZW50cyBBZnRlclZpZXdJbml0IHtcbiAgcHJlZml4ID0gJ2lzLSc7XG4gIHNpemVzID0gW1xuICAgIHtcbiAgICAgIGlkOiBTQ1JFRU5fU0laRS5YUywgbmFtZTogJ3hzJyxcbiAgICAgIGNzczogYGQtYmxvY2sgZC1zbS1ub25lYFxuICAgIH0sXG4gICAge1xuICAgICAgaWQ6IFNDUkVFTl9TSVpFLlNNLCBuYW1lOiAnc20nLFxuICAgICAgY3NzOiBgZC1ub25lIGQtc20tYmxvY2sgZC1tZC1ub25lYFxuICAgIH0sXG4gICAge1xuICAgICAgaWQ6IFNDUkVFTl9TSVpFLk1ELCBuYW1lOiAnbWQnLFxuICAgICAgY3NzOiBgZC1ub25lIGQtbWQtYmxvY2sgZC1sZy1ub25lYFxuICAgIH0sXG4gICAge1xuICAgICAgaWQ6IFNDUkVFTl9TSVpFLkxHLCBuYW1lOiAnbGcnLFxuICAgICAgY3NzOiBgZC1ub25lIGQtbGctYmxvY2sgZC14bC1ub25lYFxuICAgIH0sXG4gICAge1xuICAgICAgaWQ6IFNDUkVFTl9TSVpFLlhMLCBuYW1lOiAneGwnLFxuICAgICAgY3NzOiBgZC1ub25lIGQteGwtYmxvY2tgXG4gICAgfSxcbiAgXTtcblxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGVsZW1lbnRSZWY6IEVsZW1lbnRSZWYsXG4gICAgcHJpdmF0ZSByZXNpemVTdmM6IFJlc2l6ZVNlcnZpY2UpIHsgfVxuXG4gIEBIb3N0TGlzdGVuZXIoXCJ3aW5kb3c6cmVzaXplXCIsIFtdKVxuIG9uUmVzaXplKCkge1xuICAgIHRoaXMuZGV0ZWN0U2NyZWVuU2l6ZSgpO1xuICB9XG5cbiAgbmdBZnRlclZpZXdJbml0KCkge1xuICAgIHRoaXMuZGV0ZWN0U2NyZWVuU2l6ZSgpO1xuICB9XG5cbiAgcHJpdmF0ZSBkZXRlY3RTY3JlZW5TaXplKCkge1xuICAgIGNvbnN0IGN1cnJlbnRTaXplID0gdGhpcy5zaXplcy5maW5kKHggPT4ge1xuICAgICAgY29uc3QgZWwgPSB0aGlzLmVsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5xdWVyeVNlbGVjdG9yKGAuJHt0aGlzLnByZWZpeH0ke3guaWR9YCk7XG4gICAgICBjb25zdCBpc1Zpc2libGUgPSB3aW5kb3cuZ2V0Q29tcHV0ZWRTdHlsZShlbCkuZGlzcGxheSAhPSAnbm9uZSc7XG5cbiAgICAgIHJldHVybiBpc1Zpc2libGU7XG4gICAgfSk7XG5cbiAgICB0aGlzLnJlc2l6ZVN2Yy5vblJlc2l6ZShjdXJyZW50U2l6ZS5pZCk7XG4gIH1cblxufVxuIl19