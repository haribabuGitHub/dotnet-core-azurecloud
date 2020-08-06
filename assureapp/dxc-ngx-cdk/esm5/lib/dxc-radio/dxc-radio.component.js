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
import { CssUtils } from '../utils';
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
            size: "fitContent",
            value: null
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
        this.renderedChecked = this.checked;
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
        this.renderedChecked = this.checked;
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcRadioComponent.prototype.onValueChange = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onChange.emit($event.source.checked);
        if (this.checked === undefined || this.checked === null) {
            this.renderedChecked = $event.source.checked;
        }
        else {
            $event.source.checked = this.renderedChecked;
            $event.source._inputElement.nativeElement.checked = this.renderedChecked;
        }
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
    /**
     * @return {?}
     */
    DxcRadioComponent.prototype.ngOnDestroy = /**
     * @return {?}
     */
    function () {
        this.utils = null;
    };
    DxcRadioComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-radio",
                    template: "<mat-radio-button\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'after'\"\r\n  [disabled]=\"disabled\"\r\n  [name]=\"name\"\r\n  [required]=\"required\"\r\n  (change)=\"onValueChange($event)\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [checked]=\"renderedChecked\"\r\n  [value]=\"value\"\r\n>\r\n<span *ngIf=\"label\" [ngClass] = \"labelPosition === 'before' ? 'label-before' : 'label-after'\">\r\n  <span *ngIf=\"required\" class=\"mat-radio-required\" >*</span>\r\n  <span>{{label}}</span>\r\n</span>\r\n</mat-radio-button>\r\n",
                    providers: [CssUtils],
                    styles: [":host.light{display:inline-flex}:host.light ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--darkRed,#d0011b)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout{display:inline-flex;align-items:center}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container{margin:10px 15px;width:24px;height:24px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-frame{border-radius:4px}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background svg path{stroke:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep label.mat-radio-button-layout .mat-radio-button-inner-container .mat-radio-button-background .mat-radio-button-mixedmark{background-color:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{background-color:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--black,#000)}:host.light mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.1;background-color:var(--darkGrey,#666)}", ":host.dark ::ng-deep label.mat-radio-label .mat-radio-required{color:var(--lightRed,#ff6161)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-mixedmark{background-color:var(--black,#000)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-label-content{color:var(--white,#fff)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-outer-circle{border-color:var(--white,#fff)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-inner-circle{border-color:var(--yellow,#ffed00);background-color:var(--yellow,#ffed00)}:host.dark mat-radio-button:not(.mat-radio-disabled) ::ng-deep .mat-radio-ripple .mat-ripple-element:not(.mat-radio-persistent-ripple){opacity:.25;background-color:var(--darkGrey,#666)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-label-content{color:var(--darkGrey,#666)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-outer-circle{border-color:var(--darkGrey,#666)}:host.dark mat-radio-button.mat-radio-disabled ::ng-deep .mat-radio-inner-circle{background-color:var(--darkGrey,#666)}"]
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
        margin: [{ type: Input }],
        size: [{ type: Input }],
        value: [{ type: Input }],
        onChange: [{ type: Output }],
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
    DxcRadioComponent.prototype.margin;
    /** @type {?} */
    DxcRadioComponent.prototype.size;
    /** @type {?} */
    DxcRadioComponent.prototype.value;
    /** @type {?} */
    DxcRadioComponent.prototype.onChange;
    /** @type {?} */
    DxcRadioComponent.prototype.className;
    /** @type {?} */
    DxcRadioComponent.prototype.isLight;
    /** @type {?} */
    DxcRadioComponent.prototype.isDark;
    /** @type {?} */
    DxcRadioComponent.prototype.renderedChecked;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXJhZGlvLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1yYWRpby9keGMtcmFkaW8uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixXQUFXLEVBRVosTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUM3QyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUVwQztJQXVFRSwyQkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUE5Q1AsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBSW5ELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsT0FBTyxFQUFFLEtBQUs7WUFDZCxLQUFLLEVBQUUsT0FBTztZQUNkLFFBQVEsRUFBRSxLQUFLO1lBQ2YsYUFBYSxFQUFFLEtBQUs7WUFDcEIsS0FBSyxFQUFFLElBQUk7WUFDWCxJQUFJLEVBQUUsRUFBRTtZQUNSLFFBQVEsRUFBRSxLQUFLO1lBQ2YsYUFBYSxFQUFFLE9BQU87WUFDdEIsTUFBTSxFQUFFLElBQUk7WUFDWixJQUFJLEVBQUUsWUFBWTtZQUNsQixLQUFLLEVBQUMsSUFBSTtTQUNYLENBQUMsQ0FBQztRQUVILFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxPQUFPO1lBQ2QsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxNQUFNO1lBQ2xCLFVBQVUsRUFBRSxPQUFPO1NBQ3BCLENBQUM7UUFzQkEsSUFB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Qjs7SUFDeEIsaUNBQXNCOztJQUN0QixrQ0FBdUI7O0lBRXZCLHFDQUFzQzs7SUFFdEMsc0NBQWdDOztJQUNoQyxvQ0FBb0Q7O0lBQ3BELG1DQUFtRDs7SUFFbkQsNENBQXlCOztJQUV6QiwwQ0FZRzs7SUFFSCxrQ0FNRTs7Ozs7SUFxQlUsa0NBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRXZlbnRFbWl0dGVyIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tICcuLi91dGlscyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtcmFkaW9cIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1yYWRpby5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy1saWdodC1yYWRpby5jb21wb25lbnQuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLXJhZGlvLmNvbXBvbmVudC5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjUmFkaW9Db21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIEBJbnB1dCgpIGNoZWNrZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuIHwgc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuIHwgc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IHN0cmluZztcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgdmFsdWU6IHN0cmluZztcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2hhbmdlOiBFdmVudEVtaXR0ZXI8YW55PjtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIHJlbmRlcmVkQ2hlY2tlZDogYm9vbGVhbjtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBjaGVja2VkOiBmYWxzZSxcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgbmFtZTogXCJcIixcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGxhYmVsUG9zaXRpb246IFwiYWZ0ZXJcIixcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiLFxyXG4gICAgdmFsdWU6bnVsbFxyXG4gIH0pO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjEyMHB4XCIsXHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIlxyXG4gIH07XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLnJlbmRlcmVkQ2hlY2tlZCA9IHRoaXMuY2hlY2tlZDtcclxuICAgIFxyXG4gICAgdGhpcy5sYWJlbFBvc2l0aW9uID09PSBcImJlZm9yZVwiID8gXCJiZWZvcmVcIiA6IFwiYWZ0ZXJcIjtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcigpO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgoaW5wdXRzKSB7XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgPT09IFwiZmlsbFBhcmVudFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW2lucHV0cy5zaXplXX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkQ2hlY2tlZCA9IHRoaXMuY2hlY2tlZDtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBvblZhbHVlQ2hhbmdlKCRldmVudDogYW55KSB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlLmVtaXQoJGV2ZW50LnNvdXJjZS5jaGVja2VkKTtcclxuXHJcbiAgICBpZiAodGhpcy5jaGVja2VkID09PSB1bmRlZmluZWQgfHwgdGhpcy5jaGVja2VkID09PSBudWxsKXtcclxuICAgICAgdGhpcy5yZW5kZXJlZENoZWNrZWQgPSAkZXZlbnQuc291cmNlLmNoZWNrZWQ7XHJcbiAgICB9ZWxzZXtcclxuICAgICAgJGV2ZW50LnNvdXJjZS5jaGVja2VkID0gdGhpcy5yZW5kZXJlZENoZWNrZWQ7XHJcbiAgICAgICRldmVudC5zb3VyY2UuX2lucHV0RWxlbWVudC5uYXRpdmVFbGVtZW50LmNoZWNrZWQgPSB0aGlzLnJlbmRlcmVkQ2hlY2tlZDtcclxuICAgIH0gIFxyXG4gIH1cclxuXHJcbiAgc2V0VGV4dEFsaWduKGxhYmVsUG9zaXRpb24pe1xyXG4gICAgaWYobGFiZWxQb3NpdGlvbj09PVwiYmVmb3JlXCIpIHtcclxuICAgICAgcmV0dXJuIGNzcyBgXHJcbiAgICAgICAgdGV4dC1hbGlnbjogZW5kO1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcblxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgIG1hdC1yYWRpby1idXR0b24ge1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIC5tYXQtcmFkaW8tbGFiZWwge1xyXG4gICAgICAgICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcclxuICAgICAgICAgIC5tYXQtcmFkaW8tbGFiZWwtY29udGVudCB7XHJcbiAgICAgICAgICAgIHBhZGRpbmc6IDBweCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgICB3aWR0aDogY2FsYygxMDAlIC0gNTBweCk7XHJcbiAgICAgICAgICAgICR7dGhpcy5zZXRUZXh0QWxpZ24oaW5wdXRzLmxhYmVsUG9zaXRpb24pfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgLm1hdC1yYWRpby1yZXF1aXJlZCB7XHJcbiAgICAgICAgICAgIG1hcmdpbi1yaWdodDogMXB4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG5cclxuICAgICAgICAgIC5tYXQtcmFkaW8tY29udGFpbmVyIHtcclxuICAgICAgICAgICAgJHtpbnB1dHMubGFiZWxQb3NpdGlvbiA9PT0gXCJhZnRlclwiXHJcbiAgICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgICAgbWFyZ2luLXJpZ2h0OiAxNXB4O1xyXG4gICAgICAgICAgICAgICAgbWFyZ2luLWxlZnQ6IDE1cHg7XHJcbiAgICAgICAgICAgICAgICBtYXJnaW4tdG9wOiAxMHB4O1xyXG4gICAgICAgICAgICAgICAgbWFyZ2luLWJvdHRvbTogMTBweDtcclxuICAgICAgICAgICAgICBgXHJcbiAgICAgICAgICAgIDogaW5wdXRzLmxhYmVsUG9zaXRpb24gPT09IFwiYmVmb3JlXCJcclxuICAgICAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgICAgICBtYXJnaW4tbGVmdDogMTVweDtcclxuICAgICAgICAgICAgICAgIG1hcmdpbi1yaWdodDogMTVweDtcclxuICAgICAgICAgICAgICAgIG1hcmdpbi10b3A6IDEwcHg7XHJcbiAgICAgICAgICAgICAgICBtYXJnaW4tYm90dG9tOiAxMHB4O1xyXG4gICAgICAgICAgICAgIGBcclxuICAgICAgICAgICAgOiBjc3NgYH1cclxuXHJcbiAgICAgICAgICAgIC5tYXQtcmFkaW8tZnJhbWUge1xyXG4gICAgICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDRweDtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJi5tYXQtcmFkaW8tZGlzYWJsZWQge1xyXG4gICAgICAgICAgLm1hdC1yYWRpby1sYWJlbCB7XHJcbiAgICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKXtcclxuICAgIHRoaXMudXRpbHMgPSBudWxsO1xyXG4gIH1cclxufVxyXG4iXX0=