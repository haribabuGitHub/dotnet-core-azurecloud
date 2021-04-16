/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-text-input/number-only.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Directive, ElementRef, HostListener } from '@angular/core';
var NumberDirective = /** @class */ (function () {
    function NumberDirective(_el) {
        this._el = _el;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    NumberDirective.prototype.onInputChange = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        /** @type {?} */
        var initalValue = this._el.nativeElement.value;
        /** @type {?} */
        var isAllowDecimal = this._el.nativeElement.getAttribute('allowdecimalvalue');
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
    };
    NumberDirective.decorators = [
        { type: Directive, args: [{
                    selector: 'input[numbersOnly]'
                },] }
    ];
    /** @nocollapse */
    NumberDirective.ctorParameters = function () { return [
        { type: ElementRef }
    ]; };
    NumberDirective.propDecorators = {
        onInputChange: [{ type: HostListener, args: ['input', ['$event'],] }]
    };
    return NumberDirective;
}());
export { NumberDirective };
if (false) {
    /**
     * @type {?}
     * @private
     */
    NumberDirective.prototype._el;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoibnVtYmVyLW9ubHkuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRleHQtaW5wdXQvbnVtYmVyLW9ubHkuZGlyZWN0aXZlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBRSxVQUFVLEVBQUUsWUFBWSxFQUFTLE1BQU0sZUFBZSxDQUFDO0FBRzNFO0lBS0UseUJBQW9CLEdBQWU7UUFBZixRQUFHLEdBQUgsR0FBRyxDQUFZO0lBQUksQ0FBQzs7Ozs7SUFFTCx1Q0FBYTs7OztJQUFoRCxVQUFpRCxLQUFLOztZQUM5QyxXQUFXLEdBQUcsSUFBSSxDQUFDLEdBQUcsQ0FBQyxhQUFhLENBQUMsS0FBSzs7WUFDNUMsY0FBYyxHQUFHLElBQUksQ0FBQyxHQUFHLENBQUMsYUFBYSxDQUFDLFlBQVksQ0FBQyxtQkFBbUIsQ0FBQztRQUM3RSxjQUFjLEdBQUcsQ0FBQyxjQUFjLEtBQUssTUFBTSxDQUFDLENBQUM7UUFFN0MsSUFBSSxjQUFjLEtBQUssSUFBSSxJQUFJLENBQUMsY0FBYyxFQUFFO1lBQzlDLElBQUksQ0FBQyxHQUFHLENBQUMsYUFBYSxDQUFDLEtBQUssR0FBRyxXQUFXLENBQUMsT0FBTyxDQUFDLFVBQVUsRUFBRSxFQUFFLENBQUMsQ0FBQztTQUNwRTthQUFNO1lBQ0wsSUFBSSxDQUFDLEdBQUcsQ0FBQyxhQUFhLENBQUMsS0FBSyxHQUFHLFdBQVcsQ0FBQyxPQUFPLENBQUMsV0FBVyxFQUFFLEVBQUUsQ0FBQyxDQUFDO1NBQ3JFO1FBQ0QsSUFBSSxXQUFXLEtBQUssSUFBSSxDQUFDLEdBQUcsQ0FBQyxhQUFhLENBQUMsS0FBSyxFQUFFO1lBQ2hELEtBQUssQ0FBQyxlQUFlLEVBQUUsQ0FBQztTQUN6QjtJQUNILENBQUM7O2dCQXBCRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLG9CQUFvQjtpQkFDL0I7Ozs7Z0JBTG1CLFVBQVU7OztnQ0FVM0IsWUFBWSxTQUFDLE9BQU8sRUFBRSxDQUFDLFFBQVEsQ0FBQzs7SUFlbkMsc0JBQUM7Q0FBQSxBQXRCRCxJQXNCQztTQW5CWSxlQUFlOzs7Ozs7SUFFZCw4QkFBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEaXJlY3RpdmUsIEVsZW1lbnRSZWYsIEhvc3RMaXN0ZW5lciwgSW5wdXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcbmltcG9ydCB7IE5nQ29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcblxuQERpcmVjdGl2ZSh7XG4gIHNlbGVjdG9yOiAnaW5wdXRbbnVtYmVyc09ubHldJ1xufSlcbmV4cG9ydCBjbGFzcyBOdW1iZXJEaXJlY3RpdmUge1xuXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgX2VsOiBFbGVtZW50UmVmKSB7IH1cblxuICBASG9zdExpc3RlbmVyKCdpbnB1dCcsIFsnJGV2ZW50J10pIG9uSW5wdXRDaGFuZ2UoZXZlbnQpIHtcbiAgICBjb25zdCBpbml0YWxWYWx1ZSA9IHRoaXMuX2VsLm5hdGl2ZUVsZW1lbnQudmFsdWU7XG4gICAgbGV0IGlzQWxsb3dEZWNpbWFsID0gdGhpcy5fZWwubmF0aXZlRWxlbWVudC5nZXRBdHRyaWJ1dGUoJ2FsbG93ZGVjaW1hbHZhbHVlJyk7XG4gICAgaXNBbGxvd0RlY2ltYWwgPSAoaXNBbGxvd0RlY2ltYWwgPT09ICd0cnVlJyk7XG5cbiAgICBpZiAoaXNBbGxvd0RlY2ltYWwgIT09IG51bGwgJiYgIWlzQWxsb3dEZWNpbWFsKSB7XG4gICAgICB0aGlzLl9lbC5uYXRpdmVFbGVtZW50LnZhbHVlID0gaW5pdGFsVmFsdWUucmVwbGFjZSgvW14wLTldKi9nLCAnJyk7XG4gICAgfSBlbHNlIHtcbiAgICAgIHRoaXMuX2VsLm5hdGl2ZUVsZW1lbnQudmFsdWUgPSBpbml0YWxWYWx1ZS5yZXBsYWNlKC9bXjAtOVxcLl0vZywgJycpO1xuICAgIH1cbiAgICBpZiAoaW5pdGFsVmFsdWUgIT09IHRoaXMuX2VsLm5hdGl2ZUVsZW1lbnQudmFsdWUpIHtcbiAgICAgIGV2ZW50LnN0b3BQcm9wYWdhdGlvbigpO1xuICAgIH1cbiAgfVxuXG59XG4iXX0=