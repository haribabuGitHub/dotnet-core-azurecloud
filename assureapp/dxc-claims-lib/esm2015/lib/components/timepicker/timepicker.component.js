/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/timepicker/timepicker.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, Input, forwardRef, Output, EventEmitter } from '@angular/core';
export class TimepickerComponent {
    constructor() {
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
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => {
        });
        this.timeChanged = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => {
            this.defaultTime = this.convertTimeToUserFormat(val);
            this.onChangeRegister(this.defaultTime);
            this.defaultTimeChange.emit(val);
        });
    }
    /**
     * @return {?}
     */
    get format() {
        return this._format;
    }
    ;
    /**
     * @param {?} val
     * @return {?}
     */
    set format(val) {
        if (val && parseInt(val.toString()) === parseInt(val.toString())) {
            this._format = parseInt(val.toString());
        }
        else {
            this._format = 24;
        }
    }
    ;
    /**
     * @return {?}
     */
    get defaultTime() {
        return this.userTime;
    }
    /**
     * @param {?} val
     * @return {?}
     */
    set defaultTime(val) {
        this.userTime = (!val ? '' : val);
        this.value = this.convertTimeToControlFormat(val);
        this.defaultTimeChange.emit(this.defaultTime);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.defaultTime = val;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnChange(fn) {
        this.onChangeRegister = fn;
    }
    /**
     * @param {?} fn
     * @return {?}
     */
    registerOnTouched(fn) {
        this.onTouched = fn;
    }
    /**
     * @param {?} value
     * @return {?}
     */
    setDisabledState(value) {
        this.disabled = value;
    }
    /**
     * @private
     * @param {?} time
     * @return {?}
     */
    convertTimeToControlFormat(time) {
        /** @type {?} */
        let returnTime = '';
        if (time && time != '') {
            returnTime = (time.substr(0, 2) == '' ? '00:' : time.substr(0, 2).concat(':'));
            returnTime = returnTime.concat(time.substr(2, 2) == '' ? '00' : time.substr(2, 2));
            if (this.format == 12)
                returnTime = returnTime.concat((time.substr(0, 2) == '' ? 0 : parseInt(time.substr(0, 2))) < 12 ? ' AM' : ' PM');
        }
        return returnTime;
    }
    /**
     * @private
     * @param {?} time
     * @return {?}
     */
    convertTimeToUserFormat(time) {
        /** @type {?} */
        let returnTime = '';
        if (time && time != '' && time.split(':').length > 1) {
            /** @type {?} */
            let hours = Number(time.match(/^(\d+)/)[1]);
            /** @type {?} */
            let minutes = Number(time.match(/:(\d+)/)[1]);
            if (this.format == 12) {
                /** @type {?} */
                let sufix = time.match(/\s(.*)$/)[1];
                hours = (sufix == "PM" && hours < 12) ? (hours + 12) : (sufix == "AM" && hours == 12) ? (hours - 12) : hours;
            }
            /** @type {?} */
            let sHours = hours < 10 ? "0".concat(hours.toString()) : hours.toString();
            /** @type {?} */
            let sMinutes = minutes < 10 ? "0".concat(minutes.toString()) : minutes.toString();
            returnTime = (sHours.concat(sMinutes.concat('00')));
        }
        else {
            returnTime = time.concat('');
        }
        return returnTime;
    }
}
TimepickerComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-timepicker',
                template: "<div class=\"mat-form-field-infix border-bottom-timepicker\">\r\n<div  tabindex=\"0\" class=\"time-picker-holder\" enableKeyboardInput=\"true\" [attr.aria-label]=\"arialabel + ' ' + value\">\r\n  <ngx-timepicker-field [format]=\"format\" [toggleIcon]=\"icon\"  [defaultTime]=\"value\" [disabled]=\"disabled\"\r\n  (timeChanged)=\"timeChanged($event)\"></ngx-timepicker-field>\r\n  <ng-template #icon>\r\n    <span class=\"material-icons\" [attr.aria-label]=\"iconarialabel\">query_builder</span>\r\n</ng-template>\r\n</div>\r\n</div>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => TimepickerComponent)),
                        multi: true
                    }],
                styles: [".table{width:unset!important;margin-bottom:1rem;color:#212529}.time-picker-holder:focus{outline:0!important}"]
            }] }
];
/** @nocollapse */
TimepickerComponent.ctorParameters = () => [];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGltZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RpbWVwaWNrZXIvdGltZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFhM0YsTUFBTSxPQUFPLG1CQUFtQjtJQXVDOUI7UUF0Q1MsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNoQixzQkFBaUIsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBQ2hELGNBQVMsR0FBRyxFQUFFLENBQUM7UUFDZixrQkFBYSxHQUFHLEVBQUUsQ0FBQztRQWNuQixRQUFHLEdBQVcsT0FBTyxDQUFDO1FBQ3RCLFFBQUcsR0FBVyxPQUFPLENBQUM7UUFZL0IsYUFBUSxHQUFXLEVBQUUsQ0FBQztRQUN0QixVQUFLLEdBQVcsRUFBRSxDQUFDO1FBQ25CLFlBQU8sR0FBVyxFQUFFLENBQUM7UUFDZCxjQUFTOzs7UUFBZSxHQUFHLEVBQUUsR0FBRyxDQUFDLEVBQUM7UUFDekMscUJBQWdCOzs7O1FBQUcsQ0FBQyxHQUFHLEVBQUUsRUFBRTtRQUUzQixDQUFDLEVBQUE7UUFPRCxnQkFBVzs7OztRQUFHLENBQUMsR0FBVyxFQUFFLEVBQUU7WUFDNUIsSUFBSSxDQUFDLFdBQVcsR0FBRyxJQUFJLENBQUMsdUJBQXVCLENBQUMsR0FBRyxDQUFDLENBQUM7WUFDckQsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQztZQUN4QyxJQUFJLENBQUMsaUJBQWlCLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBQyxDQUFDO1FBQ25DLENBQUMsRUFBQTtJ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QUFDLENBQUMsQ0FBQyxDQUFDO1NBQ3JEO2FBQ0k7WUFDSCxVQUFVLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxFQUFFLENBQUMsQ0FBQztTQUM5QjtRQUNELE9BQU8sVUFBVSxDQUFDO0lBQ3BCLENBQUM7OztZQTFHRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLHVCQUF1QjtnQkFDakMscWlCQUEwQztnQkFFMUMsU0FBUyxFQUFFLENBQUM7d0JBQ1YsT0FBTyxFQUFFLGlCQUFpQjt3QkFDMUIsV0FBVyxFQUFFLFVBQVU7Ozt3QkFBQyxHQUFHLEVBQUUsQ0FBQyxtQkFBbUIsRUFBQzt3QkFDbEQsS0FBSyxFQUFFLElBQUk7cUJBQ1osQ0FBQzs7YUFDSDs7Ozs7dUJBRUUsS0FBSztnQ0FDTCxNQUFNO3dCQUNOLEtBQUs7NEJBQ0wsS0FBSztxQkFDTCxLQUFLO2tCQWFMLEtBQUs7a0JBQ0wsS0FBSzswQkFFTCxLQUFLOzs7O0lBcEJOLHVDQUEwQjs7SUFDMUIsZ0RBQXlEOztJQUN6RCx3Q0FBd0I7O0lBQ3hCLDRDQUE0Qjs7SUFjNUIsa0NBQStCOztJQUMvQixrQ0FBK0I7O0lBWS9CLHVDQUFzQjs7SUFDdEIsb0NBQW1COztJQUNuQixzQ0FBcUI7O0lBQ3JCLHdDQUF5Qzs7SUFDekMsK0NBRUM7O0lBT0QsMENBSUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgcGFyc2VIVE1MIH0gZnJvbSAnanF1ZXJ5JztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy10aW1lcGlja2VyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdGltZXBpY2tlci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdGltZXBpY2tlci5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gVGltZXBpY2tlckNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUaW1lcGlja2VyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBAT3V0cHV0KCkgZGVmYXVsdFRpbWVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKSBhcmlhbGFiZWwgPSBcIlwiO1xyXG4gIEBJbnB1dCgpIGljb25hcmlhbGFiZWwgPSBcIlwiO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGZvcm1hdCgpIHtcclxuICAgIHJldHVybiB0aGlzLl9mb3JtYXQ7XHJcbiAgfTtcclxuICBzZXQgZm9ybWF0KHZhbCkge1xyXG4gICAgaWYgKHZhbCAmJiBwYXJzZUludCh2YWwudG9TdHJpbmcoKSkgPT09IHBhcnNlSW50KHZhbC50b1N0cmluZygpKSkge1xyXG4gICAgICB0aGlzLl9mb3JtYXQgPSBwYXJzZUludCh2YWwudG9TdHJpbmcoKSk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgdGhpcy5fZm9ybWF0ID0gMjQ7XHJcbiAgICB9XHJcbiAgfTtcclxuXHJcbiAgQElucHV0KCkgbWluOiBzdHJpbmcgPSAnMDA6MDAnO1xyXG4gIEBJbnB1dCgpIG1heDogc3RyaW5nID0gXCIyMzo1OVwiO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBkZWZhdWx0VGltZSgpIHtcclxuICAgIHJldHVybiB0aGlzLnVzZXJUaW1lO1xyXG4gIH1cclxuICBzZXQgZGVmYXVsdFRpbWUodmFsOiBzdHJpbmcpIHtcclxuICAgIHRoaXMudXNlclRpbWUgPSAoIXZhbCA/ICcnIDogdmFsKTtcclxuICAgIHRoaXMudmFsdWUgPSB0aGlzLmNvbnZlcnRUaW1lVG9Db250cm9sRm9ybWF0KHZhbCk7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lQ2hhbmdlLmVtaXQodGhpcy5kZWZhdWx0VGltZSk7XHJcbiAgfVxyXG5cclxuICB1c2VyVGltZTogc3RyaW5nID0gJyc7XHJcbiAgdmFsdWU6IHN0cmluZyA9IFwiXCI7XHJcbiAgX2Zvcm1hdDogbnVtYmVyID0gMTI7XHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgdGltZUNoYW5nZWQgPSAodmFsOiBzdHJpbmcpID0+IHtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWUgPSB0aGlzLmNvbnZlcnRUaW1lVG9Vc2VyRm9ybWF0KHZhbCk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5kZWZhdWx0VGltZSk7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lQ2hhbmdlLmVtaXQodmFsKTtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWUgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUodmFsdWUpOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSB2YWx1ZTtcclxuICB9XHJcblxyXG5cclxuICBwcml2YXRlIGNvbnZlcnRUaW1lVG9Db250cm9sRm9ybWF0KHRpbWU6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICBsZXQgcmV0dXJuVGltZSA9ICcnO1xyXG4gICAgaWYgKHRpbWUgJiYgdGltZSAhPSAnJykge1xyXG4gICAgICByZXR1cm5UaW1lID0gKHRpbWUuc3Vic3RyKDAsIDIpID09ICcnID8gJzAwOicgOiB0aW1lLnN1YnN0cigwLCAyKS5jb25jYXQoJzonKSk7XHJcbiAgICAgIHJldHVyblRpbWUgPSByZXR1cm5UaW1lLmNvbmNhdCh0aW1lLnN1YnN0cigyLCAyKSA9PSAnJyA/ICcwMCcgOiB0aW1lLnN1YnN0cigyLCAyKSk7XHJcbiAgICAgIGlmICh0aGlzLmZvcm1hdCA9PSAxMilcclxuICAgICAgICByZXR1cm5UaW1lID0gcmV0dXJuVGltZS5jb25jYXQoKHRpbWUuc3Vic3RyKDAsIDIpID09ICcnID8gMCA6IHBhcnNlSW50KHRpbWUuc3Vic3RyKDAsIDIpKSkgPCAxMiA/ICcgQU0nIDogJyBQTScpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIHJldHVyblRpbWU7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGNvbnZlcnRUaW1lVG9Vc2VyRm9ybWF0KHRpbWU6IHN0cmluZyk6IHN0cmluZyB7XHJcbiAgICBsZXQgcmV0dXJuVGltZSA9ICcnO1xyXG4gICAgaWYgKHRpbWUgJiYgdGltZSAhPSAnJyAmJiB0aW1lLnNwbGl0KCc6JykubGVuZ3RoID4gMSkge1xyXG4gICAgICBsZXQgaG91cnMgPSBOdW1iZXIodGltZS5tYXRjaCgvXihcXGQrKS8pWzFdKTtcclxuICAgICAgbGV0IG1pbnV0ZXMgPSBOdW1iZXIodGltZS5tYXRjaCgvOihcXGQrKS8pWzFdKTtcclxuICAgICAgaWYgKHRoaXMuZm9ybWF0ID09IDEyKSB7XHJcbiAgICAgICAgbGV0IHN1Zml4ID0gdGltZS5tYXRjaCgvXFxzKC4qKSQvKVsxXTtcclxuICAgICAgICBob3VycyA9IChzdWZpeCA9PSBcIlBNXCIgJiYgaG91cnMgPCAxMikgPyAoaG91cnMgKyAxMikgOiAoc3VmaXggPT0gXCJBTVwiICYmIGhvdXJzID09IDEyKSA/IChob3VycyAtIDEyKSA6IGhvdXJzO1xyXG5cclxuICAgICAgfVxyXG4gICAgICBsZXQgc0hvdXJzID0gaG91cnMgPCAxMCA/IFwiMFwiLmNvbmNhdChob3Vycy50b1N0cmluZygpKSA6IGhvdXJzLnRvU3RyaW5nKCk7XHJcbiAgICAgIGxldCBzTWludXRlcyA9IG1pbnV0ZXMgPCAxMCA/IFwiMFwiLmNvbmNhdChtaW51dGVzLnRvU3RyaW5nKCkpIDogbWludXRlcy50b1N0cmluZygpO1xyXG4gICAgICByZXR1cm5UaW1lID0gKHNIb3Vycy5jb25jYXQoc01pbnV0ZXMuY29uY2F0KCcwMCcpKSk7XHJcbiAgICB9XHJcbiAgICBlbHNlIHtcclxuICAgICAgcmV0dXJuVGltZSA9IHRpbWUuY29uY2F0KCcnKTtcclxuICAgIH1cclxuICAgIHJldHVybiByZXR1cm5UaW1lO1xyXG4gIH1cclxuXHJcbn1cclxuIl19