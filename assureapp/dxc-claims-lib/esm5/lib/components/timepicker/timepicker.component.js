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
        this.min = '00:00';
        this.max = "23:59";
        this.userTime = '';
        this.value = "";
        this._format = 12;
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
    Object.defineProperty(TimepickerComponent.prototype, "format", {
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
            if (val && parseInt(val.toString()) === parseInt(val.toString())) {
                this._format = parseInt(val.toString());
            }
            else {
                this._format = 24;
            }
        },
        enumerable: true,
        configurable: true
    });
    ;
    ;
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
                    template: "<div class=\"mat-form-field-infix border-bottom-timepicker\">\r\n<div  tabindex=\"0\" class=\"time-picker-holder\" enableKeyboardInput=\"true\" [attr.aria-label]=\"arialabel + ' ' + value\">\r\n  <ngx-timepicker-field [format]=\"format\" [toggleIcon]=\"icon\"  [defaultTime]=\"value\" [disabled]=\"disabled\"\r\n  (timeChanged)=\"timeChanged($event)\"></ngx-timepicker-field>\r\n  <ng-template #icon>\r\n    <span class=\"material-icons\" [attr.aria-label]=\"iconarialabel\">query_builder</span>\r\n</ng-template>\r\n</div>\r\n</div>\r\n",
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
    TimepickerComponent.prototype.min;
    /** @type {?} */
    TimepickerComponent.prototype.max;
    /** @type {?} */
    TimepickerComponent.prototype.userTime;
    /** @type {?} */
    TimepickerComponent.prototype.value;
    /** @type {?} */
    TimepickerComponent.prototype._format;
    /** @type {?} */
    TimepickerComponent.prototype.onTouched;
    /** @type {?} */
    TimepickerComponent.prototype.onChangeRegister;
    /** @type {?} */
    TimepickerComponent.prototype.timeChanged;
    /* Skipping unhandled member: ;*/
    /* Skipping unhandled member: ;*/
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGltZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RpbWVwaWNrZXIvdGltZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFHM0Y7SUFpREU7UUFBQSxpQkFBaUI7UUF0Q1IsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNoQixzQkFBaUIsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBQ2hELGNBQVMsR0FBRyxFQUFFLENBQUM7UUFDZixrQkFBYSxHQUFHLEVBQUUsQ0FBQztRQWNuQixRQUFHLEdBQVcsT0FBTyxDQUFDO1FBQ3RCLFFBQUcsR0FBVyxPQUFPLENBQUM7UUFZL0IsYUFBUSxHQUFXLEVBQUUsQ0FBQztRQUN0QixVQUFLLEdBQVcsRUFBRSxDQUFDO1FBQ25CLFlBQU8sR0FBVyxFQUFFLENBQUM7UUFDZCxjQUFTOzs7UUFBZSxjQUFRLENBQUMsRUFBQztRQUN6QyxxQkFBZ0I7Ozs7UUFBRyxVQUFDLEdBQUc7UUFFdkIsQ0FBQyxFQUFBO1FBT0QsZ0JBQVc7Ozs7UUFBRyxVQUFDLEdBQVc7WUFDeEIsS0FBSSxDQUFDLFdBQVcsR0FBRyxLQUFJLENBQUMsdUJBQXVCLENBQUMsR0FBRyxDQUFDLENBQUM7WUFDckQsS0FBSSxDQUFDLGdCQUFnQixDQUFDLEtBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQztZQUN4QyxLQUFJLENBQUMsaUJBQWlCLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBQyxDQUFDO1FBQ25DLENBQUMsRUFBQTtJQVRlLENBQUM7SUFsQ2pCLHNCQUNJLHVDQUFNOzs7O1FBRFY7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TUFBTSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxDQUFDLENBQUMsQ0FBQztTQUNyRDthQUNJO1lBQ0gsVUFBVSxHQUFHLElBQUksQ0FBQyxNQUFNLENBQUMsRUFBRSxDQUFDLENBQUM7U0FDOUI7UUFDRCxPQUFPLFVBQVUsQ0FBQztJQUNwQixDQUFDOztnQkExR0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSx1QkFBdUI7b0JBQ2pDLHFpQkFBMEM7b0JBRTFDLFNBQVMsRUFBRSxDQUFDOzRCQUNWLE9BQU8sRUFBRSxpQkFBaUI7NEJBQzFCLFdBQVcsRUFBRSxVQUFVOzs7NEJBQUMsY0FBTSxPQUFBLG1CQUFtQixFQUFuQixDQUFtQixFQUFDOzRCQUNsRCxLQUFLLEVBQUUsSUFBSTt5QkFDWixDQUFDOztpQkFDSDs7Ozs7MkJBRUUsS0FBSztvQ0FDTCxNQUFNOzRCQUNOLEtBQUs7Z0NBQ0wsS0FBSzt5QkFDTCxLQUFLO3NCQWFMLEtBQUs7c0JBQ0wsS0FBSzs4QkFFTCxLQUFLOztJQTZFUiwwQkFBQztDQUFBLEFBNUdELElBNEdDO1NBbEdZLG1CQUFtQjs7O0lBQzlCLHVDQUEwQjs7SUFDMUIsZ0RBQXlEOztJQUN6RCx3Q0FBd0I7O0lBQ3hCLDRDQUE0Qjs7SUFjNUIsa0NBQStCOztJQUMvQixrQ0FBK0I7O0lBWS9CLHVDQUFzQjs7SUFDdEIsb0NBQW1COztJQUNuQixzQ0FBcUI7O0lBQ3JCLHdDQUF5Qzs7SUFDekMsK0NBRUM7O0lBT0QsMENBSUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgcGFyc2VIVE1MIH0gZnJvbSAnanF1ZXJ5JztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy10aW1lcGlja2VyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdGltZXBpY2tlci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdGltZXBpY2tlci5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gVGltZXBpY2tlckNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUaW1lcGlja2VyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBAT3V0cHV0KCkgZGVmYXVsdFRpbWVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKSBhcmlhbGFiZWwgPSBcIlwiO1xyXG4gIEBJbnB1dCgpIGljb25hcmlhbGFiZWwgPSBcIlwiO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGZvcm1hdCgpIHtcclxuICAgIHJldHVybiB0aGlzLl9mb3JtYXQ7XHJcbiAgfTtcclxuICBzZXQgZm9ybWF0KHZhbCkge1xyXG4gICAgaWYgKHZhbCAmJiBwYXJzZUludCh2YWwudG9TdHJpbmcoKSkgPT09IHBhcnNlSW50KHZhbC50b1N0cmluZygpKSkge1xyXG4gICAgICB0aGlzLl9mb3JtYXQgPSBwYXJzZUludCh2YWwudG9TdHJpbmcoKSk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy5fZm9ybWF0ID0gMjQ7XHJcbiAgICB9XHJcbiAgfTtcclxuXHJcbiAgQElucHV0KCkgbWluOiBzdHJpbmcgPSAnMDA6MDAnO1xyXG4gIEBJbnB1dCgpIG1heDogc3RyaW5nID0gXCIyMzo1OVwiO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBkZWZhdWx0VGltZSgpIHtcclxuICAgIHJldHVybiB0aGlzLnVzZXJUaW1lO1xyXG4gIH1cclxuICBzZXQgZGVmYXVsdFRpbWUodmFsOiBzdHJpbmcpIHtcclxuICAgIHRoaXMudXNlclRpbWUgPSAoIXZhbCA/ICcnIDogdmFsKTtcclxuICAgIHRoaXMudmFsdWUgPSB0aGlzLmNvbnZlcnRUaW1lVG9Db250cm9sRm9ybWF0KHZhbCk7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lQ2hhbmdlLmVtaXQodGhpcy5kZWZhdWx0VGltZSk7XHJcbiAgfVxyXG5cclxuICB1c2VyVGltZTogc3RyaW5nID0gJyc7XHJcbiAgdmFsdWU6IHN0cmluZyA9IFwiXCI7XHJcbiAgX2Zvcm1hdDogbnVtYmVyID0gMTI7XHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgdGltZUNoYW5nZWQgPSAodmFsOiBzdHJpbmcpID0+IHtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWUgPSB0aGlzLmNvbnZlcnRUaW1lVG9Vc2VyRm9ybWF0KHZhbCk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kZWZhdWx0VGltZSk7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lQ2hhbmdlLmVtaXQodmFsKTtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWUgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUodmFsdWUpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSB2YWx1ZTtcclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIGNvbnZlcnRUaW1lVG9Db250cm9sRm9ybWF0KHRpbWU6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICBsZXQgcmV0dXJuVGltZSA9ICcnO1xyXG4gICAgaWYgKHRpbWUgJiYgdGltZSAhPSAnJykge1xyXG4gICAgICByZXR1cm5UaW1lID0gKHRpbWUuc3Vic3RyKDAsIDIpID09ICcnID8gJzAwOicgOiB0aW1lLnN1YnN0cigwLCAyKS5jb25jYXQoJzonKSk7XHJcbiAgICAgIHJldHVyblRpbWUgPSByZXR1cm5UaW1lLmNvbmNhdCh0aW1lLnN1YnN0cigyLCAyKSA9PSAnJyA/ICcwMCcgOiB0aW1lLnN1YnN0cigyLCAyKSk7XHJcbiAgICAgIGlmICh0aGlzLmZvcm1hdCA9PSAxMilcclxuICAgICAgICByZXR1cm5UaW1lID0gcmV0dXJuVGltZS5jb25jYXQoKHRpbWUuc3Vic3RyKDAsIDIpID09ICcnID8gMCA6IHBhcnNlSW50KHRpbWUuc3Vic3RyKDAsIDIpKSkgPCAxMiA/ICcgQU0nIDogJyBQTScpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJldHVyblRpbWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNvbnZlcnRUaW1lVG9Vc2VyRm9ybWF0KHRpbWU6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICBsZXQgcmV0dXJuVGltZSA9ICcnO1xyXG4gICAgaWYgKHRpbWUgJiYgdGltZSAhPSAnJyAmJiB0aW1lLnNwbGl0KCc6JykubGVuZ3RoID4gMSkge1xyXG4gICAgICBsZXQgaG91cnMgPSBOdW1iZXIodGltZS5tYXRjaCgvXihcXGQrKS8pWzFdKTtcclxuICAgICAgbGV0IG1pbnV0ZXMgPSBOdW1iZXIodGltZS5tYXRjaCgvOihcXGQrKS8pWzFdKTtcclxuICAgICAgaWYgKHRoaXMuZm9ybWF0ID09IDEyKSB7XHJcbiAgICAgICAgbGV0IHN1Zml4ID0gdGltZS5tYXRjaCgvXFxzKC4qKSQvKVsxXTtcclxuICAgICAgICBob3VycyA9IChzdWZpeCA9PSBcIlBNXCIgJiYgaG91cnMgPCAxMikgPyAoaG91cnMgKyAxMikgOiAoc3VmaXggPT0gXCJBTVwiICYmIGhvdXJzID09IDEyKSA/IChob3VycyAtIDEyKSA6IGhvdXJzO1xyXG5cclxuICAgICAgfVxyXG4gICAgICBsZXQgc0hvdXJzID0gaG91cnMgPCAxMCA/IFwiMFwiLmNvbmNhdChob3Vycy50b1N0cmluZygpKSA6IGhvdXJzLnRvU3RyaW5nKCk7XHJcbiAgICAgIGxldCBzTWludXRlcyA9IG1pbnV0ZXMgPCAxMCA/IFwiMFwiLmNvbmNhdChtaW51dGVzLnRvU3RyaW5nKCkpIDogbWludXRlcy50b1N0cmluZygpO1xyXG4gICAgICByZXR1cm5UaW1lID0gKHNIb3Vycy5jb25jYXQoc01pbnV0ZXMuY29uY2F0KCcwMCcpKSk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgcmV0dXJuVGltZSA9IHRpbWUuY29uY2F0KCcnKTtcclxuICAgIH1cclxuICAgIHJldHVybiByZXR1cm5UaW1lO1xyXG4gIH1cclxuXHJcbn1cclxuIl19