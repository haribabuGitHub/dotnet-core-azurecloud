import { Component, Input, HostBinding, ViewChild, ContentChildren, QueryList, } from "@angular/core";
import { DxcTabComponent } from "./dxc-tab/dxc-tab.component";
import { MatTabGroup } from "@angular/material/tabs";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceNumberProperty } from "@angular/cdk/coercion";
import { ElementRef, ChangeDetectorRef } from "@angular/core";
import { TabService } from "./services/tab.service";
import { MatRipple, MAT_RIPPLE_GLOBAL_OPTIONS, } from "@angular/material/core";
const globalRippleConfig = {
    animation: {
        enterDuration: 0,
        exitDuration: 0,
    },
};
const ɵ0 = globalRippleConfig;
export class DxcTabsComponent {
    constructor(utils, _element, cdRef, service) {
        this.utils = utils;
        this._element = _element;
        this.cdRef = cdRef;
        this.service = service;
        this.allTabWithLabelAndIcon = false;
        this.defaultInputs = new BehaviorSubject({
            margin: null,
            iconPosition: null,
        });
    }
    get activeTabIndex() {
        return this._activeTabIndex;
    }
    set activeTabIndex(value) {
        this._activeTabIndex = coerceNumberProperty(value);
    }
    ngOnChanges(changes) {
        this.service.iconPosition.next(this.iconPosition || "left");
        this.renderedActiveTabIndex = this.activeTabIndex;
        if (this.tabs && this.tabs.length > 0) {
            this.generateTabs();
        }
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngOnInit() {
        this.service.iconPosition.next(this.iconPosition || "left");
        this.renderedActiveTabIndex = this.activeTabIndex;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    onSelectedTabChangeHandler($event) {
        this.setActiveTab();
    }
    setActiveTab() {
        if (this.activeTabIndex) {
            this.tabGroup.selectedIndex = this.renderedActiveTabIndex;
        }
    }
    ngAfterViewInit() {
        this.generateTabs();
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.insertUnderline();
        this.cdRef.detectChanges();
        this.setEventListeners();
        this.cdRef.detectChanges();
    }
    generateTabs() {
        const matTabsFromQueryList = this.tabs.map((tab, index) => {
            if (tab.label && tab.iconSrc) {
                this.allTabWithLabelAndIcon = true;
            }
            tab.id = index;
            return tab.matTab;
        });
        const list = new QueryList();
        list.reset([matTabsFromQueryList]);
        this.tabGroup._tabs = list;
        this.setActiveTab();
    }
    setEventListeners() {
        let tabLabels = this._element.nativeElement.getElementsByClassName("mat-tab-label");
        if ((tabLabels === null || tabLabels === void 0 ? void 0 : tabLabels.length) > 0) {
            this.tabs.map((tab, index) => {
                tabLabels[index].addEventListener("click", function () {
                    tab.onClickHandler();
                });
                tabLabels[index].addEventListener("mouseenter", function () {
                    tab.onHoverHandler();
                });
            });
        }
    }
    insertUnderline() {
        let tabList = this._element.nativeElement.getElementsByClassName("mat-tab-list")[0];
        tabList.insertAdjacentHTML("beforeend", '<div class="underline"></div>');
    }
    getDynamicStyle(inputs) {
        return css `
      .mat-tab-header-pagination-controls-enabled .mat-tab-header-pagination {
        box-shadow: none;
      }
      .mat-tab-list .underline {
        height: 1px;
        width: 100%;
        background-color: var(--tabs-divider);
      }
      .mat-tab-group {
        ${this.utils.getMargins(inputs.margin)}
        .mat-tab-header {
          background-color: white;
        }
      }
      .mat-tab-list .mat-tab-label {
        height: auto !important;
        /* max-width: 360px; */
        padding-right: 16px;
        padding-left: 16px;
        opacity: 1 !important;
        /* min-width: 90px; */
        background: var(--tabs-backgroundColor) 0% 0% no-repeat;
        .dxc-tab-label span:not(.show-dot) {
          opacity: 1;
          white-space: normal;
        }
        .dxc-tab-label span {
          color: var(--tabs-fontColor);
          opacity: 1;
          font: normal normal 600 16px/22px var(--fontFamily);
          ;
        }
        &.cdk-focused {
          outline: -webkit-focus-ring-color auto 1px;
          outline-color: var(--tabs-focusOutline);
          background-color: var(--tabs-hoverBackgroundColor) !important;
        }
        dxc-tab-icon {
          fill: var(--tabs-fontColor);
        }
        .mat-ripple-element {
          background-color: var(--tabs-pressedBackgroundColor);
        }
        .mat-tab-label-content {
          font-size: 16px;
          display: inline-grid;
          text-align: -webkit-center;
          z-index: 1;
          img,
          svg {
            width: 22px;
            height: 22px;
          }
        }
        .icon-left {
          display: inline-flex;
          align-items: center;
          justify-content: center;
          dxc-tab-icon {
            padding-right: 12px;
            align-items: center;
            justify-content: center;
            display: flex;
          }
        }
        .icon-top {
          min-height: 72px;
          display: flex;
          flex-direction: column;
          align-items: center;
          justify-content: center;
        }
        .only-text {
          min-height: 46px;
          display: flex;
          flex-direction: column;
          align-items: center;
          justify-content: center;
          /* min-width: 90px; */
        }
        .only-icon {
          min-height: 64px;
          .dxc-tab-label {
            margin-top: 4px;
            display: grid;
          }
        }
        &.mat-tab-disabled {
          .dxc-tab-label span {
            color: var(--tabs-disabledFontColor) !important;
          }
          cursor: not-allowed;
          pointer-events: all !important;
        }
        &.mat-tab-label-active {
          /* background-color: var(--tabs-backgroundColor); */
          opacity: 1 !important;
          .dxc-tab-label span {
            color: var(--tabs-selectedFontColor);
            opacity: 1;
            white-space: normal;
          }
          dxc-tab-icon {
            fill: var(--tabs-selectedIconColor);
          }
        }
      }
      &.label-icons {
        .mat-tab-list .mat-tab-label {
          height: 76px;
        }
      }
    `;
    }
}
DxcTabsComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-tabs",
                template: "<mat-tab-group\r\n  #tabGroup\r\n  matRipple \r\n  [ngClass]=\"'filled-tabs'\"\r\n  [selectedIndex]=\"renderedActiveTabIndex\"\r\n  (selectedTabChange)=\"onSelectedTabChangeHandler($event)\"\r\n>\r\n  <ng-content #outlet></ng-content>\r\n</mat-tab-group>\r\n",
                providers: [
                    CssUtils,
                    TabService,
                    { provide: MAT_RIPPLE_GLOBAL_OPTIONS, useValue: ɵ0 },
                ],
                styles: [":host .filled-tabs ::ng-deep .mat-ink-bar{background-color:var(--tabs-selectedUnderlinedColor)}:host ::ng-deep .mat-tab-list .mat-tab-labels .mat-tab-label:hover:not(.mat-tab-disabled){background-color:var(--tabs-hoverBackgroundColor)}"]
            },] }
];
DxcTabsComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ElementRef },
    { type: ChangeDetectorRef },
    { type: TabService }
];
DxcTabsComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    allTabWithLabelAndIcon: [{ type: HostBinding, args: ["class.label-icons",] }],
    margin: [{ type: Input }],
    iconPosition: [{ type: Input }],
    activeTabIndex: [{ type: Input }],
    ripple: [{ type: ViewChild, args: [MatRipple,] }],
    tabGroup: [{ type: ViewChild, args: ["tabGroup", { static: true },] }],
    tabs: [{ type: ContentChildren, args: [DxcTabComponent,] }]
};
export { ɵ0 };
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYnMuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtdGFicy9keGMtdGFicy5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUVYLFNBQVMsRUFDVCxlQUFlLEVBQ2YsU0FBUyxHQUVWLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSw2QkFBNkIsQ0FBQztBQUM5RCxPQUFPLEVBQVUsV0FBVyxFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUFDN0QsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLG9CQUFvQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDN0QsT0FBTyxFQUFFLFVBQVUsRUFBRSxpQkFBaUIsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUM5RCxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sd0JBQXdCLENBQUM7QUFDcEQsT0FBTyxFQUNMLFNBQVMsRUFDVCx5QkFBeUIsR0FFMUIsTUFBTSx3QkFBd0IsQ0FBQztBQUVoQyxNQUFNLGtCQUFrQixHQUF3QjtJQUM5QyxTQUFTLEVBQUU7UUFDVCxhQUFhLEVBQUUsQ0FBQztRQUNoQixZQUFZLEVBQUUsQ0FBQztLQUNoQjtDQUNGLENBQUM7V0FRa0Qsa0JBQWtCO0FBR3RFLE1BQU0sT0FBTyxnQkFBZ0I7SUErQjNCLFlBQ1UsS0FBZSxFQUNmLFFBQW9CLEVBQ3BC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QUNILENBQUM7SUFFRCxlQUFlO1FBQ2IsSUFBSSxPQUFPLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQyxhQUFhLENBQUMsc0JBQXNCLENBQzlELGNBQWMsQ0FDZixDQUFDLENBQUMsQ0FBQyxDQUFDO1FBQ0wsT0FBTyxDQUFDLGtCQUFrQixDQUFDLFdBQVcsRUFBRSwrQkFBK0IsQ0FBQyxDQUFDO0lBQzNFLENBQUM7SUFFRCxlQUFlLENBQUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTs7Ozs7Ozs7OztVQVVKLElBQUksQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUM7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7S0F1R3pDLENBQUM7SUFDSixDQUFDOzs7WUE5T0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxVQUFVO2dCQUNwQiw4UUFBd0M7Z0JBRXhDLFNBQVMsRUFBRTtvQkFDVCxRQUFRO29CQUNSLFVBQVU7b0JBQ1YsRUFBRSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsUUFBUSxJQUFvQixFQUFFO2lCQUNyRTs7YUFDRjs7O1lBekJRLFFBQVE7WUFFUixVQUFVO1lBQUUsaUJBQWlCO1lBQzdCLFVBQVU7Ozt3QkF3QmhCLFdBQVcsU0FBQyxPQUFPO3FDQUNuQixXQUFXLFNBQUMsbUJBQW1CO3FCQUcvQixLQUFLOzJCQUNMLEtBQUs7NkJBRUwsS0FBSztxQkFVTCxTQUFTLFNBQUMsU0FBUzt1QkFFbkIsU0FBUyxTQUFDLFVBQVUsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUU7bUJBR3RDLGVBQWUsU0FBQyxlQUFlIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFZpZXdDaGlsZCxcclxuICBDb250ZW50Q2hpbGRyZW4sXHJcbiAgUXVlcnlMaXN0LFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRHhjVGFiQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLXRhYi9keGMtdGFiLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBNYXRUYWIsIE1hdFRhYkdyb3VwIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsL3RhYnNcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY29lcmNlTnVtYmVyUHJvcGVydHkgfSBmcm9tIFwiQGFuZ3VsYXIvY2RrL2NvZXJjaW9uXCI7XHJcbmltcG9ydCB7IEVsZW1lbnRSZWYsIENoYW5nZURldGVjdG9yUmVmIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgVGFiU2VydmljZSB9IGZyb20gXCIuL3NlcnZpY2VzL3RhYi5zZXJ2aWNlXCI7XHJcbmltcG9ydCB7XHJcbiAgTWF0UmlwcGxlLFxyXG4gIE1BVF9SSVBQTEVfR0xPQkFMX09QVElPTlMsXHJcbiAgUmlwcGxlR2xvYmFsT3B0aW9ucyxcclxufSBmcm9tIFwiQGFuZ3VsYXIvbWF0ZXJpYWwvY29yZVwiO1xyXG5cclxuY29uc3QgZ2xvYmFsUmlwcGxlQ29uZmlnOiBSaXBwbGVHbG9iYWxPcHRpb25zID0ge1xyXG4gIGFuaW1hdGlvbjoge1xyXG4gICAgZW50ZXJEdXJhdGlvbjogMCxcclxuICAgIGV4aXREdXJhdGlvbjogMCxcclxuICB9LFxyXG59O1xyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtdGFic1wiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXRhYnMuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLXRhYnMuY29tcG9uZW50LnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbXHJcbiAgICBDc3NVdGlscyxcclxuICAgIFRhYlNlcnZpY2UsXHJcbiAgICB7IHByb3ZpZGU6IE1BVF9SSVBQTEVfR0xPQkFMX09QVElPTlMsIHVzZVZhbHVlOiBnbG9iYWxSaXBwbGVDb25maWcgfSxcclxuICBdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGFic0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxhYmVsLWljb25zXCIpIGFsbFRhYldpdGhMYWJlbEFuZEljb246IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgLy9EZWZhdWx0IHZhbHVlc1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIGljb25Qb3NpdGlvbjogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBhY3RpdmVUYWJJbmRleCgpOiBudW1iZXIge1xyXG4gICAgcmV0dXJuIHRoaXMuX2FjdGl2ZVRhYkluZGV4O1xyXG4gIH1cclxuICBzZXQgYWN0aXZlVGFiSW5kZXgodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fYWN0aXZlVGFiSW5kZXggPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2FjdGl2ZVRhYkluZGV4O1xyXG4gIHJlbmRlcmVkQWN0aXZlVGFiSW5kZXg6IG51bWJlcjtcclxuXHJcbiAgQFZpZXdDaGlsZChNYXRSaXBwbGUpIHJpcHBsZTogTWF0UmlwcGxlO1xyXG5cclxuICBAVmlld0NoaWxkKFwidGFiR3JvdXBcIiwgeyBzdGF0aWM6IHRydWUgfSlcclxuICBwdWJsaWMgdGFiR3JvdXA6IE1hdFRhYkdyb3VwO1xyXG5cclxuICBAQ29udGVudENoaWxkcmVuKER4Y1RhYkNvbXBvbmVudClcclxuICBwcm90ZWN0ZWQgdGFiczogUXVlcnlMaXN0PER4Y1RhYkNvbXBvbmVudD47XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgaWNvblBvc2l0aW9uOiBudWxsLFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLFxyXG4gICAgcHJpdmF0ZSBfZWxlbWVudDogRWxlbWVudFJlZixcclxuICAgIHByaXZhdGUgY2RSZWY6IENoYW5nZURldGVjdG9yUmVmLFxyXG4gICAgcHJpdmF0ZSBzZXJ2aWNlOiBUYWJTZXJ2aWNlXHJcbiAgKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgdGhpcy5zZXJ2aWNlLmljb25Qb3NpdGlvbi5uZXh0KHRoaXMuaWNvblBvc2l0aW9uIHx8IFwibGVmdFwiKTtcclxuICAgIHRoaXMucmVuZGVyZWRBY3RpdmVUYWJJbmRleCA9IHRoaXMuYWN0aXZlVGFiSW5kZXg7XHJcbiAgICBpZiAodGhpcy50YWJzICYmIHRoaXMudGFicy5sZW5ndGggPiAwKSB7XHJcbiAgICAgIHRoaXMuZ2VuZXJhdGVUYWJzKCk7XHJcbiAgICB9XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnNlcnZpY2UuaWNvblBvc2l0aW9uLm5leHQodGhpcy5pY29uUG9zaXRpb24gfHwgXCJsZWZ0XCIpO1xyXG4gICAgdGhpcy5yZW5kZXJlZEFjdGl2ZVRhYkluZGV4ID0gdGhpcy5hY3RpdmVUYWJJbmRleDtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25TZWxlY3RlZFRhYkNoYW5nZUhhbmRsZXIoJGV2ZW50KSB7XHJcbiAgICB0aGlzLnNldEFjdGl2ZVRhYigpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIHNldEFjdGl2ZVRhYigpIHtcclxuICAgIGlmICh0aGlzLmFjdGl2ZVRhYkluZGV4KSB7XHJcbiAgICAgIHRoaXMudGFiR3JvdXAuc2VsZWN0ZWRJbmRleCA9IHRoaXMucmVuZGVyZWRBY3RpdmVUYWJJbmRleDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICB0aGlzLmdlbmVyYXRlVGFicygpO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuaW5zZXJ0VW5kZXJsaW5lKCk7XHJcbiAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICAgIHRoaXMuc2V0RXZlbnRMaXN0ZW5lcnMoKTtcclxuICAgIHRoaXMuY2RSZWYuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZW5lcmF0ZVRhYnMoKSB7XHJcbiAgICBjb25zdCBtYXRUYWJzRnJvbVF1ZXJ5TGlzdCA9IHRoaXMudGFicy5tYXAoKHRhYiwgaW5kZXgpID0+IHtcclxuICAgICAgaWYgKHRhYi5sYWJlbCAmJiB0YWIuaWNvblNyYykge1xyXG4gICAgICAgIHRoaXMuYWxsVGFiV2l0aExhYmVsQW5kSWNvbiA9IHRydWU7XHJcbiAgICAgIH1cclxuICAgICAgdGFiLmlkID0gaW5kZXg7XHJcbiAgICAgIHJldHVybiB0YWIubWF0VGFiO1xyXG4gICAgfSk7XHJcbiAgICBjb25zdCBsaXN0ID0gbmV3IFF1ZXJ5TGlzdDxNYXRUYWI+KCk7XHJcbiAgICBsaXN0LnJlc2V0KFttYXRUYWJzRnJvbVF1ZXJ5TGlzdF0pO1xyXG4gICAgdGhpcy50YWJHcm91cC5fdGFicyA9IGxpc3Q7XHJcbiAgICB0aGlzLnNldEFjdGl2ZVRhYigpO1xyXG4gIH1cclxuXHJcbiAgc2V0RXZlbnRMaXN0ZW5lcnMoKSB7XHJcbiAgICBsZXQgdGFiTGFiZWxzID0gdGhpcy5fZWxlbWVudC5uYXRpdmVFbGVtZW50LmdldEVsZW1lbnRzQnlDbGFzc05hbWUoXCJtYXQtdGFiLWxhYmVsXCIpO1xyXG4gICAgaWYgKHRhYkxhYmVscz8ubGVuZ3RoID4gMCkge1xyXG4gICAgICB0aGlzLnRhYnMubWFwKCh0YWIsIGluZGV4KSA9PiB7XHJcbiAgICAgICAgdGFiTGFiZWxzW2luZGV4XS5hZGRFdmVudExpc3RlbmVyKFwiY2xpY2tcIiwgZnVuY3Rpb24gKCkge1xyXG4gICAgICAgICAgdGFiLm9uQ2xpY2tIYW5kbGVyKCk7XHJcbiAgICAgICAgfSk7XHJcbiAgICAgICAgdGFiTGFiZWxzW2luZGV4XS5hZGRFdmVudExpc3RlbmVyKFwibW91c2VlbnRlclwiLCBmdW5jdGlvbiAoKSB7XHJcbiAgICAgICAgICB0YWIub25Ib3ZlckhhbmRsZXIoKTtcclxuICAgICAgICB9KTtcclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBpbnNlcnRVbmRlcmxpbmUoKSB7XHJcbiAgICBsZXQgdGFiTGlzdCA9IHRoaXMuX2VsZW1lbnQubmF0aXZlRWxlbWVudC5nZXRFbGVtZW50c0J5Q2xhc3NOYW1lKFxyXG4gICAgICBcIm1hdC10YWItbGlzdFwiXHJcbiAgICApWzBdO1xyXG4gICAgdGFiTGlzdC5pbnNlcnRBZGphY2VudEhUTUwoXCJiZWZvcmVlbmRcIiwgJzxkaXYgY2xhc3M9XCJ1bmRlcmxpbmVcIj48L2Rpdj4nKTtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIC5tYXQtdGFiLWhlYWRlci1wYWdpbmF0aW9uLWNvbnRyb2xzLWVuYWJsZWQgLm1hdC10YWItaGVhZGVyLXBhZ2luYXRpb24ge1xyXG4gICAgICAgIGJveC1zaGFkb3c6IG5vbmU7XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC10YWItbGlzdCAudW5kZXJsaW5lIHtcclxuICAgICAgICBoZWlnaHQ6IDFweDtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS10YWJzLWRpdmlkZXIpO1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtdGFiLWdyb3VwIHtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgICAubWF0LXRhYi1oZWFkZXIge1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogd2hpdGU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtdGFiLWxpc3QgLm1hdC10YWItbGFiZWwge1xyXG4gICAgICAgIGhlaWdodDogYXV0byAhaW1wb3J0YW50O1xyXG4gICAgICAgIC8qIG1heC13aWR0aDogMzYwcHg7ICovXHJcbiAgICAgICAgcGFkZGluZy1yaWdodDogMTZweDtcclxuICAgICAgICBwYWRkaW5nLWxlZnQ6IDE2cHg7XHJcbiAgICAgICAgb3BhY2l0eTogMSAhaW1wb3J0YW50O1xyXG4gICAgICAgIC8qIG1pbi13aWR0aDogOTBweDsgKi9cclxuICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS10YWJzLWJhY2tncm91bmRDb2xvcikgMCUgMCUgbm8tcmVwZWF0O1xyXG4gICAgICAgIC5keGMtdGFiLWxhYmVsIHNwYW46bm90KC5zaG93LWRvdCkge1xyXG4gICAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIC5keGMtdGFiLWxhYmVsIHNwYW4ge1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLXRhYnMtZm9udENvbG9yKTtcclxuICAgICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgICBmb250OiBub3JtYWwgbm9ybWFsIDYwMCAxNnB4LzIycHggdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgICA7XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYuY2RrLWZvY3VzZWQge1xyXG4gICAgICAgICAgb3V0bGluZTogLXdlYmtpdC1mb2N1cy1yaW5nLWNvbG9yIGF1dG8gMXB4O1xyXG4gICAgICAgICAgb3V0bGluZS1jb2xvcjogdmFyKC0tdGFicy1mb2N1c091dGxpbmUpO1xyXG4gICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tdGFicy1ob3ZlckJhY2tncm91bmRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICB9XHJcbiAgICAgICAgZHhjLXRhYi1pY29uIHtcclxuICAgICAgICAgIGZpbGw6IHZhcigtLXRhYnMtZm9udENvbG9yKTtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1yaXBwbGUtZWxlbWVudCB7XHJcbiAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS10YWJzLXByZXNzZWRCYWNrZ3JvdW5kQ29sb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LXRhYi1sYWJlbC1jb250ZW50IHtcclxuICAgICAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgICAgIGRpc3BsYXk6IGlubGluZS1ncmlkO1xyXG4gICAgICAgICAgdGV4dC1hbGlnbjogLXdlYmtpdC1jZW50ZXI7XHJcbiAgICAgICAgICB6LWluZGV4OiAxO1xyXG4gICAgICAgICAgaW1nLFxyXG4gICAgICAgICAgc3ZnIHtcclxuICAgICAgICAgICAgd2lkdGg6IDIycHg7XHJcbiAgICAgICAgICAgIGhlaWdodDogMjJweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgICAgLmljb24tbGVmdCB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAgIGR4Yy10YWItaWNvbiB7XHJcbiAgICAgICAgICAgIHBhZGRpbmctcmlnaHQ6IDEycHg7XHJcbiAgICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICAuaWNvbi10b3Age1xyXG4gICAgICAgICAgbWluLWhlaWdodDogNzJweDtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgIH1cclxuICAgICAgICAub25seS10ZXh0IHtcclxuICAgICAgICAgIG1pbi1oZWlnaHQ6IDQ2cHg7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgZmxleC1kaXJlY3Rpb246IGNvbHVtbjtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAgIC8qIG1pbi13aWR0aDogOTBweDsgKi9cclxuICAgICAgICB9XHJcbiAgICAgICAgLm9ubHktaWNvbiB7XHJcbiAgICAgICAgICBtaW4taGVpZ2h0OiA2NHB4O1xyXG4gICAgICAgICAgLmR4Yy10YWItbGFiZWwge1xyXG4gICAgICAgICAgICBtYXJnaW4tdG9wOiA0cHg7XHJcbiAgICAgICAgICAgIGRpc3BsYXk6IGdyaWQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICAgICYubWF0LXRhYi1kaXNhYmxlZCB7XHJcbiAgICAgICAgICAuZHhjLXRhYi1sYWJlbCBzcGFuIHtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLXRhYnMtZGlzYWJsZWRGb250Q29sb3IpICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgICAgcG9pbnRlci1ldmVudHM6IGFsbCAhaW1wb3J0YW50O1xyXG4gICAgICAgIH1cclxuICAgICAgICAmLm1hdC10YWItbGFiZWwtYWN0aXZlIHtcclxuICAgICAgICAgIC8qIGJhY2tncm91bmQtY29sb3I6IHZhcigtLXRhYnMtYmFja2dyb3VuZENvbG9yKTsgKi9cclxuICAgICAgICAgIG9wYWNpdHk6IDEgIWltcG9ydGFudDtcclxuICAgICAgICAgIC5keGMtdGFiLWxhYmVsIHNwYW4ge1xyXG4gICAgICAgICAgICBjb2xvcjogdmFyKC0tdGFicy1zZWxlY3RlZEZvbnRDb2xvcik7XHJcbiAgICAgICAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBkeGMtdGFiLWljb24ge1xyXG4gICAgICAgICAgICBmaWxsOiB2YXIoLS10YWJzLXNlbGVjdGVkSWNvbkNvbG9yKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgJi5sYWJlbC1pY29ucyB7XHJcbiAgICAgICAgLm1hdC10YWItbGlzdCAubWF0LXRhYi1sYWJlbCB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDc2cHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=