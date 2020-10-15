/**
 * @fileoverview added by tsickle
 * Generated from: lib/components/password/password.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, HostBinding, Input, Output, EventEmitter, ViewChild, forwardRef } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../../scss/utils";
import { ElementRef } from '@angular/core';
import { FormControl, NG_VALUE_ACCESSOR } from '@angular/forms';
import { css } from "emotion";
export class PasswordComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.theme = "light";
        this.disabled = false;
        this.required = false;
        this.multiline = false;
        this.invalid = false;
        this.allowVisibility = false;
        this.onClickSuffix = new EventEmitter();
        this.onClickPrefix = new EventEmitter();
        this.onChange = new EventEmitter();
        this.onBlur = new EventEmitter();
        this.renderedValue = '';
        this.selectionStart = 0;
        this.selectionEnd = 0;
        this.clicked = false;
        this.type = 'password';
        this.visibleIconName = 'visibility';
        this.sizes = {
            small: "42px",
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
        this.defaultInputs = new BehaviorSubject({
            prefix: null,
            suffix: null,
            prefixIconSrc: null,
            suffixIconSrc: null,
            theme: "light",
            disabled: false,
            required: false,
            multiline: false,
            invalid: false,
            label: null,
            assistiveText: null,
            placeholder: null,
            name: null,
            value: null,
            margin: null,
            size: "medium"
        });
        this.formControl = new FormControl();
        this.matcher = new InvalidStateMatcher();
        this.onTouched = (/**
         * @return {?}
         */
        () => { });
        this.onChangeRegister = (/**
         * @param {?} val
         * @return {?}
         */
        (val) => { });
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
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedValue = this.value || '';
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngAfterViewChecked() {
        if (this._valueChangeTrack) {
            this._valueChangeTrack = false;
            this.multiline ? this.setCursorSelection(this.multiInput) : this.setCursorSelection(this.singleInput);
        }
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
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        // if (this.theme === "dark") {
        //   this.isLight = false;
        //   this.isDark = true;
        // } else {
        //   this.isLight = true;
        //   this.isDark = false;
        // }
        // this.isDisabled = this.disabled;
        this.renderedValue = this.value || '';
        this.label = this.label || '';
        this.matcher.setInvalid(this.invalid);
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this._valueChangeTrack = true;
        this.onChangeRegister(this.renderedValue);
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onChanged($event) {
        this.clicked = false;
        // this.selectionStart = $event.target.selectionStart;
        // this.selectionEnd = $event.target.selectionEnd;
        this.onChange.emit($event.target.value);
        this.renderedValue = $event.target.value;
        this.onChangeRegister(this.renderedValue);
    }
    /**
     * internal click event handler
     *
     * @param {?} $event
     * @return {?}
     */
    onClickHandle($event) {
        this.clicked = true;
    }
    /**
     * Executed when input lost the focus
     * @param {?} $event
     * @return {?}
     */
    onBlurHandle($event) {
        this.onBlur.emit(this.renderedValue);
        this.onChangeRegister(this.renderedValue);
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
     * @private
     * @param {?} input
     * @return {?}
     */
    setCursorSelection(input) {
        if (!this.clicked && input) {
            // input.nativeElement.selectionStart = this.selectionStart;
            // input.nativeElement.selectionEnd = this.selectionEnd;
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        // return css`
        //   width: ${this.sizes[inputs.size]};
        // `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      min-height: 34px;
      max-height: 74px;
      ${this.calculateWidth(inputs)}
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;

      .prefixElement {
        margin-right: 12px;
      }
      .suffixElement {
        margin-left: 8px;
        margin-right: 8px;
      }

      textarea {
        min-height: 76px;
        max-height: 100px;
        ${this.utils.calculateMinWidth(this.sizes, inputs.margin)}
        max-width: 726px;
        &::-webkit-scrollbar {
          width: 3px;
        }
        &::-webkit-scrollbar-track {
          background-color: var(--lightGrey, #D9D9D9);
          border-radius: 3px;
        }
        &::-webkit-scrollbar-thumb {
          background-color: var(--darkGrey, #666666);
          border-radius: 3px;
        }
      }

      &.disabled {
        cursor: not-allowed;
      }
      .mat-form-field {
        line-height: unset;
        width: 100%;
        max-height: 74px;
        input {
          min-height: 22px;
          text-overflow: ellipsis;
        }
        img {
          width: 20px;
          height: 20px;
        }
        &.disabled {
          pointer-events: none;
        }
      }

      .mat-form-field {
        &.mat-form-field-should-float {
          .mat-form-field-infix {
            padding-bottom: 7px;
          }
          mat-label {
            font-size: 15px;
          }
        }

        .mat-form-field-label-wrapper {
          display: flex;
          .mat-form-field-label {
            flex-direction: row-reverse;
            justify-content: flex-end;
            display: flex;
          }
        }
        .mat-form-field-subscript-wrapper {
          margin-top: 6px;
        }

        .mat-form-field-infix {
          padding-top: 6px;
        }
      }

      .mat-form-field-flex {
        align-items: center;
        .mat-form-field-infix {
          border-top: unset;
        }
      }
    `;
    }
}
PasswordComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-claims-password',
                template: "\r\n<mat-form-field [class.disabled]=\"disabled\" appearance=\"standard\">\r\n  <span\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefix && !prefixIconSrc\">\r\n    {{ prefix }}</span\r\n  >\r\n  <img\r\n    matPrefix\r\n    (click)=\"onClickPrefixHandler($event)\"\r\n    class=\"prefixElement\"\r\n    *ngIf=\"prefixIconSrc\"\r\n    src=\"{{ prefixIconSrc }}\"\r\n  />\r\n  <mat-label *ngIf=\"label\">{{ label }}</mat-label>\r\n  <input\r\n    *ngIf=\"!multiline\"\r\n    matInput\r\n    #dxcSingleInput\r\n    [value]=\"renderedValue\"\r\n    (input)=\"onChanged($event)\"\r\n    (blur)=\"onBlurHandle($event)\"\r\n    (click)=\"onClickHandle($event)\"\r\n    [required]=\"required\"\r\n    [name]=\"name\"\r\n    [type]=\"type\"\r\n    [errorStateMatcher]=\"matcher\"\r\n    [placeholder]=\"placeholder\"\r\n    />\r\n  <span\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffix && !suffixIconSrc\"\r\n    >{{ suffix }}</span\r\n  >\r\n  <img\r\n    matSuffix\r\n    (click)=\"onClickSuffixHandler($event)\"\r\n    class=\"suffixElement\"\r\n    *ngIf=\"suffixIconSrc\"\r\n    src=\"{{ suffixIconSrc }}\"\r\n  />\r\n  <dxc-claims-button *ngIf=\"allowVisibility\" [iconname]=\"visibleIconName\" (onclick)=\"changeVisible()\"></dxc-claims-button>\r\n  <mat-hint *ngIf=\"assistiveText\">{{ assistiveText }}</mat-hint>\r\n</mat-form-field>\r\n",
                providers: [CssUtils, {
                        provide: NG_VALUE_ACCESSOR,
                        useExisting: forwardRef((/**
                         * @return {?}
                         */
                        () => PasswordComponent)),
                        multi: true
                    }],
                styles: [""]
            }] }
];
/** @nocollapse */
PasswordComponent.ctorParameters = () => [
    { type: CssUtils }
];
PasswordComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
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
    placeholder: [{ type: Input }],
    allowVisibility: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    onClickSuffix: [{ type: Output }],
    onClickPrefix: [{ type: Output }],
    onChange: [{ type: Output }],
    onBlur: [{ type: Output }],
    singleInput: [{ type: ViewChild, args: ['dxcSingleInput', { static: false },] }],
    multiInput: [{ type: ViewChild, args: ['dxcMultiInput', { static: false },] }]
};
if (false) {
    /** @type {?} */
    PasswordComponent.prototype.className;
    /** @type {?} */
    PasswordComponent.prototype.prefix;
    /** @type {?} */
    PasswordComponent.prototype.suffix;
    /** @type {?} */
    PasswordComponent.prototype.prefixIconSrc;
    /** @type {?} */
    PasswordComponent.prototype.suffixIconSrc;
    /** @type {?} */
    PasswordComponent.prototype.theme;
    /** @type {?} */
    PasswordComponent.prototype.disabled;
    /** @type {?} */
    PasswordComponent.prototype.required;
    /** @type {?} */
    PasswordComponent.prototype.multiline;
    /** @type {?} */
    PasswordComponent.prototype.invalid;
    /** @type {?} */
    PasswordComponent.prototype.label;
    /** @type {?} */
    PasswordComponent.prototype.assistiveText;
    /** @type {?} */
    PasswordComponent.prototype.name;
    /** @type {?} */
    PasswordComponent.prototype.value;
    /** @type {?} */
    PasswordComponent.prototype.placeholder;
    /** @type {?} */
    PasswordComponent.prototype.allowVisibility;
    /** @type {?} */
    PasswordComponent.prototype.margin;
    /** @type {?} */
    PasswordComponent.prototype.size;
    /** @type {?} */
    PasswordComponent.prototype.onClickSuffix;
    /** @type {?} */
    PasswordComponent.prototype.onClickPrefix;
    /** @type {?} */
    PasswordComponent.prototype.onChange;
    /** @type {?} */
    PasswordComponent.prototype.onBlur;
    /** @type {?} */
    PasswordComponent.prototype.renderedValue;
    /**
     * @type {?}
     * @private
     */
    PasswordComponent.prototype._valueChangeTrack;
    /** @type {?} */
    PasswordComponent.prototype.singleInput;
    /** @type {?} */
    PasswordComponent.prototype.multiInput;
    /** @type {?} */
    PasswordComponent.prototype.selectionStart;
    /** @type {?} */
    PasswordComponent.prototype.selectionEnd;
    /** @type {?} */
    PasswordComponent.prototype.clicked;
    /** @type {?} */
    PasswordComponent.prototype.type;
    /** @type {?} */
    PasswordComponent.prototype.visibleIconName;
    /** @type {?} */
    PasswordComponent.prototype.sizes;
    /** @type {?} */
    PasswordComponent.prototype.defaultInputs;
    /** @type {?} */
    PasswordComponent.prototype.formControl;
    /** @type {?} */
    PasswordComponent.prototype.matcher;
    /** @type {?} */
    PasswordComponent.prototype.onTouched;
    /** @type {?} */
    PasswordComponent.prototype.onChangeRegister;
    /** @type {?} */
    PasswordComponent.prototype.changeVisible;
    /**
     * @type {?}
     * @private
     */
    PasswordComponent.prototype.utils;
}
/**
 * Error when invalid control is dirty, touched, or submitted.
 */
class InvalidStateMatcher {
    /**
     * @return {?}
     */
    isErrorState() {
        return this.invalid;
    }
    /**
     * @param {?} invalid
     * @return {?}
     */
    setInvalid(invalid) {
        this.invalid = invalid;
    }
}
if (false) {
    /**
     * @type {?}
     * @private
     */
    InvalidStateMatcher.prototype.invalid;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoicGFzc3dvcmQuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLWNsYWltcy1saWIvIiwic291cmNlcyI6WyJsaWIvY29tcG9uZW50cy9wYXNzd29yZC9wYXNzd29yZC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULFdBQVcsRUFDWCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFHWixTQUFTLEVBQ1QsVUFBVSxFQUNYLE1BQU0sZUFBZSxDQUFDO0FBRXZCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLGtCQUFrQixDQUFDO0FBQzVDLE9BQU8sRUFBRSxVQUFVLEVBQTRCLE1BQU0sZUFBZSxDQUFDO0FBQ3JFLE9BQU8sRUFBRSxXQUFXLEVBQUUsaUJBQWlCLEVBQXdCLE1BQU0sZ0JBQWdCLENBQUM7QUFDdEYsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQVc5QixNQUFNLE9BQU8saUJBQWlCOzs7O0lBcUU1QixZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQTdEbkIsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUN4QixhQUFRLEdBQVksS0FBSyxDQUFDO1FBQzFCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsY0FBUyxHQUFZLEtBQUssQ0FBQztRQUMzQixZQUFPLEdBQVksS0FBSyxDQUFDO1FBT3pCLG9CQUFlLEdBQUcsS0FBSyxDQUFDO1FBSXZCLGtCQUFhLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFDM0Qsa0JBQWEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUMzRCxhQUFRLEdBQXlCLElBQUksWUFBWSxFQUFVLENBQUM7UUFDNUQsV0FBTSxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBRXJFLGtCQUFhLEdBQUcsRUFBRSxDQUFDO1FBTW5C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a0NBQThCOztJQUM5QiwwQ0FBc0M7O0lBQ3RDLGlDQUE2Qjs7SUFDN0Isa0NBQThCOztJQUM5Qix3Q0FBb0M7O0lBQ3BDLDRDQUF3Qzs7SUFDeEMsbUNBQTRCOztJQUM1QixpQ0FBNkI7O0lBRTdCLDBDQUE0RTs7SUFDNUUsMENBQTRFOztJQUM1RSxxQ0FBNkU7O0lBQzdFLG1DQUFxRTs7SUFFckUsMENBQW1COzs7OztJQUNuQiw4Q0FBbUM7O0lBRW5DLHdDQUF3RTs7SUFDeEUsdUNBQXNFOztJQUV0RSwyQ0FBMkI7O0lBQzNCLHlDQUF5Qjs7SUFDekIsb0NBQXlCOztJQUN6QixpQ0FBa0I7O0lBQ2xCLDRDQUErQjs7SUFFL0Isa0NBS0U7O0lBRUYsMENBaUJHOztJQUVILHdDQUF1Qzs7SUFDdkMsb0NBQTJDOztJQUkzQyxzQ0FBeUM7O0lBQ3pDLDZDQUF1Qzs7SUEyQnZDLDBDQVFDOzs7OztJQXRDVyxrQ0FBdUI7Ozs7O0FBaU5yQyxNQUFNLG1CQUFtQjs7OztJQUV2QixZQUFZO1FBQ1YsT0FBTyxJQUFJLENBQUMsT0FBTyxDQUFDO0lBQ3RCLENBQUM7Ozs7O0lBRU0sVUFBVSxDQUFDLE9BQWdCO1FBQ2hDLElBQUksQ0FBQyxPQUFPLEdBQUcsT0FBTyxDQUFDO0lBQ3pCLENBQUM7Q0FFRjs7Ozs7O0lBVEMsc0NBQXlCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBDaGFuZ2VEZXRlY3Rpb25TdHJhdGVneSxcclxuICBWaWV3Q2hpbGQsXHJcbiAgZm9yd2FyZFJlZlxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEVycm9yU3RhdGVNYXRjaGVyIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uLy4uL3Njc3MvdXRpbHNcIjtcclxuaW1wb3J0IHsgRWxlbWVudFJlZiwgT25Jbml0LCBBZnRlclZpZXdDaGVja2VkIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEZvcm1Db250cm9sLCBOR19WQUxVRV9BQ0NFU1NPUiwgQ29udHJvbFZhbHVlQWNjZXNzb3IgfSBmcm9tICdAYW5ndWxhci9mb3Jtcyc7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWNsYWltcy1wYXNzd29yZCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL3Bhc3N3b3JkLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9wYXNzd29yZC5jb21wb25lbnQuc2NzcyddLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzLCB7XHJcbiAgICBwcm92aWRlOiBOR19WQUxVRV9BQ0NFU1NPUixcclxuICAgIHVzZUV4aXN0aW5nOiBmb3J3YXJkUmVmKCgpID0+IFBhc3N3b3JkQ29tcG9uZW50KSxcclxuICAgIG11bHRpOiB0cnVlXHJcbiAgfV1cclxufSlcclxuZXhwb3J0IGNsYXNzIFBhc3N3b3JkQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0LCBDb250cm9sVmFsdWVBY2Nlc3NvciB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgcHJlZml4OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHN1ZmZpeDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBwcmVmaXhJY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIHN1ZmZpeEljb25TcmM6IHN0cmluZztcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHRoZW1lOiBzdHJpbmcgPSBcImxpZ2h0XCI7XHJcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIHJlcXVpcmVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIG11bHRpbGluZTogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBpbnZhbGlkOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogU3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBhc3Npc3RpdmVUZXh0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgdmFsdWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgcGxhY2Vob2xkZXI6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgYWxsb3dWaXNpYmlsaXR5ID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DbGlja1N1ZmZpeDogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2tQcmVmaXg6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPHN0cmluZz4gPSBuZXcgRXZlbnRFbWl0dGVyPHN0cmluZz4oKTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQmx1cjogRXZlbnRFbWl0dGVyPGFueT4gPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgcmVuZGVyZWRWYWx1ZSA9ICcnO1xyXG4gIHByaXZhdGUgX3ZhbHVlQ2hhbmdlVHJhY2s6IGJvb2xlYW47XHJcblxyXG4gIEBWaWV3Q2hpbGQoJ2R4Y1NpbmdsZUlucHV0JywgeyBzdGF0aWM6IGZhbHNlIH0pIHNpbmdsZUlucHV0OiBFbGVtZW50UmVmO1xyXG4gIEBWaWV3Q2hpbGQoJ2R4Y011bHRpSW5wdXQnLCB7IHN0YXRpYzogZmFsc2UgfSkgbXVsdGlJbnB1dDogRWxlbWVudFJlZjtcclxuXHJcbiAgc2VsZWN0aW9uU3RhcnQ6IG51bWJlciA9IDA7XHJcbiAgc2VsZWN0aW9uRW5kOiBudW1iZXIgPSAwO1xyXG4gIGNsaWNrZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICB0eXBlID0gJ3Bhc3N3b3JkJztcclxuICB2aXNpYmxlSWNvbk5hbWUgPSAndmlzaWJpbGl0eSc7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCJcclxuICB9O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHByZWZpeDogbnVsbCxcclxuICAgIHN1ZmZpeDogbnVsbCxcclxuICAgIHByZWZpeEljb25TcmM6IG51bGwsXHJcbiAgICBzdWZmaXhJY29uU3JjOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIG11bHRpbGluZTogZmFsc2UsXHJcbiAgICBpbnZhbGlkOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgYXNzaXN0aXZlVGV4dDogbnVsbCxcclxuICAgIHBsYWNlaG9sZGVyOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICBwdWJsaWMgZm9ybUNvbnRyb2wgPSBuZXcgRm9ybUNvbnRyb2woKTtcclxuICBwdWJsaWMgbWF0Y2hlciA9IG5ldyBJbnZhbGlkU3RhdGVNYXRjaGVyKCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7XHJcbiAgfVxyXG4gIHB1YmxpYyBvblRvdWNoZWQ6ICgpID0+IHZvaWQgPSAoKSA9PiB7IH07XHJcbiAgcHVibGljIG9uQ2hhbmdlUmVnaXN0ZXIgPSAodmFsKSA9PiB7IH07XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZSB8fCAnJztcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyVmlld0NoZWNrZWQoKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5fdmFsdWVDaGFuZ2VUcmFjaykge1xyXG4gICAgICB0aGlzLl92YWx1ZUNoYW5nZVRyYWNrID0gZmFsc2U7XHJcbiAgICAgIHRoaXMubXVsdGlsaW5lID8gdGhpcy5zZXRDdXJzb3JTZWxlY3Rpb24odGhpcy5tdWx0aUlucHV0KSA6IHRoaXMuc2V0Q3Vyc29yU2VsZWN0aW9uKHRoaXMuc2luZ2xlSW5wdXQpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcblxyXG4gIHdyaXRlVmFsdWUodmFsOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMudmFsdWUgPSB2YWw7XHJcbiAgfVxyXG5cclxuICByZWdpc3Rlck9uQ2hhbmdlKGZuOiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3RlciA9IGZuO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJPblRvdWNoZWQoZm46IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vblRvdWNoZWQgPSBmbjtcclxuICB9XHJcblxyXG4gIGNoYW5nZVZpc2libGUgPSAoKSA9PiB7XHJcbiAgICBpZiAodGhpcy50eXBlID09PSAncGFzc3dvcmQnKSB7XHJcbiAgICAgIHRoaXMudHlwZSA9ICd0ZXh0JztcclxuICAgICAgdGhpcy52aXNpYmxlSWNvbk5hbWUgPSAndmlzaWJpbGl0eV9vZmYnO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy50eXBlID0gJ3Bhc3N3b3JkJztcclxuICAgICAgdGhpcy52aXNpYmxlSWNvbk5hbWUgPSAndmlzaWJpbGl0eSc7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgLy8gaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAvLyAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgLy8gICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICAvLyB9IGVsc2Uge1xyXG4gICAgLy8gICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgLy8gICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgLy8gfVxyXG4gICAgLy8gdGhpcy5pc0Rpc2FibGVkID0gdGhpcy5kaXNhYmxlZDtcclxuXHJcbiAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSB0aGlzLnZhbHVlIHx8ICcnO1xyXG4gICAgdGhpcy5sYWJlbCA9IHRoaXMubGFiZWwgfHwgJyc7XHJcbiAgICB0aGlzLm1hdGNoZXIuc2V0SW52YWxpZCh0aGlzLmludmFsaWQpO1xyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG5cclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLl92YWx1ZUNoYW5nZVRyYWNrID0gdHJ1ZTtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG9uQ2hhbmdlZCgkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5jbGlja2VkID0gZmFsc2U7XHJcbiAgICAvLyB0aGlzLnNlbGVjdGlvblN0YXJ0ID0gJGV2ZW50LnRhcmdldC5zZWxlY3Rpb25TdGFydDtcclxuICAgIC8vIHRoaXMuc2VsZWN0aW9uRW5kID0gJGV2ZW50LnRhcmdldC5zZWxlY3Rpb25FbmQ7XHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50LnRhcmdldC52YWx1ZSk7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnRhcmdldC52YWx1ZTtcclxuICAgIHRoaXMub25DaGFuZ2VSZWdpc3Rlcih0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG5cclxuICB9XHJcblxyXG4gIC8qKlxyXG4gICAqIGludGVybmFsIGNsaWNrIGV2ZW50IGhhbmRsZXJcclxuICAgKlxyXG4gICAqIEBwYXJhbSAkZXZlbnRcclxuICAgKi9cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZSgkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMuY2xpY2tlZCA9IHRydWU7XHJcbiAgfVxyXG5cclxuICAvKipcclxuICAgKkV4ZWN1dGVkIHdoZW4gaW5wdXQgbG9zdCB0aGUgZm9jdXNcclxuICAgKi9cclxuICBwdWJsaWMgb25CbHVySGFuZGxlKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQmx1ci5lbWl0KHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgICB0aGlzLm9uQ2hhbmdlUmVnaXN0ZXIodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrU3VmZml4SGFuZGxlcigkZXZlbnQpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGlja1N1ZmZpeC5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja1ByZWZpeEhhbmRsZXIoJGV2ZW50KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2tQcmVmaXguZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBzZXRDdXJzb3JTZWxlY3Rpb24oaW5wdXQ6IEVsZW1lbnRSZWYpIHtcclxuICAgIGlmICghdGhpcy5jbGlja2VkICYmIGlucHV0KSB7XHJcbiAgICAgIC8vIGlucHV0Lm5hdGl2ZUVsZW1lbnQuc2VsZWN0aW9uU3RhcnQgPSB0aGlzLnNlbGVjdGlvblN0YXJ0O1xyXG4gICAgICAvLyBpbnB1dC5uYXRpdmVFbGVtZW50LnNlbGVjdGlvbkVuZCA9IHRoaXMuc2VsZWN0aW9uRW5kO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgoaW5wdXRzKSB7XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgPT09IFwiZmlsbFBhcmVudFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyk7XHJcbiAgICB9XHJcbiAgICAvLyByZXR1cm4gY3NzYFxyXG4gICAgLy8gICB3aWR0aDogJHt0aGlzLnNpemVzW2lucHV0cy5zaXplXX07XHJcbiAgICAvLyBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgbWluLWhlaWdodDogMzRweDtcclxuICAgICAgbWF4LWhlaWdodDogNzRweDtcclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuXHJcbiAgICAgIC5wcmVmaXhFbGVtZW50IHtcclxuICAgICAgICBtYXJnaW4tcmlnaHQ6IDEycHg7XHJcbiAgICAgIH1cclxuICAgICAgLnN1ZmZpeEVsZW1lbnQge1xyXG4gICAgICAgIG1hcmdpbi1sZWZ0OiA4cHg7XHJcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiA4cHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIHRleHRhcmVhIHtcclxuICAgICAgICBtaW4taGVpZ2h0OiA3NnB4O1xyXG4gICAgICAgIG1heC1oZWlnaHQ6IDEwMHB4O1xyXG4gICAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVNaW5XaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMubWFyZ2luKX1cclxuICAgICAgICBtYXgtd2lkdGg6IDcyNnB4O1xyXG4gICAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyIHtcclxuICAgICAgICAgIHdpZHRoOiAzcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyLXRyYWNrIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWxpZ2h0R3JleSwgI0Q5RDlEOSk7XHJcbiAgICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyLXRodW1iIHtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWRhcmtHcmV5LCAjNjY2NjY2KTtcclxuICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDNweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgICYuZGlzYWJsZWQge1xyXG4gICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1mb3JtLWZpZWxkIHtcclxuICAgICAgICBsaW5lLWhlaWdodDogdW5zZXQ7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgbWF4LWhlaWdodDogNzRweDtcclxuICAgICAgICBpbnB1dCB7XHJcbiAgICAgICAgICBtaW4taGVpZ2h0OiAyMnB4O1xyXG4gICAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGltZyB7XHJcbiAgICAgICAgICB3aWR0aDogMjBweDtcclxuICAgICAgICAgIGhlaWdodDogMjBweDtcclxuICAgICAgICB9XHJcbiAgICAgICAgJi5kaXNhYmxlZCB7XHJcbiAgICAgICAgICBwb2ludGVyLWV2ZW50czogbm9uZTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZCB7XHJcbiAgICAgICAgJi5tYXQtZm9ybS1maWVsZC1zaG91bGQtZmxvYXQge1xyXG4gICAgICAgICAgLm1hdC1mb3JtLWZpZWxkLWluZml4IHtcclxuICAgICAgICAgICAgcGFkZGluZy1ib3R0b206IDdweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIG1hdC1sYWJlbCB7XHJcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMTVweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1sYWJlbC13cmFwcGVyIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICAubWF0LWZvcm0tZmllbGQtbGFiZWwge1xyXG4gICAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogcm93LXJldmVyc2U7XHJcbiAgICAgICAgICAgIGp1c3RpZnktY29udGVudDogZmxleC1lbmQ7XHJcbiAgICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1zdWJzY3JpcHQtd3JhcHBlciB7XHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiA2cHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAubWF0LWZvcm0tZmllbGQtaW5maXgge1xyXG4gICAgICAgICAgcGFkZGluZy10b3A6IDZweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tYXQtZm9ybS1maWVsZC1mbGV4IHtcclxuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIC5tYXQtZm9ybS1maWVsZC1pbmZpeCB7XHJcbiAgICAgICAgICBib3JkZXItdG9wOiB1bnNldDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcblxyXG4vKiogRXJyb3Igd2hlbiBpbnZhbGlkIGNvbnRyb2wgaXMgZGlydHksIHRvdWNoZWQsIG9yIHN1Ym1pdHRlZC4gKi9cclxuY2xhc3MgSW52YWxpZFN0YXRlTWF0Y2hlciBpbXBsZW1lbnRzIEVycm9yU3RhdGVNYXRjaGVyIHtcclxuICBwcml2YXRlIGludmFsaWQ6IGJvb2xlYW47XHJcbiAgaXNFcnJvclN0YXRlKCk6IGJvb2xlYW4ge1xyXG4gICAgcmV0dXJuIHRoaXMuaW52YWxpZDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBzZXRJbnZhbGlkKGludmFsaWQ6IGJvb2xlYW4pOiB2b2lkIHtcclxuICAgIHRoaXMuaW52YWxpZCA9IGludmFsaWQ7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=