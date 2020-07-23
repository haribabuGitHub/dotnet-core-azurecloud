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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYnMuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy10YWJzL2R4Yy10YWJzLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUdMLFdBQVcsRUFFWCxTQUFTLEVBQ1QsZUFBZSxFQUNmLFNBQVMsRUFFVixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sNkJBQTZCLENBQUM7QUFDOUQsT0FBTyxFQUFVLFdBQVcsRUFBRSxNQUFNLG1CQUFtQixDQUFDO0FBQ3hELE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxvQkFBb0IsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBWTdELE1BQU0sT0FBTyxnQkFBZ0I7Ozs7SUErQjNCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBN0JQLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUNqQiwyQkFBc0IsR0FBWSxLQUFLLENBQUM7O1FBR2pFLFNBQUksR0FBVyxRQUFRLENBQUM7UUFDeEIsVUFBSyxHQUFXLE9BQU8sQ0FBQztRQUN4QixrQkFBYSxHQUFZLEtBQUssQ0FBQztRQWdCeEMsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxJQUFJLEVBQUUsUUFBUTtZQUNkLEtBQUssRUFBRSxPQUFPO1lBQ2QsYUFBYSxFQUFFLEtBQUs7WUFDcEIsTUFBTSxFQUFFLElBQUk7U0FDYixDQUFDLENBQUM7SUFDbUMsQ0FBQzs7OztJQW5CdkMsSUFDSSxjQUFjLEtBQWEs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QUFLO29CQUNMLEtBQUs7NEJBQ0wsS0FBSztxQkFDTCxLQUFLOzZCQUVMLEtBQUs7dUJBUUwsU0FBUyxTQUFDLFdBQVcsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUU7bUJBR3ZDLGVBQWUsU0FBQyxlQUFlOzs7O0lBdEJoQyxxQ0FBZ0M7O0lBQ2hDLG1DQUFvRDs7SUFDcEQsa0NBQW1EOztJQUNuRCxrREFBMEU7O0lBRzFFLGdDQUFpQzs7SUFDakMsaUNBQWlDOztJQUNqQyx5Q0FBd0M7O0lBQ3hDLGtDQUFxQjs7Ozs7SUFPckIsMkNBQXdCOztJQUN4QixrREFBK0I7O0lBRS9CLG9DQUM2Qjs7Ozs7SUFFN0IsZ0NBQzJDOztJQUMzQyx5Q0FLRzs7Ozs7SUFDUyxpQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBWaWV3Q2hpbGQsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG4gIFF1ZXJ5TGlzdCxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRHhjVGFiQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLXRhYi9keGMtdGFiLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBNYXRUYWIsIE1hdFRhYkdyb3VwIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IGNvZXJjZU51bWJlclByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy10YWJzXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtdGFicy5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1xyXG4gICAgXCIuL2R4Yy10YWJzLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWxpZ2h0LXRhYnMuc2Nzc1wiLFxyXG4gICAgXCIuL2R4Yy1kYXJrLXRhYnMuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RhYnNDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxhYmVsLWljb25zXCIpIGFsbFRhYldpdGhMYWJlbEFuZEljb246IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgLy9EZWZhdWx0IHZhbHVlc1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZyA9IFwiZmlsbGVkXCI7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGFjdGl2ZVRhYkluZGV4KCk6IG51bWJlciB7IHJldHVybiB0aGlzLl9hY3RpdmVUYWJJbmRleDsgfVxyXG4gIHNldCBhY3RpdmVUYWJJbmRleCh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl9hY3RpdmVUYWJJbmRleCA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfYWN0aXZlVGFiSW5kZXg7XHJcbiAgcmVuZGVyZWRBY3RpdmVUYWJJbmRleDogbnVtYmVyO1xyXG5cclxuICBAVmlld0NoaWxkKE1hdFRhYkdyb3VwLCB7IHN0YXRpYzogdHJ1ZSB9KVxyXG4gIHB1YmxpYyB0YWJHcm91cDogTWF0VGFiR3JvdXA7XHJcblxyXG4gIEBDb250ZW50Q2hpbGRyZW4oRHhjVGFiQ29tcG9uZW50KVxyXG4gIHByb3RlY3RlZCB0YWJzOiBRdWVyeUxpc3Q8RHhjVGFiQ29tcG9uZW50PjtcclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1vZGU6IFwiZmlsbGVkXCIsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICBtYXJnaW46IG51bGxcclxuICB9KTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICBcclxuICAgIHRoaXMucmVuZGVyZWRBY3RpdmVUYWJJbmRleCA9IHRoaXMuYWN0aXZlVGFiSW5kZXg7XHJcbiAgICBpZiAodGhpcy50YWJzICYmIHRoaXMudGFicy5sZW5ndGggPiAwKSB7XHJcbiAgICAgIHRoaXMuZ2VuZXJhdGVUYWJzKCk7XHJcbiAgICB9XHJcbiAgICBcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5yZW5kZXJlZEFjdGl2ZVRhYkluZGV4ID0gdGhpcy5hY3RpdmVUYWJJbmRleDtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICBpZiAodGhpcy50aGVtZSA9PT0gXCJkYXJrXCIpIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gZmFsc2U7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IHRydWU7XHJcbiAgICAgIHRoaXMuaXNEYXJrID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25TZWxlY3RlZFRhYkNoYW5nZUhhbmRsZXIoJGV2ZW50KSB7XHJcbiAgICB0aGlzLnNldEFjdGl2ZVRhYigpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHNldEFjdGl2ZVRhYigpIHtcclxuICAgIGlmICh0aGlzLmFjdGl2ZVRhYkluZGV4KSB7XHJcbiAgICAgIHRoaXMudGFiR3JvdXAuc2VsZWN0ZWRJbmRleCA9IHRoaXMucmVuZGVyZWRBY3RpdmVUYWJJbmRleDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmdlbmVyYXRlVGFicygpO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2VuZXJhdGVUYWJzKCkge1xyXG4gICAgY29uc3QgbWF0VGFic0Zyb21RdWVyeUxpc3QgPSB0aGlzLnRhYnMubWFwKCh0YWIsIGluZGV4KSA9PiB7XHJcbiAgICAgIGlmICh0YWIubGFiZWwgJiYgdGFiLmljb25TcmMpIHtcclxuICAgICAgICB0aGlzLmFsbFRhYldpdGhMYWJlbEFuZEljb24gPSB0cnVlO1xyXG4gICAgICB9XHJcbiAgICAgIHRhYi5pZCA9IGluZGV4O1xyXG4gICAgICByZXR1cm4gdGFiLm1hdFRhYjtcclxuICAgIH0pO1xyXG4gICAgY29uc3QgbGlzdCA9IG5ldyBRdWVyeUxpc3Q8TWF0VGFiPigpO1xyXG4gICAgbGlzdC5yZXNldChbbWF0VGFic0Zyb21RdWVyeUxpc3RdKTtcclxuICAgIHRoaXMudGFiR3JvdXAuX3RhYnMgPSBsaXN0O1xyXG4gICAgdGhpcy5zZXRBY3RpdmVUYWIoKTtcclxuICAgIHRoaXMudGFiR3JvdXAubmdBZnRlckNvbnRlbnRJbml0KCk7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAubWF0LXRhYi1ncm91cCB7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC10YWItbGlzdCAubWF0LXRhYi1sYWJlbCB7XHJcbiAgICAgICAgaGVpZ2h0OiBhdXRvICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgbWF4LXdpZHRoOiAxODBweDtcclxuICAgICAgICBwYWRkaW5nLXJpZ2h0OiAyMHB4O1xyXG4gICAgICAgIHBhZGRpbmctbGVmdDogMjBweDtcclxuICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgIG1pbi13aWR0aDogMTgwcHg7XHJcblxyXG4gICAgICAgIC5tYXQtdGFiLWxhYmVsLWNvbnRlbnQge1xyXG4gICAgICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICAgICAgZGlzcGxheTogaW5saW5lLWdyaWQ7XHJcbiAgICAgICAgICB0ZXh0LWFsaWduOiAtd2Via2l0LWNlbnRlcjtcclxuICAgICAgICAgIHRleHQtdHJhbnNmb3JtOiB1cHBlcmNhc2U7XHJcbiAgICAgICAgICBsZXR0ZXItc3BhY2luZzogMS40M3B4O1xyXG4gICAgICAgICAgei1pbmRleDogMTtcclxuICAgICAgICAgIGltZyB7XHJcbiAgICAgICAgICAgIHdpZHRoOiAyMnB4O1xyXG4gICAgICAgICAgICBoZWlnaHQ6IDIycHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5pY29uLXRleHQge1xyXG4gICAgICAgICAgbWluLWhlaWdodDogNzhweDtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIH1cclxuICAgICAgICAub25seS10ZXh0IHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDQ4cHg7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm9ubHktaWNvbiB7XHJcbiAgICAgICAgICAuZHhjLXRhYi1sYWJlbCB7XHJcbiAgICAgICAgICAgIG1hcmdpbi10b3A6IDRweDtcclxuICAgICAgICAgICAgZGlzcGxheTogZ3JpZDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgICYubWF0LXRhYi1kaXNhYmxlZCB7XHJcbiAgICAgICAgICBvcGFjaXR5OiAwLjUgIWltcG9ydGFudDtcclxuICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5maWxsZWQtdGFicyB7XHJcbiAgICAgICAgLm1hdC10YWItbGFiZWwge1xyXG4gICAgICAgICAgLmR4Yy10YWItbGFiZWwgc3Bhbjpub3QoLnNob3ctZG90KSB7XHJcbiAgICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAxLjQzcHg7XHJcbiAgICAgICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgb3BhY2l0eTogMC44O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICAmLmxhYmVsLWljb25zIHtcclxuICAgICAgICAubWF0LXRhYi1saXN0IC5tYXQtdGFiLWxhYmVsIHtcclxuICAgICAgICAgIGhlaWdodDogNzZweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLnVuZGVybGluZWQtdGFicyB7XHJcbiAgICAgICAgLm1hdC10YWItbGFiZWw6bm90KC5tYXQtdGFiLWxhYmVsLWFjdGl2ZSkge1xyXG4gICAgICAgICAgb3BhY2l0eTogMC41O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19