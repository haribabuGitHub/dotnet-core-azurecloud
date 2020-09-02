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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZXJyb3ItdGVtcGxhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9lcnJvci10ZW1wbGF0ZS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQVdqRCxNQUFNLE9BQU8sbUJBQW1COzs7O0lBUzlCLGdCQUFnQjtRQUNkLE9BQU8sSUFBSSxDQUFDLE9BQU87WUFDakIsSUFBSSxDQUFDLE9BQU8sQ0FBQyxNQUFNO1lBQ25CLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxLQUFLLElBQUksSUFBSSxDQUFDLE9BQU8sQ0FBQyxPQUFPLENBQUMsQ0FBQztJQUNqRCxDQUFDOzs7O0lBRUQsWUFBWTtRQUNWLE9BQU8sTUFBTSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQzthQUNwQyxHQUFHOzs7O1FBQUMsS0FBSyxDQUFDLEVBQUUsQ0FBQyxJQUFJLENBQUMsVUFBVSxDQUFDLEtBQUssRUFBRSxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQyxFQUFDLENBQUM7SUFDdEUsQ0FBQzs7Ozs7OztJQUVPLFVBQVUsQ0FBQyxJQUFZLEVBQUUsTUFBVztRQUMxQyxPQUFPLG1CQUFtQixDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsQ0FBQztJQUNqRCxDQUFDOztBQXBCdUIsaUNBQWEsR0FBRztJQUN0QyxRQUFRLEVBQUUsd0JBQXdCO0NBQ25DLENBQUM7O1lBWkgsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxhQUFhO2dCQUN2QixRQUFRLEVBQUU7Ozs7RUFJVjthQUNEOzs7c0JBT0UsS0FBSzs7Ozs7OztJQUpOLGtDQUVFOzs7OztJQUVGLHNDQUM0RCIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgSW5wdXQgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQWJzdHJhY3RDb250cm9sRGlyZWN0aXZlLCBBYnN0cmFjdENvbnRyb2wgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ3Nob3ctZXJyb3JzJyxcclxuICB0ZW1wbGF0ZTogYFxyXG4gICA8dWwgKm5nSWY9XCJzaG91bGRTaG93RXJyb3JzKClcIj5cclxuICAgICA8bGkgc3R5bGU9XCJjb2xvcjogcmVkXCIgKm5nRm9yPVwibGV0IGVycm9yIG9mIGxpc3RPZkVycm9ycygpXCI+e3tlcnJvcn19PC9saT5cclxuICAgPC91bD5cclxuIGAsXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBTaG93RXJyb3JzQ29tcG9uZW50IHtcclxuXHJcbiAgcHJpdmF0ZSBzdGF0aWMgcmVhZG9ubHkgZXJyb3JNZXNzYWdlcyA9IHtcclxuICAgIHJlcXVpcmVkOiAnVGhpcyBmaWVsZCBpcyByZXF1aXJlZCdcclxuICB9O1xyXG5cclxuICBASW5wdXQoKVxyXG4gIHByaXZhdGUgY29udHJvbDogQWJzdHJhY3RDb250cm9sRGlyZWN0aXZlIHwgQWJzdHJhY3RDb250cm9sO1xyXG5cclxuICBzaG91bGRTaG93RXJyb3JzKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuY29udHJvbCAmJlxyXG4gICAgICB0aGlzLmNvbnRyb2wuZXJyb3JzICYmXHJcbiAgICAgICh0aGlzLmNvbnRyb2wuZGlydHkgfHwgdGhpcy5jb250cm9sLnRvdWNoZWQpO1xyXG4gIH1cclxuXHJcbiAgbGlzdE9mRXJyb3JzKCk6IHN0cmluZ1tdIHtcclxuICAgIHJldHVybiBPYmplY3Qua2V5cyh0aGlzLmNvbnRyb2wuZXJyb3JzKVxyXG4gICAgICAubWFwKGZpZWxkID0+IHRoaXMuZ2V0TWVzc2FnZShmaWVsZCwgdGhpcy5jb250cm9sLmVycm9yc1tmaWVsZF0pKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2V0TWVzc2FnZSh0eXBlOiBzdHJpbmcsIHBhcmFtczogYW55KSB7XHJcbiAgICByZXR1cm4gU2hvd0Vycm9yc0NvbXBvbmVudC5lcnJvck1lc3NhZ2VzW3R5cGVdO1xyXG4gIH1cclxuXHJcbn1cclxuIl19