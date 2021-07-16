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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2Nyb2xsLXNweS5kaXJlY3RpdmUuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9zY3JvbGwtc3B5L3Njcm9sbC1zcHkuZGlyZWN0aXZlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsQ0FBQztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLFlBQVksRUFBRSxNQUFNLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBRXBGO0lBY0UsNEJBQW9CLEdBQWU7UUFBZixRQUFHLEdBQUgsR0FBRyxDQUFZO1FBUG5CLGNBQVMsR0FBRyxFQUFFLENBQUM7UUFDZixXQUFNLEdBQVksQ0FBQyxDQUFDO1FBRW5CLGtCQUFhLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztJQUl0QixDQUFDO0lBTkgsQ0FBQzs7Ozs7SUFRckMsa0NBQUs7Ozs7SUFBTCxVQUFNLEtBQVU7O1lBRVYsY0FBc0I7O1lBRXBCLFFBQVEsR0FBRyxJQUFJLENBQUMsR0FBRyxDQUFDLGFBQWEsQ0FBQyxRQUFROztZQUMxQyxTQUFTLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxnQkFBZ0IsQ0FBQyxTQUFTOztZQUNuRCxZQUFZLEdBQUcsS0FBSyxDQUFDLE1BQU0sQ0FBQyxnQkFBZ0IsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLE1BQU07Z0NBRWpFLENBQUM7O2dCQUNBLE9BQU8sR0FBRyxRQUFRLENBQUMsQ0FBQyxDQUFDO1lBQzNCLElBQUksT0FBSyxTQUFTLENBQUMsSUFBSTs7OztZQUFDLFVBQUEsUUFBUSxJQUFJLE9BQUEsUUFBUSxLQUFLLE9BQU8sQ0FBQyxPQUFPLEVBQTVCLENBQTRCLEVBQUMsRUFBRTtnQkFDakUsSUFBSSxDQUFDLE9BQU8sQ0FBQyxTQUFTLEdBQUcsWUFBWSxHQUFHLENBQUMsQ0FBQyxJQUFJLFNBQVMsRUFBRTtvQkFDdkQsY0FBYyxHQUFJLE9BQU8sQ0FBQyxFQUFFLENBQUM7aUJBQzlCO2FBQ0Y7OztRQU5MLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxFQUFFLENBQUMsR0FBRyxRQUFRLENBQUMsTUFBTSxFQUFFLENBQUMsRUFBRTtvQkFBL0IsQ0FBQztTQU9SO1FBRUYsSUFBSSxjQUFjLEtBQUssSUFBSSxDQUFDLGNBQWMsSUFBSSxjQUFjLEtBQUssU0FBUyxFQUFFO1lBQzFFLElBQUksQ0FBQyxjQUFjLEdBQUcsY0FBYyxDQUFDLE1BQU0sQ0FBQyxjQUFjLENBQUMsTUFBTSxHQUFHLENBQUMsQ0FBQyxDQUFDO1lBQ3ZFLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxjQUFjLENBQUMsQ0FBQztTQUM5QztJQUNILENBQUM7O2dCQXJDRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLGNBQWM7b0JBQ3hCLElBQUksRUFBRSxFQUFDLGlCQUFpQixFQUFFLGVBQWUsRUFBQztpQkFFM0M7Ozs7Z0JBTmlELFVBQVU7Ozs0QkFTekQsS0FBSzt5QkFDTCxLQUFLO2dDQUVMLE1BQU07O0lBNEJULHlCQUFDO0NBQUEsQUF0Q0QsSUFzQ0M7U0FqQ1ksa0JBQWtCOzs7SUFFN0IsdUNBQStCOztJQUMvQixvQ0FBb0M7O0lBRXBDLDJDQUE0RDs7Ozs7SUFFNUQsNENBQStCOzs7OztJQUVuQixpQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyI7aW1wb3J0IHsgRGlyZWN0aXZlLCBJbnB1dCwgRXZlbnRFbWl0dGVyLCBPdXRwdXQsIEVsZW1lbnRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBEaXJlY3RpdmUoe1xyXG4gIHNlbGVjdG9yOiAnW3Njcm9sbC1zcHldJyxcclxuICBob3N0OiB7Jyh3aW5kb3c6c2Nyb2xsKSc6ICd0cmFjaygkZXZlbnQpJ31cclxuXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTY3JvbGxTcHlEaXJlY3RpdmUge1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgc3BpZWRUYWdzID0gW107XHJcbiAgQElucHV0KCkgcHVibGljIG9mZnNldCA6IG51bWJlciA9IDA7O1xyXG4gXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBzZWN0aW9uQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcblxyXG4gIHByaXZhdGUgY3VycmVudFNlY3Rpb246IHN0cmluZztcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBfZWw6IEVsZW1lbnRSZWYpIHt9XHJcblxyXG4gIHRyYWNrKGV2ZW50OiBhbnkpIHtcclxuICAgIFxyXG4gICAgbGV0IGN1cnJlbnRTZWN0aW9uOiBzdHJpbmc7XHJcblxyXG4gICAgY29uc3QgY2hpbGRyZW4gPSB0aGlzLl9lbC5uYXRpdmVFbGVtZW50LmNoaWxkcmVuO1xyXG4gICAgY29uc3Qgc2Nyb2xsVG9wID0gZXZlbnQudGFyZ2V0LnNjcm9sbGluZ0VsZW1lbnQuc2Nyb2xsVG9wO1xyXG4gICAgY29uc3QgcGFyZW50T2Zmc2V0ID0gZXZlbnQudGFyZ2V0LnNjcm9sbGluZ0VsZW1lbnQub2Zmc2V0VG9wICsgdGhpcy5vZmZzZXQ7XHJcblxyXG4gICAgZm9yIChsZXQgaSA9IDA7IGkgPCBjaGlsZHJlbi5sZW5ndGg7IGkrKykge1xyXG4gICAgICAgIGNvbnN0IGVsZW1lbnQgPSBjaGlsZHJlbltpXTsgICAgICBcclxuICAgICAgICBpZiAodGhpcy5zcGllZFRhZ3Muc29tZShzcGllZFRhZyA9PiBzcGllZFRhZyA9PT0gZWxlbWVudC50YWdOYW1lKSkge1xyXG4gICAgICAgICAgaWYgKChlbGVtZW50Lm9mZnNldFRvcCAtIHBhcmVudE9mZnNldCAtIDUpIDw9IHNjcm9sbFRvcCkge1xyXG4gICAgICAgICAgICBjdXJyZW50U2VjdGlvbiA9ICBlbGVtZW50LmlkO1xyXG4gICAgICAgICAgfSBcclxuICAgICAgICB9XHJcbiAgICAgfVxyXG5cclxuICAgIGlmIChjdXJyZW50U2VjdGlvbiAhPT0gdGhpcy5jdXJyZW50U2VjdGlvbiAmJiBjdXJyZW50U2VjdGlvbiAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgIHRoaXMuY3VycmVudFNlY3Rpb24gPSBjdXJyZW50U2VjdGlvbi5zdWJzdHIoY3VycmVudFNlY3Rpb24ubGVuZ3RoIC0gMSk7XHJcbiAgICAgIHRoaXMuc2VjdGlvbkNoYW5nZS5lbWl0KHRoaXMuY3VycmVudFNlY3Rpb24pO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=