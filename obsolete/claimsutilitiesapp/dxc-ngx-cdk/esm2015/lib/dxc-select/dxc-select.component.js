/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-select/dxc-select.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild } from "@angular/core";
import { isArray } from "util";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { MatSelect } from '@angular/material/select';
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
        this.size = "fillParent";
        this.disableOptionCentering = true;
        this.onChange = new EventEmitter();
        this.iconsToShow = []; //Auxiliar property used to get iconName for several values
        //Auxiliar property used to get iconName for several values
        this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
        //The value is not the correct valur to display. Use label instead
        this.showIcon = false;
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            multiple: false,
            disableRipple: true,
            disabled: false,
            required: false,
            iconPosition: "before",
            label: "",
            size: "medium",
            disableOptionCentering: true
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
        this.renderedValue = this.value;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.renderedValue) {
            this.getIconAndLabelByValue(this.renderedValue);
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
        this.renderedValue = this.value;
        if (this._dxcSelect)
            this._dxcSelect.writeValue(this.renderedValue);
        this.getIconAndLabelByValue(this.renderedValue);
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
        // if (this.value === undefined || this.value === null) {
        //   this.renderedValue = $event.value;
        //   this.getIconAndLabelByValue(this.renderedValue);
        // } else {
        //   this.renderedValue = $event.value;
        //   $event.source._selectionModel.clear();
        //   $event.source.writeValue(this.renderedValue);
        //   $event.value = this.renderedValue;
        // }
        if (this.value === undefined || this.value === null) {
            this.renderedValue = $event.value;
            this.getIconAndLabelByValue(this.renderedValue);
        }
        this.renderedValue = $event.value;
        this.getIconAndLabelByValue(this.renderedValue);
        this.value = $event.value;
        this.onChange.emit($event.value);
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
            option => option.iconName && !option.label));
        }
    }
    /**
     * @param {?} value
     * @return {?}
     */
    getIconAndLabelByValue(value) {
        this.showIcon = false;
        this.iconsToShow = [];
        this.labeltoShow = [];
        /** @type {?} */
        const multipleValue = isArray(value) ? value : [value];
        multipleValue.map((/**
         * @param {?} value
         * @return {?}
         */
        value => {
            if (this.options.filter((/**
             * @param {?} selVal
             * @return {?}
             */
            selVal => selVal.value == value))[0]) {
                if (this.options.filter((/**
                 * @param {?} selVal
                 * @return {?}
                 */
                selVal => selVal.value == value))[0].iconName) {
                    this.showIcon = true;
                }
                else {
                    this.showIcon = false;
                }
                this.iconsToShow.push(this.options.filter((/**
                 * @param {?} selVal
                 * @return {?}
                 */
                selVal => selVal.value == value))[0].iconName);
                this.labeltoShow.push(this.options.filter((/**
                 * @param {?} selVal
                 * @return {?}
                 */
                selVal => selVal.value == value))[0].label);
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
                template: "<mat-form-field>\r\n  <mat-label>{{ label }}</mat-label>\r\n  <mat-select [id]=\"name\" role=\"listbox\" (selectionChange)=\"valueChanged($event)\" [disableRipple]=\"disableRipple\" [required]=\"required\"\r\n    [disabled]=\"disabled\" [multiple]=\"multiple\" [disableOptionCentering]=\"disableOptionCentering\" [value]=\"renderedValue\" [aria-labelledby]=\"arialabelledby\">\r\n     <mat-select-trigger>\r\n   <mat-icon *ngIf=\"showIcon\"  class=\"mat-icon material-icons icon-color\">{{iconsToShow}}</mat-icon>\r\n     <span>{{ labeltoShow }}</span>\r\n     </mat-select-trigger>\r\n    <mat-option theme role=\"option\" *ngFor=\"let option of options; index as i\" [value]=\"option.value\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\">\r\n      <mat-icon *ngIf=\"option.iconName\"  class=\"mat-icon material-icons icon-color\">{{option.iconName }}</mat-icon>\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n  <input type=\"hidden\" name=\"name\" value=\"{{renderedValue}}\" />\r\n</mat-form-field>",
                providers: [CssUtils],
                styles: ["::ng-deep .dxc-panel-select-class{position:absolute;top:27px}::ng-deep .dxc-panel-select-class ::ng-deep{min-width:100%!important}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option{width:100%;height:42px;padding:10px 20px;margin-right:0}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option .mat-option-text{display:flex;flex-grow:unset;align-items:center;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-selected{background:var(--lightGrey,#d9d9d9)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option:hover:not(.mat-option-disabled){background:var(--darkWhite,#eee)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple{padding-left:11px 15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple .mat-pseudo-checkbox{width:20px;height:20px;margin-right:15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after .mat-option-text{flex-direction:row-reverse}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after img{margin-left:11px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-before img{margin-right:10px}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked{background:var(--yellow,#ffed00)}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked::after{color:var(--black,#000);top:2.4px;left:1px;width:12px;height:6px}::ng-deep .dxc-panel-select-class img{width:20px;height:20px}::ng-deep .dxc-panel-select-class.panel-icons{max-width:115px!important}:host{display:block}:host .mat-option.mat-active{background:var(--lightGrey,#d9d9d9)}:host mat-select-trigger{display:flex}:host mat-select-trigger div{display:flex}:host mat-select-trigger div.icon-after{justify-content:flex-end;flex-direction:row-reverse}:host mat-select-trigger div.icon-after img{margin-left:11px}:host mat-select-trigger div.icon-before img{margin-right:11px}:host .mat-form-field{width:100%}:host .mat-form-field-disabled{cursor:not-allowed;opacity:.69}:host .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}:host .mat-form-field-disabled::ng-deep .mat-select-disabled .mat-select-trigger{cursor:not-allowed}:host .mat-form-field-disabled::ng-deep .mat-form-field-label,:host .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--lightGrey,#d9d9d9)}:host div{display:inline}:host div:not(:last-child)::after{content:\",\";margin:0 2px}:host div img{width:20px;height:20px;padding:0 2px}:host ::ng-deep .mat-form-field-infix{padding-bottom:6px;height:20px}:host ::ng-deep .mat-form-field-label-wrapper{display:flex}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label{flex-direction:row-reverse;justify-content:flex-end;display:flex!important}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}::ng-deep .cdk-overlay-pane{transform:translateX(0)!important}.icon-color{font-size:17px;color:#6f2c91!important}", ":host.dxc-light ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-appearance-legacy .mat-form-field-underline{background-color:var(--black,#000)}", ":host.dxc-dark ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)!important}:host.dxc-dark ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)!important}:host.dxc-dark .mat-form-field ::ng-deep .mat-select-arrow,:host.dxc-dark .mat-form-field ::ng-deep .mat-select-value{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-label,:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--darkGrey,#666)}"]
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
    arialabelledby: [{ type: Input }],
    disableOptionCentering: [{ type: Input }],
    onChange: [{ type: Output }],
    _dxcSelect: [{ type: ViewChild, args: ['dxcSelect', { static: false },] }]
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
    DxcSelectComponent.prototype.arialabelledby;
    /** @type {?} */
    DxcSelectComponent.prototype.disableOptionCentering;
    /** @type {?} */
    DxcSelectComponent.prototype.onChange;
    /** @type {?} */
    DxcSelectComponent.prototype.renderedValue;
    /** @type {?} */
    DxcSelectComponent.prototype.iconsToShow;
    /** @type {?} */
    DxcSelectComponent.prototype.labeltoShow;
    /** @type {?} */
    DxcSelectComponent.prototype.showIcon;
    /** @type {?} */
    DxcSelectComponent.prototype._dxcSelect;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNlbGVjdC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtc2VsZWN0L2R4Yy1zZWxlY3QuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFDWixXQUFXLEVBR1gsU0FBUyxFQUNWLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDL0IsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLFNBQVMsRUFBRSxNQUFNLDBCQUEwQixDQUFDO0FBWXJELE1BQU0sT0FBTyxrQkFBa0I7Ozs7SUFnRDdCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBN0NILFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUNwQixpQkFBWSxHQUFZLEtBQUssQ0FBQztRQUVqRCxVQUFLLEdBQVcsT0FBTyxDQUFDO1FBSXhCLGtCQUFhLEdBQVksS0FBSyxDQUFDO1FBQy9CLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUUxQixpQkFBWSxHQUFXLFFBQVEsQ0FBQztRQUdoQyxTQUFJLEdBQVcsWUFBWSxDQUFDO1FBRW5DLDJCQUFzQixHQUFHLElBQUksQ0FBQztRQUN0QixhQUFRLEdBQXNCLElBQUksWUFBWSxFQUFPLENBQUM7UUFJaEUsZ0JBQVcsR0FBYSxFQUFFLENBQUMsQ0FBQywyREFBMkQ7O1FBQ3ZGLGdCQUFXLEdBQWEsRUFBRSxDQUFBLENBQUMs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QUs7dUJBQ0wsS0FBSzttQkFDTCxLQUFLOzJCQUNMLEtBQUs7b0JBQ0wsS0FBSztxQkFDTCxLQUFLO21CQUNMLEtBQUs7NkJBQ0wsS0FBSztxQ0FDTCxLQUFLO3VCQUNMLE1BQU07eUJBT04sU0FBUyxTQUFDLFdBQVcsRUFBRSxFQUFFLE1BQU0sRUFBRSxLQUFLLEVBQUU7Ozs7SUExQnpDLHVDQUFnQzs7SUFDaEMscUNBQXdEOztJQUN4RCxvQ0FBdUQ7O0lBQ3ZELDBDQUFpRTs7SUFFakUsbUNBQXdDOztJQUN4QyxzQ0FBa0M7O0lBQ2xDLG1DQUF5Qzs7SUFDekMscUNBQTZFOztJQUM3RSwyQ0FBK0M7O0lBQy9DLHNDQUEwQzs7SUFDMUMsc0NBQTBDOztJQUMxQyxrQ0FBNkI7O0lBQzdCLDBDQUFnRDs7SUFDaEQsbUNBQThCOztJQUM5QixvQ0FBNEI7O0lBQzVCLGtDQUE0Qzs7SUFDNUMsNENBQWdDOztJQUNoQyxvREFBdUM7O0lBQ3ZDLHNDQUF1RTs7SUFFdkUsMkNBQW1COztJQUVuQix5Q0FBa0M7O0lBQ2xDLHlDQUFpQzs7SUFDakMsc0NBQTBCOztJQUMxQix3Q0FBaUU7O0lBRWpFLDJDQVVHOztJQUVILG1DQUtFOzs7OztJQUNVLG1DQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgVmlld0NoaWxkXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgaXNBcnJheSB9IGZyb20gXCJ1dGlsXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IE1hdFNlbGVjdCB9IGZyb20gJ0Bhbmd1bGFyL21hdGVyaWFsL3NlbGVjdCc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtc2VsZWN0XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtc2VsZWN0LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLXNlbGVjdC5jb21wb25lbnQuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1saWdodC1zZWxlY3Quc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLXNlbGVjdC5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU2VsZWN0Q29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5zZWxlY3QtaWNvbnNcIikgb25seUhhc0ljb25zOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIHB1YmxpYyB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtdWx0aXBsZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBwdWJsaWMgdmFsdWU6IHN0cmluZyB8IHN0cmluZ1tdO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBvcHRpb25zOiB7IGxhYmVsPzogc3RyaW5nOyB2YWx1ZTogYW55OyBpY29uTmFtZT86IHN0cmluZyB9W107XHJcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgZGlzYWJsZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgcmVxdWlyZWQ6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBpY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XHJcbiAgQElucHV0KCkgcHVibGljIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBzdHJpbmcgPSBcImZpbGxQYXJlbnRcIjtcclxuICBASW5wdXQoKSBhcmlhbGFiZWxsZWRieTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVPcHRpb25DZW50ZXJpbmcgPSB0cnVlO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25DaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHJlbmRlcmVkVmFsdWU6IGFueTtcclxuXHJcbiAgcHVibGljIGljb25zVG9TaG93OiBzdHJpbmdbXSA9IFtdOyAvL0F1eGlsaWFyIHByb3BlcnR5IHVzZWQgdG8gZ2V0IGljb25OYW1lIGZvciBzZXZlcmFsIHZhbHVlc1xyXG4gIHB1YmxpYyBsYWJlbHRvU2hvdzogc3RyaW5nW10gPSBbXSAvL1RoZSB2YWx1ZSBpcyBub3QgdGhlIGNvcnJlY3QgdmFsdXIgdG8gZGlzcGxheS4gVXNlIGxhYmVsIGluc3RlYWRcclxuICBzaG93SWNvbjogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBWaWV3Q2hpbGQoJ2R4Y1NlbGVjdCcsIHsgc3RhdGljOiBmYWxzZSB9KSBfZHhjU2VsZWN0OiBNYXRTZWxlY3Q7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIG11bHRpcGxlOiBmYWxzZSxcclxuICAgIGRpc2FibGVSaXBwbGU6IHRydWUsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBpY29uUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBsYWJlbDogXCJcIixcclxuICAgIHNpemU6IFwibWVkaXVtXCIsXHJcbiAgICBkaXNhYmxlT3B0aW9uQ2VudGVyaW5nOiB0cnVlXHJcbiAgfSk7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNjBweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCJcclxuICB9O1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7IH1cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCk6IHZvaWQge1xyXG5cclxuICAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9IHRoaXMudmFsdWU7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG5cclxuICAgIGlmICh0aGlzLnJlbmRlcmVkVmFsdWUpIHtcclxuICAgICAgdGhpcy5nZXRJY29uQW5kTGFiZWxCeVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5oYXNPcHRpb25zT25seUljb25zKCk7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuICAgIGlmICh0aGlzLl9keGNTZWxlY3QpIHRoaXMuX2R4Y1NlbGVjdC53cml0ZVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgICB0aGlzLmdldEljb25BbmRMYWJlbEJ5VmFsdWUodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgdmFsdWVDaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICAvLyBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpIHtcclxuICAgIC8vICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnZhbHVlO1xyXG4gICAgLy8gICB0aGlzLmdldEljb25BbmRMYWJlbEJ5VmFsdWUodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICAgIC8vIH0gZWxzZSB7XHJcbiAgICAvLyAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9ICRldmVudC52YWx1ZTtcclxuICAgIC8vICAgJGV2ZW50LnNvdXJjZS5fc2VsZWN0aW9uTW9kZWwuY2xlYXIoKTtcclxuICAgIC8vICAgJGV2ZW50LnNvdXJjZS53cml0ZVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgICAvLyAgICRldmVudC52YWx1ZSA9IHRoaXMucmVuZGVyZWRWYWx1ZTtcclxuICAgIC8vIH1cclxuICAgIGlmICh0aGlzLnZhbHVlID09PSB1bmRlZmluZWQgfHwgdGhpcy52YWx1ZSA9PT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSAkZXZlbnQudmFsdWU7XHJcbiAgICAgIHRoaXMuZ2V0SWNvbkFuZExhYmVsQnlWYWx1ZSh0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnZhbHVlO1xyXG5cdHRoaXMuZ2V0SWNvbkFuZExhYmVsQnlWYWx1ZSh0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gICAgdGhpcy52YWx1ZSA9ICRldmVudC52YWx1ZTtcclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdCgkZXZlbnQudmFsdWUpO1xyXG5cclxuICB9XHJcblxyXG4gIHB1YmxpYyBoYXNPcHRpb25zT25seUljb25zKCkge1xyXG4gICAgaWYgKHRoaXMub3B0aW9ucykge1xyXG4gICAgICB0aGlzLm9ubHlIYXNJY29ucyA9IHRoaXMub3B0aW9ucy5ldmVyeShcclxuICAgICAgICBvcHRpb24gPT4gb3B0aW9uLmljb25OYW1lICYmICFvcHRpb24ubGFiZWxcclxuICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBnZXRJY29uQW5kTGFiZWxCeVZhbHVlKHZhbHVlOiBhbnkpIHtcclxuXHR0aGlzLnNob3dJY29uID0gZmFsc2U7XHJcbiAgICB0aGlzLmljb25zVG9TaG93ID0gW107XHJcbiAgICB0aGlzLmxhYmVsdG9TaG93ID0gW107XHJcbiAgICBjb25zdCBtdWx0aXBsZVZhbHVlID0gaXNBcnJheSh2YWx1ZSkgPyB2YWx1ZSA6IFt2YWx1ZV07XHJcbiAgICBtdWx0aXBsZVZhbHVlLm1hcCh2YWx1ZSA9PiB7XHJcbiAgICAgIGlmICh0aGlzLm9wdGlvbnMuZmlsdGVyKHNlbFZhbCA9PiBzZWxWYWwudmFsdWUgPT0gdmFsdWUpWzBdKSB7XHJcblx0XHQgIGlmKHRoaXMub3B0aW9ucy5maWx0ZXIoc2VsVmFsID0+IHNlbFZhbC52YWx1ZSA9PSB2YWx1ZSlbMF0uaWNvbk5hbWUpe1xyXG5cdFx0XHR0aGlzLnNob3dJY29uID0gdHJ1ZTtcclxuXHRcdCAgfVxyXG5cdFx0ICBlbHNle1xyXG5cdFx0XHQgIHRoaXMuc2hvd0ljb24gPSBmYWxzZTtcclxuXHRcdCAgfVxyXG4gICAgICAgIHRoaXMuaWNvbnNUb1Nob3cucHVzaCh0aGlzLm9wdGlvbnMuZmlsdGVyKHNlbFZhbCA9PiBzZWxWYWwudmFsdWUgPT0gdmFsdWUpWzBdLmljb25OYW1lKTtcclxuICAgICAgICB0aGlzLmxhYmVsdG9TaG93LnB1c2godGhpcy5vcHRpb25zLmZpbHRlcihzZWxWYWwgPT4gc2VsVmFsLnZhbHVlID09IHZhbHVlKVswXS5sYWJlbCk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19