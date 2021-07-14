/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/radio/radio.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
var RadioComponent = /** @class */ (function () {
    function RadioComponent() {
        var _this = this;
        this.registerOnChangeFn = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { });
        this.registerOnTouchFn = (/**
         * @return {?}
         */
        function () { });
        this.onCheckedChange = (/**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            _this.registerOnChangeFn(value);
            _this.onChange.emit(value);
        });
        this.onChange = new EventEmitter();
    }
    /**
     * @return {?}
     */
    RadioComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedChecked = this.checked;
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    RadioComponent.prototype.onValueChange = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onChange.emit($event.source.checked);
        if (this.checked === undefined || this.checked === null) {
            this.renderedChecked = $event.source.checked;
        }
        else {
            $event.source.checked = this.renderedChecked;
            $event.source._inputElement.nativeElement.checked = this.renderedChecked;
        }
        this.onCheckedChange(this.renderedChecked);
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    RadioComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
        this.renderedChecked = this.checked;
    };
    /**
     * @param {?} val
     * @return {?}
     */
    RadioComponent.prototype.writeValue = /**
     * @param {?} val
     * @return {?}
     */
    function (val) {
        this.checked = val;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    RadioComponent.prototype.registerOnChange = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.registerOnChangeFn = fn;
    };
    /**
     * @param {?} fn
     * @return {?}
     */
    RadioComponent.prototype.registerOnTouched = /**
     * @param {?} fn
     * @return {?}
     */
    function (fn) {
        this.registerOnTouchFn = fn;
    };
    /**
     * @param {?} boolV
     * @return {?}
     */
    RadioComponent.prototype.setDisabledState = /**
     * @param {?} boolV
     * @return {?}
     */
    function (boolV) {
        this.disabled = boolV;
    };
    RadioComponent.decorators = [
        { type: Component, args: [{
                    selector: 'assureclaims-common-radio',
                    template: "<!-- <dxc-radio [label]=\"label\" [required]=\"required\" [(checked)]=\"checked\"\r\n(checkedChange)=\"onCheckedChange($event)\" [size]=\"size\">\r\n</dxc-radio> -->\r\n<mat-radio-button\r\n[labelPosition]=\"labelPosition ? labelPosition :  'after'\" [disabled]=\"disabled\" [name]=\"name\"\r\n  [required]=\"required\" (change)=\"onValueChange($event)\" [disableRipple]=\"disableRipple\"\r\n   [checked]=\"checked\"\r\n  [value]=\"value\">\r\n  <span *ngIf=\"label\" [ngClass]=\"labelPosition === 'before' ? 'label-before' : 'label-after'\">\r\n    <span *ngIf=\"required\" class=\"mat-radio-required\">*</span>\r\n    <span>{{label}}</span>\r\n  </span>\r\n</mat-radio-button>\r\n",
                    providers: [{
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return RadioComponent; })),
                            multi: true
                        }],
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    RadioComponent.ctorParameters = function () { return []; };
    RadioComponent.propDecorators = {
        checked: [{ type: Input }],
        theme: [{ type: Input }],
        disableRipple: [{ type: Input }],
        disabled: [{ type: Input }],
        label: [{ type: Input }],
        name: [{ type: Input }],
        required: [{ type: Input }],
        labelPosition: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        value: [{ type: Input }],
        onChange: [{ type: Output }]
    };
    return RadioComponent;
}());
export { RadioComponent };
if (false) {
    /** @type {?} */
    RadioComponent.prototype.checked;
    /** @type {?} */
    RadioComponent.prototype.theme;
    /** @type {?} */
    RadioComponent.prototype.disableRipple;
    /** @type {?} */
    RadioComponent.prototype.disabled;
    /** @type {?} */
    RadioComponent.prototype.label;
    /** @type {?} */
    RadioComponent.prototype.name;
    /** @type {?} */
    RadioComponent.prototype.required;
    /** @type {?} */
    RadioComponent.prototype.labelPosition;
    /** @type {?} */
    RadioComponent.prototype.margin;
    /** @type {?} */
    RadioComponent.prototype.size;
    /** @type {?} */
    RadioComponent.prototype.value;
    /** @type {?} */
    RadioComponent.prototype.onChange;
    /** @type {?} */
    RadioComponent.prototype.renderedChecked;
    /** @type {?} */
    RadioComponent.prototype.registerOnChangeFn;
    /** @type {?} */
    RadioComponent.prototype.registerOnTouchFn;
    /** @type {?} */
    RadioComponent.prototype.onCheckedChange;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicmFkaW8uY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vYXNzdXJlY2xhaW1zLWNvbW1vbi8iLCJzb3VyY2VzIjpbImxpYi9jb21wb25lbnRzL3JhZGlvL3JhZGlvLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUMxRyxPQUFPLEVBQXdCLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFFekU7SUEwQkU7UUFBQSxpQkFFQztRQUNELHVCQUFrQjs7OztRQUFHLFVBQUMsR0FBRyxJQUFPLENBQUMsRUFBQztRQUNsQyxzQkFBaUI7OztRQUFHLGNBQVEsQ0FBQyxFQUFDO1FBTTlCLG9CQUFlOzs7O1FBQUcsVUFBQyxLQUFLO1lBQ3RCLEtBQUksQ0FBQyxrQkFBa0IsQ0FBQyxLQUFLLENBQUMsQ0FBQztZQUMvQixLQUFJLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUM1QixDQUFDLEVBQUE7UUFaQyxJQUFJLENBQUMsUUFBUSxHQUFHLElBQUksWUFBWSxFQUFFLENBQUM7SUFDckMsQ0FBQzs7OztJQUlELGlDQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyxlQUFlLEdBQUcsSUFBSSxDQUFDLE9BQU8sQ0FBQztJQUN0QyxDQUFDOzs7OztJQU9ELHNDQUFhOzs7O0lBQWIsVUFBYyxNQUFXO1FBQ3ZCLElBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLENBQUM7UUFFMUMsSUFBSSxJQUFJLENBQUMsT0FBTyxLQUFLLFNBQVMsSUFBSSxJQUFJLENBQUMsT0FBTyxLQUFLLElBQUksRUFBRTtZQUN2RCxJQUFJLENBQUMsZUFBZSxHQUFHLE1BQU0sQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDO1NBQzlDO2FBQU07WUFDTCxNQUFNLENBQUMsTUFBTSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDO1lBQzdDLE1BQU0sQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLGFBQWEsQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQztTQUMxRTtRQUNELElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGVBQWUsQ0FBQyxDQUFDO0lBQzdDLENBQUM7Ozs7O0lBRU0sb0NBQVc7Ozs7SUFBbEIsVUFBbUIsT0FBc0I7UUFDdkMsSUFBSSxDQUFDLGVBQWUsR0FBRyxJQUFJLENBQUMsT0FBTyxDQUFDO0lBQ3RDLENBQUM7Ozs7O0lBR0QsbUNBQVU7Ozs7SUFBVixVQUFXLEdBQVE7UUFDakIsSUFBSSxDQUFDLE9BQU8sR0FBRyxHQUFHLENBQUM7SUFDckIsQ0FBQzs7Ozs7SUFFRCx5Q0FBZ0I7Ozs7SUFBaEIsVUFBaUIsRUFBTztRQUN0QixJQUFJLENBQUMsa0JBQWtCLEdBQUcsRUFBRSxDQUFDO0lBQy9CLENBQUM7Ozs7O0lBRUQsMENBQWlCOzs7O0lBQWpCLFVBQWtCLEVBQU87UUFDdkIsSUFBSSxDQUFDLGlCQUFpQixHQUFHLEVBQUUsQ0FBQztJQUM5QixDQUFDOzs7OztJQUVELHlDQUFnQjs7OztJQUFoQixVQUFpQixLQUFLO1FBQ3BCLElBQUksQ0FBQyxRQUFRLEdBQUcsS0FBSyxDQUFDO0lBQ3hCLENBQUM7O2dCQXhFRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLDJCQUEyQjtvQkFDckMsc3JCQUFxQztvQkFFckMsU0FBUyxFQUFFLENBQUM7NEJBQ1YsT0FBTyxFQUFFLGlCQUFpQjs0QkFDMUIsV0FBVyxFQUFFLFVBQVU7Ozs0QkFBQyxjQUFNLE9BQUEsY0FBYyxFQUFkLENBQWMsRUFBQzs0QkFDN0MsS0FBSyxFQUFFLElBQUk7eUJBQ1osQ0FBQzs7aUJBQ0g7Ozs7OzBCQUVFLEtBQUs7d0JBQ0wsS0FBSztnQ0FDTCxLQUFLOzJCQUNMLEtBQUs7d0JBQ0wsS0FBSzt1QkFDTCxLQUFLOzJCQUNMLEtBQUs7Z0NBQ0wsS0FBSzt5QkFDTCxLQUFLO3VCQUNMLEtBQUs7d0JBQ0wsS0FBSzsyQkFFTCxNQUFNOztJQWtEVCxxQkFBQztDQUFBLEFBekVELElBeUVDO1NBL0RZLGNBQWM7OztJQUN6QixpQ0FBMEI7O0lBQzFCLCtCQUF1Qjs7SUFDdkIsdUNBQWdDOztJQUNoQyxrQ0FBb0M7O0lBQ3BDLCtCQUF1Qjs7SUFDdkIsOEJBQXNCOztJQUN0QixrQ0FBb0M7O0lBQ3BDLHVDQUErQjs7SUFDL0IsZ0NBQXdCOztJQUN4Qiw4QkFBc0I7O0lBQ3RCLCtCQUF1Qjs7SUFFdkIsa0NBQXNDOztJQUN0Qyx5Q0FBeUI7O0lBS3pCLDRDQUFrQzs7SUFDbEMsMkNBQThCOztJQU05Qix5Q0FHQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdhc3N1cmVjbGFpbXMtY29tbW9uLXJhZGlvJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vcmFkaW8uY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL3JhZGlvLmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbe1xyXG4gICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBSYWRpb0NvbXBvbmVudCksXHJcbiAgICBtdWx0aTogdHJ1ZVxyXG4gIH1dXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBSYWRpb0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIEBJbnB1dCgpIGNoZWNrZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuIHwgc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuIHwgc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IHN0cmluZztcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdmFsdWU6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PjtcclxuICByZW5kZXJlZENoZWNrZWQ6IGJvb2xlYW47XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkge1xyXG4gICAgdGhpcy5vbkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXIoKTtcclxuICB9XHJcbiAgcmVnaXN0ZXJPbkNoYW5nZUZuID0gKHZhbCkgPT4geyB9O1xyXG4gIHJlZ2lzdGVyT25Ub3VjaEZuID0gKCkgPT4geyB9O1xyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMucmVuZGVyZWRDaGVja2VkID0gdGhpcy5jaGVja2VkO1xyXG4gIH1cclxuXHJcbiAgb25DaGVja2VkQ2hhbmdlID0gKHZhbHVlKSA9PiB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbih2YWx1ZSk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgb25WYWx1ZUNoYW5nZSgkZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KCRldmVudC5zb3VyY2UuY2hlY2tlZCk7XHJcblxyXG4gICAgaWYgKHRoaXMuY2hlY2tlZCA9PT0gdW5kZWZpbmVkIHx8IHRoaXMuY2hlY2tlZCA9PT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkQ2hlY2tlZCA9ICRldmVudC5zb3VyY2UuY2hlY2tlZDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgICRldmVudC5zb3VyY2UuY2hlY2tlZCA9IHRoaXMucmVuZGVyZWRDaGVja2VkO1xyXG4gICAgICAkZXZlbnQuc291cmNlLl9pbnB1dEVsZW1lbnQubmF0aXZlRWxlbWVudC5jaGVja2VkID0gdGhpcy5yZW5kZXJlZENoZWNrZWQ7XHJcbiAgICB9XHJcbiAgICB0aGlzLm9uQ2hlY2tlZENoYW5nZSh0aGlzLnJlbmRlcmVkQ2hlY2tlZCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgdGhpcy5yZW5kZXJlZENoZWNrZWQgPSB0aGlzLmNoZWNrZWQ7XHJcbiAgfVxyXG5cclxuXHJcbiAgd3JpdGVWYWx1ZSh2YWw6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5jaGVja2VkID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnJlZ2lzdGVyT25DaGFuZ2VGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5yZWdpc3Rlck9uVG91Y2hGbiA9IGZuO1xyXG4gIH1cclxuXHJcbiAgc2V0RGlzYWJsZWRTdGF0ZShib29sVik6IHZvaWQge1xyXG4gICAgdGhpcy5kaXNhYmxlZCA9IGJvb2xWO1xyXG4gIH1cclxufVxyXG4iXX0=