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
                    template: "<mat-form-field>\r\n  <textarea matInput matTextareaAutosize [value]=\"value\" (input)=\"onChanged($event)\" [attr.id]=\"id\"\r\n    [matAutosizeMaxRows]=\"autosizeMaxRows\" [attr.aria-label]=\"label\" [attr.aria-labelledby]=\"arialabelledby\"\r\n    [disabled]=\"disabled\" [matAutosizeMinRows]=\"autosizeMinRows\" [matTextareaAutosize]=\"textareaAutosize\"></textarea>\r\n</mat-form-field>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return TextareaComponent; })),
                            multi: true
                        }],
                    styles: [""]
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
        disabled: [{ type: Input }]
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
    TextareaComponent.prototype.onTouched;
    /** @type {?} */
    TextareaComponent.prototype.onChangeRegister;
    /** @type {?} */
    TextareaComponent.prototype.onChanges;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dGFyZWEuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy90ZXh0YXJlYS90ZXh0YXJlYS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFDekUsT0FBTyxFQUFFLFNBQVMsRUFBRSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDbkY7SUF1QkU7UUFBQSxpQkFBaUI7UUFYRCxvQkFBZSxHQUFHLENBQUMsQ0FBQztRQUNwQixvQkFBZSxHQUFHLENBQUMsQ0FBQztRQUNwQixxQkFBZ0IsR0FBRyxJQUFJLENBQUM7UUFDeEIsVUFBSyxHQUFHLEVBQUUsQ0FBQztRQUNWLGdCQUFXLEdBQXlCLElBQUksWUFBWSxFQUFVLENBQUM7UUFHdkUsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNuQixjQUFTOzs7UUFBZSxjQUFRLENBQUMsRUFBQztRQUNsQyxxQkFBZ0I7Ozs7UUFBRyxVQUFDLEdBQUcsSUFBTyxDQUFDLEVBQUM7UUFXdkMsY0FBUzs7OztRQUFHLFVBQUMsS0FBSztZQUNoQixLQUFJLENBQUMsS0FBSyxHQUFHLEtBQUssQ0FBQztZQUNuQixLQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztZQUM3QixLQUFJLENBQUMsZ0JBQWdCLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDL0IsQ0FBQyxFQUFBO0lBYmUsQ0FBQzs7Ozs7SUFFVixxQ0FBUzs7OztJQUFoQixVQUFpQixNQUFXO1FBQzFCLElBQUksQ0FBQyxLQUFLLEdBQUcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUM7UUFDakMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ2xDLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDcEMsQ0FBQzs7Ozs7SUFVRCxzQ0FBVTs7OztJQUFWLFVBQVcsR0FBUTtRQUNqQixJQUFJLENBQUMsS0FBSyxHQUFHLEdBQUcsQ0FBQztJQUNuQixDQUFDOzs7OztJQUVELDRDQUFnQjs7OztJQUFoQixVQUFpQixFQUFPO1FBQ3RCLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxFQUFFLENBQUM7SUFDN0IsQ0FBQzs7Ozs7SUFFRCw2Q0FBaUI7Ozs7SUFBakIsVUFBa0IsRUFBTztRQUN2QixJQUFJLENBQUMsU0FBUyxHQUFHLEVBQUUsQ0FBQztJQUN0QixDQUFDOzs7OztJQUVELDRDQUFnQjs7OztJQUFoQixVQUFpQixLQUFjO1FBQzdCLElBQUksQ0FBQyxRQUFRLEdBQUcsS0FBSyxDQUFDO0lBQ3hCLENBQUM7O2dCQXJERixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLHFCQUFxQjtvQkFDL0IsdVpBQXdDO29CQUV4QyxTQUFTLEVBQUUsQ0FBQzs0QkFDVixPQUFPLEVBQUUsaUJBQWlCOzRCQUMxQixXQUFXLEVBQUUsVUFBVTs7OzRCQUFDLGNBQU0sT0FBQSxpQkFBaUIsRUFBakIsQ0FBaUIsRUFBQzs0QkFDaEQsS0FBSyxFQUFFLElBQUk7eUJBQ1osQ0FBQzs7aUJBQ0g7Ozs7O3FCQUVFLEtBQUs7a0NBQ0wsS0FBSztrQ0FDTCxLQUFLO21DQUNMLEtBQUs7d0JBQ0wsS0FBSzs4QkFDTCxNQUFNO2lDQUNOLEtBQUs7d0JBQ0wsS0FBSzsyQkFDTCxLQUFLOztJQW1DUix3QkFBQztDQUFBLEFBdERELElBc0RDO1NBNUNZLGlCQUFpQjs7O0lBQzVCLCtCQUEyQjs7SUFDM0IsNENBQW9DOztJQUNwQyw0Q0FBb0M7O0lBQ3BDLDZDQUF3Qzs7SUFDeEMsa0NBQTJCOztJQUMzQix3Q0FBZ0Y7O0lBQ2hGLDJDQUFnQzs7SUFDaEMsa0NBQThCOztJQUM5QixxQ0FBMEI7O0lBQzFCLHNDQUF5Qzs7SUFDekMsNkNBQXVDOztJQVd2QyxzQ0FJQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbnRyb2xWYWx1ZUFjY2Vzc29yLCBOR19WQUxVRV9BQ0NFU1NPUiB9IGZyb20gJ0Bhbmd1bGFyL2Zvcm1zJztcclxuaW1wb3J0IHsgQ29tcG9uZW50LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLXRleHRhcmVhJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdGV4dGFyZWEuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3RleHRhcmVhLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBUZXh0YXJlYUNvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUZXh0YXJlYUNvbXBvbmVudCBpbXBsZW1lbnRzIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuICBASW5wdXQoKSBwdWJsaWMgaWQ6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXV0b3NpemVNYXhSb3dzID0gNTtcclxuICBASW5wdXQoKSBwdWJsaWMgYXV0b3NpemVNaW5Sb3dzID0gMjtcclxuICBASW5wdXQoKSBwdWJsaWMgdGV4dGFyZWFBdXRvc2l6ZSA9IHRydWU7XHJcbiAgQElucHV0KCkgcHVibGljIHZhbHVlID0gJyc7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyB2YWx1ZUNoYW5nZTogRXZlbnRFbWl0dGVyPHN0cmluZz4gPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKSBhcmlhbGFiZWxsZWRieTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogU3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkID0gZmFsc2U7XHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBwdWJsaWMgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHsgfTtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgcHVibGljIG9uQ2hhbmdlZCgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy52YWx1ZSA9ICRldmVudC50YXJnZXQudmFsdWU7XHJcbiAgICB0aGlzLnZhbHVlQ2hhbmdlLmVtaXQodGhpcy52YWx1ZSk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy52YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgb25DaGFuZ2VzID0gKHZhbHVlKSA9PiB7XHJcbiAgICB0aGlzLnZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnZhbHVlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHZhbHVlKTtcclxuICB9XHJcblxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnZhbHVlID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2x2OiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbHY7XHJcbiAgfVxyXG59XHJcbiJdfQ==