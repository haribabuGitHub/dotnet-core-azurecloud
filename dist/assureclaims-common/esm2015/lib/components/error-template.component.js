/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/error-template.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from '@angular/core';
export class ShowErrorsComponent {
    /**
     * @return {?}
     */
    shouldShowErrors() {
        return this.control &&
            this.control.errors &&
            (this.control.dirty || this.control.touched);
    }
    /**
     * @return {?}
     */
    listOfErrors() {
        return Object.keys(this.control.errors)
            .map((/**
         * @param {?} field
         * @return {?}
         */
        field => this.getMessage(field, this.control.errors[field])));
    }
    /**
     * @private
     * @param {?} type
     * @param {?} params
     * @return {?}
     */
    getMessage(type, params) {
        return ShowErrorsComponent.errorMessages[type];
    }
}
ShowErrorsComponent.errorMessages = {
    required: 'This field is required'
};
ShowErrorsComponent.decorators = [
    { type: Component, args: [{
                selector: 'show-errors',
                template: `
   <ul *ngIf="shouldShowErrors()">
     <li style="color: red" *ngFor="let error of listOfErrors()">{{error}}</li>
   </ul>
 `
            }] }
];
ShowErrorsComponent.propDecorators = {
    control: [{ type: Input }]
};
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZXJyb3ItdGVtcGxhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2Vycm9yLXRlbXBsYXRlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBV2pELE1BQU0sT0FBTyxtQkFBbUI7Ozs7SUFTOUIsZ0JBQWdCO1FBQ2QsT0FBTyxJQUFJLENBQUMsT0FBTztZQUNqQixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU07WUFDbkIsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLEtBQUssSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE9BQU8sQ0FBQyxDQUFDO0lBQ2pELENBQUM7Ozs7SUFFRCxZQUFZO1FBQ1YsT0FBTyxNQUFNLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDO2FBQ3BDLEdBQUc7Ozs7UUFBQyxLQUFLLENBQUMsRUFBRSxDQUFDLElBQUksQ0FBQyxVQUFVLENBQUMsS0FBSyxFQUFFLElBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDLEVBQUMsQ0FBQztJQUN0RSxDQUFDOzs7Ozs7O0lBRU8sVUFBVSxDQUFDLElBQVksRUFBRSxNQUFXO1FBQzFDLE9BQU8sbUJBQW1CLENBQUMsYUFBYSxDQUFDLElBQUksQ0FBQyxDQUFDO0lBQ2pELENBQUM7O0FBcEJ1QixpQ0FBYSxHQUFHO0lBQ3RDLFFBQVEsRUFBRSx3QkFBd0I7Q0FDbkMsQ0FBQzs7WUFaSCxTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGFBQWE7Z0JBQ3ZCLFFBQVEsRUFBRTs7OztFQUlWO2FBQ0Q7OztzQkFPRSxLQUFLOzs7Ozs7O0lBSk4sa0NBRUU7Ozs7O0lBRUYsc0NBQzREIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBJbnB1dCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBBYnN0cmFjdENvbnRyb2xEaXJlY3RpdmUsIEFic3RyYWN0Q29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnc2hvdy1lcnJvcnMnLFxyXG4gIHRlbXBsYXRlOiBgXHJcbiAgIDx1bCAqbmdJZj1cInNob3VsZFNob3dFcnJvcnMoKVwiPlxyXG4gICAgIDxsaSBzdHlsZT1cImNvbG9yOiByZWRcIiAqbmdGb3I9XCJsZXQgZXJyb3Igb2YgbGlzdE9mRXJyb3JzKClcIj57e2Vycm9yfX08L2xpPlxyXG4gICA8L3VsPlxyXG4gYCxcclxufSlcclxuZXhwb3J0IGNsYXNzIFNob3dFcnJvcnNDb21wb25lbnQge1xyXG5cclxuICBwcml2YXRlIHN0YXRpYyByZWFkb25seSBlcnJvck1lc3NhZ2VzID0ge1xyXG4gICAgcmVxdWlyZWQ6ICdUaGlzIGZpZWxkIGlzIHJlcXVpcmVkJ1xyXG4gIH07XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgcHJpdmF0ZSBjb250cm9sOiBBYnN0cmFjdENvbnRyb2xEaXJlY3RpdmUgfCBBYnN0cmFjdENvbnRyb2w7XHJcblxyXG4gIHNob3VsZFNob3dFcnJvcnMoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5jb250cm9sICYmXHJcbiAgICAgIHRoaXMuY29udHJvbC5lcnJvcnMgJiZcclxuICAgICAgKHRoaXMuY29udHJvbC5kaXJ0eSB8fCB0aGlzLmNvbnRyb2wudG91Y2hlZCk7XHJcbiAgfVxyXG5cclxuICBsaXN0T2ZFcnJvcnMoKTogc3RyaW5nW10ge1xyXG4gICAgcmV0dXJuIE9iamVjdC5rZXlzKHRoaXMuY29udHJvbC5lcnJvcnMpXHJcbiAgICAgIC5tYXAoZmllbGQgPT4gdGhpcy5nZXRNZXNzYWdlKGZpZWxkLCB0aGlzLmNvbnRyb2wuZXJyb3JzW2ZpZWxkXSkpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXRNZXNzYWdlKHR5cGU6IHN0cmluZywgcGFyYW1zOiBhbnkpIHtcclxuICAgIHJldHVybiBTaG93RXJyb3JzQ29tcG9uZW50LmVycm9yTWVzc2FnZXNbdHlwZV07XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=