/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/textinput/textinput.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { NG_VALUE_ACCESSOR } from '@angular/forms';
export class TextinputComponent {
    constructor() {
        this.theme = 'light';
        this.disabled = false;
        this.required = false;
        this.multiline = false;
        this.invalid = false;
        this.type = 'text';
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
                selector: 'assureclaims-common-textinput',
                template: "<dxc-input-text label=\"\" [assistiveText]=\"assistiveText\" [suffixIconSrc]=\"suffixIconSrc\" [suffix]=\"suffix\"\r\n  [prefix]=\"prefix\" [prefixIconSrc]=\"prefixIconSrc\" [(value)]=\"value\" [size]=\"'fillParent'\" [type]=\"type\"\r\n  (onChange)=\"onChanges($event)\" (onBlur)=\"onBlurs($event)\" (onClickSuffix)=\"onClickSuffixs()\"\r\n  (onClickPrefix)=\"onClickPrefixs()\" [size]=\"size\" [required]=\"required\" [disabled]=\"disabled\"></dxc-input-text>\r\n\r\n\r\n<!-- <mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n      <span\r\n        matPrefix\r\n        (click)=\"onClickPrefixHandler($event)\"\r\n        class=\"prefixElement\"\r\n        *ngIf=\"prefix && !prefixIconSrc\">\r\n        {{ prefix }}</span\r\n      >\r\n      <img\r\n        matPrefix\r\n        (click)=\"onClickPrefixHandler($event)\"\r\n        class=\"prefixElement\"\r\n        *ngIf=\"prefixIconSrc\"\r\n        src=\"{{ prefixIconSrc }}\"\r\n      />\r\n      <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n      <input\r\n        *ngIf=\"!multiline\"\r\n        matInput\r\n        #dxcSingleInput\r\n        [value]=\"renderedValue\"\r\n        (input)=\"onChanged($event)\"\r\n        (blur)=\"onBlurHandle($event)\"\r\n        (click)=\"onClickHandle($event)\"\r\n        [required]=\"required\"\r\n        [name]=\"name\"\r\n        [type]=\"type\"\r\n        [placeholder]=\"placeholder\"\r\n        />\r\n      <textarea\r\n        *ngIf=\"multiline\"\r\n        matInput\r\n        #dxcMultiInput\r\n        [value]=\"renderedValue\"\r\n        [required]=\"required\"\r\n        [name]=\"name\"\r\n        [type]=\"'text'\"\r\n        [errorStateMatcher]=\"matcher\"\r\n        (blur)=\"onBlurHandle($event)\"\r\n        (input)=\"onChanged($event)\"\r\n        (click)=\"onClickHandle($event)\"\r\n        [placeholder]=\"placeholder\"\r\n        >\r\n      </textarea>\r\n      <span\r\n        matSuffix\r\n        (click)=\"onClickSuffixHandler($event)\"\r\n        class=\"suffixElement\"\r\n        *ngIf=\"suffix && !suffixIconSrc\"\r\n        >{{ suffix }}</span\r\n      >\r\n      <img\r\n        matSuffix\r\n        (click)=\"onClickSuffixHandler($event)\"\r\n        class=\"suffixElement\"\r\n        *ngIf=\"suffixIconSrc\"\r\n        src=\"{{ suffixIconSrc }}\"\r\n      />\r\n      <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n    </mat-form-field> -->\r\n",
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
    theme: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    multiline: [{ type: Input }],
    invalid: [{ type: Input }],
    label: [{ type: Input }],
    assistiveText: [{ type: Input }],
    name: [{ type: Input }],
    value: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    type: [{ type: Input }],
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
    TextinputComponent.prototype.onChanges;
    /** @type {?} */
    TextinputComponent.prototype.onClickPrefixs;
    /** @type {?} */
    TextinputComponent.prototype.onClickSuffixs;
    /** @type {?} */
    TextinputComponent.prototype.onBlurs;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGV4dGlucHV0LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy90ZXh0aW5wdXQvdGV4dGlucHV0LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUVBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNGLE9BQU8sRUFBbUMsaUJBQWlCLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQWNwRixNQUFNLE9BQU8sa0JBQWtCO0lBZ0M3QjtRQXBCZ0IsVUFBSyxHQUFHLE9BQU8sQ0FBQztRQUNoQixhQUFRLEdBQUcsS0FBSyxDQUFDO1FBQ2pCLGFBQVEsR0FBRyxLQUFLLENBQUM7UUFDakIsY0FBUyxHQUFHLEtBQUssQ0FBQztRQUNsQixZQUFPLEdBQUcsS0FBSyxDQUFDO1FBUWhCLFNBQUksR0FBRyxNQUFNLENBQUM7UUFFYixrQkFBYSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQzNELGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0QsYUFBUSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBQ3RELFdBQU0sR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUNwRCxnQkFBVyxHQUF5QixJQUFJLFlBQVksRUFBVSxDQUFDO1FBSXpFLGNBQVM7OztRQUFlLEdBQUcsRUFBRSxHQUFHLENBQUMsRUFBQztRQUNsQyxxQkFBZ0I7Ozs7UUFBRyxDQUFDLEdBQUcsRUFBRSxFQUFFLEdBQUcsQ0FBQyxFQUFDO1FBTXZDLGNBQVM7Ozs7UUFBRyxDQUFDLEtBQUssRUFBRSxFQUFFO1lBQ3BCLElBQUksQ0FBQyxLQUFLLEdBQUcsS0FBSyxDQUFDO1lBQ25CLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFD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RUM7O0lBRUQsNENBRUM7O0lBV0QscUNBS0MiLCJzb3VyY2VzQ29udGVudCI6WyJcclxuaW1wb3J0IHsgRm9ybUNvbnRyb2wsIFZhbGlkYXRvcnMgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIGZvcndhcmRSZWYgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRm9ybUdyb3VwLCBDb250cm9sVmFsdWVBY2Nlc3NvciwgTkdfVkFMVUVfQUNDRVNTT1IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2Fzc3VyZWNsYWltcy1jb21tb24tdGV4dGlucHV0JyxcclxuICB0ZW1wbGF0ZVVybDogJy4vdGV4dGlucHV0LmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi90ZXh0aW5wdXQuY29tcG9uZW50LnNjc3MnXSxcclxuICBwcm92aWRlcnM6IFtcclxuICAgIHtcclxuICAgICAgcHJvdmlkZTogTkdfVkFMVUVfQUNDRVNTT1IsXHJcbiAgICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFRleHRpbnB1dENvbXBvbmVudCksXHJcbiAgICAgIG11bHRpOiB0cnVlXHJcbiAgICB9XHJcbiAgXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgVGV4dGlucHV0Q29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgLy8gcHVibGljIHRleHRib3hGb3JtOiBGb3JtR3JvdXAgPSBuZXcgRm9ybUdyb3VwKHtcclxuICAvLyAgIHRleHRib3hjdHJsOiBuZXcgRm9ybUNvbnRyb2woJycsIFtWYWxpZGF0b3JzLnJlcXVpcmVkXSlcclxuICAvLyB9KTtcclxuXHJcbiAgLy8gQElucHV0KCkgcGFyZW50OiBGb3JtR3JvdXA7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXg6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHByZWZpeEljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgc3VmZml4SWNvblNyYzogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdGhlbWUgPSAnbGlnaHQnO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBkaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyByZXF1aXJlZCA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtdWx0aWxpbmUgPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgaW52YWxpZCA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYXNzaXN0aXZlVGV4dDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHZhbHVlOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHR5cGUgPSAndGV4dCc7XHJcblxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGlja1N1ZmZpeDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tQcmVmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQmx1cjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIHZhbHVlQ2hhbmdlOiBFdmVudEVtaXR0ZXI8c3RyaW5nPiA9IG5ldyBFdmVudEVtaXR0ZXI8c3RyaW5nPigpO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgfVxyXG5cclxuICBwdWJsaWMgb25Ub3VjaGVkOiAoKSA9PiB2b2lkID0gKCkgPT4geyB9O1xyXG4gIHB1YmxpYyBvbkNoYW5nZVJlZ2lzdGVyID0gKHZhbCkgPT4geyB9O1xyXG5cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZXMgPSAodmFsdWUpID0+IHtcclxuICAgIHRoaXMudmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMudmFsdWVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodmFsdWUpO1xyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KHZhbHVlKTtcclxuICB9XHJcblxyXG4gIG9uQ2xpY2tQcmVmaXhzID0gKCkgPT4ge1xyXG4gICAgdGhpcy5vbkNsaWNrUHJlZml4LmVtaXQoKTtcclxuICB9XHJcblxyXG4gIG9uQ2xpY2tTdWZmaXhzID0gKCkgPT4ge1xyXG4gICAgdGhpcy5vbkNsaWNrU3VmZml4LmVtaXQoKTtcclxuICB9XHJcblxyXG5cclxuICBwdWJsaWMgb25DbGlja1N1ZmZpeEhhbmRsZXIoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2tTdWZmaXguZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2xpY2tQcmVmaXhIYW5kbGVyKCRldmVudCk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrUHJlZml4LmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIG9uQmx1cnMgPSAodmFsdWUpID0+IHtcclxuICAgIHRoaXMudmFsdWUgPSB2YWx1ZTtcclxuICAgIHRoaXMudmFsdWVDaGFuZ2UuZW1pdCh2YWx1ZSk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodmFsdWUpO1xyXG4gICAgdGhpcy5vbkJsdXIuZW1pdCh2YWx1ZSk7XHJcbiAgfVxyXG5cclxuXHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMudmFsdWUgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG4gIHNldERpc2FibGVkU3RhdGUoYm9vbHY6IGJvb2xlYW4pOiB2b2lkIHtcclxuICAgIHRoaXMuZGlzYWJsZWQgPSBib29sdjtcclxuICB9XHJcbn1cclxuIl19