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
        this.format = 24;
        this.min = 24;
        this.max = 24;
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
                    template: "<div class=\"mat-form-field-infix border-bottom-timepicker\">\r\n  <ngx-timepicker-field [format]=\"format\" [defaultTime]=\"value\" [disabled]=\"disabled\"\r\n  (timeChanged)=\"timeChanged($event)\"></ngx-timepicker-field>\r\n</div>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return TimepickerComponent; })),
                            multi: true
                        }],
                    styles: [".table{width:unset!important;margin-bottom:1rem;color:#212529}"]
                }] }
    ];
    /** @nocollapse */
    TimepickerComponent.ctorParameters = function () { return []; };
    TimepickerComponent.propDecorators = {
        disabled: [{ type: Input }],
        defaultTimeChange: [{ type: Output }],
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGltZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RpbWVwaWNrZXIvdGltZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFHM0Y7SUFvQ0U7UUFBQSxpQkFBaUI7UUF6QlIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNoQixzQkFBaUIsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBQ2hELFdBQU0sR0FBRyxFQUFFLENBQUM7UUFFWixRQUFHLEdBQUcsRUFBRSxDQUFDO1FBQ1QsUUFBRyxHQUFHLEVBQUUsQ0FBQztRQVlsQixhQUFRLEdBQVcsRUFBRSxDQUFDO1FBQ3RCLFVBQUssR0FBVyxFQUFFLENBQUM7UUFFWixjQUFTOzs7UUFBZSxjQUFRLENBQUMsRUFBQztRQUN6QyxxQkFBZ0I7Ozs7UUFBRyxVQUFDLEdBQUc7UUFFdkIsQ0FBQyxFQUFBO1FBT0QsZ0JBQVc7Ozs7UUFBRyxVQUFDLEdBQVc7WUFDeEIsS0FBSSxDQUFDLFdBQVcsR0FBRyxLQUFJLENBQUMsdUJBQXVCLENBQUMsR0FBRyxDQUFDLENBQUM7WUFDckQsS0FBSSxDQUFDLGdCQUFnQixDQUFDLEtBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQztZQUN4QyxLQUFJLENBQUMsaUJBQWlCLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBQyxDQUFDO1FBQ25DLENBQUMsRUFBQTtJQVRlLENBQUM7SUFsQmpCLHNCQUNJLDRDQUFXOzs7O1FBRGY7WUFFRSxPQUFPLElBQUksQ0FBQyxRQUFRLENBQUM7UUFDdkIsQ0FBQzs7Ozs7UUFDRCxVQUFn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OztJQUM5Qix1Q0FBMEI7O0lBQzFCLGdEQUF5RDs7SUFDekQscUNBQXFCOztJQUVyQixrQ0FBa0I7O0lBQ2xCLGtDQUFrQjs7SUFZbEIsdUNBQXNCOztJQUN0QixvQ0FBbUI7O0lBRW5CLHdDQUF5Qzs7SUFDekMsK0NBRUM7O0lBT0QsMENBSUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgcGFyc2VIVE1MIH0gZnJvbSAnanF1ZXJ5JztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy10aW1lcGlja2VyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdGltZXBpY2tlci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdGltZXBpY2tlci5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gVGltZXBpY2tlckNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUaW1lcGlja2VyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBAT3V0cHV0KCkgZGVmYXVsdFRpbWVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKSBmb3JtYXQgPSAyNDtcclxuXHJcbiAgQElucHV0KCkgbWluID0gMjQ7XHJcbiAgQElucHV0KCkgbWF4ID0gMjQ7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRlZmF1bHRUaW1lKCkge1xyXG4gICAgcmV0dXJuIHRoaXMudXNlclRpbWU7XHJcbiAgfVxyXG4gIHNldCBkZWZhdWx0VGltZSh2YWw6IHN0cmluZykge1xyXG4gICAgdGhpcy51c2VyVGltZSA9ICghdmFsID8gJycgOiB2YWwpO1xyXG4gICAgdGhpcy52YWx1ZSA9IHRoaXMuY29udmVydFRpbWVUb0NvbnRyb2xGb3JtYXQodmFsKTtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWVDaGFuZ2UuZW1pdCh0aGlzLmRlZmF1bHRUaW1lKTtcclxuICB9XHJcblxyXG4gIHVzZXJUaW1lOiBzdHJpbmcgPSAnJztcclxuICB2YWx1ZTogc3RyaW5nID0gXCJcIjtcclxuXHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgdGltZUNoYW5nZWQgPSAodmFsOiBzdHJpbmcpID0+IHsgICBcclxuICAgIHRoaXMuZGVmYXVsdFRpbWUgPSB0aGlzLmNvbnZlcnRUaW1lVG9Vc2VyRm9ybWF0KHZhbCk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kZWZhdWx0VGltZSk7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lQ2hhbmdlLmVtaXQodmFsKTtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWUgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIGNvbnZlcnRUaW1lVG9Db250cm9sRm9ybWF0KHRpbWU6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICBsZXQgcmV0dXJuVGltZSA9ICcnO1xyXG4gICAgaWYgKHRpbWUgJiYgdGltZSAhPSAnJykge1xyXG4gICAgICByZXR1cm5UaW1lID0gKHRpbWUuc3Vic3RyKDAsIDIpID09ICcnID8gJzAwOicgOiB0aW1lLnN1YnN0cigwLCAyKS5jb25jYXQoJzonKSk7XHJcbiAgICAgIHJldHVyblRpbWUgPSByZXR1cm5UaW1lLmNvbmNhdCh0aW1lLnN1YnN0cigyLCAyKSA9PSAnJyA/ICcwMCcgOiB0aW1lLnN1YnN0cigyLCAyKSk7XHJcbiAgICAgIGlmICh0aGlzLmZvcm1hdCA9PSAxMilcclxuICAgICAgICByZXR1cm5UaW1lID0gcmV0dXJuVGltZS5jb25jYXQoKHRpbWUuc3Vic3RyKDAsIDIpID09ICcnID8gMCA6IHBhcnNlSW50KHRpbWUuc3Vic3RyKDAsIDIpKSkgPCAxMiA/ICcgQU0nIDogJyBQTScpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJldHVyblRpbWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNvbnZlcnRUaW1lVG9Vc2VyRm9ybWF0KHRpbWU6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICBsZXQgcmV0dXJuVGltZSA9ICcnO1xyXG4gICAgaWYgKHRpbWUgJiYgdGltZSAhPSAnJyAmJiB0aW1lLnNwbGl0KCc6JykubGVuZ3RoID4gMSkge1xyXG4gICAgICBsZXQgaG91cnMgPSBOdW1iZXIodGltZS5tYXRjaCgvXihcXGQrKS8pWzFdKTtcclxuICAgICAgbGV0IG1pbnV0ZXMgPSBOdW1iZXIodGltZS5tYXRjaCgvOihcXGQrKS8pWzFdKTtcclxuICAgICAgaWYgKHRoaXMuZm9ybWF0ID09IDEyKSB7XHJcbiAgICAgICAgbGV0IHN1Zml4ID0gdGltZS5tYXRjaCgvXFxzKC4qKSQvKVsxXTtcclxuICAgICAgICBob3VycyA9IChzdWZpeCA9PSBcIlBNXCIgJiYgaG91cnMgPCAxMikgPyAoaG91cnMgKyAxMikgOiAoc3VmaXggPT0gXCJBTVwiICYmIGhvdXJzID09IDEyKSA/IChob3VycyAtIDEyKSA6IGhvdXJzO1xyXG5cclxuICAgICAgfVxyXG4gICAgICBsZXQgc0hvdXJzID0gaG91cnMgPCAxMCA/IFwiMFwiLmNvbmNhdChob3Vycy50b1N0cmluZygpKSA6IGhvdXJzLnRvU3RyaW5nKCk7XHJcbiAgICAgIGxldCBzTWludXRlcyA9IG1pbnV0ZXMgPCAxMCA/IFwiMFwiLmNvbmNhdChtaW51dGVzLnRvU3RyaW5nKCkpIDogbWludXRlcy50b1N0cmluZygpO1xyXG4gICAgICByZXR1cm5UaW1lID0gKHNIb3Vycy5jb25jYXQoc01pbnV0ZXMuY29uY2F0KCcwMCcpKSk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgcmV0dXJuVGltZSA9IHRpbWUuY29uY2F0KCcnKTtcclxuICAgIH1cclxuICAgIHJldHVybiByZXR1cm5UaW1lO1xyXG4gIH1cclxuXHJcbn1cclxuIl19