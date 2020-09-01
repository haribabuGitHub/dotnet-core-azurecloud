/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/size-detector/size-detector.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ElementRef, HostListener } from '@angular/core';
import { ResizeService } from '../size-detector.service';
import { SCREEN_SIZE } from '../size-detector.enum';
export class SizeDetectorComponent {
    /**
     * @param {?} elementRef
     * @param {?} resizeSvc
     */
    constructor(elementRef, resizeSvc) {
        this.elementRef = elementRef;
        this.resizeSvc = resizeSvc;
        this.prefix = 'is-';
        this.sizes = [
            {
                id: SCREEN_SIZE.XS, name: 'xs',
                css: `d-block d-sm-none`
            },
            {
                id: SCREEN_SIZE.SM, name: 'sm',
                css: `d-none d-sm-block d-md-none`
            },
            {
                id: SCREEN_SIZE.MD, name: 'md',
                css: `d-none d-md-block d-lg-none`
            },
            {
                id: SCREEN_SIZE.LG, name: 'lg',
                css: `d-none d-lg-block d-xl-none`
            },
            {
                id: SCREEN_SIZE.XL, name: 'xl',
                css: `d-none d-xl-block`
            },
        ];
    }
    /**
     * @return {?}
     */
    onResize() {
        this.detectScreenSize();
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.detectScreenSize();
    }
    /**
     * @private
     * @return {?}
     */
    detectScreenSize() {
        /** @type {?} */
        const currentSize = this.sizes.find((/**
         * @param {?} x
         * @return {?}
         */
        x => {
            /** @type {?} */
            const el = this.elementRef.nativeElement.querySelector(`.${this.prefix}${x.id}`);
            /** @type {?} */
            const isVisible = window.getComputedStyle(el).display != 'none';
            return isVisible;
        }));
        this.resizeSvc.onResize(currentSize.id);
    }
}
SizeDetectorComponent.decorators = [
    { type: Component, args: [{
                selector: 'app-size-detector',
                template: "<div style=\"display: none;\" *ngFor=\"let s of sizes\" class=\"{{s.css + ' ' + (prefix + s.id) }}\">{{s.name}}</div>\r\n",
                styles: [""]
            }] }
];
/** @nocollapse */
SizeDetectorComponent.ctorParameters = () => [
    { type: ElementRef },
    { type: ResizeService }
];
SizeDetectorComponent.propDecorators = {
    onResize: [{ type: HostListener, args: ["window:resize", [],] }]
};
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvc2l6ZS1kZXRlY3Rvci9zaXplLWRldGVjdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQWEsVUFBVSxFQUFpQixZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDOUYsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQU9wRCxNQUFNLE9BQU8scUJBQXFCOzs7OztJQXlCaEMsWUFBb0IsVUFBc0IsRUFDaEMsU0FBd0I7UUFEZCxlQUFVLEdBQVYsVUFBVSxDQUFZO1FBQ2hDLGNBQVMsR0FBVCxTQUFTLENBQWU7UUF6QmxDLFdBQU0sR0FBRyxLQUFLLENBQUM7UUFDZixVQUFLLEdBQUc7WUFDTjtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLG1CQUFtQjthQUN6QjtZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsNkJBQTZCO2FBQ25DO1lBQ0Q7Z0JBQ0UsRUFBRSxFQUFFLFdBQVcsQ0FBQyxFQUFFLEVBQUUsSUFBSSxFQUFFLElBQUk7Z0JBQzlCLEdBQUcsRUFBRSw2QkFBNkI7YUFDbkM7WUFDRDtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLDZCQUE2QjthQUNuQztZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsbUJBQW1CO2FBQ3pCO1NBQ0YsQ0FBQztJQUdvQyxDQUFDOzs7O0lBR3hDLFFBQVE7UUFDTCxJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztJQUMxQixDQUFDOzs7O0lBRUQsZUFBZTtRQUNiLElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO0lBQzFCLENBQUM7Ozs7O0lBRU8sZ0JBQWdCOztjQUNoQixXQUFXLEdBQUcsSUFBSSxDQUFDLEtBQUssQ0FBQyxJQUFJOzs7O1FBQUMsQ0FBQyxDQUFDLEVBQUU7O2tCQUNoQyxFQUFFLEdBQUcsSUFBSSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLElBQUksSUFBSSxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUMsRUFBRSxFQUFFLENBQUM7O2tCQUMxRSxTQUFTLEdBQUcsTUFBTSxDQUFDLGdCQUFnQixDQUFDLEVBQUUsQ0FBQyxDQUFDLE9BQU8sSUFBSSxNQUFNO1lBRS9ELE9BQU8sU0FBUyxDQUFDO1FBQ25CLENBQUMsRUFBQztRQUVGLElBQUksQ0FBQyxTQUFTLENBQUMsUUFBUSxDQUFDLFdBQVcsQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUMxQyxDQUFDOzs7WUFuREYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxtQkFBbUI7Z0JBQzdCLHFJQUE2Qzs7YUFFOUM7Ozs7WUFSOEIsVUFBVTtZQUNoQyxhQUFhOzs7dUJBb0NuQixZQUFZLFNBQUMsZUFBZSxFQUFFLEVBQUU7Ozs7SUEzQmpDLHVDQUFlOztJQUNmLHNDQXFCRTs7Ozs7SUFFVSwyQ0FBOEI7Ozs7O0lBQ3hDLDBDQUFnQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBBZnRlclZpZXdJbml0LCBIb3N0TGlzdGVuZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgUmVzaXplU2VydmljZSB9IGZyb20gJy4uL3NpemUtZGV0ZWN0b3Iuc2VydmljZSc7XHJcbmltcG9ydCB7IFNDUkVFTl9TSVpFIH0gZnJvbSAnLi4vc2l6ZS1kZXRlY3Rvci5lbnVtJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnYXBwLXNpemUtZGV0ZWN0b3InLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9zaXplLWRldGVjdG9yLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9zaXplLWRldGVjdG9yLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIFNpemVEZXRlY3RvckNvbXBvbmVudCBpbXBsZW1lbnRzIEFmdGVyVmlld0luaXQge1xyXG4gIHByZWZpeCA9ICdpcy0nO1xyXG4gIHNpemVzID0gW1xyXG4gICAge1xyXG4gICAgICBpZDogU0NSRUVOX1NJWkUuWFMsIG5hbWU6ICd4cycsXHJcbiAgICAgIGNzczogYGQtYmxvY2sgZC1zbS1ub25lYFxyXG4gICAgfSxcclxuICAgIHtcclxuICAgICAgaWQ6IFNDUkVFTl9TSVpFLlNNLCBuYW1lOiAnc20nLFxyXG4gICAgICBjc3M6IGBkLW5vbmUgZC1zbS1ibG9jayBkLW1kLW5vbmVgXHJcbiAgICB9LFxyXG4gICAge1xyXG4gICAgICBpZDogU0NSRUVOX1NJWkUuTUQsIG5hbWU6ICdtZCcsXHJcbiAgICAgIGNzczogYGQtbm9uZSBkLW1kLWJsb2NrIGQtbGctbm9uZWBcclxuICAgIH0sXHJcbiAgICB7XHJcbiAgICAgIGlkOiBTQ1JFRU5fU0laRS5MRywgbmFtZTogJ2xnJyxcclxuICAgICAgY3NzOiBgZC1ub25lIGQtbGctYmxvY2sgZC14bC1ub25lYFxyXG4gICAgfSxcclxuICAgIHtcclxuICAgICAgaWQ6IFNDUkVFTl9TSVpFLlhMLCBuYW1lOiAneGwnLFxyXG4gICAgICBjc3M6IGBkLW5vbmUgZC14bC1ibG9ja2BcclxuICAgIH0sXHJcbiAgXTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBlbGVtZW50UmVmOiBFbGVtZW50UmVmLFxyXG4gICAgcHJpdmF0ZSByZXNpemVTdmM6IFJlc2l6ZVNlcnZpY2UpIHsgfVxyXG5cclxuICBASG9zdExpc3RlbmVyKFwid2luZG93OnJlc2l6ZVwiLCBbXSlcclxuIG9uUmVzaXplKCkge1xyXG4gICAgdGhpcy5kZXRlY3RTY3JlZW5TaXplKCk7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmRldGVjdFNjcmVlblNpemUoKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZGV0ZWN0U2NyZWVuU2l6ZSgpIHtcclxuICAgIGNvbnN0IGN1cnJlbnRTaXplID0gdGhpcy5zaXplcy5maW5kKHggPT4ge1xyXG4gICAgICBjb25zdCBlbCA9IHRoaXMuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoYC4ke3RoaXMucHJlZml4fSR7eC5pZH1gKTtcclxuICAgICAgY29uc3QgaXNWaXNpYmxlID0gd2luZG93LmdldENvbXB1dGVkU3R5bGUoZWwpLmRpc3BsYXkgIT0gJ25vbmUnO1xyXG5cclxuICAgICAgcmV0dXJuIGlzVmlzaWJsZTtcclxuICAgIH0pO1xyXG5cclxuICAgIHRoaXMucmVzaXplU3ZjLm9uUmVzaXplKGN1cnJlbnRTaXplLmlkKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==