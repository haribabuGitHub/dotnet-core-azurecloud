/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/textinput/textinput.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
var TextinputComponent = /** @class */ (function () {
    function TextinputComponent() {
        var _this = this;
        this.allowVisibility = false;
        this.theme = 'light';
        this.disabled = false;
        this.required = false;
        this.multiline = false;
        this.invalid = false;
        this.toolTip = '';
        this.toolTipPosition = 'below';
        this.type = 'text';
        this.allowDecimalValue = false;
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.valueChange = new EventEmitter();
        this.onTouched = (/**
         * @return {?}
         */
        function () { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        function (val) { });
        this.visibleIconName = 'visibility';
        this.onChanges = (/**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            _this.value = value;
            _this.valueChange.emit(value);
            _this.onChangeRegister(value);
            _this.onChange.emit(value);
        });
        this.changeVisible = (/**
         * @return {?}
         */
        function () {
            if (_this.type === 'password') {
                _this.type = 'text';
                _this.visibleIconName = 'visibility_off';
            }
            else {
                _this.type = 'password';
                _this.visibleIconName = 'visibility';
            }
        });
        this.onClickPrefixs = (/**
         * @return {?}
         */
        function () {
            _this.onClickPrefix.emit();
        });
        this.onClickSuffixs = (/**
         * @return {?}
         */
        function () {
            _this.onClickSuffix.emit();
        });
        this.onBlurs = (/**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            if (_this.type === 'number' && _this.allowDecimalValue && value) {
                value = parseFloat(value);
            }
            _this.value = value;
            _this.valueChange.emit(value);
            _this.onChangeRegister(value);
            _this.onBlur.emit(value);
        });
    }
    /**
     * @return {?}
     */
    TextinputComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    TextinputComponent.prototype.onClickSuffixHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClickSuffix.emit($event);
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    TextinputComponent.prototype.onClickPrefixHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClickPrefix.emit($event);
    };
    /**
     * @param {?} val
     * @return {?}
     */
    TextinputComponent.prototype.writeValue = /**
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
    TextinputComponent.prototype.registerOnChange = /**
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
    TextinputComponent.prototype.registerOnTouched = /**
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
    TextinputComponent.prototype.setDisabledState = /**
     * @param {?} boolv
     * @return {?}
     */
    function (boolv) {
        this.disabled = boolv;
    };
    TextinputComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-claims-textinput',
                    template: "<dxc-input-text id=\"cl_{{id}}\" [name]=\"'cl_'+id\" [arialabelledby]=\"arialabelledby\" label=\"\"\r\n  [assistiveText]=\"assistiveText\" [suffixIconSrc]=\"suffixIconSrc\" [suffix]=\"suffix\" [prefix]=\"prefix\"\r\n  [prefixIconSrc]=\"prefixIconSrc\" [(value)]=\"value\" [size]=\"'fillParent'\" [type]=\"type\" (onChange)=\"onChanges($event)\"\r\n  (onBlur)=\"onBlurs($event)\" (onClickSuffix)=\"onClickSuffixs()\" (onClickPrefix)=\"onClickPrefixs()\" [size]=\"size\"\r\n  [required]=\"required\" [tooltip]=\"toolTip\" [tooltipposition]=\"toolTipPosition\" [disabled]=\"disabled\"\r\n  [maxLength]=\"maxLength\" [minLength]=\"minLength\" [min]=\"min\" [max]=\"max\" [allowDecimalValue]=\"allowDecimalValue\">\r\n</dxc-input-text>\r\n<dxc-claims-button *ngIf=\"allowVisibility\" [border]=\"false\" [iconname]=\"visibleIconName\"\r\n  (onclick)=\"changeVisible()\" [disabled]=\"disabled\">\r\n</dxc-claims-button>\r\n<!-- <mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n      <span\r\n        matPrefix\r\n        (click)=\"onClickPrefixHandler($event)\"\r\n        class=\"prefixElement\"\r\n        *ngIf=\"prefix && !prefixIconSrc\">\r\n        {{ prefix }}</span\r\n      >\r\n      <img\r\n        matPrefix\r\n        (click)=\"onClickPrefixHandler($event)\"\r\n        class=\"prefixElement\"\r\n        *ngIf=\"prefixIconSrc\"\r\n        src=\"{{ prefixIconSrc }}\"\r\n      />\r\n      <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n      <input\r\n        *ngIf=\"!multiline\"\r\n        matInput\r\n        #dxcSingleInput\r\n        [value]=\"renderedValue\"\r\n        (input)=\"onChanged($event)\"\r\n        (blur)=\"onBlurHandle($event)\"\r\n        (click)=\"onClickHandle($event)\"\r\n        [required]=\"required\"\r\n        [name]=\"name\"\r\n        [type]=\"type\"\r\n        [placeholder]=\"placeholder\"\r\n        />\r\n      <textarea\r\n        *ngIf=\"multiline\"\r\n        matInput\r\n        #dxcMultiInput\r\n        [value]=\"renderedValue\"\r\n        [required]=\"required\"\r\n        [name]=\"name\"\r\n        [type]=\"'text'\"\r\n        [errorStateMatcher]=\"matcher\"\r\n        (blur)=\"onBlurHandle($event)\"\r\n        (input)=\"onChanged($event)\"\r\n        (click)=\"onClickHandle($event)\"\r\n        [placeholder]=\"placeholder\"\r\n        >\r\n      </textarea>\r\n      <span\r\n        matSuffix\r\n        (click)=\"onClickSuffixHandler($event)\"\r\n        class=\"suffixElement\"\r\n        *ngIf=\"suffix && !suffixIconSrc\"\r\n        >{{ suffix }}</span\r\n      >\r\n      <img\r\n        matSuffix\r\n        (click)=\"onClickSuffixHandler($event)\"\r\n        class=\"suffixElement\"\r\n        *ngIf=\"suffixIconSrc\"\r\n        src=\"{{ suffixIconSrc }}\"\r\n      />\r\n      <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n    </mat-form-field> -->\r\n",
                    providers: [
                        {
                            provide: NG_VALUE_ACCESSOR,
                            useExisting: forwardRef((/**
                             * @return {?}
                             */
                            function () { return TextinputComponent; })),
                            multi: true
                        }
                    ],
                    styles: ["dxc-input-text::ng-deep .mat-form-field-wrapper{padding-bottom:0!important}dxc-input-text::ng-deep .mat-form-field-appearance-standard .mat-form-field-flex{padding-top:0!important}"]
                }] }
    ];
    /** @nocollapse */
    TextinputComponent.ctorParameters = function () { return []; };
    TextinputComponent.propDecorators = {
        prefix: [{ type: Input }],
        suffix: [{ type: Input }],
        prefixIconSrc: [{ type: Input }],
        suffixIconSrc: [{ type: Input }],
        allowVisibility: [{ type: Input }],
        theme: [{ type: Input }],
        disabled: [{ type: Input }],
        required: [{ type: Input }],
        multiline: [{ type: Input }],
        invalid: [{ type: Input }],
        min: [{ type: Input }],
        maxLength: [{ type: Input }],
        minLength: [{ type: Input }],
        toolTip: [{ type: Input, args: ['tooltip',] }],
        toolTipPosition: [{ type: Input, args: ['tooltipposition',] }],
        max: [{ type: Input }],
        label: [{ type: Input }],
        assistiveText: [{ type: Input }],
        name: [{ type: Input }],
        value: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        type: [{ type: Input }],
        id: [{ type: Input }],
        arialabelledby: [{ type: Input }],
        allowDecimalValue: [{ type: Input }],
        onClickSuffix: [{ type: Output }],
        onClickPrefix: [{ type: Output }],
        onChange: [{ type: Output }],
        onBlur: [{ type: Output }],
        valueChange: [{ type: Output }]
    };
    return TextinputComponent;
}());
export { TextinputComponent };
if (false) {
    /** @type {?} */
    TextinputComponent.prototype.prefix;
    /** @type {?} */
    TextinputComponent.prototype.suffix;
    /** @type {?} */
    TextinputComponent.prototype.prefixIconSrc;
    /** @type {?} */
    TextinputComponent.prototype.suffixIconSrc;
    /** @type {?} */
    TextinputComponent.prototype.allowVisibility;
    /** @type {?} */
    TextinputComponent.prototype.theme;
    /** @type {?} */
    TextinputComponent.prototype.disabled;
    /** @type {?} */
    TextinputComponent.prototype.required;
    /** @type {?} */
    TextinputComponent.prototype.multiline;
    /** @type {?} */
    TextinputComponent.prototype.invalid;
    /** @type {?} */
    TextinputComponent.prototype.min;
    /** @type {?} */
    TextinputComponent.prototype.maxLength;
    /** @type {?} */
    TextinputComponent.prototype.minLength;
    /** @type {?} */
    TextinputComponent.prototype.toolTip;
    /** @type {?} */
    TextinputComponent.prototype.toolTipPosition;
    /** @type {?} */
    TextinputComponent.prototype.max;
    /** @type {?} */
    TextinputComponent.prototype.label;
    /** @type {?} */
    TextinputComponent.prototype.assistiveText;
    /** @type {?} */
    TextinputComponent.prototype.name;
    /** @type {?} */
    TextinputComponent.prototype.value;
    /** @type {?} */
    TextinputComponent.prototype.margin;
    /** @type {?} */
    TextinputComponent.prototype.size;
    /** @type {?} */
    TextinputComponent.prototype.type;
    /** @type {?} */
    TextinputComponent.prototype.id;
    /** @type {?} */
    TextinputComponent.prototype.arialabelledby;
    /** @type {?} */
    TextinputComponent.prototype.allowDecimalValue;
    /** @type {?} */
    TextinputComponent.prototype.onClickSuffix;
    /** @type {?} */
    TextinputComponent.prototype.onClickPrefix;
    /** @type {?} */
    TextinputComponent.prototype.onChange;
    /** @type {?} */
    TextinputComponent.prototype.onBlur;
    /** @type {?} */
    TextinputComponent.prototype.valueChange;
    /** @type {?} */
    TextinputComponent.prototype.onTouched;
    /** @type {?} */
    TextinputComponent.prototype.onChangeRegister;
    /** @type {?} */
    TextinputComponent.prototype.visibleIconName;
    /** @type {?} */
    TextinputComponent.prototype.onChanges;
    /** @type {?} */
    TextinputComponent.prototype.changeVisible;
    /** @type {?} */
    TextinputComponent.prototype.onClickPrefixs;
    /** @type {?} */
    TextinputComponent.prototype.onClickSuffixs;
    /** @type {?} */
    TextinputComponent.prototype.onBlurs;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dGlucHV0LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvdGV4dGlucHV0L3RleHRpbnB1dC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFFQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzRixPQUFPLEVBQW1DLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFFcEY7SUFtREU7UUFBQSxpQkFBaUI7UUE1QkQsb0JBQWUsR0FBRyxLQUFLLENBQUM7UUFDeEIsVUFBSyxHQUFHLE9BQU8sQ0FBQztRQUNoQixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsY0FBUyxHQUFHLEtBQUssQ0FBQztRQUNsQixZQUFPLEdBQUcsS0FBSyxDQUFDO1FBSVAsWUFBTyxHQUFHLEVBQUUsQ0FBQztRQUNMLG9CQUFlLEdBQUcsT0FBTyxDQUFDO1FBUTNDLFNBQUksR0FBRyxNQUFNLENBQUM7UUFHckIsc0JBQWlCLEdBQUcsS0FBSyxDQUFDO1FBQ2xCLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0Qsa0JBQWEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMzRCxhQUFRLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDdEQsV0FBTSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3BELGdCQUFXLEdBQXlCLElBQUksWUFBWSxFQUFVLENBQUM7UUFJekUsY0FBUzs7O1FBQWUsY0FBUSxDQUFDLEVBQUM7UUFDbEMscUJBQWdCOzs7O1FBQUcsVUFBQyxHQUFHLElBQU8sQ0FBQyxFQUFDO1FBQ3ZDLG9CQUFlLEdBQUcsWUFBWSxDQUFDO1FBTS9CLGNBQVM7Ozs7UUFBRyxVQUFDLEtBQUs7WUFDaEIsS0FBSSxDQUFDLEtBQUssR0FBRyxLQUFLLENBQUM7WUFDbkIsS0FBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7WUFDN0IsS0FBSSxDQUFDLGdCQUFnQixDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQzdCLEtBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzVCLENBQUMsRUFBQTtRQUdELGtCQUFhOzs7UUFBRztZQUNkLElBQUksS0FBSSxDQUFDLElBQUksS0FBSyxVQUFVLEVBQUU7Z0JBQzVCLEtBQUksQ0FBQyxJQUFJLEdBQUcsTUFBTSxDQUFDO2dCQUNuQixLQUFJLENBQUMsZUFBZSxHQUFHLGdCQUFnQixDQUFDO2FBQ3pDO2lCQUFNO2dCQUNMLEtBQUksQ0FBQyxJQUFJLEdBQUcsVUFBVSxDQUFDO2dCQUN2QixLQUFJLENBQUMsZUFBZSxHQUFHLFlBQVksQ0FBQzthQUNyQztRQUNILENBQUMsRUFBQTtRQUVELG1CQUFjOzs7UUFBRztZQUNmLEtBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxFQUFFLENBQUM7UUFDNUIsQ0FBQyxFQUFBO1FBRUQsbUJBQWM7OztRQUFHO1lBQ2YsS0FBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLEVBQUUsQ0FBQztRQUM1QixDQUFDLEVBQUE7UUFXRCxZQUFPOzs7O1FBQUcsVUFBQyxLQUFLO1lBQ2QsSUFBSSxLQUFJLENBQUMsSUFBSSxLQUFLLFFBQVEsSUFBSSxLQUFJLENBQUMsaUJBQWlCLElBQUksS0FBSyxFQUFFO2dCQUM3RCxLQUFLLEdBQUcsVUFBVSxDQUFDLEtBQUssQ0FBQyxDQUFDO2FBQzNCO1lBQ0QsS0FBSSxDQUFDLEtBQUssR0FBRyxLQUFLLENBQUM7WUFDbkIsS0FBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7WUFDN0IsS0FBSSxDQUFDLGdCQUFnQixDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQzdCLEtBQUksQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQzFCLENBQUMsRUFBQTtJQXJEZSxDQUFDOzs7O0lBT2pCLHFDQUFROzs7SUFBUjtJQUNBLENBQUM7Ozs7O0lBNkJNLGlEQUFvQjs7OztJQUEzQixVQUE0QixNQUFNO1FBQ2hDLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQ2xDLENBQUM7Ozs7O0lBRU0saURBQW9COzs7O0lBQTNCLFVBQTRCLE1BQU07UUFDaEMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDbEMsQ0FBQzs7Ozs7SUFjRCx1Q0FBVTs7OztJQUFWLFVBQVcsR0FBUTtRQUNqQixJQUFJLENBQUMsS0FBSyxHQUFHLEdBQUcsQ0FBQztJQUNuQixDQUFDOzs7OztJQUVELDZDQUFnQjs7OztJQUFoQixVQUFpQixFQUFPO1FBQ3RCLElBQUksQ0FBQyxnQkFBZ0IsR0FBRyxFQUFFLENBQUM7SUFDN0IsQ0FBQzs7Ozs7SUFFRCw4Q0FBaUI7Ozs7SUFBakIsVUFBa0IsRUFBTztRQUN2QixJQUFJLENBQUMsU0FBUyxHQUFHLEVBQUUsQ0FBQztJQUN0QixDQUFDOzs7OztJQUVELDZDQUFnQjs7OztJQUFoQixVQUFpQixLQUFjO1FBQzdCLElBQUksQ0FBQyxRQUFRLEdBQUcsS0FBSyxDQUFDO0lBQ3hCLENBQUM7O2dCQTFIRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLHNCQUFzQjtvQkFDaEMsbzBGQUF5QztvQkFFekMsU0FBUyxFQUFFO3dCQUNUOzRCQUNFLE9BQU8sRUFBRSxpQkFBaUI7NEJBQzFCLFdBQVcsRUFBRSxVQUFVOzs7NEJBQUMsY0FBTSxPQUFBLGtCQUFrQixFQUFsQixDQUFrQixFQUFDOzRCQUNqRCxLQUFLLEVBQUUsSUFBSTt5QkFDWjtxQkFDRjs7aUJBQ0Y7Ozs7O3lCQVFFLEtBQUs7eUJBQ0wsS0FBSztnQ0FDTCxLQUFLO2dDQUNMLEtBQUs7a0NBQ0wsS0FBSzt3QkFDTCxLQUFLOzJCQUNMLEtBQUs7MkJBQ0wsS0FBSzs0QkFDTCxLQUFLOzBCQUNMLEtBQUs7c0JBQ0wsS0FBSzs0QkFDTCxLQUFLOzRCQUNMLEtBQUs7MEJBQ0wsS0FBSyxTQUFDLFNBQVM7a0NBQ2YsS0FBSyxTQUFDLGlCQUFpQjtzQkFDdkIsS0FBSzt3QkFDTCxLQUFLO2dDQUNMLEtBQUs7dUJBQ0wsS0FBSzt3QkFDTCxLQUFLO3lCQUNMLEtBQUs7dUJBQ0wsS0FBSzt1QkFDTCxLQUFLO3FCQUNMLEtBQUs7aUNBQ0wsS0FBSztvQ0FDTCxLQUFLO2dDQUNMLE1BQU07Z0NBQ04sTUFBTTsyQkFDTixNQUFNO3lCQUNOLE1BQU07OEJBQ04sTUFBTTs7SUEwRVQseUJBQUM7Q0FBQSxBQTNIRCxJQTJIQztTQS9HWSxrQkFBa0I7OztJQU83QixvQ0FBK0I7O0lBQy9CLG9DQUErQjs7SUFDL0IsMkNBQXNDOztJQUN0QywyQ0FBc0M7O0lBQ3RDLDZDQUF3Qzs7SUFDeEMsbUNBQWdDOztJQUNoQyxzQ0FBaUM7O0lBQ2pDLHNDQUFpQzs7SUFDakMsdUNBQWtDOztJQUNsQyxxQ0FBZ0M7O0lBQ2hDLGlDQUE0Qjs7SUFDNUIsdUNBQWtDOztJQUNsQyx1Q0FBa0M7O0lBQ2xDLHFDQUFzQzs7SUFDdEMsNkNBQTJEOztJQUMzRCxpQ0FBNEI7O0lBQzVCLG1DQUE4Qjs7SUFDOUIsMkNBQXNDOztJQUN0QyxrQ0FBNkI7O0lBQzdCLG1DQUE4Qjs7SUFDOUIsb0NBQTRCOztJQUM1QixrQ0FBNkI7O0lBQzdCLGtDQUE4Qjs7SUFDOUIsZ0NBQW9COztJQUNwQiw0Q0FBZ0M7O0lBQ2hDLCtDQUFtQzs7SUFDbkMsMkNBQTRFOztJQUM1RSwyQ0FBNEU7O0lBQzVFLHNDQUF1RTs7SUFDdkUsb0NBQXFFOztJQUNyRSx5Q0FBZ0Y7O0lBSWhGLHVDQUF5Qzs7SUFDekMsOENBQXVDOztJQUN2Qyw2Q0FBK0I7O0lBTS9CLHVDQUtDOztJQUdELDJDQVFDOztJQUVELDRDQUVDOztJQUVELDRDQUVDOztJQVdELHFDQVFDIiwic291cmNlc0NvbnRlbnQiOlsiXHJcbmltcG9ydCB7IEZvcm1Db250cm9sLCBWYWxpZGF0b3JzIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5pbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBmb3J3YXJkUmVmIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEZvcm1Hcm91cCwgQ29udHJvbFZhbHVlQWNjZXNzb3IsIE5HX1ZBTFVFX0FDQ0VTU09SIH0gZnJvbSAnQGFuZ3VsYXIvZm9ybXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtY2xhaW1zLXRleHRpbnB1dCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3RleHRpbnB1dC5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vdGV4dGlucHV0LmNvbXBvbmVudC5zY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbXHJcbiAgICB7XHJcbiAgICAgIHByb3ZpZGU6IE5HX1ZBTFVFX0FDQ0VTU09SLFxyXG4gICAgICB1c2VFeGlzdGluZzogZm9yd2FyZFJlZigoKSA9PiBUZXh0aW5wdXRDb21wb25lbnQpLFxyXG4gICAgICBtdWx0aTogdHJ1ZVxyXG4gICAgfVxyXG4gIF1cclxufSlcclxuZXhwb3J0IGNsYXNzIFRleHRpbnB1dENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCwgQ29udHJvbFZhbHVlQWNjZXNzb3Ige1xyXG4gIC8vIHB1YmxpYyB0ZXh0Ym94Rm9ybTogRm9ybUdyb3VwID0gbmV3IEZvcm1Hcm91cCh7XHJcbiAgLy8gICB0ZXh0Ym94Y3RybDogbmV3IEZvcm1Db250cm9sKCcnLCBbVmFsaWRhdG9ycy5yZXF1aXJlZF0pXHJcbiAgLy8gfSk7XHJcblxyXG4gIC8vIEBJbnB1dCgpIHBhcmVudDogRm9ybUdyb3VwO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgcHJlZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHN1ZmZpeDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXhJY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHN1ZmZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYWxsb3dWaXNpYmlsaXR5ID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIHRoZW1lID0gJ2xpZ2h0JztcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgcmVxdWlyZWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbXVsdGlsaW5lID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIGludmFsaWQgPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbWluOiBudW1iZXI7XHJcbiAgQElucHV0KCkgcHVibGljIG1heExlbmd0aDogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtaW5MZW5ndGg6IG51bWJlcjtcclxuICBASW5wdXQoJ3Rvb2x0aXAnKSBwdWJsaWMgdG9vbFRpcCA9ICcnO1xyXG4gIEBJbnB1dCgndG9vbHRpcHBvc2l0aW9uJykgcHVibGljIHRvb2xUaXBQb3NpdGlvbiA9ICdiZWxvdyc7XHJcbiAgQElucHV0KCkgcHVibGljIG1heDogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgdmFsdWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcHVibGljIHNpemU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgdHlwZSA9ICd0ZXh0JztcclxuICBASW5wdXQoKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGFyaWFsYWJlbGxlZGJ5OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgYWxsb3dEZWNpbWFsVmFsdWUgPSBmYWxzZTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tTdWZmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNsaWNrUHJlZml4OiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkJsdXI6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyB2YWx1ZUNoYW5nZTogRXZlbnRFbWl0dGVyPHN0cmluZz4gPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IH1cclxuXHJcbiAgcHVibGljIG9uVG91Y2hlZDogKCkgPT4gdm9pZCA9ICgpID0+IHsgfTtcclxuICBwdWJsaWMgb25DaGFuZ2VSZWdpc3RlciA9ICh2YWwpID0+IHsgfTtcclxuICB2aXNpYmxlSWNvbk5hbWUgPSAndmlzaWJpbGl0eSc7XHJcblxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICB9XHJcblxyXG4gIG9uQ2hhbmdlcyA9ICh2YWx1ZSkgPT4ge1xyXG4gICAgdGhpcy52YWx1ZSA9IHZhbHVlO1xyXG4gICAgdGhpcy52YWx1ZUNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih2YWx1ZSk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG4gIGNoYW5nZVZpc2libGUgPSAoKSA9PiB7XHJcbiAgICBpZiAodGhpcy50eXBlID09PSAncGFzc3dvcmQnKSB7XHJcbiAgICAgIHRoaXMudHlwZSA9ICd0ZXh0JztcclxuICAgICAgdGhpcy52aXNpYmxlSWNvbk5hbWUgPSAndmlzaWJpbGl0eV9vZmYnO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy50eXBlID0gJ3Bhc3N3b3JkJztcclxuICAgICAgdGhpcy52aXNpYmxlSWNvbk5hbWUgPSAndmlzaWJpbGl0eSc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvbkNsaWNrUHJlZml4cyA9ICgpID0+IHtcclxuICAgIHRoaXMub25DbGlja1ByZWZpeC5lbWl0KCk7XHJcbiAgfVxyXG5cclxuICBvbkNsaWNrU3VmZml4cyA9ICgpID0+IHtcclxuICAgIHRoaXMub25DbGlja1N1ZmZpeC5lbWl0KCk7XHJcbiAgfVxyXG5cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tTdWZmaXhIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrU3VmZml4LmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrUHJlZml4SGFuZGxlcigkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGlja1ByZWZpeC5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBvbkJsdXJzID0gKHZhbHVlKSA9PiB7XHJcbiAgICBpZiAodGhpcy50eXBlID09PSAnbnVtYmVyJyAmJiB0aGlzLmFsbG93RGVjaW1hbFZhbHVlICYmIHZhbHVlKSB7XHJcbiAgICAgIHZhbHVlID0gcGFyc2VGbG9hdCh2YWx1ZSk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnZhbHVlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHZhbHVlKTtcclxuICAgIHRoaXMub25CbHVyLmVtaXQodmFsdWUpO1xyXG4gIH1cclxuXHJcblxyXG5cclxuICB3cml0ZVZhbHVlKHZhbDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLnZhbHVlID0gdmFsO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPbkNoYW5nZShmbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIgPSBmbjtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyT25Ub3VjaGVkKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25Ub3VjaGVkID0gZm47XHJcbiAgfVxyXG5cclxuICBzZXREaXNhYmxlZFN0YXRlKGJvb2x2OiBib29sZWFuKTogdm9pZCB7XHJcbiAgICB0aGlzLmRpc2FibGVkID0gYm9vbHY7XHJcbiAgfVxyXG59XHJcbiJdfQ==