/**
 * @fileoverview added by tsickle
 * Generated from: lib/scroll-spy/scroll-spy.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
;
import { Directive, Input, EventEmitter, Output, ElementRef } from '@angular/core';
export class ScrollSpyDirective {
    /**
     * @param {?} _el
     */
    constructor(_el) {
        this._el = _el;
        this.spiedTags = [];
        this.offset = 0;
        this.sectionChange = new EventEmitter();
    }
    ;
    /**
     * @param {?} event
     * @return {?}
     */
    track(event) {
        /** @type {?} */
        let currentSection;
        /** @type {?} */
        const children = this._el.nativeElement.children;
        /** @type {?} */
        const scrollTop = event.target.scrollingElement.scrollTop;
        /** @type {?} */
        const parentOffset = event.target.scrollingElement.offsetTop + this.offset;
        for (let i = 0; i < children.length; i++) {
            /** @type {?} */
            const element = children[i];
            if (this.spiedTags.some((/**
             * @param {?} spiedTag
             * @return {?}
             */
            spiedTag => spiedTag === element.tagName))) {
                if ((element.offsetTop - parentOffset - 5) <= scrollTop) {
                    currentSection = element.id;
                }
            }
        }
        if (currentSection !== this.currentSection && currentSection !== undefined) {
            this.currentSection = currentSection.substr(currentSection.length - 1);
            this.sectionChange.emit(this.currentSection);
        }
    }
}
ScrollSpyDirective.decorators = [
    { type: Directive, args: [{
                selector: '[scroll-spy]',
                host: { '(window:scroll)': 'track($event)' }
            },] }
];
/** @nocollapse */
ScrollSpyDirective.ctorParameters = () => [
    { type: ElementRef }
];
ScrollSpyDirective.propDecorators = {
    spiedTags: [{ type: Input }],
    offset: [{ type: Input }],
    sectionChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    ScrollSpyDirective.prototype.spiedTags;
    /** @type {?} */
    ScrollSpyDirective.prototype.offset;
    /** @type {?} */
    ScrollSpyDirective.prototype.sectionChange;
    /**
     * @type {?}
     * @private
     */
    ScrollSpyDirective.prototype.currentSection;
    /**
     * @type {?}
     * @private
     */
    ScrollSpyDirective.prototype._el;
    /* Skipping unhandled member: ;*/
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2Nyb2xsLXNweS5kaXJlY3RpdmUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvc2Nyb2xsLXNweS9zY3JvbGwtc3B5LmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLENBQUM7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxZQUFZLEVBQUUsTUFBTSxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQU9wRixNQUFNLE9BQU8sa0JBQWtCOzs7O0lBUzdCLFlBQW9CLEdBQWU7UUFBZixRQUFHLEdBQUgsR0FBRyxDQUFZO1FBUG5CLGNBQVMsR0FBRyxFQUFFLENBQUM7UUFDZixXQUFNLEdBQVksQ0FBQyxDQUFDO1FBRW5CLGtCQUFhLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztJQUl0QixDQUFDO0lBTkgsQ0FBQzs7Ozs7SUFRckMsS0FBSyxDQUFDLEtBQVU7O1lBRVYsY0FBc0I7O2NBRXBCLFFBQVEsR0FBRyxJQUFJLENBQUMsR0FBRyxDQUFDLGFBQWEsQ0FBQyxRQUFROztjQUMxQyxTQUFTLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxnQkFBZ0IsQ0FBQyxTQUFTOztjQUNuRCxZQUFZLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxnQkFBZ0IsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLE1BQU07UUFFMUUsS0FBSyxJQUFJLENBQUMsR0FBRyxDQUFDLEVBQUUsQ0FBQyxHQUFHLFFBQVEsQ0FBQyxNQUFNLEVBQUUsQ0FBQyxFQUFFLEVBQUU7O2tCQUNoQyxPQUFPLEdBQUcsUUFBUSxDQUFDLENBQUMsQ0FBQztZQUMzQixJQUFJLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSTs7OztZQUFDLFFBQVEsQ0FBQyxFQUFFLENBQUMsUUFBUSxLQUFLLE9BQU8sQ0FBQyxPQUFPLEVBQUMsRUFBRTtnQkFDakUsSUFBSSxDQUFDLE9BQU8sQ0FBQyxTQUFTLEdBQUcsWUFBWSxHQUFHLENBQUMsQ0FBQyxJQUFJLFNBQVMsRUFBRTtvQkFDdkQsY0FBYyxHQUFJLE9BQU8sQ0FBQyxFQUFFLENBQUM7aUJBQzlCO2FBQ0Y7U0FDSDtRQUVGLElBQUksY0FBYyxLQUFLLElBQUksQ0FBQyxjQUFjLElBQUksY0FBYyxLQUFLLFNBQVMsRUFBRTtZQUMxRSxJQUFJLENBQUMsY0FBYyxHQUFHLGNBQWMsQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUMsQ0FBQztZQUN2RSxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsY0FBYyxDQUFDLENBQUM7U0FDOUM7SUFDSCxDQUFDOzs7WUFyQ0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxjQUFjO2dCQUN4QixJQUFJLEVBQUUsRUFBQyxpQkFBaUIsRUFBRSxlQUFlLEVBQUM7YUFFM0M7Ozs7WUFOaUQsVUFBVTs7O3dCQVN6RCxLQUFLO3FCQUNMLEtBQUs7NEJBRUwsTUFBTTs7OztJQUhQLHVDQUErQjs7SUFDL0Isb0NBQW9DOztJQUVwQywyQ0FBNEQ7Ozs7O0lBRTVELDRDQUErQjs7Ozs7SUFFbkIsaUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiO2ltcG9ydCB7IERpcmVjdGl2ZSwgSW5wdXQsIEV2ZW50RW1pdHRlciwgT3V0cHV0LCBFbGVtZW50UmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogJ1tzY3JvbGwtc3B5XScsXHJcbiAgaG9zdDogeycod2luZG93OnNjcm9sbCknOiAndHJhY2soJGV2ZW50KSd9XHJcblxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2Nyb2xsU3B5RGlyZWN0aXZlIHtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHNwaWVkVGFncyA9IFtdO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBvZmZzZXQgOiBudW1iZXIgPSAwOztcclxuIFxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgc2VjdGlvbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBwcml2YXRlIGN1cnJlbnRTZWN0aW9uOiBzdHJpbmc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgX2VsOiBFbGVtZW50UmVmKSB7fVxyXG5cclxuICB0cmFjayhldmVudDogYW55KSB7XHJcbiAgICBcclxuICAgIGxldCBjdXJyZW50U2VjdGlvbjogc3RyaW5nO1xyXG5cclxuICAgIGNvbnN0IGNoaWxkcmVuID0gdGhpcy5fZWwubmF0aXZlRWxlbWVudC5jaGlsZHJlbjtcclxuICAgIGNvbnN0IHNjcm9sbFRvcCA9IGV2ZW50LnRhcmdldC5zY3JvbGxpbmdFbGVtZW50LnNjcm9sbFRvcDtcclxuICAgIGNvbnN0IHBhcmVudE9mZnNldCA9IGV2ZW50LnRhcmdldC5zY3JvbGxpbmdFbGVtZW50Lm9mZnNldFRvcCArIHRoaXMub2Zmc2V0O1xyXG5cclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY2hpbGRyZW4ubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjb25zdCBlbGVtZW50ID0gY2hpbGRyZW5baV07ICAgICAgXHJcbiAgICAgICAgaWYgKHRoaXMuc3BpZWRUYWdzLnNvbWUoc3BpZWRUYWcgPT4gc3BpZWRUYWcgPT09IGVsZW1lbnQudGFnTmFtZSkpIHtcclxuICAgICAgICAgIGlmICgoZWxlbWVudC5vZmZzZXRUb3AgLSBwYXJlbnRPZmZzZXQgLSA1KSA8PSBzY3JvbGxUb3ApIHtcclxuICAgICAgICAgICAgY3VycmVudFNlY3Rpb24gPSAgZWxlbWVudC5pZDtcclxuICAgICAgICAgIH0gXHJcbiAgICAgICAgfVxyXG4gICAgIH1cclxuXHJcbiAgICBpZiAoY3VycmVudFNlY3Rpb24gIT09IHRoaXMuY3VycmVudFNlY3Rpb24gJiYgY3VycmVudFNlY3Rpb24gIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICB0aGlzLmN1cnJlbnRTZWN0aW9uID0gY3VycmVudFNlY3Rpb24uc3Vic3RyKGN1cnJlbnRTZWN0aW9uLmxlbmd0aCAtIDEpO1xyXG4gICAgICB0aGlzLnNlY3Rpb25DaGFuZ2UuZW1pdCh0aGlzLmN1cnJlbnRTZWN0aW9uKTtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19