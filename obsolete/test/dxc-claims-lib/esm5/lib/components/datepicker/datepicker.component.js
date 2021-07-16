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
        this.calnview = "month";
        this.btndisabled = false;
        this.startDate = new Date();
        this.btncolor = "primary";
        this.defaultDateChange = new EventEmitter();
        this.ctrlLbl = 'Form Date';
        this.userDate = moment(new Date('09092020')).format('DD/MM/YYYY');
        this._format = "DD/MM/YYYY";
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
    ;
    ;
    Object.defineProperty(DatepickerComponent.prototype, "defaultDate", {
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
            this.defaultDateChange.emit(this.defaultDate);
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
        this.defaultDate = event.stringValue;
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
        this.defaultDate = val;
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
        debugger;
        if (date && date != '') {
            /** @type {?} */
            var day = (date.substr(0, 2) == '' ? '00' : date.substr(0, 2));
            /** @type {?} */
            var month = (date.substr(2, 2) == '' ? '00' : date.substr(2, 2));
            /** @type {?} */
            var year = (date.substr(4, 4) == '' ? '0000' : date.substr(4, 4));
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
        debugger;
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
                    template: "defaultDate{{defaultDate}}\n_format {{_format}}\n<dxc-date [format]='_format' [value]='defaultDate' (onInputChange)=\"onChange($event)\">\n</dxc-date>\n",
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
        calnview: [{ type: Input }],
        btndisabled: [{ type: Input }],
        startDate: [{ type: Input }],
        btncolor: [{ type: Input }],
        min: [{ type: Input }],
        max: [{ type: Input }],
        defaultDateChange: [{ type: Output }],
        format: [{ type: Input }],
        defaultDate: [{ type: Input }]
    };
    return DatepickerComponent;
}());
export { DatepickerComponent };
if (false) {
    /** @type {?} */
    DatepickerComponent.prototype.disabled;
    /** @type {?} */
    DatepickerComponent.prototype.calnview;
    /** @type {?} */
    DatepickerComponent.prototype.btndisabled;
    /** @type {?} */
    DatepickerComponent.prototype.startDate;
    /** @type {?} */
    DatepickerComponent.prototype.btncolor;
    /** @type {?} */
    DatepickerComponent.prototype.min;
    /** @type {?} */
    DatepickerComponent.prototype.max;
    /** @type {?} */
    DatepickerComponent.prototype.defaultDateChange;
    /** @type {?} */
    DatepickerComponent.prototype.ctrlLbl;
    /** @type {?} */
    DatepickerComponent.prototype.userDate;
    /** @type {?} */
    DatepickerComponent.prototype.value;
    /** @type {?} */
    DatepickerComponent.prototype._format;
    /** @type {?} */
    DatepickerComponent.prototype.onTouched;
    /** @type {?} */
    DatepickerComponent.prototype.onChangeRegister;
    /* Skipping unhandled member: ;*/
    /* Skipping unhandled member: ;*/
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZGF0ZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL2RhdGVwaWNrZXIvZGF0ZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzRixPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxLQUFLLE9BQU8sTUFBTSxRQUFRLENBQUM7O0lBQzVCLE1BQU0sR0FBRyxPQUFPO0FBR3RCO0lBK0NFO1FBcENTLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsYUFBUSxHQUFHLE9BQU8sQ0FBQztRQUNuQixnQkFBVyxHQUFHLEtBQUssQ0FBQztRQUNwQixjQUFTLEdBQUcsSUFBSSxJQUFJLEVBQUUsQ0FBQztRQUN2QixhQUFRLEdBQUcsU0FBUyxDQUFDO1FBR3BCLHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFvQnpELFlBQU8sR0FBVyxXQUFXLENBQUM7UUFDOUIsYUFBUSxHQUFXLE1BQU0sQ0FBQyxJQUFJLElBQUksQ0FBQyxVQUFVLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxZQUFZLENBQUMsQ0FBQztRQUVyRSxZQUFPLEdBQVcsWUFBWSxDQUFDO1FBQ3hCLGNBQVM7OztRQUFlLGNBQVEsQ0FBQyxFQUFDO1FBQ3pDLHFCQUFnQjs7OztRQUFHLFVBQUMsR0FBRztRQUV2QixDQUFDLEVBQUE7O1lBR08sV0FBVyxHQUFHLElBQUksSUFBSSxFQUFFLENBQUMsV0FBVyxFQUFFO1FBQzVDLElBQUksQ0FBQyxHQUFHLEdBQUcsSUFBSSxJQUFJLENBQUMsV0FBVyxHQUFHLEdBQUcsRUFBRSxDQUFDLEVBQUUsQ0FBQyxDQUFDLENBQUM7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OUIsa0NBQW1COztJQUNuQixrQ0FBbUI7O0lBQ25CLGdEQUF5RDs7SUFvQnpELHNDQUE4Qjs7SUFDOUIsdUNBQXFFOztJQUNyRSxvQ0FBWTs7SUFDWixzQ0FBK0I7O0lBQy9CLHdDQUF5Qzs7SUFDekMsK0NBRUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XG5pbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XG5pbXBvcnQgKiBhcyBtb21lbnRfIGZyb20gJ21vbWVudCc7XG5jb25zdCBtb21lbnQgPSBtb21lbnRfO1xuXG5cbkBDb21wb25lbnQoe1xuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtZGF0ZXBpY2tlcicsXG4gIHRlbXBsYXRlVXJsOiAnLi9kYXRlcGlja2VyLmNvbXBvbmVudC5odG1sJyxcbiAgc3R5bGVVcmxzOiBbJy4vZGF0ZXBpY2tlci5jb21wb25lbnQuc2NzcyddLFxuICBwcm92aWRlcnM6IFt7XG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gRGF0ZXBpY2tlckNvbXBvbmVudCksXG4gICAgbXVsdGk6IHRydWVcbiAgfV1cbn0pXG5leHBvcnQgY2xhc3MgRGF0ZXBpY2tlckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xuICBASW5wdXQoKSBkaXNhYmxlZCA9IGZhbHNlO1xuICBASW5wdXQoKSBjYWxudmlldyA9IFwibW9udGhcIjtcbiAgQElucHV0KCkgYnRuZGlzYWJsZWQgPSBmYWxzZTtcbiAgQElucHV0KCkgc3RhcnREYXRlID0gbmV3IERhdGUoKTtcbiAgQElucHV0KCkgYnRuY29sb3IgPSBcInByaW1hcnlcIjtcbiAgQElucHV0KCkgbWluOiBEYXRlO1xuICBASW5wdXQoKSBtYXg6IERhdGU7XG4gIEBPdXRwdXQoKSBkZWZhdWx0RGF0ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xuXG4gIEBJbnB1dCgpXG4gIGdldCBmb3JtYXQoKSB7XG4gICAgcmV0dXJuIHRoaXMuX2Zvcm1hdDtcbiAgfTtcbiAgc2V0IGZvcm1hdCh2YWwpIHtcblxuICAgIHRoaXMuX2Zvcm1hdCA9IHZhbDtcbiAgfTtcblxuICBASW5wdXQoKVxuICBnZXQgZGVmYXVsdERhdGUoKSB7XG4gICAgcmV0dXJuIHRoaXMudXNlckRhdGU7XG4gIH1cbiAgc2V0IGRlZmF1bHREYXRlKHZhbDogc3RyaW5nKSB7XG4gICAgdGhpcy51c2VyRGF0ZSA9ICghdmFsID8gJycgOiB2YWwpO1xuICAgIC8vIHRoaXMudmFsdWUgPSB0aGlzLmNvbnZlcnREYXRlVG9Db250cm9sRm9ybWF0KHZhbCk7XG4gICAgdGhpcy5kZWZhdWx0RGF0ZUNoYW5nZS5lbWl0KHRoaXMuZGVmYXVsdERhdGUpO1xuICB9XG4gIGN0cmxMYmw6IHN0cmluZyA9ICdGb3JtIERhdGUnO1xuICB1c2VyRGF0ZTogc3RyaW5nID0gbW9tZW50KG5ldyBEYXRlKCcwOTA5MjAyMCcpKS5mb3JtYXQoJ0REL01NL1lZWVknKTtcbiAgdmFsdWU6IERhdGU7XG4gIF9mb3JtYXQ6IHN0cmluZyA9IFwiREQvTU0vWVlZWVwiO1xuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4ge1xuXG4gIH1cblxuICBjb25zdHJ1Y3RvcigpIHtcbiAgICBjb25zdCBjdXJyZW50WWVhciA9IG5ldyBEYXRlKCkuZ2V0RnVsbFllYXIoKTtcbiAgICB0aGlzLm1pbiA9IG5ldyBEYXRlKGN1cnJlbnRZZWFyIC0gMTAwLCAwLCAxKTtcbiAgICB0aGlzLm1heCA9IG5ldyBEYXRlKGN1cnJlbnRZZWFyICsgMTAwLCAxMSwgMzEpXG4gIH1cblxuICBuZ09uSW5pdCgpIHtcbiAgfVxuXG4gIG9uQ2hhbmdlKGV2ZW50OiBhbnkpIHtcbiAgICB0aGlzLmRlZmF1bHREYXRlID0gZXZlbnQuc3RyaW5nVmFsdWU7XG4gICAgLy8gdGhpcy5jaGVja0RhdGUoZXZlbnQuZGF0ZVZhbHVlKTtcbiAgfVxuXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcbiAgICB0aGlzLmRlZmF1bHREYXRlID0gdmFsO1xuICB9XG5cbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XG4gIH1cblxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcbiAgfVxuXG4gIHNldERpc2FibGVkU3RhdGUodmFsdWUpOiB2b2lkIHtcbiAgICB0aGlzLmRpc2FibGVkID0gdmFsdWU7XG4gIH1cblxuXG4gIHByaXZhdGUgY29udmVydERhdGVUb0NvbnRyb2xGb3JtYXQoZGF0ZTogc3RyaW5nKTogRGF0ZSB7XG4gICAgbGV0IHJldHVybkRhdGUgPSBuZXcgRGF0ZSgpO1xuICAgIGRlYnVnZ2VyO1xuICAgIGlmIChkYXRlICYmIGRhdGUgIT0gJycpIHtcbiAgICAgIGxldCBkYXkgPSAoZGF0ZS5zdWJzdHIoMCwgMikgPT0gJycgPyAnMDAnIDogZGF0ZS5zdWJzdHIoMCwgMikpO1xuICAgICAgbGV0IG1vbnRoID0gKGRhdGUuc3Vic3RyKDIsIDIpID09ICcnID8gJzAwJyA6IGRhdGUuc3Vic3RyKDIsIDIpKTtcbiAgICAgIGxldCB5ZWFyID0gKGRhdGUuc3Vic3RyKDQsIDQpID09ICcnID8gJzAwMDAnIDogZGF0ZS5zdWJzdHIoNCwgNCkpO1xuICAgICAgcmV0dXJuRGF0ZSA9IG5ldyBEYXRlKHBhcnNlSW50KHllYXIpLCBwYXJzZUludChtb250aCksIHBhcnNlSW50KGRheSksIDAsIDAsIDAsIDApO1xuICAgIH1cblxuICAgIHJldHVybiByZXR1cm5EYXRlO1xuICB9XG5cbiAgcHJpdmF0ZSBjb252ZXJ0RGF0ZVRvVXNlckZvcm1hdChkYXRlVmFsdWU6IERhdGUpOiBzdHJpbmcge1xuICAgIGxldCByZXR1cm5EYXRlID0gJyc7XG4gICAgZGVidWdnZXI7XG4gICAgaWYgKGRhdGVWYWx1ZSAmJiBkYXRlVmFsdWUgIT0gbnVsbCkge1xuICAgICAgbGV0IG1vbnRoID0gZGF0ZVZhbHVlLmdldE1vbnRoKCkgPCAxMCA/ICcwJyArIGRhdGVWYWx1ZS5nZXRNb250aCgpIDogZGF0ZVZhbHVlLmdldE1vbnRoKCk7XG4gICAgICBsZXQgZGF5ID0gZGF0ZVZhbHVlLmdldERhdGUoKSA8IDEwID8gJzAnICsgZGF0ZVZhbHVlLmdldERhdGUoKSA6IGRhdGVWYWx1ZS5nZXREYXRlKCk7XG4gICAgICBsZXQgeWVhciA9IGRhdGVWYWx1ZS5nZXRGdWxsWWVhcigpO1xuICAgICAgcmV0dXJuRGF0ZSA9IGAke2RheX0ke21vbnRofSR7eWVhcn1gO1xuICAgIH1cbiAgICByZXR1cm4gcmV0dXJuRGF0ZTtcbiAgfVxufVxuIl19