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
        this.format = 24;
        this.min = 24;
        this.max = 24;
        this.userTime = '';
        this.value = "";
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
                template: "<div class=\"mat-form-field-infix border-bottom-timepicker\">\r\n  <ngx-timepicker-field [format]=\"format\" [defaultTime]=\"value\" [disabled]=\"disabled\"\r\n  (timeChanged)=\"timeChanged($event)\"></ngx-timepicker-field>\r\n</div>\r\n",
                providers: [{
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => TimepickerComponent)),
                        multi: true
                    }],
                styles: [".table{width:unset!important;margin-bottom:1rem;color:#212529}"]
            }] }
];
/** @nocollapse */
TimepickerComponent.ctorParameters = () => [];
TimepickerComponent.propDecorators = {
    disabled: [{ type: Input }],
    defaultTimeChange: [{ type: Output }],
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGltZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RpbWVwaWNrZXIvdGltZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFhM0YsTUFBTSxPQUFPLG1CQUFtQjtJQTBCOUI7UUF6QlMsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNoQixzQkFBaUIsR0FBRyxJQUFJLFlBQVksRUFBVSxDQUFDO1FBQ2hELFdBQU0sR0FBRyxFQUFFLENBQUM7UUFFWixRQUFHLEdBQUcsRUFBRSxDQUFDO1FBQ1QsUUFBRyxHQUFHLEVBQUUsQ0FBQztRQVlsQixhQUFRLEdBQVcsRUFBRSxDQUFDO1FBQ3RCLFVBQUssR0FBVyxFQUFFLENBQUM7UUFFWixjQUFTOzs7UUFBZSxHQUFHLEVBQUUsR0FBRyxDQUFDLEVBQUM7UUFDekMscUJBQWdCOzs7O1FBQUcsQ0FBQyxHQUFHLEVBQUUsRUFBRTtRQUUzQixDQUFDLEVBQUE7UUFPRCxnQkFBVzs7OztRQUFHLENBQUMsR0FBVyxFQUFFLEVBQUU7WUFDNUIsSUFBSSxDQUFDLFdBQVcsR0FBRyxJQUFJLENBQUMsdUJBQXVCLENBQUMsR0FBRyxDQUFDLENBQUM7WUFDckQsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxXQUFXLENBQUMsQ0FBQztZQUN4QyxJQUFJLENBQUMsaUJBQWlCLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBQyxDQUFDO1FBQ25DLENBQUMsRUFBQTtJQVRlLENBQUM7Ozs7SUFsQmpCLElBQ0ksV0FBVztRQUNiLE9BQU8sSUFBSSxDQUFDLFFBQVEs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QUFzQjs7SUFDdEIsb0NBQW1COztJQUVuQix3Q0FBeUM7O0lBQ3pDLCtDQUVDOztJQU9ELDBDQUlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IHBhcnNlSFRNTCB9IGZyb20gJ2pxdWVyeSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtdGltZXBpY2tlcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3RpbWVwaWNrZXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3RpbWVwaWNrZXIuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFRpbWVwaWNrZXJDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVGltZXBpY2tlckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgQE91dHB1dCgpIGRlZmF1bHRUaW1lQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KCkgZm9ybWF0ID0gMjQ7XHJcblxyXG4gIEBJbnB1dCgpIG1pbiA9IDI0O1xyXG4gIEBJbnB1dCgpIG1heCA9IDI0O1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBkZWZhdWx0VGltZSgpIHtcclxuICAgIHJldHVybiB0aGlzLnVzZXJUaW1lO1xyXG4gIH1cclxuICBzZXQgZGVmYXVsdFRpbWUodmFsOiBzdHJpbmcpIHtcclxuICAgIHRoaXMudXNlclRpbWUgPSAoIXZhbCA/ICcnIDogdmFsKTtcclxuICAgIHRoaXMudmFsdWUgPSB0aGlzLmNvbnZlcnRUaW1lVG9Db250cm9sRm9ybWF0KHZhbCk7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lQ2hhbmdlLmVtaXQodGhpcy5kZWZhdWx0VGltZSk7XHJcbiAgfVxyXG5cclxuICB1c2VyVGltZTogc3RyaW5nID0gJyc7XHJcbiAgdmFsdWU6IHN0cmluZyA9IFwiXCI7XHJcblxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIHRpbWVDaGFuZ2VkID0gKHZhbDogc3RyaW5nKSA9PiB7ICAgXHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lID0gdGhpcy5jb252ZXJ0VGltZVRvVXNlckZvcm1hdCh2YWwpO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMuZGVmYXVsdFRpbWUpO1xyXG4gICAgdGhpcy5kZWZhdWx0VGltZUNoYW5nZS5lbWl0KHZhbCk7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuXHJcbiAgcHJpdmF0ZSBjb252ZXJ0VGltZVRvQ29udHJvbEZvcm1hdCh0aW1lOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgbGV0IHJldHVyblRpbWUgPSAnJztcclxuICAgIGlmICh0aW1lICYmIHRpbWUgIT0gJycpIHtcclxuICAgICAgcmV0dXJuVGltZSA9ICh0aW1lLnN1YnN0cigwLCAyKSA9PSAnJyA/ICcwMDonIDogdGltZS5zdWJzdHIoMCwgMikuY29uY2F0KCc6JykpO1xyXG4gICAgICByZXR1cm5UaW1lID0gcmV0dXJuVGltZS5jb25jYXQodGltZS5zdWJzdHIoMiwgMikgPT0gJycgPyAnMDAnIDogdGltZS5zdWJzdHIoMiwgMikpO1xyXG4gICAgICBpZiAodGhpcy5mb3JtYXQgPT0gMTIpXHJcbiAgICAgICAgcmV0dXJuVGltZSA9IHJldHVyblRpbWUuY29uY2F0KCh0aW1lLnN1YnN0cigwLCAyKSA9PSAnJyA/IDAgOiBwYXJzZUludCh0aW1lLnN1YnN0cigwLCAyKSkpIDwgMTIgPyAnIEFNJyA6ICcgUE0nKTtcclxuICAgIH1cclxuICAgIHJldHVybiByZXR1cm5UaW1lO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBjb252ZXJ0VGltZVRvVXNlckZvcm1hdCh0aW1lOiBzdHJpbmcpOiBzdHJpbmcge1xyXG4gICAgbGV0IHJldHVyblRpbWUgPSAnJztcclxuICAgIGlmICh0aW1lICYmIHRpbWUgIT0gJycgJiYgdGltZS5zcGxpdCgnOicpLmxlbmd0aCA+IDEpIHtcclxuICAgICAgbGV0IGhvdXJzID0gTnVtYmVyKHRpbWUubWF0Y2goL14oXFxkKykvKVsxXSk7XHJcbiAgICAgIGxldCBtaW51dGVzID0gTnVtYmVyKHRpbWUubWF0Y2goLzooXFxkKykvKVsxXSk7XHJcbiAgICAgIGlmICh0aGlzLmZvcm1hdCA9PSAxMikge1xyXG4gICAgICAgIGxldCBzdWZpeCA9IHRpbWUubWF0Y2goL1xccyguKikkLylbMV07XHJcbiAgICAgICAgaG91cnMgPSAoc3VmaXggPT0gXCJQTVwiICYmIGhvdXJzIDwgMTIpID8gKGhvdXJzICsgMTIpIDogKHN1Zml4ID09IFwiQU1cIiAmJiBob3VycyA9PSAxMikgPyAoaG91cnMgLSAxMikgOiBob3VycztcclxuXHJcbiAgICAgIH1cclxuICAgICAgbGV0IHNIb3VycyA9IGhvdXJzIDwgMTAgPyBcIjBcIi5jb25jYXQoaG91cnMudG9TdHJpbmcoKSkgOiBob3Vycy50b1N0cmluZygpO1xyXG4gICAgICBsZXQgc01pbnV0ZXMgPSBtaW51dGVzIDwgMTAgPyBcIjBcIi5jb25jYXQobWludXRlcy50b1N0cmluZygpKSA6IG1pbnV0ZXMudG9TdHJpbmcoKTtcclxuICAgICAgcmV0dXJuVGltZSA9IChzSG91cnMuY29uY2F0KHNNaW51dGVzLmNvbmNhdCgnMDAnKSkpO1xyXG4gICAgfVxyXG4gICAgZWxzZSB7XHJcbiAgICAgIHJldHVyblRpbWUgPSB0aW1lLmNvbmNhdCgnJyk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gcmV0dXJuVGltZTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==