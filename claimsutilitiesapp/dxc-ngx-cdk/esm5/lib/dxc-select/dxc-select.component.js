/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-select/dxc-select.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter, HostBinding, ViewChild } from "@angular/core";
import { isArray } from "util";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { MatSelect } from '@angular/material/select';
var DxcSelectComponent = /** @class */ (function () {
    function DxcSelectComponent(utils) {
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
        this.iconsToShow = []; //Auxiliar property used to get iconSRC for several values
        //Auxiliar property used to get iconSRC for several values
        this.labeltoShow = []; //The value is not the correct valur to display. Use label instead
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
    DxcSelectComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedValue = this.value;
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        if (this.renderedValue) {
            this.getIconAndLabelByValue(this.renderedValue);
        }
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcSelectComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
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
        var inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        function (result, item) {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(tslib_1.__assign({}, this.defaultInputs.getValue(), inputs));
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcSelectComponent.prototype.valueChanged = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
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
    };
    /**
     * @return {?}
     */
    DxcSelectComponent.prototype.hasOptionsOnlyIcons = /**
     * @return {?}
     */
    function () {
        if (this.options) {
            this.onlyHasIcons = this.options.every((/**
             * @param {?} option
             * @return {?}
             */
            function (option) { return option.iconSrc && !option.label; }));
        }
    };
    /**
     * @param {?} value
     * @return {?}
     */
    DxcSelectComponent.prototype.getIconAndLabelByValue = /**
     * @param {?} value
     * @return {?}
     */
    function (value) {
        var _this = this;
        this.iconsToShow = [];
        this.labeltoShow = [];
        /** @type {?} */
        var multipleValue = isArray(value) ? value : [value];
        multipleValue.map((/**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            if (_this.options.filter((/**
             * @param {?} selVal
             * @return {?}
             */
            function (selVal) { return selVal.value == value; }))[0]) {
                _this.iconsToShow.push(_this.options.filter((/**
                 * @param {?} selVal
                 * @return {?}
                 */
                function (selVal) { return selVal.value == value; }))[0].iconSrc);
                _this.labeltoShow.push(_this.options.filter((/**
                 * @param {?} selVal
                 * @return {?}
                 */
                function (selVal) { return selVal.value == value; }))[0].label);
            }
        }));
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcSelectComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      ", "\n      ", "\n    "], ["\n      ", "\n      ", "\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs));
    };
    DxcSelectComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-select",
                    template: "<mat-form-field>\r\n  <mat-label>{{ label }}</mat-label>\r\n  <mat-select [id]=\"name\" role=\"listbox\" (selectionChange)=\"valueChanged($event)\" [disableRipple]=\"disableRipple\" [required]=\"required\"\r\n    [disabled]=\"disabled\" [multiple]=\"multiple\" [disableOptionCentering]=\"disableOptionCentering\" [value]=\"renderedValue\" [aria-labelledby]=\"arialabelledby\">\r\n\t <mat-select-trigger>\r\n\t <img *ngIf=\"iconsToShow\"  src=\"{{iconsToShow}}\" />\r\n\t <span>{{ labeltoShow }}</span>\r\n\t </mat-select-trigger>\r\n    <mat-option theme role=\"option\" *ngFor=\"let option of options; index as i\" [value]=\"option.value\"\r\n      [ngClass]=\"iconPosition === 'after' ? 'icon-after' : 'icon-before'\">\r\n      <img *ngIf=\"option.iconSrc\" src=\"{{ option.iconSrc }}\" />\r\n      <span *ngIf=\"option.label\">{{ option.label }}</span>\r\n    </mat-option>\r\n  </mat-select>\r\n  <input type=\"hidden\" name=\"name\" value=\"{{renderedValue}}\" />\r\n</mat-form-field>\r\n",
                    providers: [CssUtils],
                    styles: ["::ng-deep .dxc-panel-select-class{position:absolute;top:27px}::ng-deep .dxc-panel-select-class ::ng-deep{min-width:100%!important}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option{width:100%;height:42px;padding:10px 20px;margin-right:0}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option .mat-option-text{display:flex;flex-grow:unset;align-items:center;width:-webkit-fit-content;width:-moz-fit-content;width:fit-content}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-selected{background:var(--lightGrey,#d9d9d9)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option:hover:not(.mat-option-disabled){background:var(--darkWhite,#eee)}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple{padding-left:11px 15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.mat-option-multiple .mat-pseudo-checkbox{width:20px;height:20px;margin-right:15px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after .mat-option-text{flex-direction:row-reverse}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-after img{margin-left:11px}::ng-deep .dxc-panel-select-class.mat-select-panel mat-option.icon-before img{margin-right:10px}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked{background:var(--yellow,#ffed00)}::ng-deep .dxc-panel-select-class mat-pseudo-checkbox.mat-pseudo-checkbox-checked::after{color:var(--black,#000);top:2.4px;left:1px;width:12px;height:6px}::ng-deep .dxc-panel-select-class img{width:20px;height:20px}::ng-deep .dxc-panel-select-class.panel-icons{max-width:115px!important}:host{display:block}:host .mat-option.mat-active{background:var(--lightGrey,#d9d9d9)}:host mat-select-trigger{display:flex}:host mat-select-trigger div{display:flex}:host mat-select-trigger div.icon-after{justify-content:flex-end;flex-direction:row-reverse}:host mat-select-trigger div.icon-after img{margin-left:11px}:host mat-select-trigger div.icon-before img{margin-right:11px}:host .mat-form-field{width:100%}:host .mat-form-field-disabled{cursor:not-allowed;opacity:.69}:host .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--lightGrey,#d9d9d9)}:host .mat-form-field-disabled::ng-deep .mat-select-disabled .mat-select-trigger{cursor:not-allowed}:host .mat-form-field-disabled::ng-deep .mat-form-field-label,:host .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--lightGrey,#d9d9d9)}:host div{display:inline}:host div:not(:last-child)::after{content:\",\";margin:0 2px}:host div img{width:20px;height:20px;padding:0 2px}:host ::ng-deep .mat-form-field-infix{padding-bottom:6px;height:20px}:host ::ng-deep .mat-form-field-label-wrapper{display:flex}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label{flex-direction:row-reverse;justify-content:flex-end;display:flex!important}:host ::ng-deep .mat-form-field-label-wrapper .mat-form-field-label span{color:var(--darkRed,#d0011b)}::ng-deep .cdk-overlay-pane{transform:translateX(0)!important}", ":host.dxc-light ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--black,#000)}:host.dxc-light ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--darkGrey,#666)}:host.dxc-light ::ng-deep .mat-form-field-appearance-legacy .mat-form-field-underline{background-color:var(--black,#000)}", ":host.dxc-dark ::ng-deep .mat-form-field-label:not(.mat-form-field-empty){color:var(--white,#fff)!important}:host.dxc-dark ::ng-deep .mat-form-field-label.mat-form-field-empty{color:var(--lightGrey,#d9d9d9)!important}:host.dxc-dark .mat-form-field ::ng-deep .mat-select-arrow,:host.dxc-dark .mat-form-field ::ng-deep .mat-select-value{color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-ripple{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field ::ng-deep .mat-form-field-underline{background-color:var(--white,#fff)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-underline{background-color:var(--darkGrey,#666)}:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-form-field-label,:host.dxc-dark .mat-form-field-disabled::ng-deep .mat-select-arrow{color:var(--darkGrey,#666)}"]
                }] }
    ];
    /** @nocollapse */
    DxcSelectComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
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
    return DxcSelectComponent;
}());
export { DxcSelectComponent };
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
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXNlbGVjdC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtc2VsZWN0L2R4Yy1zZWxlY3QuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLE1BQU0sRUFDTixZQUFZLEVBQ1osV0FBVyxFQUdYLFNBQVMsRUFDVixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQy9CLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSwwQkFBMEIsQ0FBQztBQUVyRDtJQTBERSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUE3Q0gsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBQ3BCLGlCQUFZLEdBQVksS0FBSyxDQUFDO1FBRWpELFVBQUssR0FBVyxPQUFPLENBQUM7UUFJeEIsa0JBQWEsR0FBWSxLQUFLLENBQUM7UUFDL0IsYUFBUSxHQUFZLEtBQUssQ0FBQztRQUMxQixhQUFRLEdBQVksS0FBSyxDQUFDO1FBRTFCLGlCQUFZLEdBQVcsUUFBUSxDQUFDO1FBR2hDLFNBQUksR0FBVyxZQUFZLENBQUM7UUFFbkMsMkJBQXNCLEdBQUcsSUFBSSxDQUFDO1FBQ3RCLGFBQVEsR0FBc0IsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUloRSxnQkFBVyxHQUFhLEVBQUUsQ0FBQyxDQUFDLDBEQUEwRDs7UUFDdEYsZ0JBQVcsR0FBYSxFQUFFLENBQUEsQ0FBQyxrRUFBa0U7UUFJcEcsa0JBQWEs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QztTQWxJWSxrQkFBa0I7OztJQUU3Qix1Q0FBZ0M7O0lBQ2hDLHFDQUF3RDs7SUFDeEQsb0NBQXVEOztJQUN2RCwwQ0FBaUU7O0lBRWpFLG1DQUF3Qzs7SUFDeEMsc0NBQWtDOztJQUNsQyxtQ0FBeUM7O0lBQ3pDLHFDQUE0RTs7SUFDNUUsMkNBQStDOztJQUMvQyxzQ0FBMEM7O0lBQzFDLHNDQUEwQzs7SUFDMUMsa0NBQTZCOztJQUM3QiwwQ0FBZ0Q7O0lBQ2hELG1DQUE4Qjs7SUFDOUIsb0NBQTRCOztJQUM1QixrQ0FBNEM7O0lBQzVDLDRDQUFnQzs7SUFDaEMsb0RBQXVDOztJQUN2QyxzQ0FBdUU7O0lBRXZFLDJDQUFtQjs7SUFFbkIseUNBQWtDOztJQUNsQyx5Q0FBaUM7O0lBRWpDLHdDQUFpRTs7SUFFakUsMkNBVUc7O0lBRUgsbUNBS0U7Ozs7O0lBQ1UsbUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBWaWV3Q2hpbGRcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBpc0FycmF5IH0gZnJvbSBcInV0aWxcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgTWF0U2VsZWN0IH0gZnJvbSAnQGFuZ3VsYXIvbWF0ZXJpYWwvc2VsZWN0JztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1zZWxlY3RcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1zZWxlY3QuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtc2VsZWN0LmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWxpZ2h0LXNlbGVjdC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstc2VsZWN0LnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNTZWxlY3RDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLnNlbGVjdC1pY29uc1wiKSBvbmx5SGFzSWNvbnM6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIHRoZW1lOiBzdHJpbmcgPSBcImxpZ2h0XCI7XHJcbiAgQElucHV0KCkgcHVibGljIG11bHRpcGxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyB2YWx1ZTogc3RyaW5nIHwgc3RyaW5nW107XHJcbiAgQElucHV0KCkgcHVibGljIG9wdGlvbnM6IHsgbGFiZWw/OiBzdHJpbmc7IHZhbHVlOiBhbnk7IGljb25TcmM/OiBzdHJpbmcgfVtdO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBkaXNhYmxlUmlwcGxlOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIHJlcXVpcmVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgcHVibGljIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBwdWJsaWMgaWNvblBvc2l0aW9uOiBzdHJpbmcgPSBcImJlZm9yZVwiO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwdWJsaWMgc2l6ZTogc3RyaW5nID0gXCJmaWxsUGFyZW50XCI7XHJcbiAgQElucHV0KCkgYXJpYWxhYmVsbGVkYnk6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlT3B0aW9uQ2VudGVyaW5nID0gdHJ1ZTtcclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICByZW5kZXJlZFZhbHVlOiBhbnk7XHJcblxyXG4gIHB1YmxpYyBpY29uc1RvU2hvdzogc3RyaW5nW10gPSBbXTsgLy9BdXhpbGlhciBwcm9wZXJ0eSB1c2VkIHRvIGdldCBpY29uU1JDIGZvciBzZXZlcmFsIHZhbHVlc1xyXG4gIHB1YmxpYyBsYWJlbHRvU2hvdzogc3RyaW5nW10gPSBbXSAvL1RoZSB2YWx1ZSBpcyBub3QgdGhlIGNvcnJlY3QgdmFsdXIgdG8gZGlzcGxheS4gVXNlIGxhYmVsIGluc3RlYWRcclxuXHJcbiAgQFZpZXdDaGlsZCgnZHhjU2VsZWN0JywgeyBzdGF0aWM6IGZhbHNlIH0pIF9keGNTZWxlY3Q6IE1hdFNlbGVjdDtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgbXVsdGlwbGU6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogdHJ1ZSxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIGxhYmVsOiBcIlwiLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIixcclxuICAgIGRpc2FibGVPcHRpb25DZW50ZXJpbmc6IHRydWVcclxuICB9KTtcclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBzbWFsbDogXCI2MHB4XCIsXHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIlxyXG4gIH07XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHsgfVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKTogdm9pZCB7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG5cclxuICAgIGlmICh0aGlzLnJlbmRlcmVkVmFsdWUpIHtcclxuICAgICAgdGhpcy5nZXRJY29uQW5kTGFiZWxCeVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5oYXNPcHRpb25zT25seUljb25zKCk7XHJcblxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gdGhpcy52YWx1ZTtcclxuICAgIGlmICh0aGlzLl9keGNTZWxlY3QpIHRoaXMuX2R4Y1NlbGVjdC53cml0ZVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgICB0aGlzLmdldEljb25BbmRMYWJlbEJ5VmFsdWUodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgdmFsdWVDaGFuZ2VkKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICAvLyBpZiAodGhpcy52YWx1ZSA9PT0gdW5kZWZpbmVkIHx8IHRoaXMudmFsdWUgPT09IG51bGwpIHtcclxuICAgIC8vICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnZhbHVlO1xyXG4gICAgLy8gICB0aGlzLmdldEljb25BbmRMYWJlbEJ5VmFsdWUodGhpcy5yZW5kZXJlZFZhbHVlKTtcclxuICAgIC8vIH0gZWxzZSB7XHJcbiAgICAvLyAgIHRoaXMucmVuZGVyZWRWYWx1ZSA9ICRldmVudC52YWx1ZTtcclxuICAgIC8vICAgJGV2ZW50LnNvdXJjZS5fc2VsZWN0aW9uTW9kZWwuY2xlYXIoKTtcclxuICAgIC8vICAgJGV2ZW50LnNvdXJjZS53cml0ZVZhbHVlKHRoaXMucmVuZGVyZWRWYWx1ZSk7XHJcbiAgICAvLyAgICRldmVudC52YWx1ZSA9IHRoaXMucmVuZGVyZWRWYWx1ZTtcclxuICAgIC8vIH1cclxuICAgIGlmICh0aGlzLnZhbHVlID09PSB1bmRlZmluZWQgfHwgdGhpcy52YWx1ZSA9PT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkVmFsdWUgPSAkZXZlbnQudmFsdWU7XHJcbiAgICAgIHRoaXMuZ2V0SWNvbkFuZExhYmVsQnlWYWx1ZSh0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gICAgfVxyXG4gICAgdGhpcy5yZW5kZXJlZFZhbHVlID0gJGV2ZW50LnZhbHVlO1xyXG5cdHRoaXMuZ2V0SWNvbkFuZExhYmVsQnlWYWx1ZSh0aGlzLnJlbmRlcmVkVmFsdWUpO1xyXG4gICAgdGhpcy52YWx1ZSA9ICRldmVudC52YWx1ZTtcclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdCgkZXZlbnQudmFsdWUpO1xyXG5cclxuICB9XHJcblxyXG4gIHB1YmxpYyBoYXNPcHRpb25zT25seUljb25zKCkge1xyXG4gICAgaWYgKHRoaXMub3B0aW9ucykge1xyXG4gICAgICB0aGlzLm9ubHlIYXNJY29ucyA9IHRoaXMub3B0aW9ucy5ldmVyeShcclxuICAgICAgICBvcHRpb24gPT4gb3B0aW9uLmljb25TcmMgJiYgIW9wdGlvbi5sYWJlbFxyXG4gICAgICApO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIGdldEljb25BbmRMYWJlbEJ5VmFsdWUodmFsdWU6IGFueSkge1xyXG4gICAgdGhpcy5pY29uc1RvU2hvdyA9IFtdO1xyXG4gICAgdGhpcy5sYWJlbHRvU2hvdyA9IFtdO1xyXG4gICAgY29uc3QgbXVsdGlwbGVWYWx1ZSA9IGlzQXJyYXkodmFsdWUpID8gdmFsdWUgOiBbdmFsdWVdO1xyXG4gICAgbXVsdGlwbGVWYWx1ZS5tYXAodmFsdWUgPT4ge1xyXG4gICAgICBpZiAodGhpcy5vcHRpb25zLmZpbHRlcihzZWxWYWwgPT4gc2VsVmFsLnZhbHVlID09IHZhbHVlKVswXSkge1xyXG4gICAgICAgIHRoaXMuaWNvbnNUb1Nob3cucHVzaCh0aGlzLm9wdGlvbnMuZmlsdGVyKHNlbFZhbCA9PiBzZWxWYWwudmFsdWUgPT0gdmFsdWUpWzBdLmljb25TcmMpO1xyXG4gICAgICAgIHRoaXMubGFiZWx0b1Nob3cucHVzaCh0aGlzLm9wdGlvbnMuZmlsdGVyKHNlbFZhbCA9PiBzZWxWYWwudmFsdWUgPT0gdmFsdWUpWzBdLmxhYmVsKTtcclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyl9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=