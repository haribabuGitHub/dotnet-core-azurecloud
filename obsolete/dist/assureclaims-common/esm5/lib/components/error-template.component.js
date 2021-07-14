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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZXJyb3ItdGVtcGxhdGUuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2Vycm9yLXRlbXBsYXRlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQUUsS0FBSyxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBR2pEO0lBQUE7SUFnQ0EsQ0FBQzs7OztJQWZDLDhDQUFnQjs7O0lBQWhCO1FBQ0UsT0FBTyxJQUFJLENBQUMsT0FBTztZQUNqQixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU07WUFDbkIsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLEtBQUssSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE9BQU8sQ0FBQyxDQUFDO0lBQ2pELENBQUM7Ozs7SUFFRCwwQ0FBWTs7O0lBQVo7UUFBQSxpQkFHQztRQUZDLE9BQU8sTUFBTSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQzthQUNwQyxHQUFHOzs7O1FBQUMsVUFBQSxLQUFLLElBQUksT0FBQSxLQUFJLENBQUMsVUFBVSxDQUFDLEtBQUssRUFBRSxLQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQyxFQUFsRCxDQUFrRCxFQUFDLENBQUM7SUFDdEUsQ0FBQzs7Ozs7OztJQUVPLHdDQUFVOzs7Ozs7SUFBbEIsVUFBbUIsSUFBWSxFQUFFLE1BQVc7UUFDMUMsT0FBTyxtQkFBbUIsQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLENBQUM7SUFDakQsQ0FBQztJQXBCdUIsaUNBQWEsR0FBRztRQUN0QyxRQUFRLEVBQUUsd0JBQXdCO0tBQ25DLENBQUM7O2dCQVpILFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsYUFBYTtvQkFDdkIsUUFBUSxFQUFFLDBJQUlWO2lCQUNEOzs7MEJBT0UsS0FBSzs7SUFrQlIsMEJBQUM7Q0FBQSxBQWhDRCxJQWdDQztTQXhCWSxtQkFBbUI7Ozs7OztJQUU5QixrQ0FFRTs7Ozs7SUFFRixzQ0FDNEQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIElucHV0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEFic3RyYWN0Q29udHJvbERpcmVjdGl2ZSwgQWJzdHJhY3RDb250cm9sIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdzaG93LWVycm9ycycsXHJcbiAgdGVtcGxhdGU6IGBcclxuICAgPHVsICpuZ0lmPVwic2hvdWxkU2hvd0Vycm9ycygpXCI+XHJcbiAgICAgPGxpIHN0eWxlPVwiY29sb3I6IHJlZFwiICpuZ0Zvcj1cImxldCBlcnJvciBvZiBsaXN0T2ZFcnJvcnMoKVwiPnt7ZXJyb3J9fTwvbGk+XHJcbiAgIDwvdWw+XHJcbiBgLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2hvd0Vycm9yc0NvbXBvbmVudCB7XHJcblxyXG4gIHByaXZhdGUgc3RhdGljIHJlYWRvbmx5IGVycm9yTWVzc2FnZXMgPSB7XHJcbiAgICByZXF1aXJlZDogJ1RoaXMgZmllbGQgaXMgcmVxdWlyZWQnXHJcbiAgfTtcclxuXHJcbiAgQElucHV0KClcclxuICBwcml2YXRlIGNvbnRyb2w6IEFic3RyYWN0Q29udHJvbERpcmVjdGl2ZSB8IEFic3RyYWN0Q29udHJvbDtcclxuXHJcbiAgc2hvdWxkU2hvd0Vycm9ycygpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLmNvbnRyb2wgJiZcclxuICAgICAgdGhpcy5jb250cm9sLmVycm9ycyAmJlxyXG4gICAgICAodGhpcy5jb250cm9sLmRpcnR5IHx8IHRoaXMuY29udHJvbC50b3VjaGVkKTtcclxuICB9XHJcblxyXG4gIGxpc3RPZkVycm9ycygpOiBzdHJpbmdbXSB7XHJcbiAgICByZXR1cm4gT2JqZWN0LmtleXModGhpcy5jb250cm9sLmVycm9ycylcclxuICAgICAgLm1hcChmaWVsZCA9PiB0aGlzLmdldE1lc3NhZ2UoZmllbGQsIHRoaXMuY29udHJvbC5lcnJvcnNbZmllbGRdKSk7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldE1lc3NhZ2UodHlwZTogc3RyaW5nLCBwYXJhbXM6IGFueSkge1xyXG4gICAgcmV0dXJuIFNob3dFcnJvcnNDb21wb25lbnQuZXJyb3JNZXNzYWdlc1t0eXBlXTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==