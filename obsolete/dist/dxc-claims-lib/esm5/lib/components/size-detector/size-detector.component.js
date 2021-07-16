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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3NpemUtZGV0ZWN0b3Ivc2l6ZS1kZXRlY3Rvci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFhLFVBQVUsRUFBaUIsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzlGLE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUN6RCxPQUFPLEVBQUUsV0FBVyxFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFFcEQ7SUE4QkUsK0JBQW9CLFVBQXNCLEVBQ2hDLFNBQXdCO1FBRGQsZUFBVSxHQUFWLFVBQVUsQ0FBWTtRQUNoQyxjQUFTLEdBQVQsU0FBUyxDQUFlO1FBekJsQyxXQUFNLEdBQUcsS0FBSyxDQUFDO1FBQ2YsVUFBSyxHQUFHO1lBQ047Z0JBQ0UsRUFBRSxFQUFFLFdBQVcsQ0FBQyxFQUFFLEVBQUUsSUFBSSxFQUFFLElBQUk7Z0JBQzlCLEdBQUcsRUFBRSxtQkFBbUI7YUFDekI7WUFDRDtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLDZCQUE2QjthQUNuQztZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsNkJBQTZCO2FBQ25DO1lBQ0Q7Z0JBQ0UsRUFBRSxFQUFFLFdBQVcsQ0FBQyxFQUFFLEVBQUUsSUFBSSxFQUFFLElBQUk7Z0JBQzlCLEdBQUcsRUFBRSw2QkFBNkI7YUFDbkM7WUFDRDtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLG1CQUFtQjthQUN6QjtTQUNGLENBQUM7SUFHb0MsQ0FBQzs7OztJQUd4Qyx3Q0FBUTs7O0lBRFA7UUFFRSxJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztJQUMxQixDQUFDOzs7O0lBRUQsK0NBQWU7OztJQUFmO1FBQ0UsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7SUFDMUIsQ0FBQzs7Ozs7SUFFTyxnREFBZ0I7Ozs7SUFBeEI7UUFBQSxpQkFTQzs7WUFSTyxXQUFXLEdBQUcsSUFBSSxDQUFDLEtBQUssQ0FBQyxJQUFJOzs7O1FBQUMsVUFBQSxDQUFDOztnQkFDN0IsRUFBRSxHQUFHLEtBQUksQ0FBQyxVQUFVLENBQUMsYUFBYSxDQUFDLGFBQWEsQ0FBQyxNQUFJLEtBQUksQ0FBQyxNQUFNLEdBQUcsQ0FBQyxDQUFDLEVBQUksQ0FBQzs7Z0JBQzFFLFNBQVMsR0FBRyxNQUFNLENBQUMsZ0JBQWdCLENBQUMsRUFBRSxDQUFDLENBQUMsT0FBTyxJQUFJLE1BQU07WUFFL0QsT0FBTyxTQUFTLENBQUM7UUFDbkIsQ0FBQyxFQUFDO1FBRUYsSUFBSSxDQUFDLFNBQVMsQ0FBQyxRQUFRLENBQUMsV0FBVyxDQUFDLEVBQUUsQ0FBQyxDQUFDO0lBQzFDLENBQUM7O2dCQW5ERixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLG1CQUFtQjtvQkFDN0IscUlBQTZDOztpQkFFOUM7Ozs7Z0JBUjhCLFVBQVU7Z0JBQ2hDLGFBQWE7OzsyQkFvQ25CLFlBQVksU0FBQyxlQUFlLEVBQUUsRUFBRTs7SUFvQm5DLDRCQUFDO0NBQUEsQUFyREQsSUFxREM7U0FoRFkscUJBQXFCOzs7SUFDaEMsdUNBQWU7O0lBQ2Ysc0NBcUJFOzs7OztJQUVVLDJDQUE4Qjs7Ozs7SUFDeEMsMENBQWdDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBWaWV3Q2hpbGQsIEVsZW1lbnRSZWYsIEFmdGVyVmlld0luaXQsIEhvc3RMaXN0ZW5lciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBSZXNpemVTZXJ2aWNlIH0gZnJvbSAnLi4vc2l6ZS1kZXRlY3Rvci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgU0NSRUVOX1NJWkUgfSBmcm9tICcuLi9zaXplLWRldGVjdG9yLmVudW0nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhcHAtc2l6ZS1kZXRlY3RvcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3NpemUtZGV0ZWN0b3IuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3NpemUtZGV0ZWN0b3IuY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2l6ZURldGVjdG9yQ29tcG9uZW50IGltcGxlbWVudHMgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgcHJlZml4ID0gJ2lzLSc7XHJcbiAgc2l6ZXMgPSBbXHJcbiAgICB7XHJcbiAgICAgIGlkOiBTQ1JFRU5fU0laRS5YUywgbmFtZTogJ3hzJyxcclxuICAgICAgY3NzOiBgZC1ibG9jayBkLXNtLW5vbmVgXHJcbiAgICB9LFxyXG4gICAge1xyXG4gICAgICBpZDogU0NSRUVOX1NJWkUuU00sIG5hbWU6ICdzbScsXHJcbiAgICAgIGNzczogYGQtbm9uZSBkLXNtLWJsb2NrIGQtbWQtbm9uZWBcclxuICAgIH0sXHJcbiAgICB7XHJcbiAgICAgIGlkOiBTQ1JFRU5fU0laRS5NRCwgbmFtZTogJ21kJyxcclxuICAgICAgY3NzOiBgZC1ub25lIGQtbWQtYmxvY2sgZC1sZy1ub25lYFxyXG4gICAgfSxcclxuICAgIHtcclxuICAgICAgaWQ6IFNDUkVFTl9TSVpFLkxHLCBuYW1lOiAnbGcnLFxyXG4gICAgICBjc3M6IGBkLW5vbmUgZC1sZy1ibG9jayBkLXhsLW5vbmVgXHJcbiAgICB9LFxyXG4gICAge1xyXG4gICAgICBpZDogU0NSRUVOX1NJWkUuWEwsIG5hbWU6ICd4bCcsXHJcbiAgICAgIGNzczogYGQtbm9uZSBkLXhsLWJsb2NrYFxyXG4gICAgfSxcclxuICBdO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIGVsZW1lbnRSZWY6IEVsZW1lbnRSZWYsXHJcbiAgICBwcml2YXRlIHJlc2l6ZVN2YzogUmVzaXplU2VydmljZSkgeyB9XHJcblxyXG4gIEBIb3N0TGlzdGVuZXIoXCJ3aW5kb3c6cmVzaXplXCIsIFtdKVxyXG4gb25SZXNpemUoKSB7XHJcbiAgICB0aGlzLmRldGVjdFNjcmVlblNpemUoKTtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuZGV0ZWN0U2NyZWVuU2l6ZSgpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBkZXRlY3RTY3JlZW5TaXplKCkge1xyXG4gICAgY29uc3QgY3VycmVudFNpemUgPSB0aGlzLnNpemVzLmZpbmQoeCA9PiB7XHJcbiAgICAgIGNvbnN0IGVsID0gdGhpcy5lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQucXVlcnlTZWxlY3RvcihgLiR7dGhpcy5wcmVmaXh9JHt4LmlkfWApO1xyXG4gICAgICBjb25zdCBpc1Zpc2libGUgPSB3aW5kb3cuZ2V0Q29tcHV0ZWRTdHlsZShlbCkuZGlzcGxheSAhPSAnbm9uZSc7XHJcblxyXG4gICAgICByZXR1cm4gaXNWaXNpYmxlO1xyXG4gICAgfSk7XHJcblxyXG4gICAgdGhpcy5yZXNpemVTdmMub25SZXNpemUoY3VycmVudFNpemUuaWQpO1xyXG4gIH1cclxuXHJcbn1cclxuIl19