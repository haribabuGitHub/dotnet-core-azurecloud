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
        this.defaultTime = '00:00';
        this.defaultTimeChange = new EventEmitter();
        this.format = 24;
        this.min = 24;
        this.max = 24;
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
            _this.onChangeRegister(val);
            _this.defaultTime = val;
            _this.defaultTimeChange.emit(val);
            _this.timeModel = val;
        });
    }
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
        this.timeModel = val;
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
    TimepickerComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-timepicker',
                    template: "<div class=\"mat-form-field-infix border-bottom-timepicker\">\r\n  <ngx-timepicker-field [format]=\"format\" [defaultTime]=\"defaultTime\" [disabled]=\"disabled\"\r\n  (timeChanged)=\"timeChanged($event)\"></ngx-timepicker-field>\r\n</div>\r\n",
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
        timeModel: [{ type: Input }],
        disabled: [{ type: Input }],
        defaultTime: [{ type: Input }],
        defaultTimeChange: [{ type: Output }],
        format: [{ type: Input }],
        min: [{ type: Input }],
        max: [{ type: Input }]
    };
    return TimepickerComponent;
}());
export { TimepickerComponent };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGltZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvdGltZXBpY2tlci90aW1lcGlja2VyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBd0IsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUN6RSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUUzRjtJQXlCRTtRQUFBLGlCQUFpQjtRQWJSLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsZ0JBQVcsR0FBRyxPQUFPLENBQUM7UUFDckIsc0JBQWlCLEdBQUcsSUFBSSxZQUFZLEVBQVUsQ0FBQztRQUNoRCxXQUFNLEdBQUcsRUFBRSxDQUFDO1FBRVosUUFBRyxHQUFHLEVBQUUsQ0FBQztRQUNULFFBQUcsR0FBRyxFQUFFLENBQUM7UUFFWCxjQUFTOzs7UUFBZSxjQUFRLENBQUMsRUFBQztRQUN6QyxxQkFBZ0I7Ozs7UUFBRyxVQUFDLEdBQUc7UUFFdkIsQ0FBQyxFQUFBO1FBT0QsZ0JBQVc7Ozs7UUFBRyxVQUFDLEdBQVc7WUFDeEIsS0FBSSxDQUFDLGdCQUFnQixDQUFDLEdBQUcsQ0FBQyxDQUFDO1lBQzNCLEtBQUksQ0FBQyxXQUFXLEdBQUcsR0FBRyxDQUFDO1lBQ3ZCLEtBQUksQ0FBQyxpQkFBaUIsQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFDLENBQUM7WUFDakMsS0FBSSxDQUFDLFNBQVMsR0FBRyxHQUFHLENBQUM7UUFDdkIsQ0FBQyxFQUFBO0lBVmUsQ0FBQzs7OztJQUVqQixzQ0FBUTs7O0lBQVI7SUFDQSxDQUFDOzs7OztJQVNELHdDQUFVOzs7O0lBQVYsVUFBVyxHQUFRO1FBQ2pCLElBQUksQ0FBQyxTQUFTLEdBQUcsR0FBRyxDQUFDO1FBQ3JCLElBQUksQ0FBQyxXQUFXLEdBQUcsR0FBRyxDQUFDO0lBQ3pCLENBQUM7Ozs7O0lBRUQsOENBQWdCOzs7O0lBQWhCLFVBQWlCLEVBQU87UUFDdEIsSUFBSSxDQUFDLGdCQUFnQixHQUFHLEVBQUUsQ0FBQztJQUM3QixDQUFDOzs7OztJQUVELCtDQUFpQjs7OztJQUFqQixVQUFrQixFQUFPO1FBQ3ZCLElBQUksQ0FBQyxTQUFTLEdBQUcsRUFBRSxDQUFDO0lBQ3RCLENBQUM7O2dCQWhERixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLGdDQUFnQztvQkFDMUMsK1BBQTBDO29CQUUxQyxTQUFTLEVBQUUsQ0FBQzs0QkFDVixPQUFPLEVBQUUsaUJBQWlCOzRCQUMxQixXQUFXLEVBQUUsVUFBVTs7OzRCQUFDLGNBQU0sT0FBQSxtQkFBbUIsRUFBbkIsQ0FBbUIsRUFBQzs0QkFDbEQsS0FBSyxFQUFFLElBQUk7eUJBQ1osQ0FBQzs7aUJBQ0g7Ozs7OzRCQUVFLEtBQUs7MkJBQ0wsS0FBSzs4QkFDTCxLQUFLO29DQUNMLE1BQU07eUJBQ04sS0FBSztzQkFFTCxLQUFLO3NCQUNMLEtBQUs7O0lBaUNSLDBCQUFDO0NBQUEsQUFuREQsSUFtREM7U0F6Q1ksbUJBQW1COzs7SUFDOUIsd0NBQW1COztJQUNuQix1Q0FBMEI7O0lBQzFCLDBDQUErQjs7SUFDL0IsZ0RBQXlEOztJQUN6RCxxQ0FBcUI7O0lBRXJCLGtDQUFrQjs7SUFDbEIsa0NBQWtCOztJQUVsQix3Q0FBeUM7O0lBQ3pDLCtDQUVDOztJQU9ELDBDQUtDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIGZvcndhcmRSZWYsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tdGltZXBpY2tlcicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3RpbWVwaWNrZXIuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3RpbWVwaWNrZXIuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFRpbWVwaWNrZXJDb21wb25lbnQpLFxyXG4gICAgbXVsdGk6IHRydWVcclxuICB9XVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVGltZXBpY2tlckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIEBJbnB1dCgpIHRpbWVNb2RlbDtcclxuICBASW5wdXQoKSBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGRlZmF1bHRUaW1lID0gJzAwOjAwJztcclxuICBAT3V0cHV0KCkgZGVmYXVsdFRpbWVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKSBmb3JtYXQgPSAyNDtcclxuXHJcbiAgQElucHV0KCkgbWluID0gMjQ7XHJcbiAgQElucHV0KCkgbWF4ID0gMjQ7XHJcblxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHtcclxuXHJcbiAgfVxyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIHRpbWVDaGFuZ2VkID0gKHZhbDogc3RyaW5nKSA9PiB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodmFsKTtcclxuICAgIHRoaXMuZGVmYXVsdFRpbWUgPSB2YWw7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lQ2hhbmdlLmVtaXQodmFsKTtcclxuICAgIHRoaXMudGltZU1vZGVsID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy50aW1lTW9kZWwgPSB2YWw7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuXHJcbn1cclxuIl19