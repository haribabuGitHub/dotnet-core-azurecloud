/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/timepicker/timepicker.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, Input, forwardRef, Output, EventEmitter } from '@angular/core';
var TimepickerComponent = /** @class */ (function () {
    function TimepickerComponent() {
        var _this = this;
        this.disabled = false;
        this.defaultTimeChange = new EventEmitter();
        this.arialabel = "";
        this.iconarialabel = "";
        this.format = 24;
        this.min = '00:00';
        this.max = "23:59";
        this.userTime = '';
        this.value = "";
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
        this.timeChanged = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            _this.defaultTime = _this.convertTimeToUserFormat(val);
            _this.onChangeRegister(_this.defaultTime);
            _this.defaultTimeChange.emit(val);
        });
    }
    Object.defineProperty(TimepickerComponent.prototype, "defaultTime", {
        get: /**
         * @return {?}
         */
        function () {
            return this.userTime;
        },
        set: /**
         * @param {?} val
         * @return {?}
         */
        function (val) {
            this.userTime = (!val ? '' : val);
            this.value = this.convertTimeToControlFormat(val);
            this.defaultTimeChange.emit(this.defaultTime);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    TimepickerComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @param {?} val
     * @return {?}
     */
    TimepickerComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.defaultTime = val;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    TimepickerComponent.prototype.registerOnChange = /**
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
    TimepickerComponent.prototype.registerOnTouched = /**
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
    TimepickerComponent.prototype.setDisabledState = /**
     * @param {?} value
     * @return {?}
     */
    function (value) {
        this.disabled = value;
    };
    /**
     * @private
     * @param {?} time
     * @return {?}
     */
    TimepickerComponent.prototype.convertTimeToControlFormat = /**
     * @private
     * @param {?} time
     * @return {?}
     */
    function (time) {
        /** @type {?} */
        var returnTime = '';
        if (time && time != '') {
            returnTime = (time.substr(0, 2) == '' ? '00:' : time.substr(0, 2).concat(':'));
            returnTime = returnTime.concat(time.substr(2, 2) == '' ? '00' : time.substr(2, 2));
            if (this.format == 12)
                returnTime = returnTime.concat((time.substr(0, 2) == '' ? 0 : parseInt(time.substr(0, 2))) < 12 ? ' AM' : ' PM');
        }
        return returnTime;
    };
    /**
     * @private
     * @param {?} time
     * @return {?}
     */
    TimepickerComponent.prototype.convertTimeToUserFormat = /**
     * @private
     * @param {?} time
     * @return {?}
     */
    function (time) {
        /** @type {?} */
        var returnTime = '';
        if (time && time != '' && time.split(':').length > 1) {
            /** @type {?} */
            var hours = Number(time.match(/^(\d+)/)[1]);
            /** @type {?} */
            var minutes = Number(time.match(/:(\d+)/)[1]);
            if (this.format == 12) {
                /** @type {?} */
                var sufix = time.match(/\s(.*)$/)[1];
                hours = (sufix == "PM" && hours < 12) ? (hours + 12) : (sufix == "AM" && hours == 12) ? (hours - 12) : hours;
            }
            /** @type {?} */
            var sHours = hours < 10 ? "0".concat(hours.toString()) : hours.toString();
            /** @type {?} */
            var sMinutes = minutes < 10 ? "0".concat(minutes.toString()) : minutes.toString();
            returnTime = (sHours.concat(sMinutes.concat('00')));
        }
        else {
            returnTime = time.concat('');
        }
        return returnTime;
    };
    TimepickerComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-timepicker',
                    template: "<div class=\"mat-form-field-infix border-bottom-timepicker\">\r\n<div  tabindex=\"0\" class=\"time-picker-holder\" enableKeyboardInput=\"true\" [attr.aria-label]=\"arialabel + ' ' + value\">\r\n  <ngx-timepicker-field [format]=\"format\" [toggleIcon]=\"icon\" [min]=\"min\" [max]=\"max\" [defaultTime]=\"value\" [disabled]=\"disabled\"\r\n  (timeChanged)=\"timeChanged($event)\"></ngx-timepicker-field>\r\n  <ng-template #icon>\r\n    <span class=\"material-icons\" [attr.aria-label]=\"iconarialabel\">query_builder</span>\r\n</ng-template>\r\n</div>\r\n</div>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return TimepickerComponent; })),
                            multi: true
                        }],
                    styles: [".table{width:unset!important;margin-bottom:1rem;color:#212529}.time-picker-holder:focus{outline:0!important}"]
                }] }
    ];
    /** @nocollapse */
    TimepickerComponent.ctorParameters = function () { return []; };
    TimepickerComponent.propDecorators = {
        disabled: [{ type: Input }],
        defaultTimeChange: [{ type: Output }],
        arialabel: [{ type: Input }],
        iconarialabel: [{ type: Input }],
        format: [{ type: Input }],
        min: [{ type: Input }],
        max: [{ type: Input }],
        defaultTime: [{ type: Input }]
    };
    return TimepickerComponent;
}());
export { TimepickerComponent };
if (false) {
    /** @type {?} */
    TimepickerComponent.prototype.disabled;
    /** @type {?} */
    TimepickerComponent.prototype.defaultTimeChange;
    /** @type {?} */
    TimepickerComponent.prototype.arialabel;
    /** @type {?} */
    TimepickerComponent.prototype.iconarialabel;
    /** @type {?} */
    TimepickerComponent.prototype.format;
    /** @type {?} */
    TimepickerComponent.prototype.min;
    /** @type {?} */
    TimepickerComponent.prototype.max;
    /** @type {?} */
    TimepickerComponent.prototype.userTime;
    /** @type {?} */
    TimepickerComponent.prototype.value;
    /** @type {?} */
    TimepickerComponent.prototype.onTouched;
    /** @type {?} */
    TimepickerComponent.prototype.onChangeRegister;
    /** @type {?} */
    TimepickerComponent.prototype.timeChanged;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGltZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RpbWVwaWNrZXIvdGltZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFHM0Y7SUFzQ0U7UUFBQSxpQkFBaUI7UUEzQlIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNoQixzQkFBaUIsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBQ2hELGNBQVMsR0FBRyxFQUFFLENBQUM7UUFDZixrQkFBYSxHQUFHLEVBQUUsQ0FBQztRQUNuQixXQUFNLEdBQUcsRUFBRSxDQUFDO1FBRVosUUFBRyxHQUFVLE9BQU8sQ0FBQztRQUNyQixRQUFHLEdBQVUsT0FBTyxDQUFDO1FBWTlCLGFBQVEsR0FBVyxFQUFFLENBQUM7UUFDdEIsVUFBSyxHQUFXLEVBQUUsQ0FBQztRQUVaLGNBQVM7OztRQUFlLGNBQVEsQ0FBQyxFQUFDO1FBQ3pDLHFCQUFnQjs7OztRQUFHLFVBQUMsR0FBRztRQUV2QixDQUFDLEVBQUE7UUFPRCxnQkFBVzs7OztRQUFHLFVBQUMsR0FBVztZQUN4QixLQUFJLENBQUMsV0FBVyxHQUFHLEtBQUksQ0FBQyx1QkFBdUIsQ0FBQyxHQUFHLENBQUMsQ0FBQztZQUNyRCxLQUFJLENBQUMsZ0JBQWdCLENBQUMsS0FBSSxDQUFDLFdBQVcsQ0FBQyxDQUFDO1lBQ3hDLEtBQUksQ0FBQyxpQkFBaUIsQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFDLENBQUM7UUFDbkMsQ0FBQyxFQUFBO0lBVGUsQ0FBQztJQWxCakIsc0JBQ0ksNENBQVc7Ozs7UUFEZjtZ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LElBQUk7eUJBQ1osQ0FBQzs7aUJBQ0g7Ozs7OzJCQUVFLEtBQUs7b0NBQ0wsTUFBTTs0QkFDTixLQUFLO2dDQUNMLEtBQUs7eUJBQ0wsS0FBSztzQkFFTCxLQUFLO3NCQUNMLEtBQUs7OEJBRUwsS0FBSzs7SUE2RVIsMEJBQUM7Q0FBQSxBQWpHRCxJQWlHQztTQXZGWSxtQkFBbUI7OztJQUM5Qix1Q0FBMEI7O0lBQzFCLGdEQUF5RDs7SUFDekQsd0NBQXdCOztJQUN4Qiw0Q0FBNEI7O0lBQzVCLHFDQUFxQjs7SUFFckIsa0NBQThCOztJQUM5QixrQ0FBOEI7O0lBWTlCLHVDQUFzQjs7SUFDdEIsb0NBQW1COztJQUVuQix3Q0FBeUM7O0lBQ3pDLCtDQUVDOztJQU9ELDBDQUlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IHBhcnNlSFRNTCB9IGZyb20gJ2pxdWVyeSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtdGltZXBpY2tlcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3RpbWVwaWNrZXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3RpbWVwaWNrZXIuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFRpbWVwaWNrZXJDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVGltZXBpY2tlckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgQE91dHB1dCgpIGRlZmF1bHRUaW1lQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KCkgYXJpYWxhYmVsID0gXCJcIjtcclxuICBASW5wdXQoKSBpY29uYXJpYWxhYmVsID0gXCJcIjtcclxuICBASW5wdXQoKSBmb3JtYXQgPSAyNDtcclxuXHJcbiAgQElucHV0KCkgbWluOnN0cmluZyA9ICcwMDowMCc7XHJcbiAgQElucHV0KCkgbWF4OnN0cmluZyA9IFwiMjM6NTlcIjtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgZGVmYXVsdFRpbWUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy51c2VyVGltZTtcclxuICB9XHJcbiAgc2V0IGRlZmF1bHRUaW1lKHZhbDogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnVzZXJUaW1lID0gKCF2YWwgPyAnJyA6IHZhbCk7XHJcbiAgICB0aGlzLnZhbHVlID0gdGhpcy5jb252ZXJ0VGltZVRvQ29udHJvbEZvcm1hdCh2YWwpO1xyXG4gICAgdGhpcy5kZWZhdWx0VGltZUNoYW5nZS5lbWl0KHRoaXMuZGVmYXVsdFRpbWUpO1xyXG4gIH1cclxuXHJcbiAgdXNlclRpbWU6IHN0cmluZyA9ICcnO1xyXG4gIHZhbHVlOiBzdHJpbmcgPSBcIlwiO1xyXG5cclxuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xyXG4gIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7XHJcblxyXG4gIH1cclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICB0aW1lQ2hhbmdlZCA9ICh2YWw6IHN0cmluZykgPT4geyAgIFxyXG4gICAgdGhpcy5kZWZhdWx0VGltZSA9IHRoaXMuY29udmVydFRpbWVUb1VzZXJGb3JtYXQodmFsKTtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLmRlZmF1bHRUaW1lKTtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWVDaGFuZ2UuZW1pdCh2YWwpO1xyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5kZWZhdWx0VGltZSA9IHZhbDtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uVG91Y2hlZCA9IGZuO1xyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZSh2YWx1ZSk6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IHZhbHVlO1xyXG4gIH1cclxuXHJcblxyXG4gIHByaXZhdGUgY29udmVydFRpbWVUb0NvbnRyb2xGb3JtYXQodGltZTogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgIGxldCByZXR1cm5UaW1lID0gJyc7XHJcbiAgICBpZiAodGltZSAmJiB0aW1lICE9ICcnKSB7XHJcbiAgICAgIHJldHVyblRpbWUgPSAodGltZS5zdWJzdHIoMCwgMikgPT0gJycgPyAnMDA6JyA6IHRpbWUuc3Vic3RyKDAsIDIpLmNvbmNhdCgnOicpKTtcclxuICAgICAgcmV0dXJuVGltZSA9IHJldHVyblRpbWUuY29uY2F0KHRpbWUuc3Vic3RyKDIsIDIpID09ICcnID8gJzAwJyA6IHRpbWUuc3Vic3RyKDIsIDIpKTtcclxuICAgICAgaWYgKHRoaXMuZm9ybWF0ID09IDEyKVxyXG4gICAgICAgIHJldHVyblRpbWUgPSByZXR1cm5UaW1lLmNvbmNhdCgodGltZS5zdWJzdHIoMCwgMikgPT0gJycgPyAwIDogcGFyc2VJbnQodGltZS5zdWJzdHIoMCwgMikpKSA8IDEyID8gJyBBTScgOiAnIFBNJyk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gcmV0dXJuVGltZTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgY29udmVydFRpbWVUb1VzZXJGb3JtYXQodGltZTogc3RyaW5nKTogc3RyaW5nIHtcclxuICAgIGxldCByZXR1cm5UaW1lID0gJyc7XHJcbiAgICBpZiAodGltZSAmJiB0aW1lICE9ICcnICYmIHRpbWUuc3BsaXQoJzonKS5sZW5ndGggPiAxKSB7XHJcbiAgICAgIGxldCBob3VycyA9IE51bWJlcih0aW1lLm1hdGNoKC9eKFxcZCspLylbMV0pO1xyXG4gICAgICBsZXQgbWludXRlcyA9IE51bWJlcih0aW1lLm1hdGNoKC86KFxcZCspLylbMV0pO1xyXG4gICAgICBpZiAodGhpcy5mb3JtYXQgPT0gMTIpIHtcclxuICAgICAgICBsZXQgc3VmaXggPSB0aW1lLm1hdGNoKC9cXHMoLiopJC8pWzFdO1xyXG4gICAgICAgIGhvdXJzID0gKHN1Zml4ID09IFwiUE1cIiAmJiBob3VycyA8IDEyKSA/IChob3VycyArIDEyKSA6IChzdWZpeCA9PSBcIkFNXCIgJiYgaG91cnMgPT0gMTIpID8gKGhvdXJzIC0gMTIpIDogaG91cnM7XHJcblxyXG4gICAgICB9XHJcbiAgICAgIGxldCBzSG91cnMgPSBob3VycyA8IDEwID8gXCIwXCIuY29uY2F0KGhvdXJzLnRvU3RyaW5nKCkpIDogaG91cnMudG9TdHJpbmcoKTtcclxuICAgICAgbGV0IHNNaW51dGVzID0gbWludXRlcyA8IDEwID8gXCIwXCIuY29uY2F0KG1pbnV0ZXMudG9TdHJpbmcoKSkgOiBtaW51dGVzLnRvU3RyaW5nKCk7XHJcbiAgICAgIHJldHVyblRpbWUgPSAoc0hvdXJzLmNvbmNhdChzTWludXRlcy5jb25jYXQoJzAwJykpKTtcclxuICAgIH1cclxuICAgIGVsc2Uge1xyXG4gICAgICByZXR1cm5UaW1lID0gdGltZS5jb25jYXQoJycpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJldHVyblRpbWU7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=