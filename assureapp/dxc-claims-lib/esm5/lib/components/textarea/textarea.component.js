/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/textarea/textarea.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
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
                    template: "<mat-form-field>\r\n  <textarea matInput matTextareaAutosize [value]=\"value\"\r\n  (input)=\"onChanged($event)\" [attr.id]=\"id\" [matAutosizeMaxRows]=\"autosizeMaxRows\"\r\n    [matAutosizeMinRows]=\"autosizeMinRows\" [matTextareaAutosize]=\"textareaAutosize\"></textarea>\r\n</mat-form-field>\r\n",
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
    TextareaComponent.prototype.disabled;
    /** @type {?} */
    TextareaComponent.prototype.onTouched;
    /** @type {?} */
    TextareaComponent.prototype.onChangeRegister;
    /** @type {?} */
    TextareaComponent.prototype.onChanges;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dGFyZWEuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy90ZXh0YXJlYS90ZXh0YXJlYS5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFDQSxPQUFPLEVBQUUsU0FBUyxFQUFFLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3ZFO0lBZ0JFO1FBQUEsaUJBQWlCO1FBVEQsb0JBQWUsR0FBRyxDQUFDLENBQUM7UUFDcEIsb0JBQWUsR0FBRyxDQUFDLENBQUM7UUFDcEIscUJBQWdCLEdBQUcsSUFBSSxDQUFDO1FBQ3hCLFVBQUssR0FBRyxFQUFFLENBQUM7UUFDVixnQkFBVyxHQUF5QixJQUFJLFlBQVksRUFBVSxDQUFDO1FBQ3ZFLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDbkIsY0FBUzs7O1FBQWUsY0FBUSxDQUFDLEVBQUM7UUFDbEMscUJBQWdCOzs7O1FBQUcsVUFBQyxHQUFHLElBQU8sQ0FBQyxFQUFDO1FBV3ZDLGNBQVM7Ozs7UUFBRyxVQUFDLEtBQUs7WUFDaEIsS0FBSSxDQUFDLEtBQUssR0FBRyxLQUFLLENBQUM7WUFDbkIsS0FBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7WUFDN0IsS0FBSSxDQUFDLGdCQUFnQixDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQy9CLENBQUMsRUFBQTtJQWJlLENBQUM7Ozs7O0lBRVYscUNBQVM7Ozs7SUFBaEIsVUFBaUIsTUFBVztRQUMxQixJQUFJLENBQUMsS0FBSyxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDO1FBQ2pDLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUNsQyxJQUFJLENBQUMsZ0JBQWdCLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BDLENBQUM7Ozs7O0lBVUQsc0NBQVU7Ozs7SUFBVixVQUFXLEdBQVE7UUFDakIsSUFBSSxDQUFDLEtBQUssR0FBRyxHQUFHLENBQUM7SUFDbkIsQ0FBQzs7Ozs7SUFFRCw0Q0FBZ0I7Ozs7SUFBaEIsVUFBaUIsRUFBTztRQUN0QixJQUFJLENBQUMsZ0JBQWdCLEdBQUcsRUFBRSxDQUFDO0lBQzdCLENBQUM7Ozs7O0lBRUQsNkNBQWlCOzs7O0lBQWpCLFVBQWtCLEVBQU87UUFDdkIsSUFBSSxDQUFDLFNBQVMsR0FBRyxFQUFFLENBQUM7SUFDdEIsQ0FBQzs7Ozs7SUFFRCw0Q0FBZ0I7Ozs7SUFBaEIsVUFBaUIsS0FBYztRQUM3QixJQUFJLENBQUMsUUFBUSxHQUFHLEtBQUssQ0FBQztJQUN4QixDQUFDOztnQkE5Q0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxxQkFBcUI7b0JBQy9CLHVUQUF3Qzs7aUJBRXpDOzs7OztxQkFFRSxLQUFLO2tDQUNMLEtBQUs7a0NBQ0wsS0FBSzttQ0FDTCxLQUFLO3dCQUNMLEtBQUs7OEJBQ0wsTUFBTTsyQkFDTixLQUFLOztJQW1DUix3QkFBQztDQUFBLEFBL0NELElBK0NDO1NBMUNZLGlCQUFpQjs7O0lBQzVCLCtCQUEyQjs7SUFDM0IsNENBQW9DOztJQUNwQyw0Q0FBb0M7O0lBQ3BDLDZDQUF3Qzs7SUFDeEMsa0NBQTJCOztJQUMzQix3Q0FBZ0Y7O0lBQ2hGLHFDQUEwQjs7SUFDMUIsc0NBQXlDOztJQUN6Qyw2Q0FBdUM7O0lBV3ZDLHNDQUlDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy10ZXh0YXJlYScsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3RleHRhcmVhLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi90ZXh0YXJlYS5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUZXh0YXJlYUNvbXBvbmVudCBpbXBsZW1lbnRzIENvbnRyb2xWYWx1ZUFjY2Vzc29yIHtcclxuICBASW5wdXQoKSBwdWJsaWMgaWQ6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXV0b3NpemVNYXhSb3dzID0gNTtcclxuICBASW5wdXQoKSBwdWJsaWMgYXV0b3NpemVNaW5Sb3dzID0gMjtcclxuICBASW5wdXQoKSBwdWJsaWMgdGV4dGFyZWFBdXRvc2l6ZSA9IHRydWU7XHJcbiAgQElucHV0KCkgcHVibGljIHZhbHVlID0gJyc7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyB2YWx1ZUNoYW5nZTogRXZlbnRFbWl0dGVyPHN0cmluZz4gPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBASW5wdXQoKSBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgcHVibGljIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7IH07XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyB9XHJcblxyXG4gIHB1YmxpYyBvbkNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMudmFsdWUgPSAkZXZlbnQudGFyZ2V0LnZhbHVlO1xyXG4gICAgdGhpcy52YWx1ZUNoYW5nZS5lbWl0KHRoaXMudmFsdWUpO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHRoaXMudmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIG9uQ2hhbmdlcyA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgdGhpcy52YWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy52YWx1ZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy52YWx1ZSA9IHZhbDtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25DaGFuZ2UoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyID0gZm47XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uVG91Y2hlZChmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uVG91Y2hlZCA9IGZuO1xyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZShib29sdjogYm9vbGVhbik6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IGJvb2x2O1xyXG4gIH1cclxufVxyXG4iXX0=