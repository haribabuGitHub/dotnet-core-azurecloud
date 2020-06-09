/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-switch/dxc-switch.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, HostBinding } from "@angular/core";
import { EventEmitter, Inject } from '@angular/core';
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { ThemeService } from "../theme/theme.service";
var DxcSwitchComponent = /** @class */ (function () {
    function DxcSwitchComponent(utils, themeService) {
        this.utils = utils;
        this.themeService = themeService;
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
        this.checkedChange = new EventEmitter();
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
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
    };
    /**
     * @param {?} event
     * @return {?}
     */
    DxcSwitchComponent.prototype.onChange = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.checkedChange.emit(event.checked);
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
     * @return {?}
     */
    DxcSwitchComponent.prototype.setBarColor = /**
     * @return {?}
     */
    function () {
        /** @type {?} */
        var color = this.themeService.getActiveTheme().properties["--darkGrey"] + "66";
        return css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n      background-color: ", ";\n    "], ["\n      background-color: ", ";\n    "])), color);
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
        return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n      ", "\n      ", "\n      display: inline-flex;\n      mat-slide-toggle {\n        margin-top: 5px;\n        margin-bottom: 5px;\n        display: inline-flex;\n        height: auto;\n\n        div.mat-slide-toggle-thumb {\n          height: 24px;\n          width: 24px;\n          position: absolute;\n          top: -3px;\n          right: -2px;\n        }\n        div.mat-slide-toggle-bar {\n          height: 12px;\n          margin: 15px;\n          ", "\n        }\n        span.mat-slide-toggle-content {\n          white-space: normal;\n          ", "\n        }\n      }\n\n      .mat-slide-toggle.mat-disabled {\n        .mat-slide-toggle-label {\n          cursor: not-allowed;\n        }\n        .mat-slide-toggle-thumb {\n          cursor: not-allowed;\n        }\n      }\n    "], ["\n      ", "\n      ", "\n      display: inline-flex;\n      mat-slide-toggle {\n        margin-top: 5px;\n        margin-bottom: 5px;\n        display: inline-flex;\n        height: auto;\n\n        div.mat-slide-toggle-thumb {\n          height: 24px;\n          width: 24px;\n          position: absolute;\n          top: -3px;\n          right: -2px;\n        }\n        div.mat-slide-toggle-bar {\n          height: 12px;\n          margin: 15px;\n          ", "\n        }\n        span.mat-slide-toggle-content {\n          white-space: normal;\n          ", "\n        }\n      }\n\n      .mat-slide-toggle.mat-disabled {\n        .mat-slide-toggle-label {\n          cursor: not-allowed;\n        }\n        .mat-slide-toggle-thumb {\n          cursor: not-allowed;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin), this.utils.calculateWidth(this.sizes, inputs), this.setBarColor(), this.setTextAlign(inputs.labelPosition));
    };
    DxcSwitchComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-switch",
                    template: "<mat-slide-toggle\r\n  theme\r\n  [checked]=\"checked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition : 'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onChange($event)\"\r\n>\r\n  <span\r\n    *ngIf=\"label\"\r\n    [ngClass]=\"labelPosition === 'after' ? 'label-after' : 'label-before'\"\r\n  >\r\n    <span *ngIf=\"required\" class=\"mat-slide-toggle-required\">*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-slide-toggle>\r\n",
                    providers: [CssUtils],
                    styles: [":host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white)}:host.light mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--darkRed)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--darkGrey)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--darkGrey);opacity:.25}:host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-thumb{background-color:var(--black)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey)}:host.light mat-slide-toggle.mat-checked.mat-disabled ::ng-deep .mat-slide-toggle-thumb{background-color:var(--darkGrey)}:host.light mat-slide-toggle.mat-disabled ::ng-deep .mat-slide-toggle-bar{background-color:var(--lightGrey)}", ":host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white);opacity:1}:host.dark mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--lightRed)}:host.dark mat-slide-toggle ::ng-deep span:not(.mat-slide-toggle-content):not(.mat-slide-toggle-required){color:var(--white);opacity:1}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--yellow)}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--yellow);opacity:.25}:host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-thumb{background-color:var(--yellow)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey);opacity:1}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--white);opacity:.25}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--white)}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep{opacity:.7}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey);opacity:1}"]
                }] }
    ];
    /** @nocollapse */
    DxcSwitchComponent.ctorParameters = function () { return [
        { type: CssUtils },
        { type: ThemeService, decorators: [{ type: Inject, args: ['ThemeService',] }] }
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
        checkedChange: [{ type: Output }]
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
    DxcSwitchComponent.prototype.checkedChange;
    /** @type {?} */
    DxcSwitchComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcSwitchComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcSwitchComponent.prototype.utils;
    /**
     * @type {?}
     * @private
     */
    DxcSwitchComponent.prototype.themeService;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXN3aXRjaC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXN3aXRjaC9keGMtc3dpdGNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUVULEtBQUssRUFDTCxNQUFNLEVBQ04sV0FBVyxFQUVaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JELE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSx3QkFBd0IsQ0FBQztBQUV0RDtJQXdFRSw0QkFBb0IsS0FBZSxFQUFrQyxZQUEwQjtRQUEzRSxVQUFLLEdBQUwsS0FBSyxDQUFVO1FBQWtDLGlCQUFZLEdBQVosWUFBWSxDQUFjO1FBN0RuRSxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFnQm5ELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLElBQUk7WUFDWCxLQUFLLEVBQUUsT0FBTztZQUNkLE9BQU8sRUFBRSxLQUFLO1lBQ2QsUUFBUSxFQUFFLEtBQUs7WUFDZixhQUFhLEVBQUUsS0FBSztZQUNwQixRQUFRLEVBQUUsS0FBSztZQUNmLEtBQUssRUFBRSxJQUFJO1lBQ1gsSUFBSSxFQUFFLElBQUk7WUFDVixFQUFFLEVBQUUsSUFBSTtZQUNSLGFBQWEsRUFBRSxRQUFRO1lBQ3ZCLE1BQU0sRUFBRSxJQUFJO1lBQ1osSUFBSSxFQUFFLFlBQVk7U0FDbkIsQ0FBQyxDQUFDO1FBRUgsVUFBSyxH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XG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRXZlbnRFbWl0dGVyLCBJbmplY3QgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgVGhlbWVTZXJ2aWNlIH0gZnJvbSBcIi4uL3RoZW1lL3RoZW1lLnNlcnZpY2VcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1zd2l0Y2hcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1zd2l0Y2guY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtbGlnaHQtc3dpdGNoLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstc3dpdGNoLmNvbXBvbmVudC5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU3dpdGNoQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MubGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KCkgY2hlY2tlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSB2YWx1ZTogYW55O1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZVJpcHBsZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbiB8IHN0cmluZztcclxuICBASW5wdXQoKSByZXF1aXJlZDogYm9vbGVhbiB8IHN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBhbnk7XHJcbiAgQE91dHB1dCgpIGNoZWNrZWRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGNoZWNrZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBpZDogbnVsbCxcclxuICAgIGxhYmVsUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcImZpdENvbnRlbnRcIlxyXG4gIH0pO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjYwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMubGFiZWxQb3NpdGlvbiA9PT0gXCJhZnRlclwiID8gXCJhZnRlclwiIDogXCJiZWZvcmVcIjtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLCBASW5qZWN0KCdUaGVtZVNlcnZpY2UnKSBwcml2YXRlIHRoZW1lU2VydmljZTogVGhlbWVTZXJ2aWNlKSB7XHJcbiAgICB0aGlzLmNoZWNrZWRDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyKCk7XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZShldmVudDogYW55KSB7XHJcbiAgICB0aGlzLmNoZWNrZWRDaGFuZ2UuZW1pdChldmVudC5jaGVja2VkKTtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKG1hcmdpbiwgc2l6ZSkge1xyXG4gICAgaWYgKHNpemUgPT09IFwiZmlsbFBhcmVudFwiKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tzaXplXX07XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW3NpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBzZXRUZXh0QWxpZ24obGFiZWxQb3NpdGlvbikge1xyXG4gICAgaWYgKGxhYmVsUG9zaXRpb24gPT09IFwiYmVmb3JlXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB0ZXh0LWFsaWduOiBlbmQ7XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZXRCYXJDb2xvcigpIHtcclxuICAgIGNvbnN0IGNvbG9yID0gdGhpcy50aGVtZVNlcnZpY2UuZ2V0QWN0aXZlVGhlbWUoKS5wcm9wZXJ0aWVzW1wiLS1kYXJrR3JleVwiXSArIFwiNjZcIjtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7Y29sb3J9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIG1hdC1zbGlkZS10b2dnbGUge1xyXG4gICAgICAgIG1hcmdpbi10b3A6IDVweDtcclxuICAgICAgICBtYXJnaW4tYm90dG9tOiA1cHg7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgaGVpZ2h0OiBhdXRvO1xyXG5cclxuICAgICAgICBkaXYubWF0LXNsaWRlLXRvZ2dsZS10aHVtYiB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDI0cHg7XHJcbiAgICAgICAgICB3aWR0aDogMjRweDtcclxuICAgICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICAgICAgICAgIHRvcDogLTNweDtcclxuICAgICAgICAgIHJpZ2h0OiAtMnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBkaXYubWF0LXNsaWRlLXRvZ2dsZS1iYXIge1xyXG4gICAgICAgICAgaGVpZ2h0OiAxMnB4O1xyXG4gICAgICAgICAgbWFyZ2luOiAxNXB4O1xyXG4gICAgICAgICAgJHt0aGlzLnNldEJhckNvbG9yKCl9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHNwYW4ubWF0LXNsaWRlLXRvZ2dsZS1jb250ZW50IHtcclxuICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgICAke3RoaXMuc2V0VGV4dEFsaWduKGlucHV0cy5sYWJlbFBvc2l0aW9uKX1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tYXQtc2xpZGUtdG9nZ2xlLm1hdC1kaXNhYmxlZCB7XHJcbiAgICAgICAgLm1hdC1zbGlkZS10b2dnbGUtbGFiZWwge1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1zbGlkZS10b2dnbGUtdGh1bWIge1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==