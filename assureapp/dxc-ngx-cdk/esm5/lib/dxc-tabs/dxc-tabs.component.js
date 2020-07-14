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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYnMuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy10YWJzL2R4Yy10YWJzLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFHTCxXQUFXLEVBRVgsU0FBUyxFQUNULGVBQWUsRUFDZixTQUFTLEVBRVYsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBQzlELE9BQU8sRUFBVSxXQUFXLEVBQUUsTUFBTSxtQkFBbUIsQ0FBQztBQUN4RCxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsb0JBQW9CLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUU3RDtJQXlDRSwwQkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUE3QlAsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBQ2pCLDJCQUFzQixHQUFZLEtBQUssQ0FBQzs7UUFHakUsU0FBSSxHQUFXLFFBQVEsQ0FBQztRQUN4QixVQUFLLEdBQVcsT0FBTyxDQUFDO1FBQ3hCLGtCQUFhLEdBQVksS0FBSyxDQUFDO1FBZ0J4QyxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLElBQUksRUFBRSxRQUFRO1lBQ2QsS0FBSyxFQUFFLE9BQU87WUFDZCxhQUFhLEVBQUUsS0FBSztZQUNwQixNQUFNLEVBQUUsSUFBSTtTQUNiLENBQUMsQ0FBQztJQUNtQyxDQUFDO0lBbkJ2QyxzQkFDSSw0Q0FBYzs7OztRQURsQixjQUMrQixPQUFPLElBQUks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Q0wsS0FBSzt5QkFDTCxLQUFLO2lDQUVMLEtBQUs7MkJBUUwsU0FBUyxTQUFDLFdBQVcsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUU7dUJBR3ZDLGVBQWUsU0FBQyxlQUFlOztJQTRKbEMsdUJBQUM7Q0FBQSxBQTdMRCxJQTZMQztTQW5MWSxnQkFBZ0I7OztJQUMzQixxQ0FBZ0M7O0lBQ2hDLG1DQUFvRDs7SUFDcEQsa0NBQW1EOztJQUNuRCxrREFBMEU7O0lBRzFFLGdDQUFpQzs7SUFDakMsaUNBQWlDOztJQUNqQyx5Q0FBd0M7O0lBQ3hDLGtDQUFxQjs7Ozs7SUFPckIsMkNBQXdCOztJQUN4QixrREFBK0I7O0lBRS9CLG9DQUM2Qjs7Ozs7SUFFN0IsZ0NBQzJDOztJQUMzQyx5Q0FLRzs7Ozs7SUFDUyxpQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBWaWV3Q2hpbGQsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG4gIFF1ZXJ5TGlzdCxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRHhjVGFiQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLXRhYi9keGMtdGFiLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBNYXRUYWIsIE1hdFRhYkdyb3VwIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IGNvZXJjZU51bWJlclByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10YWJzXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtdGFicy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy10YWJzLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWxpZ2h0LXRhYnMuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLXRhYnMuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RhYnNDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxhYmVsLWljb25zXCIpIGFsbFRhYldpdGhMYWJlbEFuZEljb246IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgLy9EZWZhdWx0IHZhbHVlc1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZyA9IFwiZmlsbGVkXCI7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGFjdGl2ZVRhYkluZGV4KCk6IG51bWJlciB7IHJldHVybiB0aGlzLl9hY3RpdmVUYWJJbmRleDsgfVxyXG4gIHNldCBhY3RpdmVUYWJJbmRleCh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl9hY3RpdmVUYWJJbmRleCA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfYWN0aXZlVGFiSW5kZXg7XHJcbiAgcmVuZGVyZWRBY3RpdmVUYWJJbmRleDogbnVtYmVyO1xyXG5cclxuICBAVmlld0NoaWxkKE1hdFRhYkdyb3VwLCB7IHN0YXRpYzogdHJ1ZSB9KVxyXG4gIHB1YmxpYyB0YWJHcm91cDogTWF0VGFiR3JvdXA7XHJcblxyXG4gIEBDb250ZW50Q2hpbGRyZW4oRHhjVGFiQ29tcG9uZW50KVxyXG4gIHByb3RlY3RlZCB0YWJzOiBRdWVyeUxpc3Q8RHhjVGFiQ29tcG9uZW50PjtcclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1vZGU6IFwiZmlsbGVkXCIsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICBtYXJnaW46IG51bGxcclxuICB9KTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICBcclxuICAgIHRoaXMucmVuZGVyZWRBY3RpdmVUYWJJbmRleCA9IHRoaXMuYWN0aXZlVGFiSW5kZXg7XHJcbiAgICBpZiAodGhpcy50YWJzICYmIHRoaXMudGFicy5sZW5ndGggPiAwKSB7XHJcbiAgICAgIHRoaXMuZ2VuZXJhdGVUYWJzKCk7XHJcbiAgICB9XHJcbiAgICBcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZEFjdGl2ZVRhYkluZGV4ID0gdGhpcy5hY3RpdmVUYWJJbmRleDtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25TZWxlY3RlZFRhYkNoYW5nZUhhbmRsZXIoJGV2ZW50KSB7XHJcbiAgICB0aGlzLnNldEFjdGl2ZVRhYigpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHNldEFjdGl2ZVRhYigpIHtcclxuICAgIGlmICh0aGlzLmFjdGl2ZVRhYkluZGV4KSB7XHJcbiAgICAgIHRoaXMudGFiR3JvdXAuc2VsZWN0ZWRJbmRleCA9IHRoaXMucmVuZGVyZWRBY3RpdmVUYWJJbmRleDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmdlbmVyYXRlVGFicygpO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2VuZXJhdGVUYWJzKCkge1xyXG4gICAgY29uc3QgbWF0VGFic0Zyb21RdWVyeUxpc3QgPSB0aGlzLnRhYnMubWFwKCh0YWIsIGluZGV4KSA9PiB7XHJcbiAgICAgIGlmICh0YWIubGFiZWwgJiYgdGFiLmljb25TcmMpIHtcclxuICAgICAgICB0aGlzLmFsbFRhYldpdGhMYWJlbEFuZEljb24gPSB0cnVlO1xyXG4gICAgICB9XHJcbiAgICAgIHRhYi5pZCA9IGluZGV4O1xyXG4gICAgICByZXR1cm4gdGFiLm1hdFRhYjtcclxuICAgIH0pO1xyXG4gICAgY29uc3QgbGlzdCA9IG5ldyBRdWVyeUxpc3Q8TWF0VGFiPigpO1xyXG4gICAgbGlzdC5yZXNldChbbWF0VGFic0Zyb21RdWVyeUxpc3RdKTtcclxuICAgIHRoaXMudGFiR3JvdXAuX3RhYnMgPSBsaXN0O1xyXG4gICAgdGhpcy5zZXRBY3RpdmVUYWIoKTtcclxuICAgIHRoaXMudGFiR3JvdXAubmdBZnRlckNvbnRlbnRJbml0KCk7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAubWF0LXRhYi1ncm91cCB7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC10YWItbGlzdCAubWF0LXRhYi1sYWJlbCB7XHJcbiAgICAgICAgaGVpZ2h0OiBhdXRvICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgbWF4LXdpZHRoOiAxODBweDtcclxuICAgICAgICBwYWRkaW5nLXJpZ2h0OiAyMHB4O1xyXG4gICAgICAgIHBhZGRpbmctbGVmdDogMjBweDtcclxuICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgIG1pbi13aWR0aDogMTgwcHg7XHJcblxyXG4gICAgICAgIC5tYXQtdGFiLWxhYmVsLWNvbnRlbnQge1xyXG4gICAgICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICAgICAgZGlzcGxheTogaW5saW5lLWdyaWQ7XHJcbiAgICAgICAgICB0ZXh0LWFsaWduOiAtd2Via2l0LWNlbnRlcjtcclxuICAgICAgICAgIHRleHQtdHJhbnNmb3JtOiB1cHBlcmNhc2U7XHJcbiAgICAgICAgICBsZXR0ZXItc3BhY2luZzogMS40M3B4O1xyXG4gICAgICAgICAgei1pbmRleDogMTtcclxuICAgICAgICAgIGltZyB7XHJcbiAgICAgICAgICAgIHdpZHRoOiAyMnB4O1xyXG4gICAgICAgICAgICBoZWlnaHQ6IDIycHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5pY29uLXRleHQge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogNzhweDtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIH1cclxuICAgICAgICAub25seS10ZXh0IHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDQ4cHg7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm9ubHktaWNvbiB7XHJcbiAgICAgICAgICAuZHhjLXRhYi1sYWJlbCB7XHJcbiAgICAgICAgICAgIG1hcmdpbi10b3A6IDRweDtcclxuICAgICAgICAgICAgZGlzcGxheTogZ3JpZDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICYubWF0LXRhYi1kaXNhYmxlZCB7XHJcbiAgICAgICAgICBvcGFjaXR5OiAwLjUgIWltcG9ydGFudDtcclxuICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5maWxsZWQtdGFicyB7XHJcbiAgICAgICAgLm1hdC10YWItbGFiZWwge1xyXG4gICAgICAgICAgLmR4Yy10YWItbGFiZWwgc3Bhbjpub3QoLnNob3ctZG90KSB7XHJcbiAgICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAxLjQzcHg7XHJcbiAgICAgICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgb3BhY2l0eTogMC44O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAmLmxhYmVsLWljb25zIHtcclxuICAgICAgICAubWF0LXRhYi1saXN0IC5tYXQtdGFiLWxhYmVsIHtcclxuICAgICAgICAgIGhlaWdodDogNzZweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLnVuZGVybGluZWQtdGFicyB7XHJcbiAgICAgICAgLm1hdC10YWItbGFiZWw6bm90KC5tYXQtdGFiLWxhYmVsLWFjdGl2ZSkge1xyXG4gICAgICAgICAgb3BhY2l0eTogMC41O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19