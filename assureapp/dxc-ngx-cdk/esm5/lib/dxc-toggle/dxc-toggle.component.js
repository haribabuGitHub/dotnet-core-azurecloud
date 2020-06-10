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
    function () { };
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
        this.onClick.emit($event);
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
                    template: "<mat-button-toggle\r\n  [ngClass]=\"[mode === 'outlined' ? 'outlined' : 'basic']\"\r\n  checked=\"{{selected}}\"\r\n  (change)=\"onClickHandler($event)\"\r\n  disabled=\"{{disabled}}\"\r\n  disableRipple=\"{{disableRipple}}\"\r\n  theme\r\n>\r\n  <span\r\n    class=\"content\"\r\n    [ngClass]=\"[iconPosition === 'after' ? 'icon-after' : 'icon-before', label ? 'labelContainer' : 'iconContainer']\"\r\n  >\r\n    <img\r\n      [ngClass]=\"[label ? 'spaced' : '']\"\r\n      *ngIf=\"iconSrc\"\r\n      src=\"{{ iconSrc }}\"\r\n    />\r\n    <span *ngIf=\"label\" class=\"label\">{{ label }}</span>\r\n  </span>\r\n</mat-button-toggle>\r\n",
                    providers: [CssUtils],
                    styles: [":host.dxc-light mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.3}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite)}:host.dxc-light mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow);opacity:.3}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--black);color:var(--yellow)}:host.dxc-light mat-button-toggle.outlined{background-color:transparent}:host.dxc-light mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkWhite)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined{background-color:var(--darkWhite)}:host.dxc-light mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--lightGrey)}", ":host.dxc-dark mat-button-toggle ::ng-deep .mat-ripple-element{background-color:var(--white);opacity:.3}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked){background-color:var(--darkWhite)}:host.dxc-dark mat-button-toggle.basic:not(.mat-button-toggle-checked) ::ng-deep .mat-ripple-element{background-color:var(--yellow);opacity:.3}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic{background-color:var(--yellow)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.basic:hover:not(.mat-button-toggle-disabled){background-color:var(--lightBlack);color:var(--yellow)}:host.dxc-dark mat-button-toggle.outlined{background-color:transparent;color:var(--white);border-color:var(--white)}:host.dxc-dark mat-button-toggle.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined{background-color:transparent;border-color:var(--yellow)}:host.dxc-dark mat-button-toggle.mat-button-toggle-checked.outlined:hover:not(.mat-button-toggle-disabled){background-color:var(--darkGrey)}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRvZ2dsZS5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRvZ2dsZS9keGMtdG9nZ2xlLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxNQUFNLEVBQ04sWUFBWSxFQUNaLFdBQVcsRUFHWixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVwQztJQXVDRSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUEzQjFCLGFBQVEsR0FBWSxLQUFLLENBQUM7UUFDMUIsa0JBQWEsR0FBWSxLQUFLLENBQUM7UUFHL0IsaUJBQVksR0FBVyxRQUFRLENBQUM7UUFPVCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFFdEMsWUFBTyxHQUFzQixJQUFJLFlBQVksRUFBTyxDQUFDO1FBRXRFLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLE9BQU87WUFDYixLQUFLLEVBQUUsT0FBTztZQUNkLFFBQVEsRUFBRSxLQUFLO1lBQ2YsYUFBYSxFQUFFLEtBQUs7WUFDcEIsS0FBSyxFQUFFLEVBQUU7WUFDVCxPQUFPLEVBQUUsRUFBRTtZQUNYLFlBQVksRUFBRSxRQUFRO1lBQ3RCLFFBQVEsRUFBRSxLQUFLO1NBQ2hCLENBQUMsQ0FBQztRQTRCSCxVQUFLLEdBQUc7WUFDTixLQUFLLEVBQUUsTUFBTTtZQUNiLE1BQU0sRUFBRSxPQUFPO1lBQ2YsS0FBSyxFQUFFLE9BQU87WUFDZCxVQUFVLEVBQUUsTUFBTTtZQUNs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QUNMLEtBQUs7Z0NBQ0wsS0FBSzt3QkFDTCxLQUFLOzBCQUNMLEtBQUs7K0JBQ0wsS0FBSzsyQkFDTCxLQUFLO3lCQUVMLEtBQUs7dUJBQ0wsS0FBSzs0QkFFTCxXQUFXLFNBQUMsT0FBTzswQkFDbkIsV0FBVyxTQUFDLGlCQUFpQjt5QkFDN0IsV0FBVyxTQUFDLGdCQUFnQjswQkFFNUIsTUFBTTs7SUFrSVQseUJBQUM7Q0FBQSxBQTVKRCxJQTRKQztTQW5KWSxrQkFBa0I7OztJQUM3QixrQ0FBc0I7O0lBQ3RCLG1DQUF1Qjs7SUFDdkIsc0NBQW1DOztJQUNuQywyQ0FBd0M7O0lBQ3hDLG1DQUF1Qjs7SUFDdkIscUNBQXlCOztJQUN6QiwwQ0FBeUM7O0lBQ3pDLHNDQUEyQjs7SUFFM0Isb0NBQXFCOztJQUNyQixrQ0FBc0I7O0lBRXRCLHVDQUFnQzs7SUFDaEMscUNBQXdEOztJQUN4RCxvQ0FBdUQ7O0lBRXZELHFDQUFzRTs7SUFFdEUsMkNBU0c7O0lBNEJILG1DQU1FOzs7OztJQWhDVSxtQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10b2dnbGVcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10b2dnbGUuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtbGlnaHQtdG9nZ2xlLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstdG9nZ2xlLmNvbXBvbmVudC5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVG9nZ2xlQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBASW5wdXQoKSBtb2RlOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XHJcbiAgQElucHV0KCkgc2VsZWN0ZWQ6IGJvb2xlYW47XHJcblxyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmR4Yy1saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5keGMtZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQE91dHB1dCgpIHB1YmxpYyBvbkNsaWNrOiBFdmVudEVtaXR0ZXI8YW55PiA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1vZGU6IFwiYmFzaWNcIixcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiBmYWxzZSxcclxuICAgIGxhYmVsOiBcIlwiLFxyXG4gICAgaWNvblNyYzogXCJcIixcclxuICAgIGljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIHNlbGVjdGVkOiBmYWxzZVxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge31cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuaWNvblBvc2l0aW9uID09PSBcImFmdGVyXCIgPyBcImFmdGVyXCIgOiBcImJlZm9yZVwiO1xyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjEyMHB4XCIsXHJcbiAgICBsYXJnZTogXCIyNDBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCJcclxuICB9O1xyXG5cclxuICBzZXRQYWRkaW5nKHNpemUpIHtcclxuICAgIGlmIChzaXplID09PSBcInNtYWxsXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBwYWRkaW5nOiAxMXB4O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgcGFkZGluZzogMTJweCAzMHB4O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIG1hdC1idXR0b24tdG9nZ2xlIHtcclxuICAgICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgICB3aGl0ZS1zcGFjZTogbm9ybWFsO1xyXG4gICAgICAgIC5tYXQtYnV0dG9uLXRvZ2dsZS1idXR0b24ge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIH1cclxuICAgICAgICAmLm1hdC1idXR0b24tdG9nZ2xlLWRpc2FibGVkIHtcclxuICAgICAgICAgIG9wYWNpdHk6IDAuNTtcclxuICAgICAgICAgIC5tYXQtYnV0dG9uLXRvZ2dsZS1idXR0b24ge1xyXG4gICAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICAmLmJhc2ljIHtcclxuICAgICAgICAgIGJvcmRlcjogbm9uZTtcclxuICAgICAgICAgIGhlaWdodDogNDNweDtcclxuICAgICAgICAgIC5tYXQtYnV0dG9uLXRvZ2dsZS1idXR0b24ge1xyXG4gICAgICAgICAgICAke3RoaXMuc2V0UGFkZGluZyhpbnB1dHMuc2l6ZSl9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYub3V0bGluZWQge1xyXG4gICAgICAgICAgYm9yZGVyOiAycHggc29saWQ7XHJcbiAgICAgICAgICBoZWlnaHQ6IDM5cHg7XHJcbiAgICAgICAgICAubWF0LWJ1dHRvbi10b2dnbGUtYnV0dG9uIHtcclxuICAgICAgICAgICAgJHt0aGlzLnNldFBhZGRpbmcoaW5wdXRzLnNpemUpfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1idXR0b24tdG9nZ2xlLWxhYmVsLWNvbnRlbnQge1xyXG4gICAgICAgICAgbGluZS1oZWlnaHQ6IDE7XHJcbiAgICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBzcGFuLmNvbnRlbnQge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBmb250LXNpemU6IDE0cHg7XHJcbiAgICAgICAgICBmb250LWZhbWlseTogXCJPcGVuIFNhbnNcIiwgc2Fucy1zZXJpZjtcclxuICAgICAgICAgIHRleHQtdHJhbnNmb3JtOiB1cHBlcmNhc2U7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogJHtpbnB1dHMuaWNvblBvc2l0aW9uID09PSBcImFmdGVyXCJcclxuICAgICAgICAgICAgPyBcInJvdy1yZXZlcnNlXCJcclxuICAgICAgICAgICAgOiBcInJvd1wifTtcclxuICAgICAgICAgICYuaWNvbi1iZWZvcmUge1xyXG4gICAgICAgICAgICBpbWcuc3BhY2VkIHtcclxuICAgICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDE1cHg7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgICYuaWNvbi1hZnRlciB7XHJcbiAgICAgICAgICAgIGltZy5zcGFjZWQge1xyXG4gICAgICAgICAgICAgIG1hcmdpbi1sZWZ0OiAxNXB4O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpbWcge1xyXG4gICAgICAgICAgICB3aWR0aDogMjBweDtcclxuICAgICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19