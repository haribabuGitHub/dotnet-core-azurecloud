/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/textarea/textarea.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { NG_VALUE_ACCESSOR } from '@angular/forms';
import { Component, Input, Output, EventEmitter, forwardRef } from '@angular/core';
var TextareaComponent = /** @class */ (function () {
    function TextareaComponent() {
        var _this = this;
        this.autosizeMaxRows = 5;
        this.autosizeMinRows = 2;
        this.textareaAutosize = true;
        this.value = '';
        this.valueChange = new EventEmitter();
        this.disabled = false;
        this.onTouched = (/**
         * @return {?}
         */
        function () { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { });
        this.onChanges = (/**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            _this.value = value;
            _this.valueChange.emit(value);
            _this.onChangeRegister(value);
        });
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    TextareaComponent.prototype.onChanged = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.value = $event.target.value;
        this.valueChange.emit(this.value);
        this.onChangeRegister(this.value);
    };
    /**
     * @param {?} val
     * @return {?}
     */
    TextareaComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.value = val;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    TextareaComponent.prototype.registerOnChange = /**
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
    TextareaComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.onTouched = fn;
    };
    /**
     * @param {?} boolv
     * @return {?}
     */
    TextareaComponent.prototype.setDisabledState = /**
     * @param {?} boolv
     * @return {?}
     */
    function (boolv) {
        this.disabled = boolv;
    };
    TextareaComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-textarea',
                    template: "<mat-form-field class=\"area-description\">\r\n  <textarea type=\"textarea\" class=\"mt-n4 pt-4 cdk-textarea-autosize-measuring\" matInput matTextareaAutosize [value]=\"value\" (input)=\"onChanged($event)\" [attr.id]=\"id\"\r\n    [matAutosizeMaxRows]=\"autosizeMaxRows\" [attr.maxlength]=\"maxLength\" [attr.aria-label]=\"label\" [attr.aria-labelledby]=\"arialabelledby\"\r\n    [disabled]=\"disabled\" [matAutosizeMinRows]=\"autosizeMinRows\" [matTextareaAutosize]=\"textareaAutosize\"></textarea>\r\n</mat-form-field>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return TextareaComponent; })),
                            multi: true
                        }],
                    styles: ["textarea.cdk-textarea-autosize{resize:auto!important;height:500px!important;min-height:52px!important}"]
                }] }
    ];
    /** @nocollapse */
    TextareaComponent.ctorParameters = function () { return []; };
    TextareaComponent.propDecorators = {
        id: [{ type: Input }],
        autosizeMaxRows: [{ type: Input }],
        autosizeMinRows: [{ type: Input }],
        textareaAutosize: [{ type: Input }],
        value: [{ type: Input }],
        valueChange: [{ type: Output }],
        arialabelledby: [{ type: Input }],
        label: [{ type: Input }],
        disabled: [{ type: Input }],
        maxLength: [{ type: Input }]
    };
    return TextareaComponent;
}());
export { TextareaComponent };
if (false) {
    /** @type {?} */
    TextareaComponent.prototype.id;
    /** @type {?} */
    TextareaComponent.prototype.autosizeMaxRows;
    /** @type {?} */
    TextareaComponent.prototype.autosizeMinRows;
    /** @type {?} */
    TextareaComponent.prototype.textareaAutosize;
    /** @type {?} */
    TextareaComponent.prototype.value;
    /** @type {?} */
    TextareaComponent.prototype.valueChange;
    /** @type {?} */
    TextareaComponent.prototype.arialabelledby;
    /** @type {?} */
    TextareaComponent.prototype.label;
    /** @type {?} */
    TextareaComponent.prototype.disabled;
    /** @type {?} */
    TextareaComponent.prototype.maxLength;
    /** @type {?} */
    TextareaComponent.prototype.onTouched;
    /** @type {?} */
    TextareaComponent.prototype.onChangeRegister;
    /** @type {?} */
    TextareaComponent.prototype.onChanges;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dGFyZWEuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy90ZXh0YXJlYS90ZXh0YXJlYS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDbkY7SUF5QkU7UUFBQSxpQkFBaUI7UUFiRCxvQkFBZSxHQUFHLENBQUMsQ0FBQztRQUNwQixvQkFBZSxHQUFHLENBQUMsQ0FBQztRQUNwQixxQkFBZ0IsR0FBRyxJQUFJLENBQUM7UUFDeEIsVUFBSyxHQUFHLEVBQUUsQ0FBQztRQUNWLGdCQUFXLEdBQXlCLElBQUksWUFBWSxFQUFVLENBQUM7UUFHdkUsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUduQixjQUFTOzs7UUFBZSxjQUFRLENBQUMsRUFBQztRQUNsQyxxQkFBZ0I7Ozs7UUFBRyxVQUFDLEdBQUcsSUFBTyxDQUFDLEVBQUM7UUFXdkMsY0FBUzs7OztRQUFHLFVBQUMsS0FBSztZQUNoQixLQUFJLENBQUMsS0FBSyxHQUFHLEtBQUssQ0FBQztZQUNuQixLQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztZQUM3QixLQUFJLENBQUMsZ0JBQWdCLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDL0IsQ0FBQyxFQUFBO0lBYmUsQ0FBQzs7Ozs7SUFFVixxQ0FBUzs7OztJQUFoQixVQUFpQixNQUFXO1FBQzFCLElBQUksQ0FBQyxLQUFLLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUM7UUFDakMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ2xDLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDcEMsQ0FBQzs7Ozs7SUFVRCxzQ0FBVTs7OztJQUFWLFVBQVcsR0FBUTtRQUNqQixJQUFJLENBQUMsS0FBSyxHQUFHLEdBQUcsQ0FBQztJQUNuQixDQUFDOzs7OztJQUVELDRDQUFnQjs7OztJQUFoQixVQUFpQixFQUFPO1FBQ3RCLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxFQUFFLENBQUM7SUFDN0IsQ0FBQzs7Ozs7SUFFRCw2Q0FBaUI7Ozs7SUFBakIsVUFBa0IsRUFBTztRQUN2QixJQUFJLENBQUMsU0FBUyxHQUFHLEVBQUUsQ0FBQztJQUN0QixDQUFDOzs7OztJQUVELDRDQUFnQjs7OztJQUFoQixVQUFpQixLQUFjO1FBQzdCLElBQUksQ0FBQyxRQUFRLEdBQUcsS0FBSyxDQUFDO0lBQ3hCLENBQUM7O2dCQXZERixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLHFCQUFxQjtvQkFDL0Isd2hCQUF3QztvQkFFeEMsU0FBUyxFQUFFLENBQUM7NEJBQ1YsT0FBTyxFQUFFLGlCQUFpQjs0QkFDMUIsV0FBVyxFQUFFLFVBQVU7Ozs0QkFBQyxjQUFNLE9BQUEsaUJBQWlCLEVBQWpCLENBQWlCLEVBQUM7NEJBQ2hELEtBQUssRUFBRSxJQUFJO3lCQUNaLENBQUM7O2lCQUNIOzs7OztxQkFFRSxLQUFLO2tDQUNMLEtBQUs7a0NBQ0wsS0FBSzttQ0FDTCxLQUFLO3dCQUNMLEtBQUs7OEJBQ0wsTUFBTTtpQ0FDTixLQUFLO3dCQUNMLEtBQUs7MkJBQ0wsS0FBSzs0QkFDTCxLQUFLOztJQW9DUix3QkFBQztDQUFBLEFBeERELElBd0RDO1NBOUNZLGlCQUFpQjs7O0lBQzVCLCtCQUEyQjs7SUFDM0IsNENBQW9DOztJQUNwQyw0Q0FBb0M7O0lBQ3BDLDZDQUF3Qzs7SUFDeEMsa0NBQTJCOztJQUMzQix3Q0FBZ0Y7O0lBQ2hGLDJDQUFnQzs7SUFDaEMsa0NBQThCOztJQUM5QixxQ0FBMEI7O0lBQzFCLHNDQUFrQzs7SUFFbEMsc0NBQXlDOztJQUN6Qyw2Q0FBdUM7O0lBV3ZDLHNDQUlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgZm9yd2FyZFJlZiB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtdGV4dGFyZWEnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi90ZXh0YXJlYS5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdGV4dGFyZWEuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFt7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFRleHRhcmVhQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIFRleHRhcmVhQ29tcG9uZW50IGltcGxlbWVudHMgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhdXRvc2l6ZU1heFJvd3MgPSA1O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhdXRvc2l6ZU1pblJvd3MgPSAyO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyB0ZXh0YXJlYUF1dG9zaXplID0gdHJ1ZTtcclxuICBASW5wdXQoKSBwdWJsaWMgdmFsdWUgPSAnJztcclxuICBAT3V0cHV0KCkgcHVibGljIHZhbHVlQ2hhbmdlOiBFdmVudEVtaXR0ZXI8c3RyaW5nPiA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG4gIEBJbnB1dCgpIGFyaWFsYWJlbGxlZGJ5OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGxhYmVsOiBTdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbWF4TGVuZ3RoOiBudW1iZXI7XHJcbiAgXHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBwdWJsaWMgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHsgfTtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgcHVibGljIG9uQ2hhbmdlZCgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy52YWx1ZSA9ICRldmVudC50YXJnZXQudmFsdWU7XHJcbiAgICB0aGlzLnZhbHVlQ2hhbmdlLmVtaXQodGhpcy52YWx1ZSk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy52YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgb25DaGFuZ2VzID0gKHZhbHVlKSA9PiB7XHJcbiAgICB0aGlzLnZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnZhbHVlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnZhbHVlID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2x2OiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbHY7XHJcbiAgfVxyXG59XHJcbiJdfQ==