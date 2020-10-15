/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/error-template.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from '@angular/core';
var ShowErrorsComponent = /** @class */ (function () {
    function ShowErrorsComponent() {
    }
    /**
     * @return {?}
     */
    ShowErrorsComponent.prototype.shouldShowErrors = /**
     * @return {?}
     */
    function () {
        return this.control &&
            this.control.errors &&
            (this.control.dirty || this.control.touched);
    };
    /**
     * @return {?}
     */
    ShowErrorsComponent.prototype.listOfErrors = /**
     * @return {?}
     */
    function () {
        var _this = this;
        return Object.keys(this.control.errors)
            .map((/**
         * @param {?} field
         * @return {?}
         */
        function (field) { return _this.getMessage(field, _this.control.errors[field]); }));
    };
    /**
     * @private
     * @param {?} type
     * @param {?} params
     * @return {?}
     */
    ShowErrorsComponent.prototype.getMessage = /**
     * @private
     * @param {?} type
     * @param {?} params
     * @return {?}
     */
    function (type, params) {
        return ShowErrorsComponent.errorMessages[type];
    };
    ShowErrorsComponent.errorMessages = {
        required: 'This field is required'
    };
    ShowErrorsComponent.decorators = [
        { type: Component, args: [{
                    selector: 'show-errors',
                    template: "\n   <ul *ngIf=\"shouldShowErrors()\">\n     <li style=\"color: red\" *ngFor=\"let error of listOfErrors()\">{{error}}</li>\n   </ul>\n "
                }] }
    ];
    ShowErrorsComponent.propDecorators = {
        control: [{ type: Input }]
    };
    return ShowErrorsComponent;
}());
export { ShowErrorsComponent };
if (false) {
    /**
     * @type {?}
     * @private
     */
    ShowErrorsComponent.errorMessages;
    /**
     * @type {?}
     * @private
     */
    ShowErrorsComponent.prototype.control;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZXJyb3ItdGVtcGxhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9lcnJvci10ZW1wbGF0ZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUdqRDtJQUFBO0lBZ0NBLENBQUM7Ozs7SUFmQyw4Q0FBZ0I7OztJQUFoQjtRQUNFLE9BQU8sSUFBSSxDQUFDLE9BQU87WUFDakIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNO1lBQ25CLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxLQUFLLElBQUksSUFBSSxDQUFDLE9BQU8sQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUNqRCxDQUFDOzs7O0lBRUQsMENBQVk7OztJQUFaO1FBQUEsaUJBR0M7UUFGQyxPQUFPLE1BQU0sQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUM7YUFDcEMsR0FBRzs7OztRQUFDLFVBQUEsS0FBSyxJQUFJLE9BQUEsS0FBSSxDQUFDLFVBQVUsQ0FBQyxLQUFLLEVBQUUsS0FBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUMsRUFBbEQsQ0FBa0QsRUFBQyxDQUFDO0lBQ3RFLENBQUM7Ozs7Ozs7SUFFTyx3Q0FBVTs7Ozs7O0lBQWxCLFVBQW1CLElBQVksRUFBRSxNQUFXO1FBQzFDLE9BQU8sbUJBQW1CLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxDQUFDO0lBQ2pELENBQUM7SUFwQnVCLGlDQUFhLEdBQUc7UUFDdEMsUUFBUSxFQUFFLHdCQUF3QjtLQUNuQyxDQUFDOztnQkFaSCxTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLGFBQWE7b0JBQ3ZCLFFBQVEsRUFBRSwwSUFJVjtpQkFDRDs7OzBCQU9FLEtBQUs7O0lBa0JSLDBCQUFDO0NBQUEsQUFoQ0QsSUFnQ0M7U0F4QlksbUJBQW1COzs7Ozs7SUFFOUIsa0NBRUU7Ozs7O0lBRUYsc0NBQzREIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBJbnB1dCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBBYnN0cmFjdENvbnRyb2xEaXJlY3RpdmUsIEFic3RyYWN0Q29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnc2hvdy1lcnJvcnMnLFxyXG4gIHRlbXBsYXRlOiBgXHJcbiAgIDx1bCAqbmdJZj1cInNob3VsZFNob3dFcnJvcnMoKVwiPlxyXG4gICAgIDxsaSBzdHlsZT1cImNvbG9yOiByZWRcIiAqbmdGb3I9XCJsZXQgZXJyb3Igb2YgbGlzdE9mRXJyb3JzKClcIj57e2Vycm9yfX08L2xpPlxyXG4gICA8L3VsPlxyXG4gYCxcclxufSlcclxuZXhwb3J0IGNsYXNzIFNob3dFcnJvcnNDb21wb25lbnQge1xyXG5cclxuICBwcml2YXRlIHN0YXRpYyByZWFkb25seSBlcnJvck1lc3NhZ2VzID0ge1xyXG4gICAgcmVxdWlyZWQ6ICdUaGlzIGZpZWxkIGlzIHJlcXVpcmVkJ1xyXG4gIH07XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgcHJpdmF0ZSBjb250cm9sOiBBYnN0cmFjdENvbnRyb2xEaXJlY3RpdmUgfCBBYnN0cmFjdENvbnRyb2w7XHJcblxyXG4gIHNob3VsZFNob3dFcnJvcnMoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5jb250cm9sICYmXHJcbiAgICAgIHRoaXMuY29udHJvbC5lcnJvcnMgJiZcclxuICAgICAgKHRoaXMuY29udHJvbC5kaXJ0eSB8fCB0aGlzLmNvbnRyb2wudG91Y2hlZCk7XHJcbiAgfVxyXG5cclxuICBsaXN0T2ZFcnJvcnMoKTogc3RyaW5nW10ge1xyXG4gICAgcmV0dXJuIE9iamVjdC5rZXlzKHRoaXMuY29udHJvbC5lcnJvcnMpXHJcbiAgICAgIC5tYXAoZmllbGQgPT4gdGhpcy5nZXRNZXNzYWdlKGZpZWxkLCB0aGlzLmNvbnRyb2wuZXJyb3JzW2ZpZWxkXSkpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXRNZXNzYWdlKHR5cGU6IHN0cmluZywgcGFyYW1zOiBhbnkpIHtcclxuICAgIHJldHVybiBTaG93RXJyb3JzQ29tcG9uZW50LmVycm9yTWVzc2FnZXNbdHlwZV07XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=