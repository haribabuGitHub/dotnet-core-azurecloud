/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-checkbox/dxc-checkbox.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, HostBinding } from "@angular/core";
import { EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcCheckboxComponent = /** @class */ (function () {
    function DxcCheckboxComponent(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            value: null,
            theme: "light",
            checked: false,
            disabled: false,
            disableRipple: false,
            required: false,
            label: null,
            name: null,
            id: null,
            labelPosition: "before",
            margin: null,
            size: "fitContent"
        });
        this.sizes = {
            small: "120px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
        this.onChange = new EventEmitter();
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcCheckboxComponent.prototype.ngOnChanges = /**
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
        this.renderedChecked = this.checked;
        this.labelPosition === "after" ? "after" : "before";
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
     * @return {?}
     */
    DxcCheckboxComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedChecked = this.checked;
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        if (this.required === "") {
            this.required = true;
        }
        else if (this.required === "false") {
            this.required = false;
        }
        else if (this.required === "true") {
            this.required = true;
        }
        if (this.disabled === "" || this.disabled === true) {
            this.required = false;
        }
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcCheckboxComponent.prototype.onValueChange = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onChange.emit($event.checked);
        if (this.checked === undefined || this.checked === null) {
            this.renderedChecked = $event.checked;
        }
        else {
            this.renderedChecked = $event.checked;
            $event.source.checked = this.renderedChecked;
            $event.source._checked = this.renderedChecked;
            $event.source._inputElement.nativeElement.checked = this.renderedChecked;
        }
    };
    /**
     * @param {?} margin
     * @param {?} size
     * @return {?}
     */
    DxcCheckboxComponent.prototype.calculateWidth = /**
     * @param {?} margin
     * @param {?} size
     * @return {?}
     */
    function (margin, size) {
        if (size === "fillParent") {
            return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n        width: ", ";\n      "], ["\n        width: ", ";\n      "])), this.sizes[size]);
        }
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[size]);
    };
    /**
     * @param {?} labelPosition
     * @return {?}
     */
    DxcCheckboxComponent.prototype.setTextAlign = /**
     * @param {?} labelPosition
     * @return {?}
     */
    function (labelPosition) {
        if (labelPosition === "before") {
            return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n        text-align: end;\n      "], ["\n        text-align: end;\n      "])));
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcCheckboxComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n      ", "\n      ", "\n      display: inline-flex;\n      .mat-checkbox-indeterminate.mat-accent .mat-checkbox-background,\n      .mat-checkbox-checked.mat-accent .mat-checkbox-background{\n          background: var(--yellow) !important;\n      }\n      mat-checkbox {\n        width: 100%;\n        label.mat-checkbox-layout {\n          display: inline-flex;\n          align-items: center;\n          width: 100%;\n          white-space: normal;\n\n          span.mat-checkbox-label {\n            width: calc(100% - 50px);\n            word-break: break-word;\n            ", "\n          }\n\n          .mat-checkbox-inner-container {\n            margin: 10px 15px;\n            width: 20px;\n            height: 20px;\n\n            .mat-checkbox-background,\n            .mat-checkbox-frame {\n              border-radius: 4px;\n            }\n\n            .mat-checkbox-background {\n              svg path {\n                stroke: black !important;\n                stroke-width: 3px;\n              }\n            }\n          }\n        }\n\n        &.mat-checkbox-disabled {\n          cursor: not-allowed;\n        }\n\n        .mat-checkbox-ripple {\n          left: calc(50% - 23.3px);\n          top: calc(50% - 23.3px);\n          height: 46.6px;\n          width: 46.6px;\n        }\n\n        .mat-ripple-element:not(.mat-checkbox-persistent-ripple) {\n          height: 46.6px !important;\n          width: 46.6px !important;\n          left: 0px !important;\n          top: 0px !important;\n          opacity: 0.25;\n        }\n\n        .mat-checkbox-inner-container:focus .mat-checkbox-persistent-ripple {\n          opacity: 0.15;\n        }\n      }\n    "], ["\n      ", "\n      ",
            "\n      display: inline-flex;\n      .mat-checkbox-indeterminate.mat-accent .mat-checkbox-background,\n      .mat-checkbox-checked.mat-accent .mat-checkbox-background{\n          background: var(--yellow) !important;\n      }\n      mat-checkbox {\n        width: 100%;\n        label.mat-checkbox-layout {\n          display: inline-flex;\n          align-items: center;\n          width: 100%;\n          white-space: normal;\n\n          span.mat-checkbox-label {\n            width: calc(100% - 50px);\n            word-break: break-word;\n            ", "\n          }\n\n          .mat-checkbox-inner-container {\n            margin: 10px 15px;\n            width: 20px;\n            height: 20px;\n\n            .mat-checkbox-background,\n            .mat-checkbox-frame {\n              border-radius: 4px;\n            }\n\n            .mat-checkbox-background {\n              svg path {\n                stroke: black !important;\n                stroke-width: 3px;\n              }\n            }\n          }\n        }\n\n        &.mat-checkbox-disabled {\n          cursor: not-allowed;\n        }\n\n        .mat-checkbox-ripple {\n          left: calc(50% - 23.3px);\n          top: calc(50% - 23.3px);\n          height: 46.6px;\n          width: 46.6px;\n        }\n\n        .mat-ripple-element:not(.mat-checkbox-persistent-ripple) {\n          height: 46.6px !important;\n          width: 46.6px !important;\n          left: 0px !important;\n          top: 0px !important;\n          opacity: 0.25;\n        }\n\n        .mat-checkbox-inner-container:focus .mat-checkbox-persistent-ripple {\n          opacity: 0.15;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.calculateWidth(inputs.margin, inputs.size), this.setTextAlign(inputs.labelPosition));
    };
    DxcCheckboxComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-checkbox",
                    template: "<mat-checkbox\r\n  theme\r\n  [checked]=\"renderedChecked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [value]=\"value\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  [aria-labelledby]=\"arialabelledby\"\r\n  (change)=\"onValueChange($event)\"\r\n  data-testid=\"dxcCheckbox\"\r\n  >\r\n  <span *ngIf=\"label\" class=\"checkboxLabel\">\r\n    <span *ngIf=\"required\" class=\"mat-checkbox-required\" >*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-checkbox>\r\n",
                    providers: [CssUtils],
                    styles: ["", ":host.light{display:inline-flex}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--darkGrey,#666)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--darkGrey,#666)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:var(--black,#000)}:host.light mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow,#ffed00)}:host.light mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--darkRed,#d0011b);margin-right:1px}:host.light mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-inner-container .mat-checkbox-background svg path.mat-checkbox-checkmark-path{stroke:var(--white,#fff)!important}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--darkGrey,#666);opacity:.5}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{opacity:.5}", ":host.dark{display:inline-flex}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:transparent}:host.dark mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow,#ffed00)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label{color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--lightRed,#ff6161);margin-right:1px}:host.dark mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{border-color:var(--darkGrey,#666)!important}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--white,#fff);opacity:.7}:host.dark mat-checkbox.mat-checkbox-disabled.mat-checkbox-checked ::ng-deep .mat-checkbox-background{background-color:var(--darkGrey,#666)!important}"]
                }] }
    ];
    /** @nocollapse */
    DxcCheckboxComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcCheckboxComponent.propDecorators = {
        value: [{ type: Input }],
        theme: [{ type: Input }],
        checked: [{ type: Input }],
        disableRipple: [{ type: Input }],
        disabled: [{ type: Input }],
        required: [{ type: Input }],
        label: [{ type: Input }],
        name: [{ type: Input }],
        id: [{ type: Input }],
        labelPosition: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        arialabelledby: [{ type: Input }],
        onChange: [{ type: Output }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.light",] }],
        isDark: [{ type: HostBinding, args: ["class.dark",] }]
    };
    return DxcCheckboxComponent;
}());
export { DxcCheckboxComponent };
if (false) {
    /** @type {?} */
    DxcCheckboxComponent.prototype.value;
    /** @type {?} */
    DxcCheckboxComponent.prototype.theme;
    /** @type {?} */
    DxcCheckboxComponent.prototype.checked;
    /** @type {?} */
    DxcCheckboxComponent.prototype.disableRipple;
    /** @type {?} */
    DxcCheckboxComponent.prototype.disabled;
    /** @type {?} */
    DxcCheckboxComponent.prototype.required;
    /** @type {?} */
    DxcCheckboxComponent.prototype.label;
    /** @type {?} */
    DxcCheckboxComponent.prototype.name;
    /** @type {?} */
    DxcCheckboxComponent.prototype.id;
    /** @type {?} */
    DxcCheckboxComponent.prototype.labelPosition;
    /** @type {?} */
    DxcCheckboxComponent.prototype.margin;
    /** @type {?} */
    DxcCheckboxComponent.prototype.size;
    /** @type {?} */
    DxcCheckboxComponent.prototype.arialabelledby;
    /** @type {?} */
    DxcCheckboxComponent.prototype.onChange;
    /** @type {?} */
    DxcCheckboxComponent.prototype.className;
    /** @type {?} */
    DxcCheckboxComponent.prototype.isLight;
    /** @type {?} */
    DxcCheckboxComponent.prototype.isDark;
    /** @type {?} */
    DxcCheckboxComponent.prototype.renderedChecked;
    /** @type {?} */
    DxcCheckboxComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcCheckboxComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcCheckboxComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNoZWNrYm94LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtY2hlY2tib3gvZHhjLWNoZWNrYm94LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFDTCxNQUFNLEVBQ04sV0FBVyxFQUVaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDN0MsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFFcEM7SUEwRUUsOEJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBL0NQLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUluRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxJQUFJO1lBQ1gsS0FBSyxFQUFFLE9BQU87WUFDZCxPQUFPLEVBQUUsS0FBSztZQUNkLFFBQVEsRUFBRSxLQUFLO1lBQ2YsYUFBYSxFQUFFLEtBQUs7WUFDcEIsUUFBUSxFQUFFLEtBQUs7WUFDZixLQUFLLEVBQUUsSUFBSTtZQUNYLElBQUksRUFBRSxJQUFJO1lBQ1YsRUFBRSxFQUFFLElBQUk7WUFDUixhQUFhLEVBQUUsUUFBUTtZQUN2QixNQUFNLEVBQUUsSUFBSTtZQUNaLElBQUksRUFBRSxZQUFZO1NBQ25CLENBQUMsQ0FBQztRQUVILFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxPQUFPO1lBQ2QsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxNQUFNO1lBQ2xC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QkFDTCxLQUFLO3VCQUNMLEtBQUs7aUNBQ0wsS0FBSzsyQkFDTCxNQUFNOzRCQUVOLFdBQVcsU0FBQyxPQUFPOzBCQUNuQixXQUFXLFNBQUMsYUFBYTt5QkFDekIsV0FBVyxTQUFDLFlBQVk7O0lBeUszQiwyQkFBQztDQUFBLEFBck1ELElBcU1DO1NBM0xZLG9CQUFvQjs7O0lBQy9CLHFDQUF1Qjs7SUFDdkIscUNBQXVCOztJQUN2Qix1Q0FBMEI7O0lBQzFCLDZDQUFnQzs7SUFDaEMsd0NBQW9DOztJQUNwQyx3Q0FBb0M7O0lBQ3BDLHFDQUF1Qjs7SUFDdkIsb0NBQXNCOztJQUN0QixrQ0FBb0I7O0lBQ3BCLDZDQUErQjs7SUFDL0Isc0NBQXFCOztJQUNyQixvQ0FBbUI7O0lBQ25CLDhDQUFnQzs7SUFDaEMsd0NBQXNDOztJQUV0Qyx5Q0FBZ0M7O0lBQ2hDLHVDQUFvRDs7SUFDcEQsc0NBQW1EOztJQUVuRCwrQ0FBeUI7O0lBRXpCLDZDQWFHOztJQUVILHFDQU1FOzs7OztJQXFCVSxxQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBFdmVudEVtaXR0ZXIgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWNoZWNrYm94XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtY2hlY2tib3guY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtY2hlY2tib3guY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtbGlnaHQtY2hlY2tib3guY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1jaGVja2JveC5jb21wb25lbnQuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0NoZWNrYm94Q29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSB2YWx1ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgY2hlY2tlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuIHwgc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuIHwgc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWxQb3NpdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IGFueTtcclxuICBASW5wdXQoKSBhcmlhbGFiZWxsZWRieTogc3RyaW5nO1xyXG4gIEBPdXRwdXQoKSBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT47XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICByZW5kZXJlZENoZWNrZWQ6IGJvb2xlYW47XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdmFsdWU6IG51bGwsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgY2hlY2tlZDogZmFsc2UsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIGlkOiBudWxsLFxyXG4gICAgbGFiZWxQb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiXHJcbiAgfSk7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiMTIwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMucmVuZGVyZWRDaGVja2VkID0gdGhpcy5jaGVja2VkO1xyXG5cclxuICAgIHRoaXMubGFiZWxQb3NpdGlvbiA9PT0gXCJhZnRlclwiID8gXCJhZnRlclwiIDogXCJiZWZvcmVcIjtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkQ2hlY2tlZCA9IHRoaXMuY2hlY2tlZDtcclxuXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgaWYgKHRoaXMucmVxdWlyZWQgPT09IFwiXCIpIHtcclxuICAgICAgdGhpcy5yZXF1aXJlZCA9IHRydWU7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMucmVxdWlyZWQgPT09IFwiZmFsc2VcIikge1xyXG4gICAgICB0aGlzLnJlcXVpcmVkID0gZmFsc2U7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMucmVxdWlyZWQgPT09IFwidHJ1ZVwiKSB7XHJcbiAgICAgIHRoaXMucmVxdWlyZWQgPSB0cnVlO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLmRpc2FibGVkID09PSBcIlwiIHx8IHRoaXMuZGlzYWJsZWQgPT09IHRydWUpIHtcclxuICAgICAgdGhpcy5yZXF1aXJlZCA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25WYWx1ZUNoYW5nZSgkZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KCRldmVudC5jaGVja2VkKTtcclxuXHJcbiAgICBpZiAodGhpcy5jaGVja2VkID09PSB1bmRlZmluZWQgfHwgdGhpcy5jaGVja2VkID09PSBudWxsKSB7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRDaGVja2VkID0gJGV2ZW50LmNoZWNrZWQ7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkQ2hlY2tlZCA9ICRldmVudC5jaGVja2VkO1xyXG4gICAgICAkZXZlbnQuc291cmNlLmNoZWNrZWQgPSB0aGlzLnJlbmRlcmVkQ2hlY2tlZDtcclxuICAgICAgJGV2ZW50LnNvdXJjZS5fY2hlY2tlZCA9IHRoaXMucmVuZGVyZWRDaGVja2VkO1xyXG4gICAgICAkZXZlbnQuc291cmNlLl9pbnB1dEVsZW1lbnQubmF0aXZlRWxlbWVudC5jaGVja2VkID0gdGhpcy5yZW5kZXJlZENoZWNrZWQ7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChtYXJnaW4sIHNpemUpIHtcclxuICAgIGlmIChzaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbc2l6ZV19O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tzaXplXX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgc2V0VGV4dEFsaWduKGxhYmVsUG9zaXRpb24pIHtcclxuICAgIGlmIChsYWJlbFBvc2l0aW9uID09PSBcImJlZm9yZVwiKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgdGV4dC1hbGlnbjogZW5kO1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChcclxuICAgICAgaW5wdXRzLm1hcmdpbixcclxuICAgICAgaW5wdXRzLnNpemVcclxuICAgICl9XHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAubWF0LWNoZWNrYm94LWluZGV0ZXJtaW5hdGUubWF0LWFjY2VudCAubWF0LWNoZWNrYm94LWJhY2tncm91bmQsXHJcbiAgICAgIC5tYXQtY2hlY2tib3gtY2hlY2tlZC5tYXQtYWNjZW50IC5tYXQtY2hlY2tib3gtYmFja2dyb3VuZHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXllbGxvdykgIWltcG9ydGFudDtcclxuICAgICAgfVxyXG4gICAgICBtYXQtY2hlY2tib3gge1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIGxhYmVsLm1hdC1jaGVja2JveC1sYXlvdXQge1xyXG4gICAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgICB3aGl0ZS1zcGFjZTogbm9ybWFsO1xyXG5cclxuICAgICAgICAgIHNwYW4ubWF0LWNoZWNrYm94LWxhYmVsIHtcclxuICAgICAgICAgICAgd2lkdGg6IGNhbGMoMTAwJSAtIDUwcHgpO1xyXG4gICAgICAgICAgICB3b3JkLWJyZWFrOiBicmVhay13b3JkO1xyXG4gICAgICAgICAgICAke3RoaXMuc2V0VGV4dEFsaWduKGlucHV0cy5sYWJlbFBvc2l0aW9uKX1cclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAubWF0LWNoZWNrYm94LWlubmVyLWNvbnRhaW5lciB7XHJcbiAgICAgICAgICAgIG1hcmdpbjogMTBweCAxNXB4O1xyXG4gICAgICAgICAgICB3aWR0aDogMjBweDtcclxuICAgICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG5cclxuICAgICAgICAgICAgLm1hdC1jaGVja2JveC1iYWNrZ3JvdW5kLFxyXG4gICAgICAgICAgICAubWF0LWNoZWNrYm94LWZyYW1lIHtcclxuICAgICAgICAgICAgICBib3JkZXItcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIC5tYXQtY2hlY2tib3gtYmFja2dyb3VuZCB7XHJcbiAgICAgICAgICAgICAgc3ZnIHBhdGgge1xyXG4gICAgICAgICAgICAgICAgc3Ryb2tlOiBibGFjayAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgICAgICAgc3Ryb2tlLXdpZHRoOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAmLm1hdC1jaGVja2JveC1kaXNhYmxlZCB7XHJcbiAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1jaGVja2JveC1yaXBwbGUge1xyXG4gICAgICAgICAgbGVmdDogY2FsYyg1MCUgLSAyMy4zcHgpO1xyXG4gICAgICAgICAgdG9wOiBjYWxjKDUwJSAtIDIzLjNweCk7XHJcbiAgICAgICAgICBoZWlnaHQ6IDQ2LjZweDtcclxuICAgICAgICAgIHdpZHRoOiA0Ni42cHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAubWF0LXJpcHBsZS1lbGVtZW50Om5vdCgubWF0LWNoZWNrYm94LXBlcnNpc3RlbnQtcmlwcGxlKSB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDQ2LjZweCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgd2lkdGg6IDQ2LjZweCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgbGVmdDogMHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICB0b3A6IDBweCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgb3BhY2l0eTogMC4yNTtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5tYXQtY2hlY2tib3gtaW5uZXItY29udGFpbmVyOmZvY3VzIC5tYXQtY2hlY2tib3gtcGVyc2lzdGVudC1yaXBwbGUge1xyXG4gICAgICAgICAgb3BhY2l0eTogMC4xNTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==