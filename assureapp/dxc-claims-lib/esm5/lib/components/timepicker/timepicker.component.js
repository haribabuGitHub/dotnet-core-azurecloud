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
                    selector: 'dxc-claims-timepicker',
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGltZXBpY2tlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3RpbWVwaWNrZXIvdGltZXBpY2tlci5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsVUFBVSxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFFM0Y7SUF5QkU7UUFBQSxpQkFBaUI7UUFiUixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLGdCQUFXLEdBQUcsT0FBTyxDQUFDO1FBQ3JCLHNCQUFpQixHQUFHLElBQUksWUFBWSxFQUFVLENBQUM7UUFDaEQsV0FBTSxHQUFHLEVBQUUsQ0FBQztRQUVaLFFBQUcsR0FBRyxFQUFFLENBQUM7UUFDVCxRQUFHLEdBQUcsRUFBRSxDQUFDO1FBRVgsY0FBUzs7O1FBQWUsY0FBUSxDQUFDLEVBQUM7UUFDekMscUJBQWdCOzs7O1FBQUcsVUFBQyxHQUFHO1FBRXZCLENBQUMsRUFBQTtRQU9ELGdCQUFXOzs7O1FBQUcsVUFBQyxHQUFXO1lBQ3hCLEtBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxHQUFHLENBQUMsQ0FBQztZQUMzQixLQUFJLENBQUMsV0FBVyxHQUFHLEdBQUcsQ0FBQztZQUN2QixLQUFJLENBQUMsaUJBQWlCLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBQyxDQUFDO1lBQ2pDLEtBQUksQ0FBQyxTQUFTLEdBQUcsR0FBRyxDQUFDO1FBQ3ZCLENBQUMsRUFBQTtJQVZlLENBQUM7Ozs7SUFFakIsc0NBQVE7OztJQUFSO0lBQ0EsQ0FBQzs7Ozs7SUFTRCx3Q0FBVTs7OztJQUFWLFVBQVcsR0FBUTtRQUNqQixJQUFJLENBQUMsU0FBUyxHQUFHLEdBQUcsQ0FBQztRQUNyQixJQUFJLENBQUMsV0FBVyxHQUFHLEdBQUcsQ0FBQztJQUN6QixDQUFDOzs7OztJQUVELDhDQUFnQjs7OztJQUFoQixVQUFpQixFQUFPO1FBQ3RCLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxFQUFFLENBQUM7SUFDN0IsQ0FBQzs7Ozs7SUFFRCwrQ0FBaUI7Ozs7SUFBakIsVUFBa0IsRUFBTztRQUN2QixJQUFJLENBQUMsU0FBUyxHQUFHLEVBQUUsQ0FBQztJQUN0QixDQUFDOztnQkFoREYsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSx1QkFBdUI7b0JBQ2pDLCtQQUEwQztvQkFFMUMsU0FBUyxFQUFFLENBQUM7NEJBQ1YsT0FBTyxFQUFFLGlCQUFpQjs0QkFDMUIsV0FBVyxFQUFFLFVBQVU7Ozs0QkFBQyxjQUFNLE9BQUEsbUJBQW1CLEVBQW5CLENBQW1CLEVBQUM7NEJBQ2xELEtBQUssRUFBRSxJQUFJO3lCQUNaLENBQUM7O2lCQUNIOzs7Ozs0QkFFRSxLQUFLOzJCQUNMLEtBQUs7OEJBQ0wsS0FBSztvQ0FDTCxNQUFNO3lCQUNOLEtBQUs7c0JBRUwsS0FBSztzQkFDTCxLQUFLOztJQWlDUiwwQkFBQztDQUFBLEFBbkRELElBbURDO1NBekNZLG1CQUFtQjs7O0lBQzlCLHdDQUFtQjs7SUFDbkIsdUNBQTBCOztJQUMxQiwwQ0FBK0I7O0lBQy9CLGdEQUF5RDs7SUFDekQscUNBQXFCOztJQUVyQixrQ0FBa0I7O0lBQ2xCLGtDQUFrQjs7SUFFbEIsd0NBQXlDOztJQUN6QywrQ0FFQzs7SUFPRCwwQ0FLQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBmb3J3YXJkUmVmLCBPdXRwdXQsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLXRpbWVwaWNrZXInLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi90aW1lcGlja2VyLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi90aW1lcGlja2VyLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBUaW1lcGlja2VyQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIFRpbWVwaWNrZXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuICBASW5wdXQoKSB0aW1lTW9kZWw7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBkZWZhdWx0VGltZSA9ICcwMDowMCc7XHJcbiAgQE91dHB1dCgpIGRlZmF1bHRUaW1lQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxzdHJpbmc+KCk7XHJcbiAgQElucHV0KCkgZm9ybWF0ID0gMjQ7XHJcblxyXG4gIEBJbnB1dCgpIG1pbiA9IDI0O1xyXG4gIEBJbnB1dCgpIG1heCA9IDI0O1xyXG5cclxuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xyXG4gIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7XHJcblxyXG4gIH1cclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICB0aW1lQ2hhbmdlZCA9ICh2YWw6IHN0cmluZykgPT4ge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHZhbCk7XHJcbiAgICB0aGlzLmRlZmF1bHRUaW1lID0gdmFsO1xyXG4gICAgdGhpcy5kZWZhdWx0VGltZUNoYW5nZS5lbWl0KHZhbCk7XHJcbiAgICB0aGlzLnRpbWVNb2RlbCA9IHZhbDtcclxuICB9XHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMudGltZU1vZGVsID0gdmFsO1xyXG4gICAgdGhpcy5kZWZhdWx0VGltZSA9IHZhbDtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uVG91Y2hlZCA9IGZuO1xyXG4gIH1cclxuXHJcblxyXG59XHJcbiJdfQ==