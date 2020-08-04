/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabs/dxc-tabs.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding, ViewChild, ContentChildren, QueryList } from "@angular/core";
import { DxcTabComponent } from "./dxc-tab/dxc-tab.component";
import { MatTabGroup } from "@angular/material";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceNumberProperty } from '@angular/cdk/coercion';
var DxcTabsComponent = /** @class */ (function () {
    function DxcTabsComponent(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.allTabWithLabelAndIcon = false;
        //Default values
        this.mode = "filled";
        this.theme = "light";
        this.disableRipple = false;
        this.defaultInputs = new BehaviorSubject({
            mode: "filled",
            theme: "light",
            disableRipple: false,
            margin: null
        });
    }
    Object.defineProperty(DxcTabsComponent.prototype, "activeTabIndex", {
        get: /**
         * @return {?}
         */
        function () { return this._activeTabIndex; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._activeTabIndex = coerceNumberProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcTabsComponent.prototype.ngOnChanges = /**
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
        this.renderedActiveTabIndex = this.activeTabIndex;
        if (this.tabs && this.tabs.length > 0) {
            this.generateTabs();
        }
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
    DxcTabsComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.renderedActiveTabIndex = this.activeTabIndex;
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcTabsComponent.prototype.onSelectedTabChangeHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.setActiveTab();
    };
    /**
     * @return {?}
     */
    DxcTabsComponent.prototype.setActiveTab = /**
     * @return {?}
     */
    function () {
        if (this.activeTabIndex) {
            this.tabGroup.selectedIndex = this.renderedActiveTabIndex;
        }
    };
    /**
     * @return {?}
     */
    DxcTabsComponent.prototype.ngAfterViewInit = /**
     * @return {?}
     */
    function () {
        this.generateTabs();
        this.className = "" + this.getDynamicStyle(this.defaultInputs.getValue());
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    };
    /**
     * @private
     * @return {?}
     */
    DxcTabsComponent.prototype.generateTabs = /**
     * @private
     * @return {?}
     */
    function () {
        var _this = this;
        /** @type {?} */
        var matTabsFromQueryList = this.tabs.map((/**
         * @param {?} tab
         * @param {?} index
         * @return {?}
         */
        function (tab, index) {
            if (tab.label && tab.iconSrc) {
                _this.allTabWithLabelAndIcon = true;
            }
            tab.id = index;
            return tab.matTab;
        }));
        /** @type {?} */
        var list = new QueryList();
        list.reset([matTabsFromQueryList]);
        this.tabGroup._tabs = list;
        this.setActiveTab();
        this.tabGroup.ngAfterContentInit();
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcTabsComponent.prototype.getDynamicStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n      .mat-tab-group {\n        ", "\n      }\n      .mat-tab-list .mat-tab-label {\n        height: auto !important;\n        max-width: 180px;\n        padding-right: 20px;\n        padding-left: 20px;\n        opacity: 1;\n        min-width: 180px;\n\n        .mat-tab-label-content {\n          font-size: 16px;\n          display: inline-grid;\n          text-align: -webkit-center;\n          text-transform: uppercase;\n          letter-spacing: 1.43px;\n          z-index: 1;\n          img {\n            width: 22px;\n            height: 22px;\n          }\n        }\n        .icon-text {\n          min-height: 78px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-text {\n          min-height: 48px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-icon {\n          .dxc-tab-label {\n            margin-top: 4px;\n            display: grid;\n          }\n        }\n\n        &.mat-tab-disabled {\n          opacity: 0.5 !important;\n          cursor: not-allowed;\n        }\n      }\n      .filled-tabs {\n        .mat-tab-label {\n          .dxc-tab-label span:not(.show-dot) {\n            letter-spacing: 1.43px;\n            opacity: 1;\n            white-space: normal;\n          }\n          &:hover {\n            opacity: 0.8;\n          }\n        }\n      }\n      &.label-icons {\n        .mat-tab-list .mat-tab-label {\n          height: 76px;\n        }\n      }\n      .underlined-tabs {\n        .mat-tab-label:not(.mat-tab-label-active) {\n          opacity: 0.5;\n        }\n      }\n    "], ["\n      .mat-tab-group {\n        ", "\n      }\n      .mat-tab-list .mat-tab-label {\n        height: auto !important;\n        max-width: 180px;\n        padding-right: 20px;\n        padding-left: 20px;\n        opacity: 1;\n        min-width: 180px;\n\n        .mat-tab-label-content {\n          font-size: 16px;\n          display: inline-grid;\n          text-align: -webkit-center;\n          text-transform: uppercase;\n          letter-spacing: 1.43px;\n          z-index: 1;\n          img {\n            width: 22px;\n            height: 22px;\n          }\n        }\n        .icon-text {\n          min-height: 78px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-text {\n          min-height: 48px;\n          display: flex;\n          flex-direction: column;\n          align-items: center;\n          justify-content: center;\n        }\n        .only-icon {\n          .dxc-tab-label {\n            margin-top: 4px;\n            display: grid;\n          }\n        }\n\n        &.mat-tab-disabled {\n          opacity: 0.5 !important;\n          cursor: not-allowed;\n        }\n      }\n      .filled-tabs {\n        .mat-tab-label {\n          .dxc-tab-label span:not(.show-dot) {\n            letter-spacing: 1.43px;\n            opacity: 1;\n            white-space: normal;\n          }\n          &:hover {\n            opacity: 0.8;\n          }\n        }\n      }\n      &.label-icons {\n        .mat-tab-list .mat-tab-label {\n          height: 76px;\n        }\n      }\n      .underlined-tabs {\n        .mat-tab-label:not(.mat-tab-label-active) {\n          opacity: 0.5;\n        }\n      }\n    "])), this.utils.getMargins(inputs.margin));
    };
    DxcTabsComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-tabs",
                    template: "<mat-tab-group\r\n  #tabGroup\r\n  [ngClass]=\"mode === 'filled' ? 'filled-tabs' : 'underlined-tabs'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [selectedIndex]=\"renderedActiveTabIndex\"\r\n  (selectedTabChange)=\"onSelectedTabChangeHandler($event)\"\r\n  >\r\n  <ng-content #outlet></ng-content>\r\n</mat-tab-group>\r\n",
                    providers: [CssUtils],
                    styles: [":host ::ng-deep .mat-tab-list .mat-tab-label{height:auto!important;max-width:180px;padding-right:20px;padding-left:20px;opacity:1;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content{font-size:16px;display:-ms-inline-grid;display:inline-grid;text-align:-webkit-center;text-transform:uppercase;letter-spacing:1.43px;z-index:1}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content img{width:22px;height:22px}:host ::ng-deep .mat-tab-list .mat-tab-label .icon-text{min-height:78px;display:flex;flex-direction:column;align-items:center;justify-content:center}:host ::ng-deep .mat-tab-list .mat-tab-label .only-text{min-height:48px;display:flex;flex-direction:column;align-items:center;justify-content:center;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .only-icon .dxc-tab-label{margin-top:4px;display:-ms-grid;display:grid}:host ::ng-deep .mat-tab-list .mat-tab-label.mat-tab-disabled{opacity:.5!important;cursor:not-allowed}:host .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span:not(.show-dot){letter-spacing:1.43px;opacity:1;white-space:normal}:host .filled-tabs ::ng-deep .mat-tab-label:hover{opacity:.8}:host .underlined-tabs .mat-tab-label:not(.mat-tab-label-active){opacity:.5}", ":host.light .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--black,#000);opacity:1}:host.light .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.light .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--lightGrey,#d9d9d9) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--darkGrey,#666);opacity:1}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--lightGrey,#d9d9d9)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--black,#000)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--white,#fff);opacity:1}:host.light .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow,#ffed00)}:host.light .underlined-tabs ::ng-deep{background-color:var(--white,#fff)}:host.light .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey,#666)!important;opacity:1}", ":host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--white,#fff);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white,#fff);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--white,#fff)}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--black,#000);opacity:1}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow,#ffed00)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-header{border-bottom:1px solid var(--white,#fff)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled) .dxc-tab-label span{color:var(--white,#fff);opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep div.mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white,#fff);opacity:.75}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey,#666)!important;opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-ink-bar{background-color:var(--white,#fff)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled{color:var(--darkGrey,#666) B3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active{color:var(--darkGrey,#666) FF}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active+.mat-ink-bar{background-color:var(--darkGrey,#666)}"]
                }] }
    ];
    /** @nocollapse */
    DxcTabsComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcTabsComponent.propDecorators = {
        className: [{ type: HostBinding, args: ["class",] }],
        isLight: [{ type: HostBinding, args: ["class.light",] }],
        isDark: [{ type: HostBinding, args: ["class.dark",] }],
        allTabWithLabelAndIcon: [{ type: HostBinding, args: ["class.label-icons",] }],
        mode: [{ type: Input }],
        theme: [{ type: Input }],
        disableRipple: [{ type: Input }],
        margin: [{ type: Input }],
        activeTabIndex: [{ type: Input }],
        tabGroup: [{ type: ViewChild, args: [MatTabGroup, { static: true },] }],
        tabs: [{ type: ContentChildren, args: [DxcTabComponent,] }]
    };
    return DxcTabsComponent;
}());
export { DxcTabsComponent };
if (false) {
    /** @type {?} */
    DxcTabsComponent.prototype.className;
    /** @type {?} */
    DxcTabsComponent.prototype.isLight;
    /** @type {?} */
    DxcTabsComponent.prototype.isDark;
    /** @type {?} */
    DxcTabsComponent.prototype.allTabWithLabelAndIcon;
    /** @type {?} */
    DxcTabsComponent.prototype.mode;
    /** @type {?} */
    DxcTabsComponent.prototype.theme;
    /** @type {?} */
    DxcTabsComponent.prototype.disableRipple;
    /** @type {?} */
    DxcTabsComponent.prototype.margin;
    /**
     * @type {?}
     * @private
     */
    DxcTabsComponent.prototype._activeTabIndex;
    /** @type {?} */
    DxcTabsComponent.prototype.renderedActiveTabIndex;
    /** @type {?} */
    DxcTabsComponent.prototype.tabGroup;
    /**
     * @type {?}
     * @protected
     */
    DxcTabsComponent.prototype.tabs;
    /** @type {?} */
    DxcTabsComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcTabsComponent.prototype.utils;
}
var templateObject_1;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYnMuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhYnMvZHhjLXRhYnMuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUdMLFdBQVcsRUFFWCxTQUFTLEVBQ1QsZUFBZSxFQUNmLFNBQVMsRUFFVixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sNkJBQTZCLENBQUM7QUFDOUQsT0FBTyxFQUFVLFdBQVcsRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQ3hELE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBRTdEO0lBeUNFLDBCQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQTdCUCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFDakIsMkJBQXNCLEdBQVksS0FBSyxDQUFDOztRQUdqRSxTQUFJLEdBQVcsUUFBUSxDQUFDO1FBQ3hCLFVBQUssR0FBVyxPQUFPLENBQUM7UUFDeEIsa0JBQWEsR0FBWSxLQUFLLENBQUM7UUFnQnhDLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLFFBQVE7WUFDZCxLQUFLLEVBQUUsT0FBTztZQUNkLGFBQWEsRUFBRSxLQUFLO1lBQ3BCLE1BQU0sRUFBRSxJQUFJO1NBQ2IsQ0FBQyxDQUFDO0lBQ21DLENBQUM7SUFuQnZDLHNCQUNJLDRDQUFjOzs7O1FBRGxCLGNBQytCLE9BQU8sSUFBSSxDQUFDLGVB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O3lCQUNMLEtBQUs7aUNBRUwsS0FBSzsyQkFRTCxTQUFTLFNBQUMsV0FBVyxFQUFFLEVBQUUsTUFBTSxFQUFFLElBQUksRUFBRTt1QkFHdkMsZUFBZSxTQUFDLGVBQWU7O0lBNEpsQyx1QkFBQztDQUFBLEFBN0xELElBNkxDO1NBbkxZLGdCQUFnQjs7O0lBQzNCLHFDQUFnQzs7SUFDaEMsbUNBQW9EOztJQUNwRCxrQ0FBbUQ7O0lBQ25ELGtEQUEwRTs7SUFHMUUsZ0NBQWlDOztJQUNqQyxpQ0FBaUM7O0lBQ2pDLHlDQUF3Qzs7SUFDeEMsa0NBQXFCOzs7OztJQU9yQiwyQ0FBd0I7O0lBQ3hCLGtEQUErQjs7SUFFL0Isb0NBQzZCOzs7OztJQUU3QixnQ0FDMkM7O0lBQzNDLHlDQUtHOzs7OztJQUNTLGlDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFZpZXdDaGlsZCxcclxuICBDb250ZW50Q2hpbGRyZW4sXHJcbiAgUXVlcnlMaXN0LFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBEeGNUYWJDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtdGFiL2R4Yy10YWIuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IE1hdFRhYiwgTWF0VGFiR3JvdXAgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWxcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY29lcmNlTnVtYmVyUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXRhYnNcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10YWJzLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLXRhYnMuY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtbGlnaHQtdGFicy5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstdGFicy5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGFic0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MubGFiZWwtaWNvbnNcIikgYWxsVGFiV2l0aExhYmVsQW5kSWNvbjogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICAvL0RlZmF1bHQgdmFsdWVzXHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nID0gXCJmaWxsZWRcIjtcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgYWN0aXZlVGFiSW5kZXgoKTogbnVtYmVyIHsgcmV0dXJuIHRoaXMuX2FjdGl2ZVRhYkluZGV4OyB9XHJcbiAgc2V0IGFjdGl2ZVRhYkluZGV4KHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX2FjdGl2ZVRhYkluZGV4ID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9hY3RpdmVUYWJJbmRleDtcclxuICByZW5kZXJlZEFjdGl2ZVRhYkluZGV4OiBudW1iZXI7XHJcblxyXG4gIEBWaWV3Q2hpbGQoTWF0VGFiR3JvdXAsIHsgc3RhdGljOiB0cnVlIH0pXHJcbiAgcHVibGljIHRhYkdyb3VwOiBNYXRUYWJHcm91cDtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNUYWJDb21wb25lbnQpXHJcbiAgcHJvdGVjdGVkIHRhYnM6IFF1ZXJ5TGlzdDxEeGNUYWJDb21wb25lbnQ+O1xyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbW9kZTogXCJmaWxsZWRcIixcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiBmYWxzZSxcclxuICAgIG1hcmdpbjogbnVsbFxyXG4gIH0pO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIFxyXG4gICAgdGhpcy5yZW5kZXJlZEFjdGl2ZVRhYkluZGV4ID0gdGhpcy5hY3RpdmVUYWJJbmRleDtcclxuICAgIGlmICh0aGlzLnRhYnMgJiYgdGhpcy50YWJzLmxlbmd0aCA+IDApIHtcclxuICAgICAgdGhpcy5nZW5lcmF0ZVRhYnMoKTtcclxuICAgIH1cclxuICAgIFxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkQWN0aXZlVGFiSW5kZXggPSB0aGlzLmFjdGl2ZVRhYkluZGV4O1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvblNlbGVjdGVkVGFiQ2hhbmdlSGFuZGxlcigkZXZlbnQpIHtcclxuICAgIHRoaXMuc2V0QWN0aXZlVGFiKCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgc2V0QWN0aXZlVGFiKCkge1xyXG4gICAgaWYgKHRoaXMuYWN0aXZlVGFiSW5kZXgpIHtcclxuICAgICAgdGhpcy50YWJHcm91cC5zZWxlY3RlZEluZGV4ID0gdGhpcy5yZW5kZXJlZEFjdGl2ZVRhYkluZGV4O1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuZ2VuZXJhdGVUYWJzKCk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZW5lcmF0ZVRhYnMoKSB7XHJcbiAgICBjb25zdCBtYXRUYWJzRnJvbVF1ZXJ5TGlzdCA9IHRoaXMudGFicy5tYXAoKHRhYiwgaW5kZXgpID0+IHtcclxuICAgICAgaWYgKHRhYi5sYWJlbCAmJiB0YWIuaWNvblNyYykge1xyXG4gICAgICAgIHRoaXMuYWxsVGFiV2l0aExhYmVsQW5kSWNvbiA9IHRydWU7XHJcbiAgICAgIH1cclxuICAgICAgdGFiLmlkID0gaW5kZXg7XHJcbiAgICAgIHJldHVybiB0YWIubWF0VGFiO1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCBsaXN0ID0gbmV3IFF1ZXJ5TGlzdDxNYXRUYWI+KCk7XHJcbiAgICBsaXN0LnJlc2V0KFttYXRUYWJzRnJvbVF1ZXJ5TGlzdF0pO1xyXG4gICAgdGhpcy50YWJHcm91cC5fdGFicyA9IGxpc3Q7XHJcbiAgICB0aGlzLnNldEFjdGl2ZVRhYigpO1xyXG4gICAgdGhpcy50YWJHcm91cC5uZ0FmdGVyQ29udGVudEluaXQoKTtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIC5tYXQtdGFiLWdyb3VwIHtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgfVxyXG4gICAgICAubWF0LXRhYi1saXN0IC5tYXQtdGFiLWxhYmVsIHtcclxuICAgICAgICBoZWlnaHQ6IGF1dG8gIWltcG9ydGFudDtcclxuICAgICAgICBtYXgtd2lkdGg6IDE4MHB4O1xyXG4gICAgICAgIHBhZGRpbmctcmlnaHQ6IDIwcHg7XHJcbiAgICAgICAgcGFkZGluZy1sZWZ0OiAyMHB4O1xyXG4gICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgbWluLXdpZHRoOiAxODBweDtcclxuXHJcbiAgICAgICAgLm1hdC10YWItbGFiZWwtY29udGVudCB7XHJcbiAgICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZ3JpZDtcclxuICAgICAgICAgIHRleHQtYWxpZ246IC13ZWJraXQtY2VudGVyO1xyXG4gICAgICAgICAgdGV4dC10cmFuc2Zvcm06IHVwcGVyY2FzZTtcclxuICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAxLjQzcHg7XHJcbiAgICAgICAgICB6LWluZGV4OiAxO1xyXG4gICAgICAgICAgaW1nIHtcclxuICAgICAgICAgICAgd2lkdGg6IDIycHg7XHJcbiAgICAgICAgICAgIGhlaWdodDogMjJweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgLmljb24tdGV4dCB7XHJcbiAgICAgICAgICBtaW4taGVpZ2h0OiA3OHB4O1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5vbmx5LXRleHQge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogNDhweDtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIH1cclxuICAgICAgICAub25seS1pY29uIHtcclxuICAgICAgICAgIC5keGMtdGFiLWxhYmVsIHtcclxuICAgICAgICAgICAgbWFyZ2luLXRvcDogNHB4O1xyXG4gICAgICAgICAgICBkaXNwbGF5OiBncmlkO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJi5tYXQtdGFiLWRpc2FibGVkIHtcclxuICAgICAgICAgIG9wYWNpdHk6IDAuNSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLmZpbGxlZC10YWJzIHtcclxuICAgICAgICAubWF0LXRhYi1sYWJlbCB7XHJcbiAgICAgICAgICAuZHhjLXRhYi1sYWJlbCBzcGFuOm5vdCguc2hvdy1kb3QpIHtcclxuICAgICAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDEuNDNweDtcclxuICAgICAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICAgICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICBvcGFjaXR5OiAwLjg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgICYubGFiZWwtaWNvbnMge1xyXG4gICAgICAgIC5tYXQtdGFiLWxpc3QgLm1hdC10YWItbGFiZWwge1xyXG4gICAgICAgICAgaGVpZ2h0OiA3NnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAudW5kZXJsaW5lZC10YWJzIHtcclxuICAgICAgICAubWF0LXRhYi1sYWJlbDpub3QoLm1hdC10YWItbGFiZWwtYWN0aXZlKSB7XHJcbiAgICAgICAgICBvcGFjaXR5OiAwLjU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=