/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-toggle/dxc-toggle.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter, HostBinding } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcToggleComponent = /** @class */ (function () {
    function DxcToggleComponent(utils) {
        this.utils = utils;
        this.disabled = false;
        this.disableRipple = false;
        this.iconPosition = "before";
        this.isLight = true;
        this.isDark = false;
        this.onClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            mode: "basic",
            theme: "light",
            disabled: false,
            disableRipple: false,
            label: "",
            iconSrc: "",
            iconPosition: "before",
            selected: false
        });
        this.sizes = {
            small: "42px",
            medium: "120px",
            large: "240px",
            fillParent: "100%",
            fitContent: "unset"
        };
    }
    /**
     * @return {?}
     */
    DxcToggleComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedSelected = this.selected;
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcToggleComponent.prototype.ngOnChanges = /**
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
        this.iconPosition === "after" ? "after" : "before";
        this.renderedSelected = this.selected;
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
    DxcToggleComponent.prototype.onClickHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClick.emit($event.source._checked);
        if (this.selected === undefined || this.selected === null) {
            this.renderedSelected = $event.source._checked;
        }
        else {
            $event.source._checked = this.renderedSelected;
        }
    };
    /**
     * @param {?} size
     * @return {?}
     */
    DxcToggleComponent.prototype.setPadding = /**
     * @param {?} size
     * @return {?}
     */
    function (size) {
        if (size === "small") {
            return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n        padding: 11px;\n      "], ["\n        padding: 11px;\n      "])));
        }
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n      padding: 12px 30px;\n    "], ["\n      padding: 12px 30px;\n    "])));
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcToggleComponent.prototype.calculateWidth = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcToggleComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n      mat-button-toggle {\n        ", "\n        ", "\n        white-space: normal;\n        .mat-button-toggle-button {\n          display: flex;\n          justify-content: center;\n        }\n        &.mat-button-toggle-disabled {\n          opacity: 0.5;\n          .mat-button-toggle-button {\n            cursor: not-allowed;\n          }\n        }\n        &.basic {\n          border: none;\n          height: 43px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n        &.outlined {\n          border: 2px solid;\n          height: 39px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n\n        .mat-button-toggle-label-content {\n          line-height: 1;\n          padding: 0px;\n        }\n\n        span.content {\n          display: flex;\n          align-items: center;\n          font-size: 14px;\n          font-family: \"Open Sans\", sans-serif;\n          text-transform: uppercase;\n          flex-direction: ", ";\n          &.icon-before {\n            img.spaced {\n              margin-right: 15px;\n            }\n          }\n          &.icon-after {\n            img.spaced {\n              margin-left: 15px;\n            }\n          }\n          img {\n            width: 20px;\n            height: 20px;\n          }\n        }\n      }\n    "], ["\n      mat-button-toggle {\n        ", "\n        ", "\n        white-space: normal;\n        .mat-button-toggle-button {\n          display: flex;\n          justify-content: center;\n        }\n        &.mat-button-toggle-disabled {\n          opacity: 0.5;\n          .mat-button-toggle-button {\n            cursor: not-allowed;\n          }\n        }\n        &.basic {\n          border: none;\n          height: 43px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n        &.outlined {\n          border: 2px solid;\n          height: 39px;\n          .mat-button-toggle-button {\n            ", "\n          }\n        }\n\n        .mat-button-toggle-label-content {\n          line-height: 1;\n          padding: 0px;\n        }\n\n        span.content {\n          display: flex;\n          align-items: center;\n          font-size: 14px;\n          font-family: \"Open Sans\", sans-serif;\n          text-transform: uppercase;\n          flex-direction: ",
            ";\n          &.icon-before {\n            img.spaced {\n              margin-right: 15px;\n            }\n          }\n          &.icon-after {\n            img.spaced {\n              margin-left: 15px;\n            }\n          }\n          img {\n            width: 20px;\n            height: 20px;\n          }\n        }\n      }\n    "])), this.calculateWidth(inputs), this.utils.getMargins(inputs.margin), this.setPadding(inputs.size), this.setPadding(inputs.size), inputs.iconPosition === "after"
            ? "row-reverse"
            : "row");
    };
    DxcToggleComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-toggle",
                    template: "<mat-button-toggle\r\n  [ngClass]=\"[mode === 'outlined' ? 'outlined' : 'basic']\"\r\n  [checked]=\"renderedSelected\"\r\n  (change)=\"onClickHandler($event)\"\r\n  [disabled]=\"disabled\"\r\n  [disableRipple]=\"disableRipple\"\r\n>\r\n  <span\r\n    class=\"content\"\r\n    [ngClass]=\"[iconPosition === 'after' ? 'icon-after' : 'icon-before', label ? 'labelContainer' : 'iconContainer']\"\r\n  >\r\n    <img\r\n      [ngClass]=\"[label ? 'spaced' : '']\"\r\n      *ngIf=\"iconSrc\"\r\n      src=\"{{ iconSrc }}\"\r\n    />\r\n    <span *ngIf=\"label\" class=\"label\">{{ label }}</span>\r\n  </span>\r\n</mat-button-toggle>\r\n",
                    providers: [CssUtils],
                    styles: [":host.dxc-light mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow,#ffed00);opacity:.3}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow,#ffed00)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--black,#000);color:var(--yellow,#ffed00)}:host.dxc-light mat-button-toggle.outlined{background-color:transparent}:host.dxc-light mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined{background-color:var(--darkWhite,#eee)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--lightGrey,#d9d9d9)}", ":host.dxc-dark mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite,#eee)}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow,#ffed00);opacity:.3}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--lightBlack,lightBlack);color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.outlined{background-color:transparent;color:var(--white,#fff);border-color:var(--white,#fff)}:host.dxc-dark mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey,#666)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined{background-color:transparent;border-color:var(--yellow,#ffed00)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey,#666)}"]
                }] }
    ];
    /** @nocollapse */
    DxcToggleComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcToggleComponent.propDecorators = {
        mode: [{ type: Input }],
        theme: [{ type: Input }],
        disabled: [{ type: Input }],
        disableRipple: [{ type: Input }],
        label: [{ type: Input }],
        iconSrc: [{ type: Input }],
        iconPosition: [{ type: Input }],
        selected: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.dxc-light",] }],
        isDark: [{ type: HostBinding, args: ["class.dxc-dark",] }],
        onClick: [{ type: Output }]
    };
    return DxcToggleComponent;
}());
export { DxcToggleComponent };
if (false) {
    /** @type {?} */
    DxcToggleComponent.prototype.mode;
    /** @type {?} */
    DxcToggleComponent.prototype.theme;
    /** @type {?} */
    DxcToggleComponent.prototype.disabled;
    /** @type {?} */
    DxcToggleComponent.prototype.disableRipple;
    /** @type {?} */
    DxcToggleComponent.prototype.label;
    /** @type {?} */
    DxcToggleComponent.prototype.iconSrc;
    /** @type {?} */
    DxcToggleComponent.prototype.iconPosition;
    /** @type {?} */
    DxcToggleComponent.prototype.selected;
    /** @type {?} */
    DxcToggleComponent.prototype.margin;
    /** @type {?} */
    DxcToggleComponent.prototype.size;
    /** @type {?} */
    DxcToggleComponent.prototype.className;
    /** @type {?} */
    DxcToggleComponent.prototype.isLight;
    /** @type {?} */
    DxcToggleComponent.prototype.isDark;
    /** @type {?} */
    DxcToggleComponent.prototype.onClick;
    /** @type {?} */
    DxcToggleComponent.prototype.renderedSelected;
    /** @type {?} */
    DxcToggleComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcToggleComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcToggleComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRvZ2dsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRvZ2dsZS9keGMtdG9nZ2xlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsRUFHWixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVwQztJQXlDRSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUE3QjFCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsa0JBQWEsR0FBWSxLQUFLLENBQUM7UUFHL0IsaUJBQVksR0FBVyxRQUFRLENBQUM7UUFPVCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFFdEMsWUFBTyxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBSXRFLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLE9BQU87WUFDYixLQUFLLEVBQUUsT0FBTztZQUNkLFFBQVEsRUFBRSxLQUFLO1lBQ2YsYUFBYSxFQUFFLEtBQUs7WUFDcEIsS0FBSyxFQUFFLEVBQUU7WUFDVCxPQUFPLEVBQUUsRUFBRTtZQUNYLFlBQVksRUFBRSxRQUFRO1lBQ3RCLFFBQVEsRUFBRSxLQUFLO1NBQ2hCLENBQUMsQ0FBQztRQXNDSCxVQUFLLEdBQUc7WUFDTixLQUFLLEVBQUUsTUFBTTtZQUNiLE1BQU0sRUFBRSxPQUFPO1lBQ2YsS0FBSyxFQUFFLE9BQU87WUFDZCxVQUFVLEVBQUUsTUFBTTtZQUNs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XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXRvZ2dsZVwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXRvZ2dsZS5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC10b2dnbGUuY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay10b2dnbGUuY29tcG9uZW50LnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUb2dnbGVDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgZGlzYWJsZVJpcHBsZTogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25Qb3NpdGlvbjogc3RyaW5nID0gXCJiZWZvcmVcIjtcclxuICBASW5wdXQoKSBzZWxlY3RlZDogYm9vbGVhbjtcclxuXHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgc2l6ZTogc3RyaW5nO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZHhjLWxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBAT3V0cHV0KCkgcHVibGljIG9uQ2xpY2s6IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIHJlbmRlcmVkU2VsZWN0ZWQ6IGJvb2xlYW47XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbW9kZTogXCJiYXNpY1wiLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIGRpc2FibGVSaXBwbGU6IGZhbHNlLFxyXG4gICAgbGFiZWw6IFwiXCIsXHJcbiAgICBpY29uU3JjOiBcIlwiLFxyXG4gICAgaWNvblBvc2l0aW9uOiBcImJlZm9yZVwiLFxyXG4gICAgc2VsZWN0ZWQ6IGZhbHNlXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkU2VsZWN0ZWQgPSB0aGlzLnNlbGVjdGVkO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcblxyXG4gICAgdGhpcy5pY29uUG9zaXRpb24gPT09IFwiYWZ0ZXJcIiA/IFwiYWZ0ZXJcIiA6IFwiYmVmb3JlXCI7XHJcbiAgICB0aGlzLnJlbmRlcmVkU2VsZWN0ZWQgPSB0aGlzLnNlbGVjdGVkO1xyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50LnNvdXJjZS5fY2hlY2tlZCk7XHJcbiAgICBpZiAodGhpcy5zZWxlY3RlZCA9PT0gdW5kZWZpbmVkIHx8IHRoaXMuc2VsZWN0ZWQgPT09IG51bGwpe1xyXG4gICAgICB0aGlzLnJlbmRlcmVkU2VsZWN0ZWQgPSAkZXZlbnQuc291cmNlLl9jaGVja2VkO1xyXG4gICAgfWVsc2V7XHJcbiAgICAgICRldmVudC5zb3VyY2UuX2NoZWNrZWQgPSB0aGlzLnJlbmRlcmVkU2VsZWN0ZWQ7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjQycHhcIixcclxuICAgIG1lZGl1bTogXCIxMjBweFwiLFxyXG4gICAgbGFyZ2U6IFwiMjQwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgc2V0UGFkZGluZyhzaXplKSB7XHJcbiAgICBpZiAoc2l6ZSA9PT0gXCJzbWFsbFwiKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgcGFkZGluZzogMTFweDtcclxuICAgICAgYDtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHBhZGRpbmc6IDEycHggMzBweDtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIpIHtcclxuICAgICAgcmV0dXJuIHRoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKTtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbaW5wdXRzLnNpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBtYXQtYnV0dG9uLXRvZ2dsZSB7XHJcbiAgICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcclxuICAgICAgICAubWF0LWJ1dHRvbi10b2dnbGUtYnV0dG9uIHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICB9XHJcbiAgICAgICAgJi5tYXQtYnV0dG9uLXRvZ2dsZS1kaXNhYmxlZCB7XHJcbiAgICAgICAgICBvcGFjaXR5OiAwLjU7XHJcbiAgICAgICAgICAubWF0LWJ1dHRvbi10b2dnbGUtYnV0dG9uIHtcclxuICAgICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgJi5iYXNpYyB7XHJcbiAgICAgICAgICBib3JkZXI6IG5vbmU7XHJcbiAgICAgICAgICBoZWlnaHQ6IDQzcHg7XHJcbiAgICAgICAgICAubWF0LWJ1dHRvbi10b2dnbGUtYnV0dG9uIHtcclxuICAgICAgICAgICAgJHt0aGlzLnNldFBhZGRpbmcoaW5wdXRzLnNpemUpfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICAmLm91dGxpbmVkIHtcclxuICAgICAgICAgIGJvcmRlcjogMnB4IHNvbGlkO1xyXG4gICAgICAgICAgaGVpZ2h0OiAzOXB4O1xyXG4gICAgICAgICAgLm1hdC1idXR0b24tdG9nZ2xlLWJ1dHRvbiB7XHJcbiAgICAgICAgICAgICR7dGhpcy5zZXRQYWRkaW5nKGlucHV0cy5zaXplKX1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5tYXQtYnV0dG9uLXRvZ2dsZS1sYWJlbC1jb250ZW50IHtcclxuICAgICAgICAgIGxpbmUtaGVpZ2h0OiAxO1xyXG4gICAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgc3Bhbi5jb250ZW50IHtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAgZm9udC1zaXplOiAxNHB4O1xyXG4gICAgICAgICAgZm9udC1mYW1pbHk6IFwiT3BlbiBTYW5zXCIsIHNhbnMtc2VyaWY7XHJcbiAgICAgICAgICB0ZXh0LXRyYW5zZm9ybTogdXBwZXJjYXNlO1xyXG4gICAgICAgICAgZmxleC1kaXJlY3Rpb246ICR7aW5wdXRzLmljb25Qb3NpdGlvbiA9PT0gXCJhZnRlclwiXHJcbiAgICAgICAgICAgID8gXCJyb3ctcmV2ZXJzZVwiXHJcbiAgICAgICAgICAgIDogXCJyb3dcIn07XHJcbiAgICAgICAgICAmLmljb24tYmVmb3JlIHtcclxuICAgICAgICAgICAgaW1nLnNwYWNlZCB7XHJcbiAgICAgICAgICAgICAgbWFyZ2luLXJpZ2h0OiAxNXB4O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAmLmljb24tYWZ0ZXIge1xyXG4gICAgICAgICAgICBpbWcuc3BhY2VkIHtcclxuICAgICAgICAgICAgICBtYXJnaW4tbGVmdDogMTVweDtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaW1nIHtcclxuICAgICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICAgIGhlaWdodDogMjBweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==