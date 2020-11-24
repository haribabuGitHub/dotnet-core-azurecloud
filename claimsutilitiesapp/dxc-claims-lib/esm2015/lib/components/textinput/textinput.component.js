/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/textinput/textinput.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
export class TextinputComponent {
    constructor() {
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
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
        this.visibleIconName = 'visibility';
        this.onChanges = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            this.value = value;
            this.valueChange.emit(value);
            this.onChangeRegister(value);
            this.onChange.emit(value);
        });
        this.changeVisible = (/**
         * @return {?}
         */
        () => {
            if (this.type === 'password') {
                this.type = 'text';
                this.visibleIconName = 'visibility_off';
            }
            else {
                this.type = 'password';
                this.visibleIconName = 'visibility';
            }
        });
        this.onClickPrefixs = (/**
         * @return {?}
         */
        () => {
            this.onClickPrefix.emit();
        });
        this.onClickSuffixs = (/**
         * @return {?}
         */
        () => {
            this.onClickSuffix.emit();
        });
        this.onBlurs = (/**
         * @param {?} value
         * @return {?}
         */
        (value) => {
            if (this.type === 'number' && this.allowDecimalValue) {
                value = parseFloat(value);
            }
            this.value = value;
            this.valueChange.emit(value);
            this.onChangeRegister(value);
            this.onBlur.emit(value);
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickSuffixHandler($event) {
        this.onClickSuffix.emit($event);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickPrefixHandler($event) {
        this.onClickPrefix.emit($event);
    }
    /**
     * @param {?} val
     * @return {?}
     */
    writeValue(val) {
        this.value = val;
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
     * @param {?} boolv
     * @return {?}
     */
    setDisabledState(boolv) {
        this.disabled = boolv;
    }
}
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
                        () => TextinputComponent)),
                        multi: true
                    }
                ],
                styles: ["dxc-input-text::ng-deep .mat-form-field-wrapper{padding-bottom:0!important}dxc-input-text::ng-deep .mat-form-field-appearance-standard .mat-form-field-flex{padding-top:0!important}"]
            }] }
];
/** @nocollapse */
TextinputComponent.ctorParameters = () => [];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dGlucHV0LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL2NvbXBvbmVudHMvdGV4dGlucHV0L3RleHRpbnB1dC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFFQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLFVBQVUsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUMzRixPQUFPLEVBQW1DLGlCQUFpQixFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFjcEYsTUFBTSxPQUFPLGtCQUFrQjtJQXVDN0I7UUE1QmdCLG9CQUFlLEdBQUcsS0FBSyxDQUFDO1FBQ3hCLFVBQUssR0FBRyxPQUFPLENBQUM7UUFDaEIsYUFBUSxHQUFHLEtBQUssQ0FBQztRQUNqQixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLGNBQVMsR0FBRyxLQUFLLENBQUM7UUFDbEIsWUFBTyxHQUFHLEtBQUssQ0FBQztRQUlQLFlBQU8sR0FBRyxFQUFFLENBQUM7UUFDTCxvQkFBZSxHQUFHLE9BQU8sQ0FBQztRQVEzQyxTQUFJLEdBQUcsTUFBTSxDQUFDO1FBR3JCLHNCQUFpQixHQUFHLEtBQUssQ0FBQztRQUNsQixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsYUFBUSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3RELFdBQU0sR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUNwRCxnQkFBVyxHQUF5QixJQUFJLFlBQVksRUFBVSxDQUFDO1FBSXpFLGNBQVM7OztRQUFlLEdBQUcsRUFBRSxHQUFHLENBQUMsRUFBQztRQUNsQyxxQkFBZ0I7Ozs7UUFBRyxDQUFDLEdBQUcsRUFBRSxFQUFFLEdBQUcsQ0FBQyxFQUFDO1FBQ3ZDLG9CQUFlLEdBQUcsWUFBWSxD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O3dCQUNMLEtBQUs7c0JBQ0wsS0FBSztrQkFDTCxLQUFLO3dCQUNMLEtBQUs7d0JBQ0wsS0FBSztzQkFDTCxLQUFLLFNBQUMsU0FBUzs4QkFDZixLQUFLLFNBQUMsaUJBQWlCO2tCQUN2QixLQUFLO29CQUNMLEtBQUs7NEJBQ0wsS0FBSzttQkFDTCxLQUFLO29CQUNMLEtBQUs7cUJBQ0wsS0FBSzttQkFDTCxLQUFLO21CQUNMLEtBQUs7aUJBQ0wsS0FBSzs2QkFDTCxLQUFLO2dDQUNMLEtBQUs7NEJBQ0wsTUFBTTs0QkFDTixNQUFNO3VCQUNOLE1BQU07cUJBQ04sTUFBTTswQkFDTixNQUFNOzs7O0lBOUJQLG9DQUErQjs7SUFDL0Isb0NBQStCOztJQUMvQiwyQ0FBc0M7O0lBQ3RDLDJDQUFzQzs7SUFDdEMsNkNBQXdDOztJQUN4QyxtQ0FBZ0M7O0lBQ2hDLHNDQUFpQzs7SUFDakMsc0NBQWlDOztJQUNqQyx1Q0FBa0M7O0lBQ2xDLHFDQUFnQzs7SUFDaEMsaUNBQTRCOztJQUM1Qix1Q0FBa0M7O0lBQ2xDLHVDQUFrQzs7SUFDbEMscUNBQXNDOztJQUN0Qyw2Q0FBMkQ7O0lBQzNELGlDQUE0Qjs7SUFDNUIsbUNBQThCOztJQUM5QiwyQ0FBc0M7O0lBQ3RDLGtDQUE2Qjs7SUFDN0IsbUNBQThCOztJQUM5QixvQ0FBNEI7O0lBQzVCLGtDQUE2Qjs7SUFDN0Isa0NBQThCOztJQUM5QixnQ0FBb0I7O0lBQ3BCLDRDQUFnQzs7SUFDaEMsK0NBQW1DOztJQUNuQywyQ0FBNEU7O0lBQzVFLDJDQUE0RTs7SUFDNUUsc0NBQXVFOztJQUN2RSxvQ0FBcUU7O0lBQ3JFLHlDQUFnRjs7SUFJaEYsdUNBQXlDOztJQUN6Qyw4Q0FBdUM7O0lBQ3ZDLDZDQUErQjs7SUFNL0IsdUNBS0M7O0lBR0QsMkNBUUM7O0lBRUQsNENBRUM7O0lBRUQsNENBRUM7O0lBV0QscUNBUUMiLCJzb3VyY2VzQ29udGVudCI6WyJcclxuaW1wb3J0IHsgRm9ybUNvbnRyb2wsIFZhbGlkYXRvcnMgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRm9ybUdyb3VwLCBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy1jbGFpbXMtdGV4dGlucHV0JyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdGV4dGlucHV0LmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi90ZXh0aW5wdXQuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFtcclxuICAgIHtcclxuICAgICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFRleHRpbnB1dENvbXBvbmVudCksXHJcbiAgICAgIG11bHRpOiB0cnVlXHJcbiAgICB9XHJcbiAgXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVGV4dGlucHV0Q29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgLy8gcHVibGljIHRleHRib3hGb3JtOiBGb3JtR3JvdXAgPSBuZXcgRm9ybUdyb3VwKHtcclxuICAvLyAgIHRleHRib3hjdHJsOiBuZXcgRm9ybUNvbnRyb2woJycsIFtWYWxpZGF0b3JzLnJlcXVpcmVkXSlcclxuICAvLyB9KTtcclxuXHJcbiAgLy8gQElucHV0KCkgcGFyZW50OiBGb3JtR3JvdXA7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXg6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHByZWZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4SWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhbGxvd1Zpc2liaWxpdHkgPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgdGhlbWUgPSAnbGlnaHQnO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyByZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtdWx0aWxpbmUgPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgaW52YWxpZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtaW46IG51bWJlcjtcclxuICBASW5wdXQoKSBwdWJsaWMgbWF4TGVuZ3RoOiBudW1iZXI7XHJcbiAgQElucHV0KCkgcHVibGljIG1pbkxlbmd0aDogbnVtYmVyO1xyXG4gIEBJbnB1dCgndG9vbHRpcCcpIHB1YmxpYyB0b29sVGlwID0gJyc7XHJcbiAgQElucHV0KCd0b29sdGlwcG9zaXRpb24nKSBwdWJsaWMgdG9vbFRpcFBvc2l0aW9uID0gJ2JlbG93JztcclxuICBASW5wdXQoKSBwdWJsaWMgbWF4OiBudW1iZXI7XHJcbiAgQElucHV0KCkgcHVibGljIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyB2YWx1ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgc2l6ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyB0eXBlID0gJ3RleHQnO1xyXG4gIEBJbnB1dCgpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgYXJpYWxhYmVsbGVkYnk6IHN0cmluZztcclxuICBASW5wdXQoKSBhbGxvd0RlY2ltYWxWYWx1ZSA9IGZhbHNlO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGlja1N1ZmZpeDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tQcmVmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQmx1cjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIHZhbHVlQ2hhbmdlOiBFdmVudEVtaXR0ZXI8c3RyaW5nPiA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xyXG4gIHB1YmxpYyBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9O1xyXG4gIHZpc2libGVJY29uTmFtZSA9ICd2aXNpYmlsaXR5JztcclxuXHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gIH1cclxuXHJcbiAgb25DaGFuZ2VzID0gKHZhbHVlKSA9PiB7XHJcbiAgICB0aGlzLnZhbHVlID0gdmFsdWU7XHJcbiAgICB0aGlzLnZhbHVlQ2hhbmdlLmVtaXQodmFsdWUpO1xyXG4gICAgdGhpcy5vbkNoYW5nZVJlZ2lzdGVyKHZhbHVlKTtcclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcbiAgY2hhbmdlVmlzaWJsZSA9ICgpID0+IHtcclxuICAgIGlmICh0aGlzLnR5cGUgPT09ICdwYXNzd29yZCcpIHtcclxuICAgICAgdGhpcy50eXBlID0gJ3RleHQnO1xyXG4gICAgICB0aGlzLnZpc2libGVJY29uTmFtZSA9ICd2aXNpYmlsaXR5X29mZic7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnR5cGUgPSAncGFzc3dvcmQnO1xyXG4gICAgICB0aGlzLnZpc2libGVJY29uTmFtZSA9ICd2aXNpYmlsaXR5JztcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG9uQ2xpY2tQcmVmaXhzID0gKCkgPT4ge1xyXG4gICAgdGhpcy5vbkNsaWNrUHJlZml4LmVtaXQoKTtcclxuICB9XHJcblxyXG4gIG9uQ2xpY2tTdWZmaXhzID0gKCkgPT4ge1xyXG4gICAgdGhpcy5vbkNsaWNrU3VmZml4LmVtaXQoKTtcclxuICB9XHJcblxyXG5cclxuICBwdWJsaWMgb25DbGlja1N1ZmZpeEhhbmRsZXIoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2tTdWZmaXguZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tQcmVmaXhIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrUHJlZml4LmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIG9uQmx1cnMgPSAodmFsdWUpID0+IHtcclxuICAgIGlmICh0aGlzLnR5cGUgPT09ICdudW1iZXInICYmIHRoaXMuYWxsb3dEZWNpbWFsVmFsdWUpIHtcclxuICAgICAgdmFsdWUgPSBwYXJzZUZsb2F0KHZhbHVlKTtcclxuICAgIH1cclxuICAgIHRoaXMudmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMudmFsdWVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodmFsdWUpO1xyXG4gICAgdGhpcy5vbkJsdXIuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMudmFsdWUgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUoYm9vbHY6IGJvb2xlYW4pOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSBib29sdjtcclxuICB9XHJcbn1cclxuIl19