/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-select/dxc-select.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding } from "@angular/core";
import { isArray } from "util";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export class DxcSelectComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.onlyHasIcons = false;
        this.theme = "light";
        this.disableRipple = false;
        this.disabled = false;
        this.required = false;
        this.iconPosition = "before";
        this.size = "medium";
        this.valueChange = new EventEmitter();
        this.iconsToShow = []; //Auxiliar property used to get iconSRC for several values
        //Auxiliar property used to get iconSRC for several values
        this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
        //The value is not the correct valur to display. Use label instead
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            multiple: false,
            disableRipple: true,
            disabled: false,
            required: false,
            iconPosition: "before",
            label: "",
            size: "medium"
        });
        this.sizes = {
            small: "60px",
            medium: "240px",
            large: "480px",
            fillParent: "100%"
        };
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.value) {
            this.getIconAndLabelByValue(this.value);
        }
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        this.hasOptionsOnlyIcons();
        this.getIconAndLabelByValue(this.value);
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
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    valueChanged($event) {
        this.value = $event.value;
        this.getIconAndLabelByValue(this.value);
        this.valueChange.emit(this.value);
    }
    /**
     * @return {?}
     */
    hasOptionsOnlyIcons() {
        if (this.options) {
            this.onlyHasIcons = this.options.every((/**
             * @param {?} option
             * @return {?}
             */
            option => option.iconSrc && !option.label));
        }
    }
    /**
     * @param {?} value
     * @return {?}
     */
    getIconAndLabelByValue(value) {
        this.iconsToShow = [];
        this.labeltoShow = [];
        /** @type {?} */
        const multipleValue = isArray(value) ? value : [value];
        multipleValue.map((/**
         * @param {?} value
         * @return {?}
         */
        value => {
            if (this.options[value - 1]) {
                this.iconsToShow.push(this.options[value - 1].iconSrc);
                this.labeltoShow.push(this.options[value - 1].label);
            }
        }));
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      ${this.utils.calculateWidth(this.sizes, inputs)}
    `;
    }
}
DxcSelectComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-select",
                template: "<mat-form-field theme>\r\n  <mat-label>{{ label }}</mat-label>\r\n  <mat-select\r\n    theme\r\n    disableOptionCentering\r\n    [panelClass]=\"\r\n      onlyHasIcons && !multiple\r\n        ? 'dxc-panel-select-class panel-icons'\r\n        : !onlyHasIcons && multiple\r\n        ? 'dxc-panel-select-class multiple'\r\n        : onlyHasIcons && multiple ? 'dxc-panel-select-class panel-icons multiple' : 'dxc-panel-select-class'\r\n    \"\r\n    (selectionChange)=\"valueChanged($event)\"\r\n    [disableRipple]=\"disableRipple\"\r\n    [required]=\"required\"\r\n    [disabled]=\"disabled\"\r\n    [multiple]=\"multiple\"\r\n    [value]=\"value\"\r\n  >\r\n    <mat-select-trigger theme>\r\n      <ng-container *ngIf=\"value && onlyHasIcons\">\r\n        <div *ngFor=\"let icon of iconsToShow\">\r\n          <img src=\"{{ icon }}\" />\r\n        </div>\r\n      </ng-container>\r\n\r\n      <div\r\n        *ngIf=\"value && !onlyHasIcons\"\r\n        [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n      >\r\n        <img *ngIf=\"iconsToShow[0] && !this.multiple && iconsToShow.length === 1\" src=\"{{ iconsToShow[0] }}\" />\r\n        <span>{{ labeltoShow }}</span>\r\n    </div>\r\n    </mat-select-trigger>\r\n\r\n    <mat-option\r\n      theme\r\n      *ngFor=\"let option of options; index as i\"\r\n      value=\"{{ option.value }}\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\"\r\n    >\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n  <input type=\"hidden\" name=\"name\" value=\"{{value}}\" />\r\n</mat-form-field>\r\n",
                providers: [CssUtils],
                styles: ["::ng-deep .dxc-panel-select-class{position:absolute;top:27px}::ng-deep .dxc-panel-select-class ::ng-deep{min-width:100%!important}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option{width:100%;height:42px;padding:10px 20px;margin-right:0}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option .mat-option-text{display:-webkit-box;display:flex;-webkit-box-flex:unset;flex-grow:unset;-webkit-box-align:center;align-items:center;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-selected{background:var(--lightGrey)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option:hover:not(.mat-option-disabled){background:var(--darkWhite)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple{padding-left:11px 15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple .mat-pseudo-checkbox{width:20px;height:20px;margin-right:15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after .mat-option-text{-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after img{margin-left:11px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-before img{margin-right:10px}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked{background:var(--yellow)}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked::after{color:var(--black);top:2.4px;left:1px;width:12px;height:6px}::ng-deep .dxc-panel-select-class img{width:20px;height:20px}::ng-deep .dxc-panel-select-class.panel-icons{max-width:115px!important}:host{display:block}:host .mat-option.mat-active{background:var(--lightGrey)}:host mat-select-trigger{display:-webkit-box;display:flex}:host mat-select-trigger div{display:-webkit-box;display:flex}:host mat-select-trigger div.icon-after{-webkit-box-pack:end;justify-content:flex-end;-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse}:host mat-select-trigger div.icon-after img{margin-left:11px}:host mat-select-trigger div.icon-before img{margin-right:11px}:host .mat-form-field{width:100%}:host .mat-form-field-disabled{cursor:not-allowed;opacity:.69}:host .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--lightGrey)}:host .mat-form-field-disabled::ng-deep .mat-select-disabled .mat-select-trigger{cursor:not-allowed}:host .mat-form-field-disabled::ng-deep .mat-form-field-label,:host .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--lightGrey)}:host div{display:inline}:host div:not(:last-child)::after{content:\",\";margin:0 2px}:host div img{width:20px;height:20px;padding:0 2px}:host ::ng-deep .mat-form-field-infix{padding-bottom:6px;height:20px}:host ::ng-deep .mat-form-field-label-wrapper{display:-webkit-box;display:flex}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label{-webkit-box-orient:horizontal;-webkit-box-direction:reverse;flex-direction:row-reverse;-webkit-box-pack:end;justify-content:flex-end;display:-webkit-box!important;display:flex!important}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed)}::ng-deep .cdk-overlay-pane{-webkit-transform:translateX(0)!important;transform:translateX(0)!important}", ":host.dxc-light ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--black)}:host.dxc-light ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--darkGrey)}:host.dxc-light ::ng-deep .mat-form-field-appearance-legacy .mat-form-field-underline{background-color:var(--black)}", ":host.dxc-dark ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--white)!important}:host.dxc-dark ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--lightGrey)!important}:host.dxc-dark .mat-form-field ::ng-deep .mat-select-arrow,:host.dxc-dark .mat-form-field ::ng-deep .mat-select-value{color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--darkGrey)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-label,:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--darkGrey)}"]
            }] }
];
/** @nocollapse */
DxcSelectComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcSelectComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
    isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
    onlyHasIcons: [{ type: HostBinding, args: ["class.select-icons",] }],
    theme: [{ type: Input }],
    multiple: [{ type: Input }],
    value: [{ type: Input }],
    options: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    name: [{ type: Input }],
    iconPosition: [{ type: Input }],
    label: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    valueChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    DxcSelectComponent.prototype.className;
    /** @type {?} */
    DxcSelectComponent.prototype.isLight;
    /** @type {?} */
    DxcSelectComponent.prototype.isDark;
    /** @type {?} */
    DxcSelectComponent.prototype.onlyHasIcons;
    /** @type {?} */
    DxcSelectComponent.prototype.theme;
    /** @type {?} */
    DxcSelectComponent.prototype.multiple;
    /** @type {?} */
    DxcSelectComponent.prototype.value;
    /** @type {?} */
    DxcSelectComponent.prototype.options;
    /** @type {?} */
    DxcSelectComponent.prototype.disableRipple;
    /** @type {?} */
    DxcSelectComponent.prototype.disabled;
    /** @type {?} */
    DxcSelectComponent.prototype.required;
    /** @type {?} */
    DxcSelectComponent.prototype.name;
    /** @type {?} */
    DxcSelectComponent.prototype.iconPosition;
    /** @type {?} */
    DxcSelectComponent.prototype.label;
    /** @type {?} */
    DxcSelectComponent.prototype.margin;
    /** @type {?} */
    DxcSelectComponent.prototype.size;
    /** @type {?} */
    DxcSelectComponent.prototype.valueChange;
    /** @type {?} */
    DxcSelectComponent.prototype.iconsToShow;
    /** @type {?} */
    DxcSelectComponent.prototype.labeltoShow;
    /** @type {?} */
    DxcSelectComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcSelectComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcSelectComponent.prototype.utils;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNlbGVjdC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXNlbGVjdC9keGMtc2VsZWN0LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUdaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDL0IsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFZcEMsTUFBTSxPQUFPLGtCQUFrQjs7OztJQXdDN0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFyQ0gsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBQ3BCLGlCQUFZLEdBQVksS0FBSyxDQUFDO1FBRWpELFVBQUssR0FBVyxPQUFPLENBQUM7UUFJeEIsa0JBQWEsR0FBWSxLQUFLLENBQUM7UUFDL0IsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUMxQixhQUFRLEdBQVksS0FBSyxDQUFDO1FBRTFCLGlCQUFZLEdBQVcsUUFBUSxDQUFDO1FBR2hDLFNBQUksR0FBVyxRQUFRLENBQUM7UUFDdkIsZ0JBQVcsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUNuRSxnQkFBVyxHQUFhLEVBQUUsQ0FBQyxDQUFDLDBEQUEwRDs7UUFDdEYsZ0JBQVcsR0FBYSxFQUFFLENBQUEsQ0FBQyxrRUFBa0U7O1FBRXBHLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLE9BQU87WUFDZCxRQUFRLEVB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a0M7O0lBQ2xDLG1DQUF5Qzs7SUFDekMscUNBQTRFOztJQUM1RSwyQ0FBK0M7O0lBQy9DLHNDQUEwQzs7SUFDMUMsc0NBQTBDOztJQUMxQyxrQ0FBNkI7O0lBQzdCLDBDQUFnRDs7SUFDaEQsbUNBQThCOztJQUM5QixvQ0FBNEI7O0lBQzVCLGtDQUF3Qzs7SUFDeEMseUNBQTBFOztJQUMxRSx5Q0FBa0M7O0lBQ2xDLHlDQUFpQzs7SUFFakMsMkNBU0c7O0lBRUgsbUNBS0U7Ozs7O0lBQ1UsbUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgU2ltcGxlQ2hhbmdlc1xyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGlzQXJyYXkgfSBmcm9tIFwidXRpbFwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXNlbGVjdFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXNlbGVjdC5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1zZWxlY3QuY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtbGlnaHQtc2VsZWN0LnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1zZWxlY3Quc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1NlbGVjdENvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtbGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3Muc2VsZWN0LWljb25zXCIpIG9ubHlIYXNJY29uczogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBwdWJsaWMgbXVsdGlwbGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgcHVibGljIHZhbHVlOiBzdHJpbmcgfCBzdHJpbmdbXTtcclxuICBASW5wdXQoKSBwdWJsaWMgb3B0aW9uczogeyBsYWJlbD86IHN0cmluZzsgdmFsdWU6IGFueTsgaWNvblNyYz86IHN0cmluZyB9W107XHJcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgcmVxdWlyZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBpY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XHJcbiAgQElucHV0KCkgcHVibGljIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBzdHJpbmcgPSBcIm1lZGl1bVwiO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgdmFsdWVDaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcbiAgcHVibGljIGljb25zVG9TaG93OiBzdHJpbmdbXSA9IFtdOyAvL0F1eGlsaWFyIHByb3BlcnR5IHVzZWQgdG8gZ2V0IGljb25TUkMgZm9yIHNldmVyYWwgdmFsdWVzXHJcbiAgcHVibGljIGxhYmVsdG9TaG93OiBzdHJpbmdbXSA9IFtdIC8vVGhlIHZhbHVlIGlzIG5vdCB0aGUgY29ycmVjdCB2YWx1ciB0byBkaXNwbGF5LiBVc2UgbGFiZWwgaW5zdGVhZFxyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBtdWx0aXBsZTogZmFsc2UsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiB0cnVlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgcmVxdWlyZWQ6IGZhbHNlLFxyXG4gICAgaWNvblBvc2l0aW9uOiBcImJlZm9yZVwiLFxyXG4gICAgbGFiZWw6IFwiXCIsXHJcbiAgICBzaXplOiBcIm1lZGl1bVwiXHJcbiAgfSk7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNjBweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCJcclxuICB9O1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG5cclxuICAgIGlmKHRoaXMudmFsdWUpIHtcclxuICAgICAgdGhpcy5nZXRJY29uQW5kTGFiZWxCeVZhbHVlKHRoaXMudmFsdWUpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuaGFzT3B0aW9uc09ubHlJY29ucygpO1xyXG4gICAgdGhpcy5nZXRJY29uQW5kTGFiZWxCeVZhbHVlKHRoaXMudmFsdWUpO1xyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyB2YWx1ZUNoYW5nZWQoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMudmFsdWUgPSAkZXZlbnQudmFsdWU7XHJcbiAgICB0aGlzLmdldEljb25BbmRMYWJlbEJ5VmFsdWUodGhpcy52YWx1ZSk7XHJcbiAgICB0aGlzLnZhbHVlQ2hhbmdlLmVtaXQodGhpcy52YWx1ZSk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgaGFzT3B0aW9uc09ubHlJY29ucygpIHtcclxuICAgIGlmICh0aGlzLm9wdGlvbnMpIHtcclxuICAgICAgdGhpcy5vbmx5SGFzSWNvbnMgPSB0aGlzLm9wdGlvbnMuZXZlcnkoXHJcbiAgICAgICAgb3B0aW9uID0+IG9wdGlvbi5pY29uU3JjICYmICFvcHRpb24ubGFiZWxcclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBnZXRJY29uQW5kTGFiZWxCeVZhbHVlKHZhbHVlOiBhbnkpIHtcclxuICAgIHRoaXMuaWNvbnNUb1Nob3cgPSBbXTtcclxuICAgIHRoaXMubGFiZWx0b1Nob3cgPSBbXTtcclxuICAgIGNvbnN0IG11bHRpcGxlVmFsdWUgPSBpc0FycmF5KHZhbHVlKSA/IHZhbHVlIDogW3ZhbHVlXTtcclxuICAgIG11bHRpcGxlVmFsdWUubWFwKHZhbHVlID0+IHtcclxuICAgICAgaWYodGhpcy5vcHRpb25zW3ZhbHVlIC0gMV0pIHtcclxuICAgICAgICB0aGlzLmljb25zVG9TaG93LnB1c2godGhpcy5vcHRpb25zW3ZhbHVlIC0gMV0uaWNvblNyYyk7XHJcbiAgICAgICAgdGhpcy5sYWJlbHRvU2hvdy5wdXNoKHRoaXMub3B0aW9uc1t2YWx1ZSAtIDFdLmxhYmVsKTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyl9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=