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
        this.defaultTime = '00:00';
        this.defaultTimeChange = new EventEmitter();
        this.format = 24;
        this.min = 24;
        this.max = 24;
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
            this.onChangeRegister(val);
            this.defaultTime = val;
            this.defaultTimeChange.emit(val);
            this.timeModel = val;
        });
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
        this.timeModel = val;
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
}
TimepickerComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-timepicker',
                template: "<div class=\"mat-form-field-infix border-bottom-timepicker\">\r\n  <ngx-timepicker-field [format]=\"format\" [defaultTime]=\"defaultTime\" [disabled]=\"disabled\"\r\n  (timeChanged)=\"timeChanged($event)\"></ngx-timepicker-field>\r\n</div>\r\n",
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
    timeModel: [{ type: Input }],
    disabled: [{ type: Input }],
    defaultTime: [{ type: Input }],
    defaultTimeChange: [{ type: Output }],
    format: [{ type: Input }],
    min: [{ type: Input }],
    max: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    TimepickerComponent.prototype.timeModel;
    /** @type {?} */
    TimepickerComponent.prototype.disabled;
    /** @type {?} */
    TimepickerComponent.prototype.defaultTime;
    /** @type {?} */
    TimepickerComponent.prototype.defaultTimeChange;
    /** @type {?} */
    TimepickerComponent.prototype.format;
    /** @type {?} */
    TimepickerComponent.prototype.min;
    /** @type {?} */
    TimepickerComponent.prototype.max;
    /** @type {?} */
    TimepickerComponent.prototype.onTouched;
    /** @type {?} */
    TimepickerComponent.prototype.onChangeRegister;
    /** @type {?} */
    TimepickerComponent.prototype.timeChanged;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGltZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RpbWVwaWNrZXIvdGltZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFZM0YsTUFBTSxPQUFPLG1CQUFtQjtJQWU5QjtRQWJTLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsZ0JBQVcsR0FBRyxPQUFPLENBQUM7UUFDckIsc0JBQWlCLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUNoRCxXQUFNLEdBQUcsRUFBRSxDQUFDO1FBRVosUUFBRyxHQUFHLEVBQUUsQ0FBQztRQUNULFFBQUcsR0FBRyxFQUFFLENBQUM7UUFFWCxjQUFTOzs7UUFBZSxHQUFHLEVBQUUsR0FBRyxDQUFDLEVBQUM7UUFDekMscUJBQWdCOzs7O1FBQUcsQ0FBQyxHQUFHLEVBQUUsRUFBRTtRQUUzQixDQUFDLEVBQUE7UUFPRCxnQkFBVzs7OztRQUFHLENBQUMsR0FBVyxFQUFFLEVBQUU7WUFDNUIsSUFBSSxDQUFDLGdCQUFnQixDQUFDLEdBQUcsQ0FBQyxDQUFDO1lBQzNCLElBQUksQ0FBQyxXQUFXLEdBQUcsR0FBRyxDQUFDO1lBQ3ZCLElBQUksQ0FBQyxpQkFBaUIsQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFDLENBQUM7WUFDakMsSUFBSSxDQUFDLFNBQVMsR0FBRyxHQUFHLENBQUM7UUFDdkIsQ0FBQyxFQUFBO0lBVmUsQ0FBQzs7OztJQUVqQixRQUFRO0lBQ1IsQ0FBQzs7Ozs7SUFTRCxVQUFVLENBQUMsR0FBUTtRQUNqQixJQUFJLENBQUMsU0FBUyxHQUFHLEdBQUcsQ0FBQztRQUNyQixJQUFJLENBQUMsV0FBVyxHQUFHLEdBQUcsQ0FBQztJQUN6QixDQUFDOzs7OztJQUVELGdCQUFnQixDQUFDLEVBQU87UUFDdEIsSUFBSSxDQUFDLGdCQUFnQixHQUFHLEVBQUUsQ0FBQztJQUM3QixDQUFDOzs7OztJQUVELGlCQUFpQixDQUFDLEVBQU87UUFDdkIsSUFBSSxDQUFDLFNBQVMsR0FBRyxFQUFFLENBQUM7SUFDdEIsQ0FBQzs7O1lBaERGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsdUJBQXVCO2dCQUNqQywrUEFBMEM7Z0JBRTFDLFNBQVMsRUFBRSxDQUFDO3dCQUNWLE9BQU8sRUFBRSxpQkFBaUI7d0JBQzFCLFdBQVcsRUFBRSxVQUFVOzs7d0JBQUMsR0FBRyxFQUFFLENBQUMsbUJBQW1CLEVBQUM7d0JBQ2xELEtBQUssRUFBRSxJQUFJO3FCQUNaLENBQUM7O2FBQ0g7Ozs7O3dCQUVFLEtBQUs7dUJBQ0wsS0FBSzswQkFDTCxLQUFLO2dDQUNMLE1BQU07cUJBQ04sS0FBSztrQkFFTCxLQUFLO2tCQUNMLEtBQUs7Ozs7SUFQTix3Q0FBbUI7O0lBQ25CLHVDQUEwQjs7SUFDMUIsMENBQStCOztJQUMvQixnREFBeUQ7O0lBQ3pELHFDQUFxQjs7SUFFckIsa0NBQWtCOztJQUNsQixrQ0FBa0I7O0lBRWxCLHdDQUF5Qzs7SUFDekMsK0NBRUM7O0lBT0QsMENBS0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgZm9yd2FyZFJlZiwgT3V0cHV0LCBFdmVudEVtaXR0ZXIgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy10aW1lcGlja2VyJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdGltZXBpY2tlci5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdGltZXBpY2tlci5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW3tcclxuICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgdXNlRXhpc3Rpbmc6IGZvcndhcmRSZWYoKCkgPT4gVGltZXBpY2tlckNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUaW1lcGlja2VyQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQElucHV0KCkgdGltZU1vZGVsO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgQElucHV0KCkgZGVmYXVsdFRpbWUgPSAnMDA6MDAnO1xyXG4gIEBPdXRwdXQoKSBkZWZhdWx0VGltZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpIGZvcm1hdCA9IDI0O1xyXG5cclxuICBASW5wdXQoKSBtaW4gPSAyNDtcclxuICBASW5wdXQoKSBtYXggPSAyNDtcclxuXHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4ge1xyXG5cclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgdGltZUNoYW5nZWQgPSAodmFsOiBzdHJpbmcpID0+IHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih2YWwpO1xyXG4gICAgdGhpcy5kZWZhdWx0VGltZSA9IHZhbDtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWVDaGFuZ2UuZW1pdCh2YWwpO1xyXG4gICAgdGhpcy50aW1lTW9kZWwgPSB2YWw7XHJcbiAgfVxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnRpbWVNb2RlbCA9IHZhbDtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWUgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG5cclxufVxyXG4iXX0=