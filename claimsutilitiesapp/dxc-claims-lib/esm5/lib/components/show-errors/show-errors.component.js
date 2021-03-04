/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/show-errors/show-errors.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input } from '@angular/core';
var ShowErrorsComponent = /** @class */ (function () {
    function ShowErrorsComponent() {
        var _this = this;
        this.errorMessages = (/**
         * @param {?} key
         * @param {?=} params
         * @return {?}
         */
        function (key, params) {
            /** @type {?} */
            var msg = '';
            switch (key) {
                case 'required':
                    msg = 'This field is required';
                    break;
                case 'minlength':
                    msg = 'The min number of characters is ' + params.requiredLength;
                    break;
                case 'maxlength':
                    msg = 'The max allowed number of characters is ' + params.requiredLength;
                    break;
                case 'pattern':
                    msg = 'The required pattern is: ' + params.requiredPattern;
                    break;
                case 'invalidNumber':
                    msg = 'Invalid Number';
                    break;
                case 'countryCity':
                    msg = params.message;
                    break;
                case 'uniqueName':
                    msg = params.message;
                    break;
                case 'telephoneNumbers':
                    msg = params.message;
                default:
                    break;
            }
            return msg;
        });
        this.listOfErrors = (/**
         * @return {?}
         */
        function () {
            return Object.keys(_this.control.errors)
                .map((/**
             * @param {?} field
             * @return {?}
             */
            function (field) { return _this.getMessage(field, _this.control.errors[field]); }));
        });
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
        return this.errorMessages(type, params);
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
    ShowErrorsComponent.prototype.errorMessages;
    /**
     * @type {?}
     * @private
     */
    ShowErrorsComponent.prototype.control;
    /** @type {?} */
    ShowErrorsComponent.prototype.listOfErrors;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2hvdy1lcnJvcnMuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zaG93LWVycm9ycy9zaG93LWVycm9ycy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUdqRDtJQUFBO1FBQUEsaUJBOERDO1FBcERTLGtCQUFhOzs7OztRQUNuQixVQUFDLEdBQVcsRUFBRSxNQUFrQzs7Z0JBQzFDLEdBQUcsR0FBRyxFQUFFO1lBRVosUUFBUSxHQUFHLEVBQUU7Z0JBQ1gsS0FBSyxVQUFVO29CQUNiLEdBQUcsR0FBRyx3QkFBd0IsQ0FBQztvQkFDL0IsTUFBTTtnQkFDUixLQUFLLFdBQVc7b0JBQ2QsR0FBRyxHQUFHLGtDQUFrQyxHQUFHLE1BQU0sQ0FBQyxjQUFjLENBQUM7b0JBQ2pFLE1BQU07Z0JBQ1IsS0FBSyxXQUFXO29CQUNkLEdBQUcsR0FBRywwQ0FBMEMsR0FBRyxNQUFNLENBQUMsY0FBYyxDQUFDO29CQUN6RSxNQUFNO2dCQUNSLEtBQUssU0FBUztvQkFDWixHQUFHLEdBQUcsMkJBQTJCLEdBQUcsTUFBTSxDQUFDLGVBQWUsQ0FBQztvQkFDM0QsTUFBTTtnQkFDUixLQUFLLGVBQWU7b0JBQ2xCLEdBQUcsR0FBRyxnQkFBZ0IsQ0FBQztvQkFDdkIsTUFBTTtnQkFDUixLQUFLLGFBQWE7b0JBQ2hCLEdBQUcsR0FBRyxNQUFNLENBQUMsT0FBTyxDQUFDO29CQUNyQixNQUFNO2dCQUNSLEtBQUssWUFBWTtvQkFDZixHQUFHLEdBQUcsTUFBTSxDQUFDLE9BQU8sQ0FBQztvQkFDckIsTUFBTTtnQkFDUixLQUFLLGtCQUFrQjtvQkFDckIsR0FBRyxHQUFHLE1BQU0sQ0FBQyxPQUFPLENBQUM7Z0JBQ3ZCO29CQUNFLE1BQU07YUFDVDtZQUNELE9BQU8sR0FBRyxDQUFBO1FBQ1osQ0FBQyxFQUFDO1FBV0osaUJBQVk7OztRQUFHO1lBQ2IsT0FBTyxNQUFNLENBQUMsSUFBSSxDQUFDLEtBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDO2lCQUNwQyxHQUFHOzs7O1lBQUMsVUFBQSxLQUFLLElBQUksT0FBQSxLQUFJLENBQUMsVUFBVSxDQUFDLEtBQUssRUFBRSxLQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQyxFQUFsRCxDQUFrRCxFQUFDLENBQUM7UUFDdEUsQ0FBQyxFQUFBO0lBTUgsQ0FBQzs7OztJQWZDLDhDQUFnQjs7O0lBQWhCO1FBQ0UsT0FBTyxJQUFJLENBQUMsT0FBTztZQUNqQixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU07WUFDbkIsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLEtBQUssSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE9BQU8sQ0FBQyxDQUFDO0lBQ2pELENBQUM7Ozs7Ozs7SUFPTyx3Q0FBVTs7Ozs7O0lBQWxCLFVBQW1CLElBQVksRUFBRSxNQUFXO1FBQzFDLE9BQU8sSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLEVBQUUsTUFBTSxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7Z0JBNURGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsYUFBYTtvQkFDdkIsUUFBUSxFQUFFLDBJQUlWO2lCQUNEOzs7MEJBcUNFLEtBQUs7O0lBa0JSLDBCQUFDO0NBQUEsQUE5REQsSUE4REM7U0F0RFksbUJBQW1COzs7Ozs7SUFFOUIsNENBZ0NJOzs7OztJQUVKLHNDQUM0RDs7SUFRNUQsMkNBR0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIElucHV0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEFic3RyYWN0Q29udHJvbERpcmVjdGl2ZSwgQWJzdHJhY3RDb250cm9sIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdzaG93LWVycm9ycycsXHJcbiAgdGVtcGxhdGU6IGBcclxuICAgPHVsICpuZ0lmPVwic2hvdWxkU2hvd0Vycm9ycygpXCI+XHJcbiAgICAgPGxpIHN0eWxlPVwiY29sb3I6IHJlZFwiICpuZ0Zvcj1cImxldCBlcnJvciBvZiBsaXN0T2ZFcnJvcnMoKVwiPnt7ZXJyb3J9fTwvbGk+XHJcbiAgIDwvdWw+XHJcbiBgLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgU2hvd0Vycm9yc0NvbXBvbmVudCB7XHJcblxyXG4gIHByaXZhdGUgZXJyb3JNZXNzYWdlcyA9XHJcbiAgICAoa2V5OiBzdHJpbmcsIHBhcmFtcz86IHsgW2tleTogc3RyaW5nXTogc3RyaW5nIH0pOiBzdHJpbmcgPT4ge1xyXG4gICAgICBsZXQgbXNnID0gJyc7XHJcblxyXG4gICAgICBzd2l0Y2ggKGtleSkge1xyXG4gICAgICAgIGNhc2UgJ3JlcXVpcmVkJzpcclxuICAgICAgICAgIG1zZyA9ICdUaGlzIGZpZWxkIGlzIHJlcXVpcmVkJztcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgJ21pbmxlbmd0aCc6XHJcbiAgICAgICAgICBtc2cgPSAnVGhlIG1pbiBudW1iZXIgb2YgY2hhcmFjdGVycyBpcyAnICsgcGFyYW1zLnJlcXVpcmVkTGVuZ3RoO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSAnbWF4bGVuZ3RoJzpcclxuICAgICAgICAgIG1zZyA9ICdUaGUgbWF4IGFsbG93ZWQgbnVtYmVyIG9mIGNoYXJhY3RlcnMgaXMgJyArIHBhcmFtcy5yZXF1aXJlZExlbmd0aDtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgJ3BhdHRlcm4nOlxyXG4gICAgICAgICAgbXNnID0gJ1RoZSByZXF1aXJlZCBwYXR0ZXJuIGlzOiAnICsgcGFyYW1zLnJlcXVpcmVkUGF0dGVybjtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgJ2ludmFsaWROdW1iZXInOlxyXG4gICAgICAgICAgbXNnID0gJ0ludmFsaWQgTnVtYmVyJztcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgJ2NvdW50cnlDaXR5JzpcclxuICAgICAgICAgIG1zZyA9IHBhcmFtcy5tZXNzYWdlO1xyXG4gICAgICAgICAgYnJlYWs7XHJcbiAgICAgICAgY2FzZSAndW5pcXVlTmFtZSc6XHJcbiAgICAgICAgICBtc2cgPSBwYXJhbXMubWVzc2FnZTtcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICAgIGNhc2UgJ3RlbGVwaG9uZU51bWJlcnMnOlxyXG4gICAgICAgICAgbXNnID0gcGFyYW1zLm1lc3NhZ2U7XHJcbiAgICAgICAgZGVmYXVsdDpcclxuICAgICAgICAgIGJyZWFrO1xyXG4gICAgICB9XHJcbiAgICAgIHJldHVybiBtc2dcclxuICAgIH07XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgcHJpdmF0ZSBjb250cm9sOiBBYnN0cmFjdENvbnRyb2xEaXJlY3RpdmUgfCBBYnN0cmFjdENvbnRyb2w7XHJcblxyXG4gIHNob3VsZFNob3dFcnJvcnMoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5jb250cm9sICYmXHJcbiAgICAgIHRoaXMuY29udHJvbC5lcnJvcnMgJiZcclxuICAgICAgKHRoaXMuY29udHJvbC5kaXJ0eSB8fCB0aGlzLmNvbnRyb2wudG91Y2hlZCk7XHJcbiAgfVxyXG5cclxuICBsaXN0T2ZFcnJvcnMgPSAoKTogc3RyaW5nW10gPT4ge1xyXG4gICAgcmV0dXJuIE9iamVjdC5rZXlzKHRoaXMuY29udHJvbC5lcnJvcnMpXHJcbiAgICAgIC5tYXAoZmllbGQgPT4gdGhpcy5nZXRNZXNzYWdlKGZpZWxkLCB0aGlzLmNvbnRyb2wuZXJyb3JzW2ZpZWxkXSkpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXRNZXNzYWdlKHR5cGU6IHN0cmluZywgcGFyYW1zOiBhbnkpIHtcclxuICAgIHJldHVybiB0aGlzLmVycm9yTWVzc2FnZXModHlwZSwgcGFyYW1zKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==