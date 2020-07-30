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
                template: "<div *ngFor=\"let s of sizes\" class=\"{{s.css + ' ' + (prefix + s.id) }}\">{{s.name}}</div>\n",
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvc2l6ZS1kZXRlY3Rvci9zaXplLWRldGVjdG9yLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQWEsVUFBVSxFQUFpQixZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDOUYsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBQ3pELE9BQU8sRUFBRSxXQUFXLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQU9wRCxNQUFNLE9BQU8scUJBQXFCOzs7OztJQXlCaEMsWUFBb0IsVUFBc0IsRUFDaEMsU0FBd0I7UUFEZCxlQUFVLEdBQVYsVUFBVSxDQUFZO1FBQ2hDLGNBQVMsR0FBVCxTQUFTLENBQWU7UUF6QmxDLFdBQU0sR0FBRyxLQUFLLENBQUM7UUFDZixVQUFLLEdBQUc7WUFDTjtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLG1CQUFtQjthQUN6QjtZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsNkJBQTZCO2FBQ25DO1lBQ0Q7Z0JBQ0UsRUFBRSxFQUFFLFdBQVcsQ0FBQyxFQUFFLEVBQUUsSUFBSSxFQUFFLElBQUk7Z0JBQzlCLEdBQUcsRUFBRSw2QkFBNkI7YUFDbkM7WUFDRDtnQkFDRSxFQUFFLEVBQUUsV0FBVyxDQUFDLEVBQUUsRUFBRSxJQUFJLEVBQUUsSUFBSTtnQkFDOUIsR0FBRyxFQUFFLDZCQUE2QjthQUNuQztZQUNEO2dCQUNFLEVBQUUsRUFBRSxXQUFXLENBQUMsRUFBRSxFQUFFLElBQUksRUFBRSxJQUFJO2dCQUM5QixHQUFHLEVBQUUsbUJBQW1CO2FBQ3pCO1NBQ0YsQ0FBQztJQUdvQyxDQUFDOzs7O0lBR3hDLFFBQVE7UUFDTCxJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztJQUMxQixDQUFDOzs7O0lBRUQsZUFBZTtRQUNiLElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO0lBQzFCLENBQUM7Ozs7O0lBRU8sZ0JBQWdCOztjQUNoQixXQUFXLEdBQUcsSUFBSSxDQUFDLEtBQUssQ0FBQyxJQUFJOzs7O1FBQUMsQ0FBQyxDQUFDLEVBQUU7O2tCQUNoQyxFQUFFLEdBQUcsSUFBSSxDQUFDLFVBQVUsQ0FBQyxhQUFhLENBQUMsYUFBYSxDQUFDLElBQUksSUFBSSxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUMsRUFBRSxFQUFFLENBQUM7O2tCQUMxRSxTQUFTLEdBQUcsTUFBTSxDQUFDLGdCQUFnQixDQUFDLEVBQUUsQ0FBQyxDQUFDLE9BQU8sSUFBSSxNQUFNO1lBRS9ELE9BQU8sU0FBUyxDQUFDO1FBQ25CLENBQUMsRUFBQztRQUVGLElBQUksQ0FBQyxTQUFTLENBQUMsUUFBUSxDQUFDLFdBQVcsQ0FBQyxFQUFFLENBQUMsQ0FBQztJQUMxQyxDQUFDOzs7WUFuREYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxtQkFBbUI7Z0JBQzdCLDBHQUE2Qzs7YUFFOUM7Ozs7WUFSOEIsVUFBVTtZQUNoQyxhQUFhOzs7dUJBb0NuQixZQUFZLFNBQUMsZUFBZSxFQUFFLEVBQUU7Ozs7SUEzQmpDLHVDQUFlOztJQUNmLHNDQXFCRTs7Ozs7SUFFVSwyQ0FBOEI7Ozs7O0lBQ3hDLDBDQUFnQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgVmlld0NoaWxkLCBFbGVtZW50UmVmLCBBZnRlclZpZXdJbml0LCBIb3N0TGlzdGVuZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IFJlc2l6ZVNlcnZpY2UgfSBmcm9tICcuLi9zaXplLWRldGVjdG9yLnNlcnZpY2UnO1xuaW1wb3J0IHsgU0NSRUVOX1NJWkUgfSBmcm9tICcuLi9zaXplLWRldGVjdG9yLmVudW0nO1xuXG5AQ29tcG9uZW50KHtcbiAgc2VsZWN0b3I6ICdhcHAtc2l6ZS1kZXRlY3RvcicsXG4gIHRlbXBsYXRlVXJsOiAnLi9zaXplLWRldGVjdG9yLmNvbXBvbmVudC5odG1sJyxcbiAgc3R5bGVVcmxzOiBbJy4vc2l6ZS1kZXRlY3Rvci5jb21wb25lbnQuc2NzcyddXG59KVxuZXhwb3J0IGNsYXNzIFNpemVEZXRlY3RvckNvbXBvbmVudCBpbXBsZW1lbnRzIEFmdGVyVmlld0luaXQge1xuICBwcmVmaXggPSAnaXMtJztcbiAgc2l6ZXMgPSBbXG4gICAge1xuICAgICAgaWQ6IFNDUkVFTl9TSVpFLlhTLCBuYW1lOiAneHMnLFxuICAgICAgY3NzOiBgZC1ibG9jayBkLXNtLW5vbmVgXG4gICAgfSxcbiAgICB7XG4gICAgICBpZDogU0NSRUVOX1NJWkUuU00sIG5hbWU6ICdzbScsXG4gICAgICBjc3M6IGBkLW5vbmUgZC1zbS1ibG9jayBkLW1kLW5vbmVgXG4gICAgfSxcbiAgICB7XG4gICAgICBpZDogU0NSRUVOX1NJWkUuTUQsIG5hbWU6ICdtZCcsXG4gICAgICBjc3M6IGBkLW5vbmUgZC1tZC1ibG9jayBkLWxnLW5vbmVgXG4gICAgfSxcbiAgICB7XG4gICAgICBpZDogU0NSRUVOX1NJWkUuTEcsIG5hbWU6ICdsZycsXG4gICAgICBjc3M6IGBkLW5vbmUgZC1sZy1ibG9jayBkLXhsLW5vbmVgXG4gICAgfSxcbiAgICB7XG4gICAgICBpZDogU0NSRUVOX1NJWkUuWEwsIG5hbWU6ICd4bCcsXG4gICAgICBjc3M6IGBkLW5vbmUgZC14bC1ibG9ja2BcbiAgICB9LFxuICBdO1xuXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgZWxlbWVudFJlZjogRWxlbWVudFJlZixcbiAgICBwcml2YXRlIHJlc2l6ZVN2YzogUmVzaXplU2VydmljZSkgeyB9XG5cbiAgQEhvc3RMaXN0ZW5lcihcIndpbmRvdzpyZXNpemVcIiwgW10pXG4gb25SZXNpemUoKSB7XG4gICAgdGhpcy5kZXRlY3RTY3JlZW5TaXplKCk7XG4gIH1cblxuICBuZ0FmdGVyVmlld0luaXQoKSB7XG4gICAgdGhpcy5kZXRlY3RTY3JlZW5TaXplKCk7XG4gIH1cblxuICBwcml2YXRlIGRldGVjdFNjcmVlblNpemUoKSB7XG4gICAgY29uc3QgY3VycmVudFNpemUgPSB0aGlzLnNpemVzLmZpbmQoeCA9PiB7XG4gICAgICBjb25zdCBlbCA9IHRoaXMuZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LnF1ZXJ5U2VsZWN0b3IoYC4ke3RoaXMucHJlZml4fSR7eC5pZH1gKTtcbiAgICAgIGNvbnN0IGlzVmlzaWJsZSA9IHdpbmRvdy5nZXRDb21wdXRlZFN0eWxlKGVsKS5kaXNwbGF5ICE9ICdub25lJztcblxuICAgICAgcmV0dXJuIGlzVmlzaWJsZTtcbiAgICB9KTtcblxuICAgIHRoaXMucmVzaXplU3ZjLm9uUmVzaXplKGN1cnJlbnRTaXplLmlkKTtcbiAgfVxuXG59XG4iXX0=