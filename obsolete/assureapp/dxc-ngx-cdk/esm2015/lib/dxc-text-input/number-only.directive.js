/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-text-input/number-only.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Directive, ElementRef, HostListener } from '@angular/core';
export class NumberDirective {
    /**
     * @param {?} _el
     */
    constructor(_el) {
        this._el = _el;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onInputChange(event) {
        /** @type {?} */
        const initalValue = this._el.nativeElement.value;
        /** @type {?} */
        let isAllowDecimal = this._el.nativeElement.getAttribute('allowdecimalvalue');
        isAllowDecimal = (isAllowDecimal === 'true');
        if (isAllowDecimal !== null && !isAllowDecimal) {
            this._el.nativeElement.value = initalValue.replace(/[^0-9]*/g, '');
        }
        else {
            this._el.nativeElement.value = initalValue.replace(/[^0-9\.]/g, '');
        }
        if (initalValue !== this._el.nativeElement.value) {
            event.stopPropagation();
        }
    }
}
NumberDirective.decorators = [
    { type: Directive, args: [{
                selector: 'input[numbersOnly]'
            },] }
];
/** @nocollapse */
NumberDirective.ctorParameters = () => [
    { type: ElementRef }
];
NumberDirective.propDecorators = {
    onInputChange: [{ type: HostListener, args: ['input', ['$event'],] }]
};
if (false) {
    /**
     * @type {?}
     * @private
     */
    NumberDirective.prototype._el;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibnVtYmVyLW9ubHkuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRleHQtaW5wdXQvbnVtYmVyLW9ubHkuZGlyZWN0aXZlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxVQUFVLEVBQUUsWUFBWSxFQUFTLE1BQU0sZUFBZSxDQUFDO0FBTTNFLE1BQU0sT0FBTyxlQUFlOzs7O0lBRTFCLFlBQW9CLEdBQWU7UUFBZixRQUFHLEdBQUgsR0FBRyxDQUFZO0lBQUksQ0FBQzs7Ozs7SUFFTCxhQUFhLENBQUMsS0FBSzs7Y0FDOUMsV0FBVyxHQUFHLElBQUksQ0FBQyxHQUFHLENBQUMsYUFBYSxDQUFDLEtBQUs7O1lBQzVDLGNBQWMsR0FBRyxJQUFJLENBQUMsR0FBRyxDQUFDLGFBQWEsQ0FBQyxZQUFZLENBQUMsbUJBQW1CLENBQUM7UUFDN0UsY0FBYyxHQUFHLENBQUMsY0FBYyxLQUFLLE1BQU0sQ0FBQyxDQUFDO1FBRTdDLElBQUksY0FBYyxLQUFLLElBQUksSUFBSSxDQUFDLGNBQWMsRUFBRTtZQUM5QyxJQUFJLENBQUMsR0FBRyxDQUFDLGFBQWEsQ0FBQyxLQUFLLEdBQUcsV0FBVyxDQUFDLE9BQU8sQ0FBQyxVQUFVLEVBQUUsRUFBRSxDQUFDLENBQUM7U0FDcEU7YUFBTTtZQUNMLElBQUksQ0FBQyxHQUFHLENBQUMsYUFBYSxDQUFDLEtBQUssR0FBRyxXQUFXLENBQUMsT0FBTyxDQUFDLFdBQVcsRUFBRSxFQUFFLENBQUMsQ0FBQztTQUNyRTtRQUNELElBQUksV0FBVyxLQUFLLElBQUksQ0FBQyxHQUFHLENBQUMsYUFBYSxDQUFDLEtBQUssRUFBRTtZQUNoRCxLQUFLLENBQUMsZUFBZSxFQUFFLENBQUM7U0FDekI7SUFDSCxDQUFDOzs7WUFwQkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxvQkFBb0I7YUFDL0I7Ozs7WUFMbUIsVUFBVTs7OzRCQVUzQixZQUFZLFNBQUMsT0FBTyxFQUFFLENBQUMsUUFBUSxDQUFDOzs7Ozs7O0lBRnJCLDhCQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IERpcmVjdGl2ZSwgRWxlbWVudFJlZiwgSG9zdExpc3RlbmVyLCBJbnB1dCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xuaW1wb3J0IHsgTmdDb250cm9sIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xuXG5ARGlyZWN0aXZlKHtcbiAgc2VsZWN0b3I6ICdpbnB1dFtudW1iZXJzT25seV0nXG59KVxuZXhwb3J0IGNsYXNzIE51bWJlckRpcmVjdGl2ZSB7XG5cbiAgY29uc3RydWN0b3IocHJpdmF0ZSBfZWw6IEVsZW1lbnRSZWYpIHsgfVxuXG4gIEBIb3N0TGlzdGVuZXIoJ2lucHV0JywgWyckZXZlbnQnXSkgb25JbnB1dENoYW5nZShldmVudCkge1xuICAgIGNvbnN0IGluaXRhbFZhbHVlID0gdGhpcy5fZWwubmF0aXZlRWxlbWVudC52YWx1ZTtcbiAgICBsZXQgaXNBbGxvd0RlY2ltYWwgPSB0aGlzLl9lbC5uYXRpdmVFbGVtZW50LmdldEF0dHJpYnV0ZSgnYWxsb3dkZWNpbWFsdmFsdWUnKTtcbiAgICBpc0FsbG93RGVjaW1hbCA9IChpc0FsbG93RGVjaW1hbCA9PT0gJ3RydWUnKTtcblxuICAgIGlmIChpc0FsbG93RGVjaW1hbCAhPT0gbnVsbCAmJiAhaXNBbGxvd0RlY2ltYWwpIHtcbiAgICAgIHRoaXMuX2VsLm5hdGl2ZUVsZW1lbnQudmFsdWUgPSBpbml0YWxWYWx1ZS5yZXBsYWNlKC9bXjAtOV0qL2csICcnKTtcbiAgICB9IGVsc2Uge1xuICAgICAgdGhpcy5fZWwubmF0aXZlRWxlbWVudC52YWx1ZSA9IGluaXRhbFZhbHVlLnJlcGxhY2UoL1teMC05XFwuXS9nLCAnJyk7XG4gICAgfVxuICAgIGlmIChpbml0YWxWYWx1ZSAhPT0gdGhpcy5fZWwubmF0aXZlRWxlbWVudC52YWx1ZSkge1xuICAgICAgZXZlbnQuc3RvcFByb3BhZ2F0aW9uKCk7XG4gICAgfVxuICB9XG5cbn1cbiJdfQ==