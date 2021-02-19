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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoic2hvdy1lcnJvcnMuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9zaG93LWVycm9ycy9zaG93LWVycm9ycy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUdqRDtJQUFBO1FBQUEsaUJBOERDO1FBcERTLGtCQUFhOzs7OztRQUNuQixVQUFDLEdBQVcsRUFBRSxNQUFrQzs7Z0JBQzFDLEdBQUcsR0FBRyxFQUFFO1lBRVosUUFBUSxHQUFHLEVBQUU7Z0JBQ1gsS0FBSyxVQUFVO29CQUNiLEdBQUcsR0FBRyx3QkFBd0IsQ0FBQztvQkFDL0IsTUFBTTtnQkFDUixLQUFLLFdBQVc7b0JBQ2QsR0FBRyxHQUFHLGtDQUFrQyxHQUFHLE1BQU0sQ0FBQyxjQUFjLENBQUM7b0JBQ2pFLE1BQU07Z0JBQ1IsS0FBSyxXQUFXO29CQUNkLEdBQUcsR0FBRywwQ0FBMEMsR0FBRyxNQUFNLENBQUMsY0FBYyxDQUFDO29CQUN6RSxNQUFNO2dCQUNSLEtBQUssU0FBUztvQkFDWixHQUFHLEdBQUcsMkJBQTJCLEdBQUcsTUFBTSxDQUFDLGVBQWUsQ0FBQztvQkFDM0QsTUFBTTtnQkFDUixLQUFLLGVBQWU7b0JBQ2xCLEdBQUcsR0FBRyxnQkFBZ0IsQ0FBQztvQkFDdkIsTUFBTTtnQkFDUixLQUFLLGFBQWE7b0JBQ2hCLEdBQUcsR0FBRyxNQUFNLENBQUMsT0FBTyxDQUFDO29CQUNyQixNQUFNO2dCQUNSLEtBQUssWUFBWTtvQkFDZixHQUFHLEdBQUcsTUFBTSxDQUFDLE9BQU8sQ0FBQztvQkFDckIsTUFBTTtnQkFDUixLQUFLLGtCQUFrQjtvQkFDckIsR0FBRyxHQUFHLE1BQU0sQ0FBQyxPQUFPLENBQUM7Z0JBQ3ZCO29CQUNFLE1BQU07YUFDVDtZQUNELE9BQU8sR0FBRyxDQUFBO1FBQ1osQ0FBQyxFQUFDO1FBV0osaUJBQVk7OztRQUFHO1lBQ2IsT0FBTyxNQUFNLENBQUMsSUFBSSxDQUFDLEtBQUksQ0FBQyxPQUFPLENBQUMsTUFBTSxDQUFDO2lCQUNwQyxHQUFHOzs7O1lBQUMsVUFBQSxLQUFLLElBQUksT0FBQSxLQUFJLENBQUMsVUFBVSxDQUFDLEtBQUssRUFBRSxLQUFJLENBQUMsT0FBTyxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQyxFQUFsRCxDQUFrRCxFQUFDLENBQUM7UUFDdEUsQ0FBQyxFQUFBO0lBTUgsQ0FBQzs7OztJQWZDLDhDQUFnQjs7O0lBQWhCO1FBQ0UsT0FBTyxJQUFJLENBQUMsT0FBTztZQUNqQixJQUFJLENBQUMsT0FBTyxDQUFDLE1BQU07WUFDbkIsQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLEtBQUssSUFBSSxJQUFJLENBQUMsT0FBTyxDQUFDLE9BQU8sQ0FBQyxDQUFDO0lBQ2pELENBQUM7Ozs7Ozs7SUFPTyx3Q0FBVTs7Ozs7O0lBQWxCLFVBQW1CLElBQVksRUFBRSxNQUFXO1FBQzFDLE9BQU8sSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLEVBQUUsTUFBTSxDQUFDLENBQUM7SUFDMUMsQ0FBQzs7Z0JBNURGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsYUFBYTtvQkFDdkIsUUFBUSxFQUFFLDBJQUlWO2lCQUNEOzs7MEJBcUNFLEtBQUs7O0lBa0JSLDBCQUFDO0NBQUEsQUE5REQsSUE4REM7U0F0RFksbUJBQW1COzs7Ozs7SUFFOUIsNENBZ0NJOzs7OztJQUVKLHNDQUM0RDs7SUFRNUQsMkNBR0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIElucHV0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5pbXBvcnQgeyBBYnN0cmFjdENvbnRyb2xEaXJlY3RpdmUsIEFic3RyYWN0Q29udHJvbCB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcblxuQENvbXBvbmVudCh7XG4gIHNlbGVjdG9yOiAnc2hvdy1lcnJvcnMnLFxuICB0ZW1wbGF0ZTogYFxuICAgPHVsICpuZ0lmPVwic2hvdWxkU2hvd0Vycm9ycygpXCI+XG4gICAgIDxsaSBzdHlsZT1cImNvbG9yOiByZWRcIiAqbmdGb3I9XCJsZXQgZXJyb3Igb2YgbGlzdE9mRXJyb3JzKClcIj57e2Vycm9yfX08L2xpPlxuICAgPC91bD5cbiBgLFxufSlcbmV4cG9ydCBjbGFzcyBTaG93RXJyb3JzQ29tcG9uZW50IHtcblxuICBwcml2YXRlIGVycm9yTWVzc2FnZXMgPVxuICAgIChrZXk6IHN0cmluZywgcGFyYW1zPzogeyBba2V5OiBzdHJpbmddOiBzdHJpbmcgfSk6IHN0cmluZyA9PiB7XG4gICAgICBsZXQgbXNnID0gJyc7XG5cbiAgICAgIHN3aXRjaCAoa2V5KSB7XG4gICAgICAgIGNhc2UgJ3JlcXVpcmVkJzpcbiAgICAgICAgICBtc2cgPSAnVGhpcyBmaWVsZCBpcyByZXF1aXJlZCc7XG4gICAgICAgICAgYnJlYWs7XG4gICAgICAgIGNhc2UgJ21pbmxlbmd0aCc6XG4gICAgICAgICAgbXNnID0gJ1RoZSBtaW4gbnVtYmVyIG9mIGNoYXJhY3RlcnMgaXMgJyArIHBhcmFtcy5yZXF1aXJlZExlbmd0aDtcbiAgICAgICAgICBicmVhaztcbiAgICAgICAgY2FzZSAnbWF4bGVuZ3RoJzpcbiAgICAgICAgICBtc2cgPSAnVGhlIG1heCBhbGxvd2VkIG51bWJlciBvZiBjaGFyYWN0ZXJzIGlzICcgKyBwYXJhbXMucmVxdWlyZWRMZW5ndGg7XG4gICAgICAgICAgYnJlYWs7XG4gICAgICAgIGNhc2UgJ3BhdHRlcm4nOlxuICAgICAgICAgIG1zZyA9ICdUaGUgcmVxdWlyZWQgcGF0dGVybiBpczogJyArIHBhcmFtcy5yZXF1aXJlZFBhdHRlcm47XG4gICAgICAgICAgYnJlYWs7XG4gICAgICAgIGNhc2UgJ2ludmFsaWROdW1iZXInOlxuICAgICAgICAgIG1zZyA9ICdJbnZhbGlkIE51bWJlcic7XG4gICAgICAgICAgYnJlYWs7XG4gICAgICAgIGNhc2UgJ2NvdW50cnlDaXR5JzpcbiAgICAgICAgICBtc2cgPSBwYXJhbXMubWVzc2FnZTtcbiAgICAgICAgICBicmVhaztcbiAgICAgICAgY2FzZSAndW5pcXVlTmFtZSc6XG4gICAgICAgICAgbXNnID0gcGFyYW1zLm1lc3NhZ2U7XG4gICAgICAgICAgYnJlYWs7XG4gICAgICAgIGNhc2UgJ3RlbGVwaG9uZU51bWJlcnMnOlxuICAgICAgICAgIG1zZyA9IHBhcmFtcy5tZXNzYWdlO1xuICAgICAgICBkZWZhdWx0OlxuICAgICAgICAgIGJyZWFrO1xuICAgICAgfVxuICAgICAgcmV0dXJuIG1zZ1xuICAgIH07XG5cbiAgQElucHV0KClcbiAgcHJpdmF0ZSBjb250cm9sOiBBYnN0cmFjdENvbnRyb2xEaXJlY3RpdmUgfCBBYnN0cmFjdENvbnRyb2w7XG5cbiAgc2hvdWxkU2hvd0Vycm9ycygpOiBib29sZWFuIHtcbiAgICByZXR1cm4gdGhpcy5jb250cm9sICYmXG4gICAgICB0aGlzLmNvbnRyb2wuZXJyb3JzICYmXG4gICAgICAodGhpcy5jb250cm9sLmRpcnR5IHx8IHRoaXMuY29udHJvbC50b3VjaGVkKTtcbiAgfVxuXG4gIGxpc3RPZkVycm9ycyA9ICgpOiBzdHJpbmdbXSA9PiB7XG4gICAgcmV0dXJuIE9iamVjdC5rZXlzKHRoaXMuY29udHJvbC5lcnJvcnMpXG4gICAgICAubWFwKGZpZWxkID0+IHRoaXMuZ2V0TWVzc2FnZShmaWVsZCwgdGhpcy5jb250cm9sLmVycm9yc1tmaWVsZF0pKTtcbiAgfVxuXG4gIHByaXZhdGUgZ2V0TWVzc2FnZSh0eXBlOiBzdHJpbmcsIHBhcmFtczogYW55KSB7XG4gICAgcmV0dXJuIHRoaXMuZXJyb3JNZXNzYWdlcyh0eXBlLCBwYXJhbXMpO1xuICB9XG5cbn1cbiJdfQ==