/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabs/dxc-tabs.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostBinding, ViewChild, ContentChildren, QueryList } from "@angular/core";
import { DxcTabComponent } from "./dxc-tab/dxc-tab.component";
import { MatTabGroup } from "@angular/material";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceNumberProperty } from '@angular/cdk/coercion';
export class DxcTabsComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
    /**
     * @return {?}
     */
    get activeTabIndex() { return this._activeTabIndex; }
    /**
     * @param {?} value
     * @return {?}
     */
    set activeTabIndex(value) {
        this._activeTabIndex = coerceNumberProperty(value);
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.renderedActiveTabIndex = this.activeTabIndex;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onSelectedTabChangeHandler($event) {
        this.setActiveTab();
    }
    /**
     * @return {?}
     */
    setActiveTab() {
        if (this.activeTabIndex) {
            this.tabGroup.selectedIndex = this.renderedActiveTabIndex;
        }
    }
    /**
     * @return {?}
     */
    ngAfterViewInit() {
        this.generateTabs();
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
    }
    /**
     * @private
     * @return {?}
     */
    generateTabs() {
        /** @type {?} */
        const matTabsFromQueryList = this.tabs.map((/**
         * @param {?} tab
         * @param {?} index
         * @return {?}
         */
        (tab, index) => {
            if (tab.label && tab.iconSrc) {
                this.allTabWithLabelAndIcon = true;
            }
            tab.id = index;
            return tab.matTab;
        }));
        /** @type {?} */
        const list = new QueryList();
        list.reset([matTabsFromQueryList]);
        this.tabGroup._tabs = list;
        this.setActiveTab();
        this.tabGroup.ngAfterContentInit();
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      .mat-tab-group {
        ${this.utils.getMargins(inputs.margin)}
      }
      .mat-tab-list .mat-tab-label {
        height: auto !important;
        max-width: 180px;
        padding-right: 20px;
        padding-left: 20px;
        opacity: 1;
        min-width: 180px;

        .mat-tab-label-content {
          font-size: 16px;
          display: inline-grid;
          text-align: -webkit-center;
          text-transform: uppercase;
          letter-spacing: 1.43px;
          z-index: 1;
          img {
            width: 22px;
            height: 22px;
          }
        }
        .icon-text {
          min-height: 78px;
          display: flex;
          flex-direction: column;
          align-items: center;
          justify-content: center;
        }
        .only-text {
          min-height: 48px;
          display: flex;
          flex-direction: column;
          align-items: center;
          justify-content: center;
        }
        .only-icon {
          .dxc-tab-label {
            margin-top: 4px;
            display: grid;
          }
        }

        &.mat-tab-disabled {
          opacity: 0.5 !important;
          cursor: not-allowed;
        }
      }
      .filled-tabs {
        .mat-tab-label {
          .dxc-tab-label span:not(.show-dot) {
            letter-spacing: 1.43px;
            opacity: 1;
            white-space: normal;
          }
          &:hover {
            opacity: 0.8;
          }
        }
      }
      &.label-icons {
        .mat-tab-list .mat-tab-label {
          height: 76px;
        }
      }
      .underlined-tabs {
        .mat-tab-label:not(.mat-tab-label-active) {
          opacity: 0.5;
        }
      }
    `;
    }
}
DxcTabsComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-tabs",
                template: "<mat-tab-group\r\n  #tabGroup\r\n  [ngClass]=\"mode === 'filled' ? 'filled-tabs' : 'underlined-tabs'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [selectedIndex]=\"renderedActiveTabIndex\"\r\n  (selectedTabChange)=\"onSelectedTabChangeHandler($event)\"\r\n  >\r\n  <ng-content #outlet></ng-content>\r\n</mat-tab-group>\r\n",
                providers: [CssUtils],
                styles: [":host ::ng-deep .mat-tab-list .mat-tab-label{height:auto!important;max-width:180px;padding-right:20px;padding-left:20px;opacity:1;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content{font-size:16px;display:-ms-inline-grid;display:inline-grid;text-align:-webkit-center;text-transform:uppercase;letter-spacing:1.43px;z-index:1}:host ::ng-deep .mat-tab-list .mat-tab-label .mat-tab-label-content img{width:22px;height:22px}:host ::ng-deep .mat-tab-list .mat-tab-label .icon-text{min-height:78px;display:flex;flex-direction:column;align-items:center;justify-content:center}:host ::ng-deep .mat-tab-list .mat-tab-label .only-text{min-height:48px;display:flex;flex-direction:column;align-items:center;justify-content:center;min-width:180px}:host ::ng-deep .mat-tab-list .mat-tab-label .only-icon .dxc-tab-label{margin-top:4px;display:-ms-grid;display:grid}:host ::ng-deep .mat-tab-list .mat-tab-label.mat-tab-disabled{opacity:.5!important;cursor:not-allowed}:host .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span:not(.show-dot){letter-spacing:1.43px;opacity:1;white-space:normal}:host .filled-tabs ::ng-deep .mat-tab-label:hover{opacity:.8}:host .underlined-tabs .mat-tab-label:not(.mat-tab-label-active){opacity:.5}", ":host.light .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--black,#000);opacity:1}:host.light .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.light .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--lightGrey,#d9d9d9) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--darkGrey,#666);opacity:1}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.light .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--lightGrey,#d9d9d9)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--black,#000)}:host.light .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--white,#fff);opacity:1}:host.light .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow,#ffed00)}:host.light .underlined-tabs ::ng-deep{background-color:var(--white,#fff)}:host.light .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey,#666)!important;opacity:1}", ":host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label-container div.mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep div.mat-tab-label-active .mat-ripple-element{background-color:var(--darkGrey,#666);opacity:.3}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label{opacity:1;background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label .dxc-tab-label span{color:var(--white,#fff);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){background:var(--darkGrey,#666) 0 0 no-repeat padding-box}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white,#fff);opacity:.8}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active{background-color:var(--white,#fff)}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-tab-label.mat-tab-label-active .dxc-tab-label span{color:var(--black,#000);opacity:1}:host.dark ::ng-deep .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--yellow,#ffed00)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-header{border-bottom:1px solid var(--white,#fff)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled) .dxc-tab-label span{color:var(--white,#fff);opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep div.mat-ripple-element{background-color:var(--white,#fff);opacity:.3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:not(.mat-tab-disabled):not(.mat-tab-label-active) .dxc-tab-label span{color:var(--white,#fff);opacity:.75}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-label:hover:not(.mat-tab-disabled):not(.mat-tab-label-active){color:var(--darkGrey,#666)!important;opacity:1}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-ink-bar{background-color:var(--white,#fff)}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled{color:var(--darkGrey,#666) B3}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active{color:var(--darkGrey,#666) FF}:host.dark ::ng-deep .underlined-tabs ::ng-deep .mat-tab-disabled.mat-tab-label-active+.mat-ink-bar{background-color:var(--darkGrey,#666)}"]
            }] }
];
/** @nocollapse */
DxcTabsComponent.ctorParameters = () => [
    { type: CssUtils }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYnMuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhYnMvZHhjLXRhYnMuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBR0wsV0FBVyxFQUVYLFNBQVMsRUFDVCxlQUFlLEVBQ2YsU0FBUyxFQUVWLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQUM5RCxPQUFPLEVBQVUsV0FBVyxFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFDeEQsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLG9CQUFvQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFZN0QsTUFBTSxPQUFPLGdCQUFnQjs7OztJQStCM0IsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUE3QlAsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBQ2pCLDJCQUFzQixHQUFZLEtBQUssQ0FBQzs7UUFHakUsU0FBSSxHQUFXLFFBQVEsQ0FBQztRQUN4QixVQUFLLEdBQVcsT0FBTyxDQUFDO1FBQ3hCLGtCQUFhLEdBQVksS0FBSyxDQUFDO1FBZ0J4QyxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLElBQUksRUFBRSxRQUFRO1lBQ2QsS0FBSyxFQUFFLE9BQU87WUFDZCxhQUFhLEVBQUUsS0FBSztZQUNwQixNQUFNLEVBQUUsSUFBSTtTQUNiLENBQUMsQ0FBQztJQUNtQyxDQUFDOzs7O0lBbkJ2QyxJQUNJLGNBQWMsS0FBYSxPQUFPLElBQUksQ0FBQyxlQUFlLENBQUMsQ0FBQyxDQUFDOzs7OztJQUM3RCxJQUFJLGNBQWMsQ0FBQyxLQUFhO1FBQzlCLElBQUksQ0FBQyxlQUFlLEdBQUcsb0JBQW9CLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDckQsQ0FBQzs7Ozs7SUFpQk0sV0FBVyxDQUFDLE9BQXNCO1FBQ3ZDLElBQUksSUFBSSxDQUFDLEtBQUssS0FBSyxNQUFNLEVBQUU7WUFDekIsSUFBSSxDQUFDLE9BQU8sR0FBRyxLQUFLLENBQUM7WUFDckIsSUFBSSxDQUFDLE1BQU0sR0FBRyxJQUFJLENBQUM7U0FDcEI7YUFBTTtZQUNMLElBQUksQ0FBQyxPQUFPLEdBQUcsSUFBSSxDQUFDO1lBQ3BCLElBQUksQ0FBQyxNQUFNLEdBQUcsS0FBSyxDQUFDO1NBQ3JCO1FBRUQsSUFBSSxDQUFDLHNCQUFzQixHQUFHLElBQUksQ0FBQyxjQUFjLENBQUM7UUFDbEQsSUFBSSxJQUFJLENBQUMsSUFBSSxJQUFJLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxHQUFHLENBQUMsRUFBRTtZQUNyQyxJQUFJLENBQUMsWUFBWSxFQUFFLENBQUM7U0FDckI7O2NBRUssTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMsTUFBTTs7Ozs7UUFBQyxDQUFDLE1BQU0sRUFBRSxJQUFJLEVBQUUsRUFBRTtZQUMxRCxNQUFNLENBQUMsSUFBSSxDQUFDLEdBQUcsT0FBTyxDQUFDLElBQUksQ0FBQyxDQUFDLFlBQVksQ0FBQztZQUMxQyxPQUFPLE1BQU0sQ0FBQztRQUNoQixDQUFDLEdBQUUsRUFBRSxDQUFDO1FBQ04sSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLG1CQUFNLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEVBQUssTUFBTSxFQUFHLENBQUM7UUFDekUsSUFBSSxDQUFDLFNBQVMsR0FBRyxHQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxFQUFFLENBQUM7SUFDNUUsQ0FBQzs7OztJQUVELFFBQVE7UUFDTixJQUFJLENBQUMsc0JBQXNCLEdBQUcsSUFBSSxDQUFDLGNBQWMsQ0FBQztRQUNsRCxJQUFJLENBQUMsU0FBUyxHQUFHLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztRQUMxRSxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssTUFBTSxFQUFFO1lBQ3pCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FBSyxDQUFDO1lBQ3JCLElBQUksQ0FBQyxNQUFNLEdBQUcsSUFBSSxDQUFDO1NBQ3BCO2FBQU07WUFDTCxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQztZQUNwQixJQUFJLENBQUMsTUFBTSxHQUFHLEtBQUssQ0FBQztTQUNyQjtJQUNILENBQUM7Ozs7O0lBRU0sMEJBQTBCLENBQUMsTUFBTTtRQUN0QyxJQUFJLENBQUMsWUFBWSxFQUFFLENBQUM7SUFDdEIsQ0FBQzs7OztJQUVNLFlBQVk7UUFDakIsSUFBSSxJQUFJLENBQUMsY0FBYyxFQUFFO1lBQ3ZCLElBQUksQ0FBQyxRQUFRLENBQUMsYUFBYSxHQUFHLElBQUksQ0FBQyxzQkFBc0IsQ0FBQztTQUMzRDtJQUNILENBQUM7Ozs7SUFFTSxlQUFlO1FBQ3BCLElBQUksQ0FBQyxZQUFZLEVBQUUsQ0FBQztRQUNwQixJQUFJLENBQUMsU0FBUyxHQUFHLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztRQUMxRSxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssTUFBTSxFQUFFO1lBQ3pCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FBSyxDQUFDO1lBQ3JCLElBQUksQ0FBQyxNQUFNLEdBQUcsSUFBSSxDQUFDO1NBQ3BCO2FBQU07WUFDTCxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQztZQUNwQixJQUFJLENBQUMsTUFBTSxHQUFHLEtBQUssQ0FBQztTQUNyQjtJQUNILENBQUM7Ozs7O0lBRU8sWUFBWTs7Y0FDWixvQkFBb0IsR0FBRyxJQUFJLENBQUMsSUFBSSxDQUFDLEdBQUc7Ozs7O1FBQUMsQ0FBQyxHQUFHLEVBQUUsS0FBSyxFQUFFLEVBQUU7WUFDeEQsSUFBSSxHQUFHLENBQUMsS0FBSyxJQUFJLEdBQUcsQ0FBQyxPQUFPLEVBQUU7Z0JBQzVCLElBQUksQ0FBQyxzQkFBc0IsR0FBRyxJQUFJLENBQUM7YUFDcEM7WUFDRCxHQUFHLENBQUMsRUFBRSxHQUFHLEtBQUssQ0FBQztZQUNmLE9BQU8sR0FBRyxDQUFDLE1BQU0sQ0FBQztRQUNwQixDQUFDLEVBQUM7O2NBQ0ksSUFBSSxHQUFHLElBQUksU0FBUyxFQUFVO1FBQ3BDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQyxvQkFBb0IsQ0FBQyxDQUFDLENBQUM7UUFDbkMsSUFBSSxDQUFDLFFBQVEsQ0FBQyxLQUFLLEdBQUcsSUFBSSxDQUFDO1FBQzNCLElBQUksQ0FBQyxZQUFZLEVBQUUsQ0FBQztRQUNwQixJQUFJLENBQUMsUUFBUSxDQUFDLGtCQUFrQixFQUFFLENBQUM7SUFDckMsQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTs7VUFFSixJQUFJLENBQUMsS0FBSyxDQUFDLFVBQVUsQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDOzs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7O0tBc0V6QyxDQUFDO0lBQ0osQ0FBQzs7O1lBNUxGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsVUFBVTtnQkFDcEIsK1VBQXdDO2dCQU14QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2FBQ3RCOzs7O1lBWlEsUUFBUTs7O3dCQWNkLFdBQVcsU0FBQyxPQUFPO3NCQUNuQixXQUFXLFNBQUMsYUFBYTtxQkFDekIsV0FBVyxTQUFDLFlBQVk7cUNBQ3hCLFdBQVcsU0FBQyxtQkFBbUI7bUJBRy9CLEtBQUs7b0JBQ0wsS0FBSzs0QkFDTCxLQUFLO3FCQUNMLEtBQUs7NkJBRUwsS0FBSzt1QkFRTCxTQUFTLFNBQUMsV0FBVyxFQUFFLEVBQUUsTUFBTSxFQUFFLElBQUksRUFBRTttQkFHdkMsZUFBZSxTQUFDLGVBQWU7Ozs7SUF0QmhDLHFDQUFnQzs7SUFDaEMsbUNBQW9EOztJQUNwRCxrQ0FBbUQ7O0lBQ25ELGtEQUEwRTs7SUFHMUUsZ0NBQWlDOztJQUNqQyxpQ0FBaUM7O0lBQ2pDLHlDQUF3Qzs7SUFDeEMsa0NBQXFCOzs7OztJQU9yQiwyQ0FBd0I7O0lBQ3hCLGtEQUErQjs7SUFFL0Isb0NBQzZCOzs7OztJQUU3QixnQ0FDMkM7O0lBQzNDLHlDQUtHOzs7OztJQUNTLGlDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBFdmVudEVtaXR0ZXIsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFZpZXdDaGlsZCxcclxuICBDb250ZW50Q2hpbGRyZW4sXHJcbiAgUXVlcnlMaXN0LFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBEeGNUYWJDb21wb25lbnQgfSBmcm9tIFwiLi9keGMtdGFiL2R4Yy10YWIuY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IE1hdFRhYiwgTWF0VGFiR3JvdXAgfSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWxcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY29lcmNlTnVtYmVyUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLXRhYnNcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy10YWJzLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLXRhYnMuY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtbGlnaHQtdGFicy5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstdGFicy5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGFic0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MubGFiZWwtaWNvbnNcIikgYWxsVGFiV2l0aExhYmVsQW5kSWNvbjogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICAvL0RlZmF1bHQgdmFsdWVzXHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nID0gXCJmaWxsZWRcIjtcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nID0gXCJsaWdodFwiO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVSaXBwbGU6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgYWN0aXZlVGFiSW5kZXgoKTogbnVtYmVyIHsgcmV0dXJuIHRoaXMuX2FjdGl2ZVRhYkluZGV4OyB9XHJcbiAgc2V0IGFjdGl2ZVRhYkluZGV4KHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX2FjdGl2ZVRhYkluZGV4ID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9hY3RpdmVUYWJJbmRleDtcclxuICByZW5kZXJlZEFjdGl2ZVRhYkluZGV4OiBudW1iZXI7XHJcblxyXG4gIEBWaWV3Q2hpbGQoTWF0VGFiR3JvdXAsIHsgc3RhdGljOiB0cnVlIH0pXHJcbiAgcHVibGljIHRhYkdyb3VwOiBNYXRUYWJHcm91cDtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNUYWJDb21wb25lbnQpXHJcbiAgcHJvdGVjdGVkIHRhYnM6IFF1ZXJ5TGlzdDxEeGNUYWJDb21wb25lbnQ+O1xyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbW9kZTogXCJmaWxsZWRcIixcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiBmYWxzZSxcclxuICAgIG1hcmdpbjogbnVsbFxyXG4gIH0pO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIFxyXG4gICAgdGhpcy5yZW5kZXJlZEFjdGl2ZVRhYkluZGV4ID0gdGhpcy5hY3RpdmVUYWJJbmRleDtcclxuICAgIGlmICh0aGlzLnRhYnMgJiYgdGhpcy50YWJzLmxlbmd0aCA+IDApIHtcclxuICAgICAgdGhpcy5nZW5lcmF0ZVRhYnMoKTtcclxuICAgIH1cclxuICAgIFxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkQWN0aXZlVGFiSW5kZXggPSB0aGlzLmFjdGl2ZVRhYkluZGV4O1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBvblNlbGVjdGVkVGFiQ2hhbmdlSGFuZGxlcigkZXZlbnQpIHtcclxuICAgIHRoaXMuc2V0QWN0aXZlVGFiKCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgc2V0QWN0aXZlVGFiKCkge1xyXG4gICAgaWYgKHRoaXMuYWN0aXZlVGFiSW5kZXgpIHtcclxuICAgICAgdGhpcy50YWJHcm91cC5zZWxlY3RlZEluZGV4ID0gdGhpcy5yZW5kZXJlZEFjdGl2ZVRhYkluZGV4O1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nQWZ0ZXJWaWV3SW5pdCgpIHtcclxuICAgIHRoaXMuZ2VuZXJhdGVUYWJzKCk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZW5lcmF0ZVRhYnMoKSB7XHJcbiAgICBjb25zdCBtYXRUYWJzRnJvbVF1ZXJ5TGlzdCA9IHRoaXMudGFicy5tYXAoKHRhYiwgaW5kZXgpID0+IHtcclxuICAgICAgaWYgKHRhYi5sYWJlbCAmJiB0YWIuaWNvblNyYykge1xyXG4gICAgICAgIHRoaXMuYWxsVGFiV2l0aExhYmVsQW5kSWNvbiA9IHRydWU7XHJcbiAgICAgIH1cclxuICAgICAgdGFiLmlkID0gaW5kZXg7XHJcbiAgICAgIHJldHVybiB0YWIubWF0VGFiO1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCBsaXN0ID0gbmV3IFF1ZXJ5TGlzdDxNYXRUYWI+KCk7XHJcbiAgICBsaXN0LnJlc2V0KFttYXRUYWJzRnJvbVF1ZXJ5TGlzdF0pO1xyXG4gICAgdGhpcy50YWJHcm91cC5fdGFicyA9IGxpc3Q7XHJcbiAgICB0aGlzLnNldEFjdGl2ZVRhYigpO1xyXG4gICAgdGhpcy50YWJHcm91cC5uZ0FmdGVyQ29udGVudEluaXQoKTtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIC5tYXQtdGFiLWdyb3VwIHtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgfVxyXG4gICAgICAubWF0LXRhYi1saXN0IC5tYXQtdGFiLWxhYmVsIHtcclxuICAgICAgICBoZWlnaHQ6IGF1dG8gIWltcG9ydGFudDtcclxuICAgICAgICBtYXgtd2lkdGg6IDE4MHB4O1xyXG4gICAgICAgIHBhZGRpbmctcmlnaHQ6IDIwcHg7XHJcbiAgICAgICAgcGFkZGluZy1sZWZ0OiAyMHB4O1xyXG4gICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgbWluLXdpZHRoOiAxODBweDtcclxuXHJcbiAgICAgICAgLm1hdC10YWItbGFiZWwtY29udGVudCB7XHJcbiAgICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZ3JpZDtcclxuICAgICAgICAgIHRleHQtYWxpZ246IC13ZWJraXQtY2VudGVyO1xyXG4gICAgICAgICAgdGV4dC10cmFuc2Zvcm06IHVwcGVyY2FzZTtcclxuICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAxLjQzcHg7XHJcbiAgICAgICAgICB6LWluZGV4OiAxO1xyXG4gICAgICAgICAgaW1nIHtcclxuICAgICAgICAgICAgd2lkdGg6IDIycHg7XHJcbiAgICAgICAgICAgIGhlaWdodDogMjJweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgLmljb24tdGV4dCB7XHJcbiAgICAgICAgICBtaW4taGVpZ2h0OiA3OHB4O1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5vbmx5LXRleHQge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogNDhweDtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIH1cclxuICAgICAgICAub25seS1pY29uIHtcclxuICAgICAgICAgIC5keGMtdGFiLWxhYmVsIHtcclxuICAgICAgICAgICAgbWFyZ2luLXRvcDogNHB4O1xyXG4gICAgICAgICAgICBkaXNwbGF5OiBncmlkO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJi5tYXQtdGFiLWRpc2FibGVkIHtcclxuICAgICAgICAgIG9wYWNpdHk6IDAuNSAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLmZpbGxlZC10YWJzIHtcclxuICAgICAgICAubWF0LXRhYi1sYWJlbCB7XHJcbiAgICAgICAgICAuZHhjLXRhYi1sYWJlbCBzcGFuOm5vdCguc2hvdy1kb3QpIHtcclxuICAgICAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDEuNDNweDtcclxuICAgICAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICAgICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICBvcGFjaXR5OiAwLjg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgICYubGFiZWwtaWNvbnMge1xyXG4gICAgICAgIC5tYXQtdGFiLWxpc3QgLm1hdC10YWItbGFiZWwge1xyXG4gICAgICAgICAgaGVpZ2h0OiA3NnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAudW5kZXJsaW5lZC10YWJzIHtcclxuICAgICAgICAubWF0LXRhYi1sYWJlbDpub3QoLm1hdC10YWItbGFiZWwtYWN0aXZlKSB7XHJcbiAgICAgICAgICBvcGFjaXR5OiAwLjU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=