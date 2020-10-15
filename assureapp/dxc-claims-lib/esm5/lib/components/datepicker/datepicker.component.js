/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/datepicker/datepicker.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, forwardRef, Output, EventEmitter } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import * as moment_ from 'moment';
/** @type {?} */
var moment = moment_;
var DatepickerComponent = /** @class */ (function () {
    function DatepickerComponent() {
        this.disabled = false;
        this.view = 'month';
        this.seletiondisabled = false;
        this.startDate = new Date();
        this.label = '';
        this.iconSrc = '';
        this.size = 'fillParent';
        this.name = '';
        this.defaultDateChange = new EventEmitter();
        this._format = 'DD/MM/YYYY';
        this.userDate = moment(new Date('09092020')).format('DD/MM/YYYY');
        this.onTouched = (/**
         * @return {?}
         */
        function () { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) {
        });
        /** @type {?} */
        var currentYear = new Date().getFullYear();
        this.min = new Date(currentYear - 100, 0, 1);
        this.max = new Date(currentYear + 100, 11, 31);
    }
    Object.defineProperty(DatepickerComponent.prototype, "Date", {
        get: /**
         * @return {?}
         */
        function () {
            return this.userDate;
        },
        set: /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.userDate = (!val ? '' : val);
            // this.value = this.convertDateToControlFormat(val);
            this.defaultDateChange.emit(this.Date);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DatepickerComponent.prototype, "format", {
        get: /**
         * @return {?}
         */
        function () {
            return this._format;
        },
        set: /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this._format = val;
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    DatepickerComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DatepickerComponent.prototype.onChange = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.Date = event.stringValue;
        // this.checkDate(event.dateValue);
    };
    /**
     * @param {?} val
     * @return {?}
     */
    DatepickerComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.Date = val;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    DatepickerComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onChangeRegister = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    DatepickerComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onTouched = fn;
    };
    /**
     * @param {?} value
     * @return {?}
     */
    DatepickerComponent.prototype.setDisabledState = /**
     * @param {?} value
     * @return {?}
     */
    function (value) {
        this.disabled = value;
    };
    /**
     * @private
     * @param {?} date
     * @return {?}
     */
    DatepickerComponent.prototype.convertDateToControlFormat = /**
     * @private
     * @param {?} date
     * @return {?}
     */
    function (date) {
        /** @type {?} */
        var returnDate = new Date();
        if (date && date !== '') {
            /** @type {?} */
            var day = (date.substr(0, 2) === '' ? '00' : date.substr(0, 2));
            /** @type {?} */
            var month = (date.substr(2, 2) === '' ? '00' : date.substr(2, 2));
            /** @type {?} */
            var year = (date.substr(4, 4) === '' ? '0000' : date.substr(4, 4));
            returnDate = new Date(parseInt(year), parseInt(month), parseInt(day), 0, 0, 0, 0);
        }
        return returnDate;
    };
    /**
     * @private
     * @param {?} dateValue
     * @return {?}
     */
    DatepickerComponent.prototype.convertDateToUserFormat = /**
     * @private
     * @param {?} dateValue
     * @return {?}
     */
    function (dateValue) {
        /** @type {?} */
        var returnDate = '';
        if (dateValue && dateValue != null) {
            /** @type {?} */
            var month = dateValue.getMonth() < 10 ? '0' + dateValue.getMonth() : dateValue.getMonth();
            /** @type {?} */
            var day = dateValue.getDate() < 10 ? '0' + dateValue.getDate() : dateValue.getDate();
            /** @type {?} */
            var year = dateValue.getFullYear();
            returnDate = "" + day + month + year;
        }
        return returnDate;
    };
    DatepickerComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-datepicker',
                    template: "<dxc-date [format]='_format' [iconSrc]=\"iconSrc\" [name]=\"name\"\r\n[disabled]=\"disabled\" [required]=\"required\" [size]=\"size\" [value]='Date' (onInputChange)=\"onChange($event)\">\r\n</dxc-date>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return DatepickerComponent; })),
                            multi: true
                        }],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    DatepickerComponent.ctorParameters = function () { return []; };
    DatepickerComponent.propDecorators = {
        disabled: [{ type: Input }],
        view: [{ type: Input }],
        seletiondisabled: [{ type: Input }],
        startDate: [{ type: Input }],
        min: [{ type: Input }],
        max: [{ type: Input }],
        label: [{ type: Input }],
        iconSrc: [{ type: Input }],
        required: [{ type: Input }],
        size: [{ type: Input }],
        name: [{ type: Input }],
        defaultDateChange: [{ type: Output }],
        Date: [{ type: Input }],
        format: [{ type: Input }]
    };
    return DatepickerComponent;
}());
export { DatepickerComponent };
if (false) {
    /** @type {?} */
    DatepickerComponent.prototype.disabled;
    /** @type {?} */
    DatepickerComponent.prototype.view;
    /** @type {?} */
    DatepickerComponent.prototype.seletiondisabled;
    /** @type {?} */
    DatepickerComponent.prototype.startDate;
    /** @type {?} */
    DatepickerComponent.prototype.min;
    /** @type {?} */
    DatepickerComponent.prototype.max;
    /** @type {?} */
    DatepickerComponent.prototype.label;
    /** @type {?} */
    DatepickerComponent.prototype.iconSrc;
    /** @type {?} */
    DatepickerComponent.prototype.required;
    /** @type {?} */
    DatepickerComponent.prototype.size;
    /** @type {?} */
    DatepickerComponent.prototype.name;
    /** @type {?} */
    DatepickerComponent.prototype.defaultDateChange;
    /** @type {?} */
    DatepickerComponent.prototype._format;
    /** @type {?} */
    DatepickerComponent.prototype.userDate;
    /** @type {?} */
    DatepickerComponent.prototype.value;
    /** @type {?} */
    DatepickerComponent.prototype.onTouched;
    /** @type {?} */
    DatepickerComponent.prototype.onChangeRegister;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGF0ZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2RhdGVwaWNrZXIvZGF0ZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzRixPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFHekUsT0FBTyxLQUFLLE9BQU8sTUFBTSxRQUFRLENBQUM7O0lBQzVCLE1BQU0sR0FBRyxPQUFPO0FBRXRCO0lBb0RFO1FBeENTLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsU0FBSSxHQUFHLE9BQU8sQ0FBQztRQUNmLHFCQUFnQixHQUFHLEtBQUssQ0FBQztRQUN6QixjQUFTLEdBQUcsSUFBSSxJQUFJLEVBQUUsQ0FBQztRQUd2QixVQUFLLEdBQUcsRUFBRSxDQUFDO1FBQ1gsWUFBTyxHQUFHLEVBQUUsQ0FBQztRQUViLFNBQUksR0FBRyxZQUFZLENBQUM7UUFDcEIsU0FBSSxHQUFHLEVBQUUsQ0FBQztRQUNULHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFtQnpELFlBQU8sR0FBRyxZQUFZLENBQUM7UUFDdkIsYUFBUSxHQUFXLE1BQU0sQ0FBQyxJQUFJLElBQUksQ0FBQyxVQUFVLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxZQUFZLENBQUMsQ0FBQztRQUk5RCxjQUFTOzs7UUFBZSxjQUFRLENBQUMsRUFBQztRQUN6QyxxQkFBZ0I7Ozs7UUFBRyxVQUFDLEdBQUc7UUFFdkIsQ0FBQyxFQUFBOztZQUdPLFdBQVcsR0FBRyxJQUFJLElBQUksRUFBRSxDQUFDLFdBQVcsRUFBRTtRQUM1QyxJQUFJLENBQUMsR0FBRyxHQUFHLElBQUksSUFBSSxDQUFDLFdBQVcsR0FBRyxHQUFHLEVBQUUsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDO1FBQzdDLElBQUksQ0FBQyxHQUFHLEdBQUcsSUFBSSxJQUFJLENBQUMsV0FBVyxHQUFHLEdBQUcsRUFBRSxFQUFFLEVBQUUsRUFBRSxDQUFDLENBQUE7SUFDaEQsQ0FBQztJQWhDRCxzQkFDSSxxQ0FBSTs7OztRQURSO1lBRUUsT0FBTyxJQUFJLENBQUMsUUFBUSxDQUFDO1FBQ3ZCLENBQUM7Ozs7O1FBQ0QsVUFBUyxHQUFXO1lBQ2xCLElBQUksQ0FBQyxRQUFRLEdBQUcsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsRUFBRSxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUMsQ0FBQztZQUNsQyxxREFBcUQ7WUFDckQsSUFBSSxDQUFDLGlCQUFpQixDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLENBQUM7UUFDekMsQ0FBQzs7O09BTEE7SUFPRCxzQkFDSSx1Q0FBTTs7OztRQURWO1lBRUUsT0FBTyxJQUFJLENBQUMsT0FBTyxDQUFDO1FBQ3RCLENBQUM7Ozs7O1FBQ0QsVUFBVyxHQUFHO1lBQ1osSUFBSSxDQUFDLE9BQU8sR0FBRyxHQUFHLENBQUM7UUFDckIsQ0FBQzs7O09BSEE7Ozs7SUFxQkQsc0NBQVE7OztJQUFSO0lBQ0EsQ0FBQzs7Ozs7SUFFRCxzQ0FBUTs7OztJQUFSLFVBQVMsS0FBVTtRQUNqQixJQUFJLENBQUMsSUFBSSxHQUFHLEtBQUssQ0FBQyxXQUFXLENBQUM7UUFDOUIsbUNBQW1DO0lBQ3JDLENBQUM7Ozs7O0lBRUQsd0NBQVU7Ozs7SUFBVixVQUFXLEdBQVE7UUFDakIsSUFBSSxDQUFDLElBQUksR0FBRyxHQUFHLENBQUM7SUFDbEIsQ0FBQzs7Ozs7SUFFRCw4Q0FBZ0I7Ozs7SUFBaEIsVUFBaUIsRUFBTztRQUN0QixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsRUFBRSxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsK0NBQWlCOzs7O0lBQWpCLFVBQWtCLEVBQU87UUFDdkIsSUFBSSxDQUFDLFNBQVMsR0FBRyxFQUFFLENBQUM7SUFDdEIsQ0FBQzs7Ozs7SUFFRCw4Q0FBZ0I7Ozs7SUFBaEIsVUFBaUIsS0FBSztRQUNwQixJQUFJLENBQUMsUUFBUSxHQUFHLEtBQUssQ0FBQztJQUN4QixDQUFDOzs7Ozs7SUFHTyx3REFBMEI7Ozs7O0lBQWxDLFVBQW1DLElBQVk7O1lBQ3pDLFVBQVUsR0FBRyxJQUFJLElBQUksRUFBRTtRQUMzQixJQUFJLElBQUksSUFBSSxJQUFJLEtBQUssRUFBRSxFQUFFOztnQkFDakIsR0FBRyxHQUFHLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLEtBQUssRUFBRSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDOztnQkFDM0QsS0FBSyxHQUFHLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLEtBQUssRUFBRSxDQUFDLENBQUMsQ0FBQyxJQUFJLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDOztnQkFDN0QsSUFBSSxHQUFHLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLEtBQUssRUFBRSxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDO1lBQ3BFLFVBQVUsR0FBRyxJQUFJLElBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLEVBQUUsUUFBUSxDQUFDLEtBQUssQ0FBQyxFQUFFLFFBQVEsQ0FBQyxHQUFHLENBQUMsRUFBRSxDQUFDLEVBQUUsQ0FBQyxFQUFFLENBQUMsRUFBRSxDQUFDLENBQUMsQ0FBQztTQUNuRjtRQUVELE9BQU8sVUFBVSxDQUFDO0lBQ3BCLENBQUM7Ozs7OztJQUVPLHFEQUF1Qjs7Ozs7SUFBL0IsVUFBZ0MsU0FBZTs7WUFDekMsVUFBVSxHQUFHLEVBQUU7UUFDbkIsSUFBSSxTQUFTLElBQUksU0FBUyxJQUFJLElBQUksRUFBRTs7Z0JBQzVCLEtBQUssR0FBRyxTQUFTLENBQUMsUUFBUSxFQUFFLEdBQUcsRUFBRSxDQUFDLENBQUMsQ0FBQyxHQUFHLEdBQUcsU0FBUyxDQUFDLFFBQVEsRUFBRSxDQUFDLENBQUMsQ0FBQyxTQUFTLENBQUMsUUFBUSxFQUFFOztnQkFDckYsR0FBRyxHQUFHLFNBQVMsQ0FBQyxPQUFPLEVBQUUsR0FBRyxFQUFFLENBQUMsQ0FBQyxDQUFDLEdBQUcsR0FBRyxTQUFTLENBQUMsT0FBTyxFQUFFLENBQUMsQ0FBQyxDQUFDLFNBQVMsQ0FBQyxPQUFPLEVBQUU7O2dCQUNoRixJQUFJLEdBQUcsU0FBUyxDQUFDLFdBQVcsRUFBRTtZQUNwQyxVQUFVLEdBQUcsS0FBRyxHQUFHLEdBQUcsS0FBSyxHQUFHLElBQU0sQ0FBQztTQUN0QztRQUNELE9BQU8sVUFBVSxDQUFDO0lBQ3BCLENBQUM7O2dCQXhHRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLHVCQUF1QjtvQkFDakMseU5BQTBDO29CQUUxQyxTQUFTLEVBQUUsQ0FBQzs0QkFDVixPQUFPLEVBQUUsaUJBQWlCOzRCQUMxQixXQUFXLEVBQUUsVUFBVTs7OzRCQUFDLGNBQU0sT0FBQSxtQkFBbUIsRUFBbkIsQ0FBbUIsRUFBQzs0QkFDbEQsS0FBSyxFQUFFLElBQUk7eUJBQ1osQ0FBQzs7aUJBQ0g7Ozs7OzJCQUdFLEtBQUs7dUJBQ0wsS0FBSzttQ0FDTCxLQUFLOzRCQUNMLEtBQUs7c0JBQ0wsS0FBSztzQkFDTCxLQUFLO3dCQUNMLEtBQUs7MEJBQ0wsS0FBSzsyQkFDTCxLQUFLO3VCQUNMLEtBQUs7dUJBQ0wsS0FBSztvQ0FDTCxNQUFNO3VCQUNOLEtBQUs7eUJBVUwsS0FBSzs7SUF1RVIsMEJBQUM7Q0FBQSxBQXpHRCxJQXlHQztTQS9GWSxtQkFBbUI7OztJQUU5Qix1Q0FBMEI7O0lBQzFCLG1DQUF3Qjs7SUFDeEIsK0NBQWtDOztJQUNsQyx3Q0FBZ0M7O0lBQ2hDLGtDQUFtQjs7SUFDbkIsa0NBQW1COztJQUNuQixvQ0FBb0I7O0lBQ3BCLHNDQUFzQjs7SUFDdEIsdUNBQTJCOztJQUMzQixtQ0FBNkI7O0lBQzdCLG1DQUFtQjs7SUFDbkIsZ0RBQXlEOztJQW1CekQsc0NBQXVCOztJQUN2Qix1Q0FBcUU7O0lBQ3JFLG9DQUFZOztJQUdaLHdDQUF5Qzs7SUFDekMsK0NBRUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuXHJcblxyXG5pbXBvcnQgKiBhcyBtb21lbnRfIGZyb20gJ21vbWVudCc7XHJcbmNvbnN0IG1vbWVudCA9IG1vbWVudF87XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtZGF0ZXBpY2tlcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2RhdGVwaWNrZXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2RhdGVwaWNrZXIuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IERhdGVwaWNrZXJDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRGF0ZXBpY2tlckNvbXBvbmVudCBpbXBsZW1lbnRzXHJcbiAgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSB2aWV3ID0gJ21vbnRoJztcclxuICBASW5wdXQoKSBzZWxldGlvbmRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgc3RhcnREYXRlID0gbmV3IERhdGUoKTtcclxuICBASW5wdXQoKSBtaW46IERhdGU7XHJcbiAgQElucHV0KCkgbWF4OiBEYXRlO1xyXG4gIEBJbnB1dCgpIGxhYmVsID0gJyc7XHJcbiAgQElucHV0KCkgaWNvblNyYyA9ICcnO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHNpemUgPSAnZmlsbFBhcmVudCc7XHJcbiAgQElucHV0KCkgbmFtZSA9ICcnO1xyXG4gIEBPdXRwdXQoKSBkZWZhdWx0RGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IERhdGUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy51c2VyRGF0ZTtcclxuICB9XHJcbiAgc2V0IERhdGUodmFsOiBzdHJpbmcpIHtcclxuICAgIHRoaXMudXNlckRhdGUgPSAoIXZhbCA/ICcnIDogdmFsKTtcclxuICAgIC8vIHRoaXMudmFsdWUgPSB0aGlzLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHZhbCk7XHJcbiAgICB0aGlzLmRlZmF1bHREYXRlQ2hhbmdlLmVtaXQodGhpcy5EYXRlKTtcclxuICB9XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGZvcm1hdCgpIHtcclxuICAgIHJldHVybiB0aGlzLl9mb3JtYXQ7XHJcbiAgfVxyXG4gIHNldCBmb3JtYXQodmFsKSB7XHJcbiAgICB0aGlzLl9mb3JtYXQgPSB2YWw7XHJcbiAgfVxyXG5cclxuICBfZm9ybWF0ID0gJ0REL01NL1lZWVknO1xyXG4gIHVzZXJEYXRlOiBzdHJpbmcgPSBtb21lbnQobmV3IERhdGUoJzA5MDkyMDIwJykpLmZvcm1hdCgnREQvTU0vWVlZWScpO1xyXG4gIHZhbHVlOiBEYXRlO1xyXG5cclxuXHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkge1xyXG4gICAgY29uc3QgY3VycmVudFllYXIgPSBuZXcgRGF0ZSgpLmdldEZ1bGxZZWFyKCk7XHJcbiAgICB0aGlzLm1pbiA9IG5ldyBEYXRlKGN1cnJlbnRZZWFyIC0gMTAwLCAwLCAxKTtcclxuICAgIHRoaXMubWF4ID0gbmV3IERhdGUoY3VycmVudFllYXIgKyAxMDAsIDExLCAzMSlcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgb25DaGFuZ2UoZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5EYXRlID0gZXZlbnQuc3RyaW5nVmFsdWU7XHJcbiAgICAvLyB0aGlzLmNoZWNrRGF0ZShldmVudC5kYXRlVmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5EYXRlID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKHZhbHVlKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gdmFsdWU7XHJcbiAgfVxyXG5cclxuXHJcbiAgcHJpdmF0ZSBjb252ZXJ0RGF0ZVRvQ29udHJvbEZvcm1hdChkYXRlOiBzdHJpbmcpOiBEYXRlIHtcclxuICAgIGxldCByZXR1cm5EYXRlID0gbmV3IERhdGUoKTtcclxuICAgIGlmIChkYXRlICYmIGRhdGUgIT09ICcnKSB7XHJcbiAgICAgIGNvbnN0IGRheSA9IChkYXRlLnN1YnN0cigwLCAyKSA9PT0gJycgPyAnMDAnIDogZGF0ZS5zdWJzdHIoMCwgMikpO1xyXG4gICAgICBjb25zdCBtb250aCA9IChkYXRlLnN1YnN0cigyLCAyKSA9PT0gJycgPyAnMDAnIDogZGF0ZS5zdWJzdHIoMiwgMikpO1xyXG4gICAgICBjb25zdCB5ZWFyID0gKGRhdGUuc3Vic3RyKDQsIDQpID09PSAnJyA/ICcwMDAwJyA6IGRhdGUuc3Vic3RyKDQsIDQpKTtcclxuICAgICAgcmV0dXJuRGF0ZSA9IG5ldyBEYXRlKHBhcnNlSW50KHllYXIpLCBwYXJzZUludChtb250aCksIHBhcnNlSW50KGRheSksIDAsIDAsIDAsIDApO1xyXG4gICAgfVxyXG5cclxuICAgIHJldHVybiByZXR1cm5EYXRlO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBjb252ZXJ0RGF0ZVRvVXNlckZvcm1hdChkYXRlVmFsdWU6IERhdGUpOiBzdHJpbmcge1xyXG4gICAgbGV0IHJldHVybkRhdGUgPSAnJztcclxuICAgIGlmIChkYXRlVmFsdWUgJiYgZGF0ZVZhbHVlICE9IG51bGwpIHtcclxuICAgICAgY29uc3QgbW9udGggPSBkYXRlVmFsdWUuZ2V0TW9udGgoKSA8IDEwID8gJzAnICsgZGF0ZVZhbHVlLmdldE1vbnRoKCkgOiBkYXRlVmFsdWUuZ2V0TW9udGgoKTtcclxuICAgICAgY29uc3QgZGF5ID0gZGF0ZVZhbHVlLmdldERhdGUoKSA8IDEwID8gJzAnICsgZGF0ZVZhbHVlLmdldERhdGUoKSA6IGRhdGVWYWx1ZS5nZXREYXRlKCk7XHJcbiAgICAgIGNvbnN0IHllYXIgPSBkYXRlVmFsdWUuZ2V0RnVsbFllYXIoKTtcclxuICAgICAgcmV0dXJuRGF0ZSA9IGAke2RheX0ke21vbnRofSR7eWVhcn1gO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJldHVybkRhdGU7XHJcbiAgfVxyXG59XHJcbiJdfQ==