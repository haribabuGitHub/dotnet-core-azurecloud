/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-switch/dxc-switch.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, HostBinding } from "@angular/core";
import { EventEmitter } from '@angular/core';
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
var DxcSwitchComponent = /** @class */ (function () {
    function DxcSwitchComponent(utils) {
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
            small: "60px",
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
    DxcSwitchComponent.prototype.ngOnChanges = /**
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
    DxcSwitchComponent.prototype.ngOnInit = /**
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
    DxcSwitchComponent.prototype.onChangeHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onChange.emit($event.checked);
        if (this.checked === undefined || this.checked === null) {
            this.renderedChecked = $event.checked;
        }
        else {
            $event.checked = this.renderedChecked;
            $event.source._checked = this.renderedChecked;
            $event.source._inputElement.nativeElement.checked = this.renderedChecked;
        }
    };
    /**
     * @param {?} margin
     * @param {?} size
     * @return {?}
     */
    DxcSwitchComponent.prototype.calculateWidth = /**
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
    DxcSwitchComponent.prototype.setTextAlign = /**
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
    DxcSwitchComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n      ", "\n      ", "\n      display: inline-flex;\n      mat-slide-toggle {\n        margin-top: 5px;\n        margin-bottom: 5px;\n        display: inline-flex;\n        height: auto;\n\n        div.mat-slide-toggle-thumb {\n          height: 24px;\n          width: 24px;\n          position: absolute;\n          top: -3px;\n          right: -2px;\n        }\n        div.mat-slide-toggle-bar {\n          height: 12px;\n          margin: 15px;\n          background-color: #66666666;\n        }\n        span.mat-slide-toggle-content {\n          white-space: normal;\n          ", "\n        }\n      }\n\n      .mat-slide-toggle.mat-disabled {\n        .mat-slide-toggle-label {\n          cursor: not-allowed;\n        }\n        .mat-slide-toggle-thumb {\n          cursor: not-allowed;\n        }\n      }\n    "], ["\n      ", "\n      ", "\n      display: inline-flex;\n      mat-slide-toggle {\n        margin-top: 5px;\n        margin-bottom: 5px;\n        display: inline-flex;\n        height: auto;\n\n        div.mat-slide-toggle-thumb {\n          height: 24px;\n          width: 24px;\n          position: absolute;\n          top: -3px;\n          right: -2px;\n        }\n        div.mat-slide-toggle-bar {\n          height: 12px;\n          margin: 15px;\n          background-color: #66666666;\n        }\n        span.mat-slide-toggle-content {\n          white-space: normal;\n          ", "\n        }\n      }\n\n      .mat-slide-toggle.mat-disabled {\n        .mat-slide-toggle-label {\n          cursor: not-allowed;\n        }\n        .mat-slide-toggle-thumb {\n          cursor: not-allowed;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs), this.setTextAlign(inputs.labelPosition));
    };
    DxcSwitchComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-switch",
                    template: "<mat-slide-toggle\r\n  [checked]=\"renderedChecked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition : 'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onChangeHandler($event)\"\r\n>\r\n  <span\r\n    *ngIf=\"label\"\r\n    [ngClass]=\"labelPosition === 'after' ? 'label-after' : 'label-before'\"\r\n  >\r\n    <span *ngIf=\"required\" class=\"mat-slide-toggle-required\">*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-slide-toggle>\r\n",
                    providers: [CssUtils],
                    styles: [":host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white,#fff)}:host.light mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--darkRed,#d0011b)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--darkGrey,#666)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--darkGrey,#666);opacity:.25}:host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-thumb{background-color:var(--black,#000)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey,#666)}:host.light mat-slide-toggle.mat-checked.mat-disabled ::ng-deep .mat-slide-toggle-thumb{background-color:var(--darkGrey,#666)}:host.light mat-slide-toggle.mat-disabled ::ng-deep .mat-slide-toggle-bar{background-color:var(--lightGrey,#d9d9d9)}", ":host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white,#fff);opacity:1}:host.dark mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--lightRed,#ff6161)}:host.dark mat-slide-toggle ::ng-deep span:not(.mat-slide-toggle-content):not(.mat-slide-toggle-required){color:var(--white,#fff);opacity:1}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--yellow,#ffed00)}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--yellow,#ffed00);opacity:.25}:host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-thumb{background-color:var(--yellow,#ffed00)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey,#666);opacity:1}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--white,#fff);opacity:.25}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--white,#fff)}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep{opacity:.7}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey,#666);opacity:1}"]
                }] }
    ];
    /** @nocollapse */
    DxcSwitchComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcSwitchComponent.propDecorators = {
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.light",] }],
        isDark: [{ type: HostBinding, args: ["class.dark",] }],
        checked: [{ type: Input }],
        value: [{ type: Input }],
        theme: [{ type: Input }],
        disableRipple: [{ type: Input }],
        disabled: [{ type: Input }],
        required: [{ type: Input }],
        label: [{ type: Input }],
        name: [{ type: Input }],
        id: [{ type: Input }],
        labelPosition: [{ type: Input }],
        margin: [{ type: Input }],
        size: [{ type: Input }],
        onChange: [{ type: Output }]
    };
    return DxcSwitchComponent;
}());
export { DxcSwitchComponent };
if (false) {
    /** @type {?} */
    DxcSwitchComponent.prototype.className;
    /** @type {?} */
    DxcSwitchComponent.prototype.isLight;
    /** @type {?} */
    DxcSwitchComponent.prototype.isDark;
    /** @type {?} */
    DxcSwitchComponent.prototype.checked;
    /** @type {?} */
    DxcSwitchComponent.prototype.value;
    /** @type {?} */
    DxcSwitchComponent.prototype.theme;
    /** @type {?} */
    DxcSwitchComponent.prototype.disableRipple;
    /** @type {?} */
    DxcSwitchComponent.prototype.disabled;
    /** @type {?} */
    DxcSwitchComponent.prototype.required;
    /** @type {?} */
    DxcSwitchComponent.prototype.label;
    /** @type {?} */
    DxcSwitchComponent.prototype.name;
    /** @type {?} */
    DxcSwitchComponent.prototype.id;
    /** @type {?} */
    DxcSwitchComponent.prototype.labelPosition;
    /** @type {?} */
    DxcSwitchComponent.prototype.margin;
    /** @type {?} */
    DxcSwitchComponent.prototype.size;
    /** @type {?} */
    DxcSwitchComponent.prototype.onChange;
    /** @type {?} */
    DxcSwitchComponent.prototype.renderedChecked;
    /** @type {?} */
    DxcSwitchComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcSwitchComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcSwitchComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXN3aXRjaC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtc3dpdGNoL2R4Yy1zd2l0Y2guY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixXQUFXLEVBRVosTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFlBQVksRUFBVSxNQUFNLGVBQWUsQ0FBQztBQUNyRCxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUdwQztJQThFRSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFuRVAsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBbUJuRCxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLEtBQUssRUFBRSxJQUFJO1lBQ1gsS0FBSyxFQUFFLE9BQU87WUFDZCxPQUFPLEVBQUUsS0FBSztZQUNkLFFBQVEsRUFBRSxLQUFLO1lBQ2YsYUFBYSxFQUFFLEtBQUs7WUFDcEIsUUFBUSxFQUFFLEtBQUs7WUFDZixLQUFLLEVBQUUsSUFBSTtZQUNYLElBQUksRUFBRSxJQUFJO1lBQ1YsRUFBRSxFQUFFLElBQUk7WUFDUixhQUFhLEVBQUUsUUFBUTtZQUN2QixNQUFNLEVBQUUsSUFBSTtZQUNaLElBQUksRUFBRSxZQUFZO1NBQ25CLENBQUMsQ0FBQztRQUVILFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxNQUFNO1lBQ2IsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxNQUFNO1lBQ2xCLFVBQVUsRUFBRSxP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dXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgU2ltcGxlQ2hhbmdlc1xyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEV2ZW50RW1pdHRlciwgSW5qZWN0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IFRoZW1lU2VydmljZSB9IGZyb20gXCIuLi90aGVtZS90aGVtZS5zZXJ2aWNlXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtc3dpdGNoXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtc3dpdGNoLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWxpZ2h0LXN3aXRjaC5jb21wb25lbnQuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLXN3aXRjaC5jb21wb25lbnQuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1N3aXRjaENvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIEBJbnB1dCgpIGNoZWNrZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgdmFsdWU6IGFueTtcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgZGlzYWJsZWQ6IGJvb2xlYW4gfCBzdHJpbmc7XHJcbiAgQElucHV0KCkgcmVxdWlyZWQ6IGJvb2xlYW4gfCBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBuYW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWQ6IHN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbFBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgc2l6ZTogYW55O1xyXG5cclxuICBAT3V0cHV0KCkgb25DaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+O1xyXG5cclxuICByZW5kZXJlZENoZWNrZWQgOiBib29sZWFuO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGNoZWNrZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBpZDogbnVsbCxcclxuICAgIGxhYmVsUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcImZpdENvbnRlbnRcIlxyXG4gIH0pO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjYwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLnJlbmRlcmVkQ2hlY2tlZCA9IHRoaXMuY2hlY2tlZDtcclxuICAgIHRoaXMubGFiZWxQb3NpdGlvbiA9PT0gXCJhZnRlclwiID8gXCJhZnRlclwiIDogXCJiZWZvcmVcIjtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZENoZWNrZWQgPSB0aGlzLmNoZWNrZWQ7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHtcclxuICAgIHRoaXMub25DaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyKCk7XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZUhhbmRsZXIoJGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMub25DaGFuZ2UuZW1pdCgkZXZlbnQuY2hlY2tlZCk7XHJcbiAgICBpZiAodGhpcy5jaGVja2VkID09PSB1bmRlZmluZWQgfHwgdGhpcy5jaGVja2VkID09PSBudWxsKXtcclxuICAgICAgdGhpcy5yZW5kZXJlZENoZWNrZWQgPSAkZXZlbnQuY2hlY2tlZDtcclxuICAgIH1lbHNle1xyXG4gICAgICAkZXZlbnQuY2hlY2tlZCA9IHRoaXMucmVuZGVyZWRDaGVja2VkO1xyXG4gICAgICAkZXZlbnQuc291cmNlLl9jaGVja2VkID0gdGhpcy5yZW5kZXJlZENoZWNrZWQ7XHJcbiAgICAgICRldmVudC5zb3VyY2UuX2lucHV0RWxlbWVudC5uYXRpdmVFbGVtZW50LmNoZWNrZWQgPSB0aGlzLnJlbmRlcmVkQ2hlY2tlZDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKG1hcmdpbiwgc2l6ZSkge1xyXG4gICAgaWYgKHNpemUgPT09IFwiZmlsbFBhcmVudFwiKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tzaXplXX07XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW3NpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBzZXRUZXh0QWxpZ24obGFiZWxQb3NpdGlvbikge1xyXG4gICAgaWYgKGxhYmVsUG9zaXRpb24gPT09IFwiYmVmb3JlXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB0ZXh0LWFsaWduOiBlbmQ7XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG4gIFxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIG1hdC1zbGlkZS10b2dnbGUge1xyXG4gICAgICAgIG1hcmdpbi10b3A6IDVweDtcclxuICAgICAgICBtYXJnaW4tYm90dG9tOiA1cHg7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgaGVpZ2h0OiBhdXRvO1xyXG5cclxuICAgICAgICBkaXYubWF0LXNsaWRlLXRvZ2dsZS10aHVtYiB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDI0cHg7XHJcbiAgICAgICAgICB3aWR0aDogMjRweDtcclxuICAgICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICAgICAgICAgIHRvcDogLTNweDtcclxuICAgICAgICAgIHJpZ2h0OiAtMnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBkaXYubWF0LXNsaWRlLXRvZ2dsZS1iYXIge1xyXG4gICAgICAgICAgaGVpZ2h0OiAxMnB4O1xyXG4gICAgICAgICAgbWFyZ2luOiAxNXB4O1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogIzY2NjY2NjY2O1xyXG4gICAgICAgIH1cclxuICAgICAgICBzcGFuLm1hdC1zbGlkZS10b2dnbGUtY29udGVudCB7XHJcbiAgICAgICAgICB3aGl0ZS1zcGFjZTogbm9ybWFsO1xyXG4gICAgICAgICAgJHt0aGlzLnNldFRleHRBbGlnbihpbnB1dHMubGFiZWxQb3NpdGlvbil9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcblxyXG4gICAgICAubWF0LXNsaWRlLXRvZ2dsZS5tYXQtZGlzYWJsZWQge1xyXG4gICAgICAgIC5tYXQtc2xpZGUtdG9nZ2xlLWxhYmVsIHtcclxuICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5tYXQtc2xpZGUtdG9nZ2xlLXRodW1iIHtcclxuICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=