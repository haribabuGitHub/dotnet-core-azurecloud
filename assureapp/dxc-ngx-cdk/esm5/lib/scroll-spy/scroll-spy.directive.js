/**
 * @fileoverview added by tsickle
 * Generated from: lib/scroll-spy/scroll-spy.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
;
import { Directive, Input, EventEmitter, Output, ElementRef } from '@angular/core';
var ScrollSpyDirective = /** @class */ (function () {
    function ScrollSpyDirective(_el) {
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
    ScrollSpyDirective.prototype.track = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        /** @type {?} */
        var currentSection;
        /** @type {?} */
        var children = this._el.nativeElement.children;
        /** @type {?} */
        var scrollTop = event.target.scrollingElement.scrollTop;
        /** @type {?} */
        var parentOffset = event.target.scrollingElement.offsetTop + this.offset;
        var _loop_1 = function (i) {
            /** @type {?} */
            var element = children[i];
            if (this_1.spiedTags.some((/**
             * @param {?} spiedTag
             * @return {?}
             */
            function (spiedTag) { return spiedTag === element.tagName; }))) {
                if ((element.offsetTop - parentOffset - 5) <= scrollTop) {
                    currentSection = element.id;
                }
            }
        };
        var this_1 = this;
        for (var i = 0; i < children.length; i++) {
            _loop_1(i);
        }
        if (currentSection !== this.currentSection && currentSection !== undefined) {
            this.currentSection = currentSection.substr(currentSection.length - 1);
            this.sectionChange.emit(this.currentSection);
        }
    };
    ScrollSpyDirective.decorators = [
        { type: Directive, args: [{
                    selector: '[scroll-spy]',
                    host: { '(window:scroll)': 'track($event)' }
                },] }
    ];
    /** @nocollapse */
    ScrollSpyDirective.ctorParameters = function () { return [
        { type: ElementRef }
    ]; };
    ScrollSpyDirective.propDecorators = {
        spiedTags: [{ type: Input }],
        offset: [{ type: Input }],
        sectionChange: [{ type: Output }]
    };
    return ScrollSpyDirective;
}());
export { ScrollSpyDirective };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2Nyb2xsLXNweS5kaXJlY3RpdmUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvc2Nyb2xsLXNweS9zY3JvbGwtc3B5LmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLENBQUM7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxZQUFZLEVBQUUsTUFBTSxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUVwRjtJQWNFLDRCQUFvQixHQUFlO1FBQWYsUUFBRyxHQUFILEdBQUcsQ0FBWTtRQVBuQixjQUFTLEdBQUcsRUFBRSxDQUFDO1FBQ2YsV0FBTSxHQUFZLENBQUMsQ0FBQztRQUVuQixrQkFBYSxHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7SUFJdEIsQ0FBQztJQU5ILENBQUM7Ozs7O0lBUXJDLGtDQUFLOzs7O0lBQUwsVUFBTSxLQUFVOztZQUVWLGNBQXNCOztZQUVwQixRQUFRLEdBQUcsSUFBSSxDQUFDLEdBQUcsQ0FBQyxhQUFhLENBQUMsUUFBUTs7WUFDMUMsU0FBUyxHQUFHLEtBQUssQ0FBQyxNQUFNLENBQUMsZ0JBQWdCLENBQUMsU0FBUzs7WUFDbkQsWUFBWSxHQUFHLEtBQUssQ0FBQyxNQUFNLENBQUMsZ0JBQWdCLENBQUMsU0FBUyxHQUFHLElBQUksQ0FBQyxNQUFNO2dDQUVqRSxDQUFDOztnQkFDQSxPQUFPLEdBQUcsUUFBUSxDQUFDLENBQUMsQ0FBQztZQUMzQixJQUFJLE9BQUssU0FBUyxDQUFDLElBQUk7Ozs7WUFBQyxVQUFBLFFBQVEsSUFBSSxPQUFBLFFBQVEsS0FBSyxPQUFPLENBQUMsT0FBTyxFQUE1QixDQUE0QixFQUFDLEVBQUU7Z0JBQ2pFLElBQUksQ0FBQyxPQUFPLENBQUMsU0FBUyxHQUFHLFlBQVksR0FBRyxDQUFDLENBQUMsSUFBSSxTQUFTLEVBQUU7b0JBQ3ZELGNBQWMsR0FBSSxPQUFPLENBQUMsRUFBRSxDQUFDO2lCQUM5QjthQUNGOzs7UUFOTCxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEdBQUcsUUFBUSxDQUFDLE1BQU0sRUFBRSxDQUFDLEVBQUU7b0JBQS9CLENBQUM7U0FPUjtRQUVGLElBQUksY0FBYyxLQUFLLElBQUksQ0FBQyxjQUFjLElBQUksY0FBYyxLQUFLLFNBQVMsRUFBRTtZQUMxRSxJQUFJLENBQUMsY0FBYyxHQUFHLGNBQWMsQ0FBQyxNQUFNLENBQUMsY0FBYyxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUMsQ0FBQztZQUN2RSxJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsY0FBYyxDQUFDLENBQUM7U0FDOUM7SUFDSCxDQUFDOztnQkFyQ0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxjQUFjO29CQUN4QixJQUFJLEVBQUUsRUFBQyxpQkFBaUIsRUFBRSxlQUFlLEVBQUM7aUJBRTNDOzs7O2dCQU5pRCxVQUFVOzs7NEJBU3pELEtBQUs7eUJBQ0wsS0FBSztnQ0FFTCxNQUFNOztJQTRCVCx5QkFBQztDQUFBLEFBdENELElBc0NDO1NBakNZLGtCQUFrQjs7O0lBRTdCLHVDQUErQjs7SUFDL0Isb0NBQW9DOztJQUVwQywyQ0FBNEQ7Ozs7O0lBRTVELDRDQUErQjs7Ozs7SUFFbkIsaUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiO2ltcG9ydCB7IERpcmVjdGl2ZSwgSW5wdXQsIEV2ZW50RW1pdHRlciwgT3V0cHV0LCBFbGVtZW50UmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogJ1tzY3JvbGwtc3B5XScsXHJcbiAgaG9zdDogeycod2luZG93OnNjcm9sbCknOiAndHJhY2soJGV2ZW50KSd9XHJcblxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2Nyb2xsU3B5RGlyZWN0aXZlIHtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHNwaWVkVGFncyA9IFtdO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBvZmZzZXQgOiBudW1iZXIgPSAwOztcclxuIFxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgc2VjdGlvbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBwcml2YXRlIGN1cnJlbnRTZWN0aW9uOiBzdHJpbmc7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgX2VsOiBFbGVtZW50UmVmKSB7fVxyXG5cclxuICB0cmFjayhldmVudDogYW55KSB7XHJcbiAgICBcclxuICAgIGxldCBjdXJyZW50U2VjdGlvbjogc3RyaW5nO1xyXG5cclxuICAgIGNvbnN0IGNoaWxkcmVuID0gdGhpcy5fZWwubmF0aXZlRWxlbWVudC5jaGlsZHJlbjtcclxuICAgIGNvbnN0IHNjcm9sbFRvcCA9IGV2ZW50LnRhcmdldC5zY3JvbGxpbmdFbGVtZW50LnNjcm9sbFRvcDtcclxuICAgIGNvbnN0IHBhcmVudE9mZnNldCA9IGV2ZW50LnRhcmdldC5zY3JvbGxpbmdFbGVtZW50Lm9mZnNldFRvcCArIHRoaXMub2Zmc2V0O1xyXG5cclxuICAgIGZvciAobGV0IGkgPSAwOyBpIDwgY2hpbGRyZW4ubGVuZ3RoOyBpKyspIHtcclxuICAgICAgICBjb25zdCBlbGVtZW50ID0gY2hpbGRyZW5baV07ICAgICAgXHJcbiAgICAgICAgaWYgKHRoaXMuc3BpZWRUYWdzLnNvbWUoc3BpZWRUYWcgPT4gc3BpZWRUYWcgPT09IGVsZW1lbnQudGFnTmFtZSkpIHtcclxuICAgICAgICAgIGlmICgoZWxlbWVudC5vZmZzZXRUb3AgLSBwYXJlbnRPZmZzZXQgLSA1KSA8PSBzY3JvbGxUb3ApIHtcclxuICAgICAgICAgICAgY3VycmVudFNlY3Rpb24gPSAgZWxlbWVudC5pZDtcclxuICAgICAgICAgIH0gXHJcbiAgICAgICAgfVxyXG4gICAgIH1cclxuXHJcbiAgICBpZiAoY3VycmVudFNlY3Rpb24gIT09IHRoaXMuY3VycmVudFNlY3Rpb24gJiYgY3VycmVudFNlY3Rpb24gIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICB0aGlzLmN1cnJlbnRTZWN0aW9uID0gY3VycmVudFNlY3Rpb24uc3Vic3RyKGN1cnJlbnRTZWN0aW9uLmxlbmd0aCAtIDEpO1xyXG4gICAgICB0aGlzLnNlY3Rpb25DaGFuZ2UuZW1pdCh0aGlzLmN1cnJlbnRTZWN0aW9uKTtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19