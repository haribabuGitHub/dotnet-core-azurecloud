/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-radio/dxc-radio.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, HostBinding } from "@angular/core";
import { EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcRadioComponent = /** @class */ (function () {
    function DxcRadioComponent(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            checked: false,
            theme: "light",
            disabled: false,
            disableRipple: false,
            label: null,
            name: "",
            required: false,
            labelPosition: "after",
            margin: null,
            size: "medium"
        });
        this.sizes = {
            small: "120px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
        this.checkedChange = new EventEmitter();
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcRadioComponent.prototype.ngOnChanges = /**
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
        this.labelPosition === "before" ? "before" : "after";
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
     * @param {?} inputs
     * @return {?}
     */
    DxcRadioComponent.prototype.calculateWidth = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        if (inputs.size === "fillParent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      width: ", ";\n    "], ["\n      width: ", ";\n    "])), this.sizes[inputs.size]);
    };
    /**
     * @return {?}
     */
    DxcRadioComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcRadioComponent.prototype.onChange = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.checkedChange.emit(event.source.checked);
    };
    /**
     * @param {?} labelPosition
     * @return {?}
     */
    DxcRadioComponent.prototype.setTextAlign = /**
     * @param {?} labelPosition
     * @return {?}
     */
    function (labelPosition) {
        if (labelPosition === "before") {
            return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n        text-align: end;\n      "], ["\n        text-align: end;\n      "])));
        }
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcRadioComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["\n      display: inline-flex;\n\n      ", "\n      ", "\n      mat-radio-button {\n        width: 100%;\n        .mat-radio-label {\n          white-space: normal;\n          .mat-radio-label-content {\n            padding: 0px !important;\n            width: calc(100% - 50px);\n            ", "\n          }\n          .mat-radio-required {\n            margin-right: 1px;\n          }\n          display: inline-flex;\n          align-items: center;\n\n          .mat-radio-container {\n            ", "\n\n            .mat-radio-frame {\n              border-radius: 4px;\n            }\n          }\n        }\n\n        &.mat-radio-disabled {\n          .mat-radio-label {\n            cursor: not-allowed;\n          }\n        }\n      }\n    "], ["\n      display: inline-flex;\n\n      ", "\n      ", "\n      mat-radio-button {\n        width: 100%;\n        .mat-radio-label {\n          white-space: normal;\n          .mat-radio-label-content {\n            padding: 0px !important;\n            width: calc(100% - 50px);\n            ", "\n          }\n          .mat-radio-required {\n            margin-right: 1px;\n          }\n          display: inline-flex;\n          align-items: center;\n\n          .mat-radio-container {\n            ",
            "\n\n            .mat-radio-frame {\n              border-radius: 4px;\n            }\n          }\n        }\n\n        &.mat-radio-disabled {\n          .mat-radio-label {\n            cursor: not-allowed;\n          }\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.calculateWidth(inputs), this.setTextAlign(inputs.labelPosition), inputs.labelPosition === "after"
            ? css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n                margin-right: 15px;\n                margin-left: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "], ["\n                margin-right: 15px;\n                margin-left: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "]))) : inputs.labelPosition === "before"
            ? css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n                margin-left: 15px;\n                margin-right: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "], ["\n                margin-left: 15px;\n                margin-right: 15px;\n                margin-top: 10px;\n                margin-bottom: 10px;\n              "]))) : css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject([""], [""]))));
    };
    DxcRadioComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-radio",
                    template: "<mat-radio-button\r\n  theme\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'after'\"\r\n  [disabled]=\"disabled\"\r\n  [name]=\"name\"\r\n  [required]=\"required\"\r\n  (change)=\"onChange($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [checked]=\"checked\"\r\n>\r\n<span *ngIf=\"label\" [ngClass] = \"labelPosition === 'before' ? 'label-before' : 'label-after'\">\r\n  <span *ngIf=\"required\" class=\"mat-radio-required\" >*</span>\r\n  <span>{{label}}</span>\r\n</span>\r\n</mat-radio-button>\r\n",
                    providers: [CssUtils],
                    styles: [":host.light{display:-webkit-inline-box;display:inline-flex}:host.light ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--darkRed)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout{display:-webkit-inline-box;display:inline-flex;-webkit-box-align:center;align-items:center}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container{margin:10px 15px;width:24px;height:24px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-frame{border-radius:4px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background svg path{stroke:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background .mat-radio-button-mixedmark{background-color:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{background-color:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--black)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.1;background-color:var(--darkGrey)}", ":host.dark ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--lightRed)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-mixedmark{background-color:var(--black)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-label-content{color:var(--white)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--white)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{border-color:var(--yellow);background-color:var(--yellow)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.25;background-color:var(--darkGrey)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-label-content{color:var(--darkGrey)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-outer-circle{border-color:var(--darkGrey)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-inner-circle{background-color:var(--darkGrey)}"]
                }] }
    ];
    /** @nocollapse */
    DxcRadioComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcRadioComponent.propDecorators = {
        checked: [{ type: Input }],
        theme: [{ type: Input }],
        disableRipple: [{ type: Input }],
        disabled: [{ type: Input }],
        label: [{ type: Input }],
        name: [{ type: Input }],
        required: [{ type: Input }],
        labelPosition: [{ type: Input }],
        checkedChange: [{ type: Output }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.light",] }],
        isDark: [{ type: HostBinding, args: ["class.dark",] }]
    };
    return DxcRadioComponent;
}());
export { DxcRadioComponent };
if (false) {
    /** @type {?} */
    DxcRadioComponent.prototype.checked;
    /** @type {?} */
    DxcRadioComponent.prototype.theme;
    /** @type {?} */
    DxcRadioComponent.prototype.disableRipple;
    /** @type {?} */
    DxcRadioComponent.prototype.disabled;
    /** @type {?} */
    DxcRadioComponent.prototype.label;
    /** @type {?} */
    DxcRadioComponent.prototype.name;
    /** @type {?} */
    DxcRadioComponent.prototype.required;
    /** @type {?} */
    DxcRadioComponent.prototype.labelPosition;
    /** @type {?} */
    DxcRadioComponent.prototype.checkedChange;
    /** @type {?} */
    DxcRadioComponent.prototype.margin;
    /** @type {?} */
    DxcRadioComponent.prototype.size;
    /** @type {?} */
    DxcRadioComponent.prototype.className;
    /** @type {?} */
    DxcRadioComponent.prototype.isLight;
    /** @type {?} */
    DxcRadioComponent.prototype.isDark;
    /** @type {?} */
    DxcRadioComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcRadioComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcRadioComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXJhZGlvLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtcmFkaW8vZHhjLXJhZGlvLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFDTCxNQUFNLEVBQ04sV0FBVyxFQUVaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDN0MsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFFcEM7SUFnRUUsMkJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBekNQLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUVuRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLE9BQU8sRUFBRSxLQUFLO1lBQ2QsS0FBSyxFQUFFLE9BQU87WUFDZCxRQUFRLEVBQUUsS0FBSztZQUNmLGFBQWEsRUFBRSxLQUFLO1lBQ3BCLEtBQUssRUFBRSxJQUFJO1lBQ1gsSUFBSSxFQUFFLEVBQUU7WUFDUixRQUFRLEVBQUUsS0FBSztZQUNmLGFBQWEsRUFBRSxPQUFPO1lBQ3RCLE1BQU0sRUFBRSxJQUFJO1lBQ1osSUFBSSxFQUFFLFFBQVE7U0FDZixDQUFDLENBQUM7UUFFSCxVQUFLLEdBQUc7WUFDTixLQUFLLEVBQUUsT0FBTztZQUNkLE1BQU0sRUFBRSxPQUFPO1lBQ2YsS0FBSyxFQUFFLE9BQU87WUFDZCxVQUFVLEVBQUUsTUFBTTtZQUNsQixVQUFVLEVBQUUsT0FBTztTQUNwQixDQUFDO1FBb0JBLElBQUksQ0FBQyxhQUFhLEdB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LFFBQVEsRUFBRSxXQUFXO29CQUNyQixnaEJBQXlDO29CQUt6QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2lCQUN0Qjs7OztnQkFWUSxRQUFROzs7MEJBWWQsS0FBSzt3QkFDTCxLQUFLO2dDQUNMLEtBQUs7MkJBQ0wsS0FBSzt3QkFDTCxLQUFLO3VCQUNMLEtBQUs7MkJBQ0wsS0FBSztnQ0FDTCxLQUFLO2dDQUNMLE1BQU07eUJBQ04sS0FBSzt1QkFDTCxLQUFLOzRCQUVMLFdBQVcsU0FBQyxPQUFPOzBCQUNuQixXQUFXLFNBQUMsYUFBYTt5QkFDekIsV0FBVyxTQUFDLFlBQVk7O0lBeUgzQix3QkFBQztDQUFBLEFBakpELElBaUpDO1NBeElZLGlCQUFpQjs7O0lBQzVCLG9DQUEwQjs7SUFDMUIsa0NBQXVCOztJQUN2QiwwQ0FBZ0M7O0lBQ2hDLHFDQUFvQzs7SUFDcEMsa0NBQXVCOztJQUN2QixpQ0FBc0I7O0lBQ3RCLHFDQUFvQzs7SUFDcEMsMENBQStCOztJQUMvQiwwQ0FBMkM7O0lBQzNDLG1DQUF3Qjs7SUFDeEIsaUNBQXNCOztJQUV0QixzQ0FBZ0M7O0lBQ2hDLG9DQUFvRDs7SUFDcEQsbUNBQW1EOztJQUVuRCwwQ0FXRzs7SUFFSCxrQ0FNRTs7Ozs7SUFtQlUsa0NBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRXZlbnRFbWl0dGVyIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1yYWRpb1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXJhZGlvLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LXJhZGlvLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstcmFkaW8uY29tcG9uZW50LnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNSYWRpb0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgY2hlY2tlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW4gfCBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgcmVxdWlyZWQ6IGJvb2xlYW4gfCBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWxQb3NpdGlvbjogc3RyaW5nO1xyXG4gIEBPdXRwdXQoKSBjaGVja2VkQ2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PjtcclxuICBASW5wdXQoKSBtYXJnaW46IHN0cmluZztcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIGNoZWNrZWQ6IGZhbHNlLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICAgIGRpc2FibGVSaXBwbGU6IGZhbHNlLFxyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBuYW1lOiBcIlwiLFxyXG4gICAgcmVxdWlyZWQ6IGZhbHNlLFxyXG4gICAgbGFiZWxQb3NpdGlvbjogXCJhZnRlclwiLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJtZWRpdW1cIlxyXG4gIH0pO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjEyMHB4XCIsXHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIlxyXG4gIH07XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmxhYmVsUG9zaXRpb24gPT09IFwiYmVmb3JlXCIgPyBcImJlZm9yZVwiIDogXCJhZnRlclwiO1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHtcclxuICAgIHRoaXMuY2hlY2tlZENoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXIoKTtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dHMpO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tpbnB1dHMuc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG9uQ2hhbmdlKGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMuY2hlY2tlZENoYW5nZS5lbWl0KGV2ZW50LnNvdXJjZS5jaGVja2VkKTtcclxuICB9XHJcblxyXG4gIHNldFRleHRBbGlnbihsYWJlbFBvc2l0aW9uKXtcclxuICAgIGlmKGxhYmVsUG9zaXRpb249PT1cImJlZm9yZVwiKSB7XHJcbiAgICAgIHJldHVybiBjc3MgYFxyXG4gICAgICAgIHRleHQtYWxpZ246IGVuZDtcclxuICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG5cclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICBtYXQtcmFkaW8tYnV0dG9uIHtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICAubWF0LXJhZGlvLWxhYmVsIHtcclxuICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgICAubWF0LXJhZGlvLWxhYmVsLWNvbnRlbnQge1xyXG4gICAgICAgICAgICBwYWRkaW5nOiAwcHggIWltcG9ydGFudDtcclxuICAgICAgICAgICAgd2lkdGg6IGNhbGMoMTAwJSAtIDUwcHgpO1xyXG4gICAgICAgICAgICAke3RoaXMuc2V0VGV4dEFsaWduKGlucHV0cy5sYWJlbFBvc2l0aW9uKX1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5tYXQtcmFkaW8tcmVxdWlyZWQge1xyXG4gICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDFweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuXHJcbiAgICAgICAgICAubWF0LXJhZGlvLWNvbnRhaW5lciB7XHJcbiAgICAgICAgICAgICR7aW5wdXRzLmxhYmVsUG9zaXRpb24gPT09IFwiYWZ0ZXJcIlxyXG4gICAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICAgIG1hcmdpbi1yaWdodDogMTVweDtcclxuICAgICAgICAgICAgICAgIG1hcmdpbi1sZWZ0OiAxNXB4O1xyXG4gICAgICAgICAgICAgICAgbWFyZ2luLXRvcDogMTBweDtcclxuICAgICAgICAgICAgICAgIG1hcmdpbi1ib3R0b206IDEwcHg7XHJcbiAgICAgICAgICAgICAgYFxyXG4gICAgICAgICAgICA6IGlucHV0cy5sYWJlbFBvc2l0aW9uID09PSBcImJlZm9yZVwiXHJcbiAgICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgICAgbWFyZ2luLWxlZnQ6IDE1cHg7XHJcbiAgICAgICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDE1cHg7XHJcbiAgICAgICAgICAgICAgICBtYXJnaW4tdG9wOiAxMHB4O1xyXG4gICAgICAgICAgICAgICAgbWFyZ2luLWJvdHRvbTogMTBweDtcclxuICAgICAgICAgICAgICBgXHJcbiAgICAgICAgICAgIDogY3NzYGB9XHJcblxyXG4gICAgICAgICAgICAubWF0LXJhZGlvLWZyYW1lIHtcclxuICAgICAgICAgICAgICBib3JkZXItcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICYubWF0LXJhZGlvLWRpc2FibGVkIHtcclxuICAgICAgICAgIC5tYXQtcmFkaW8tbGFiZWwge1xyXG4gICAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19