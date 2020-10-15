/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabbed-section/dxc-tabbed-section.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, ViewChild, Input } from '@angular/core';
import { EventEmitter } from 'events';
import { css } from "emotion";
import { DxcTabsComponent } from '../dxc-tabs/dxc-tabs.component';
import { BehaviorSubject } from 'rxjs';
import { coerceArray, coerceNumberProperty, coerceBooleanProperty } from '@angular/cdk/coercion';
export class DxcTabbedSectionComponent {
    constructor() {
        //input attributes
        this.tabsMode = "filled";
        this.tabsTheme = "light";
        this.tabChange = new EventEmitter();
        this.selectecTab = 0;
        this.TABS_HEIGHT = 54;
        this.offset = 0;
        this.defaultInputs = new BehaviorSubject({
            tabsMode: "filled",
            tabsTheme: "light",
            disableTabsRipple: "false",
            stickAtPx: 0,
        });
        this.stickAtPx = 0;
        this.disableTabsRipple = false;
    }
    ;
    ;
    /**
     * @return {?}
     */
    get disableTabsRipple() { return this._disableTabsRipple; }
    /**
     * @param {?} value
     * @return {?}
     */
    set disableTabsRipple(value) {
        this._disableTabsRipple = coerceBooleanProperty(value);
    }
    /**
     * @return {?}
     */
    get stickAtPx() { return this._stickAtPx; }
    /**
     * @param {?} value
     * @return {?}
     */
    set stickAtPx(value) {
        this._stickAtPx = coerceNumberProperty(value);
    }
    /**
     * @return {?}
     */
    get sections() { return this._sections; }
    /**
     * @param {?} value
     * @return {?}
     */
    set sections(value) {
        this._sections = coerceArray(value);
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.styledDxcSectionTabbedGroup = `${this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue())}`;
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
        this.styledDxcSectionTabbedGroup = `${this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue())}`;
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
    }
    /**
     * @param {?} section
     * @return {?}
     */
    scroll(section) {
        /** @type {?} */
        const topOfElement = document.getElementById(section).offsetTop - 1;
        window.scroll({ top: topOfElement - this.offset + 10, behavior: "smooth" });
    }
    /**
     * @param {?} sectionId
     * @return {?}
     */
    onSectionChange(sectionId) {
        if (sectionId !== undefined && sectionId !== null) {
            this.tabId = +sectionId;
        }
        else {
            this.tabId = 0;
        }
    }
    /**
     * @param {?} stickAtPx
     * @return {?}
     */
    calculateOffset(stickAtPx) {
        this.offset = +stickAtPx + this.TABS_HEIGHT;
    }
    /**
     * @param {?} input
     * @return {?}
     */
    setStyledDxcSectionTabbedGroup(input) {
        return css `
     #dxcTabbedSection .mat-tab-group {
        ${input.stickAtPx ? css `
          z-index: 500;
          position: sticky;
          top: ${+input.stickAtPx}px;`
            : css `
          z-index: 10;
          position: initial;
          top: unset;
        `};
      }`;
    }
}
DxcTabbedSectionComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-tabbed-section',
                template: "<div [class]=\"styledDxcSectionTabbedGroup\">\r\n    <dxc-tabs \r\n        [mode]=\"tabsMode\" \r\n        [theme]=\"tabsTheme\" \r\n        [disableRipple] =\"disableTabsRipple\"\r\n        id=\"dxcTabbedSection\"\r\n        [activeTabIndex]=\"tabId\"\r\n        >\r\n        <dxc-tab \r\n            *ngFor=\"let currentSection of sections; let i = index\" \r\n            [label]=\"currentSection.label\" \r\n            (onClick)=\"scroll(currentSection.selector + i)\">\r\n        </dxc-tab>\r\n    </dxc-tabs>\r\n    <div id=\"parentTabbedContainer\" scroll-spy [spiedTags]=\"['DIV']\" \r\n        (sectionChange)=\"onSectionChange($event)\" [offset]=\"offset\">\r\n            <ng-content></ng-content>\r\n    </div>\r\n</div>",
                styles: [""]
            }] }
];
/** @nocollapse */
DxcTabbedSectionComponent.ctorParameters = () => [];
DxcTabbedSectionComponent.propDecorators = {
    tabsMode: [{ type: Input }],
    tabsTheme: [{ type: Input }],
    disableTabsRipple: [{ type: Input }],
    stickAtPx: [{ type: Input }],
    sections: [{ type: Input }],
    sectionTabGroup: [{ type: ViewChild, args: [DxcTabsComponent, { static: true },] }]
};
if (false) {
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.tabsMode;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.tabsTheme;
    /**
     * @type {?}
     * @private
     */
    DxcTabbedSectionComponent.prototype._disableTabsRipple;
    /**
     * @type {?}
     * @private
     */
    DxcTabbedSectionComponent.prototype._stickAtPx;
    /**
     * @type {?}
     * @private
     */
    DxcTabbedSectionComponent.prototype._sections;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.sectionTabGroup;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.tabChange;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.selectecTab;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.styledDxcSectionTabbedGroup;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.tabId;
    /**
     * @type {?}
     * @private
     */
    DxcTabbedSectionComponent.prototype.TABS_HEIGHT;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.offset;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.defaultInputs;
    /* Skipping unhandled member: ;*/
    /* Skipping unhandled member: ;*/
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy10YWJiZWQtc2VjdGlvbi9keGMtdGFiYmVkLXNlY3Rpb24uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxTQUFTLEVBQUUsS0FBSyxFQUFpQixNQUFNLGVBQWUsQ0FBQztBQUNuRixPQUFPLEVBQUUsWUFBWSxFQUFFLE1BQU0sUUFBUSxDQUFDO0FBQ3RDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0sZ0NBQWdDLENBQUM7QUFDbEUsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsV0FBVyxFQUFFLG9CQUFvQixFQUFFLHFCQUFxQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFPakcsTUFBTSxPQUFPLHlCQUF5QjtJQThDcEM7O1FBM0NTLGFBQVEsR0FBVyxRQUFRLENBQUM7UUFDNUIsY0FBUyxHQUFXLE9BQU8sQ0FBQztRQTBCckMsY0FBUyxHQUFHLElBQUksWUFBWSxFQUFFLENBQUM7UUFDL0IsZ0JBQVcsR0FBRyxDQUFDLENBQUM7UUFLUixnQkFBVyxHQUFZLEVBQUUsQ0FBQztRQUNsQyxXQUFNLEdBQVcsQ0FBQyxDQUFDO1FBRW5CLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsUUFBUSxFQUFFLFFBQVE7WUFDbEIsU0FBUyxFQUFFLE9BQU87WUFDbEIsaUJBQWlCLEVBQUUsT0FBTztZQUMxQixTQUFTLEVBQUUsQ0FBQztTQUNiLENBQUMsQ0FBQztRQUdELElBQUksQ0FBQyxTQUFTLEdBQUcsQ0FBQyxDQUFDO1FBQ25CLElBQUksQ0FBQyxpQkFBaUIsR0FBRyxLQUFLLENBQUM7SUFDakMsQ0FBQztJQTlDb0MsQ0FBQztJQUNELENBQUM7Ozs7SUFFdEMsSUFDSSxpQkFBaUIsS0FBYyxPQUFPLElBQUksQ0FBQyxrQkFBa0IsQ0FBQyxDQUFDLENBQUM7Ozs7O0lBQ3BFLElBQUksaUJBQWlCLENBQUMsS0FBYztRQUNsQyxJQUFJLENBQUMsa0JBQWtCLEdBQUcscUJBQXFCLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDekQsQ0FBQzs7OztJQUdELElBQ0ksU0FBUyxLQUFhLE9BQU8sSUFBSSxDQUFDLFVBQVUsQ0FBQyxDQUFDLENBQUM7Ozs7O0lBQ25ELElBQUksU0FBUyxDQUFDLEtBQWE7UUFDekIsSUFBSSxDQUFDLFVBQVUsR0FBRyxvQkFBb0IsQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNoRCxDQUFDOzs7O0lBR0QsSUFDSSxRQUFRLEtBQWlCLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUM7Ozs7O0lBQ3JELElBQUksUUFBUSxDQUFDLEtBQWlCO1FBQzVCLElBQUksQ0FBQyxTQUFTLEdBQUcsV0FBVyxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3RDLENBQUM7Ozs7SUEyQkQsUUFBUTtRQUNOLElBQUksQ0FBQywyQkFBMkIsR0FBRyxHQUFHLElBQUksQ0FBQyw4QkFBOEIsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztRQUMzRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsU0FBUyxDQUFDLENBQUM7SUFDaEUsQ0FBQzs7Ozs7SUFFTSxXQUFXLENBQUMsT0FBc0I7O2NBQ2pDLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU07Ozs7O1FBQUMsQ0FBQyxNQUFNLEVBQUUsSUFBSSxFQUFFLEVBQUU7WUFDMUQsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDMUMsT0FBTyxNQUFNLENBQUM7UUFDaEIsQ0FBQyxHQUFFLEVBQUUsQ0FBQztRQUNOLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxtQkFBTSxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxFQUFLLE1BQU0sRUFBRyxDQUFDO1FBQ3pFLElBQUksQ0FBQywyQkFBMkIsR0FBRyxHQUFHLElBQUksQ0FBQyw4QkFBOEIsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztRQUMzRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsU0FBUyxDQUFDLENBQUM7SUFDaEUsQ0FBQzs7Ozs7SUFFRCxNQUFNLENBQUUsT0FBTzs7Y0FDUCxZQUFZLEdBQUcsUUFBUSxDQUFDLGNBQWMsQ0FBQyxPQUFPLENBQUMsQ0FBQyxTQUFTLEdBQUksQ0FBQztRQUNwRSxNQUFNLENBQUMsTUFBTSxDQUFDLEVBQUUsR0FBRyxFQUFFLFlBQVksR0FBRyxJQUFJLENBQUMsTUFBTSxHQUFHLEVBQUUsRUFBRSxRQUFRLEVBQUUsUUFBUSxFQUFFLENBQUMsQ0FBQztJQUM5RSxDQUFDOzs7OztJQUVELGVBQWUsQ0FBQyxTQUFpQjtRQUMvQixJQUFJLFNBQVMsS0FBSyxTQUFTLElBQUksU0FBUyxLQUFLLElBQUksRUFBRTtZQUNqRCxJQUFJLENBQUMsS0FBSyxHQUFHLENBQUMsU0FBUyxDQUFDO1NBQ3pCO2FBQU07WUFDTCxJQUFJLENBQUMsS0FBSyxHQUFHLENBQUMsQ0FBQztTQUNoQjtJQUNILENBQUM7Ozs7O0lBRUQsZUFBZSxDQUFDLFNBQWlCO1FBQy9CLElBQUksQ0FBQyxNQUFNLEdBQUcsQ0FBQyxTQUFTLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQztJQUM5QyxDQUFDOzs7OztJQUVELDhCQUE4QixDQUFDLEtBQVU7UUFDdkMsT0FBTyxHQUFHLENBQUE7O1VBRUosS0FBSyxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFBOzs7aUJBR2QsQ0FBQyxLQUFLLENBQUMsU0FBUyxLQUFLO1lBQzlCLENBQUMsQ0FBQyxHQUFHLENBQUE7Ozs7U0FJSjtRQUNELENBQUM7SUFDUCxDQUFDOzs7WUFyR0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxvQkFBb0I7Z0JBQzlCLHl1QkFBa0Q7O2FBRW5EOzs7Ozt1QkFJRSxLQUFLO3dCQUNMLEtBQUs7Z0NBRUwsS0FBSzt3QkFPTCxLQUFLO3VCQU9MLEtBQUs7OEJBT0wsU0FBUyxTQUFDLGdCQUFnQixFQUFFLEVBQUUsTUFBTSxFQUFFLElBQUksRUFBRTs7OztJQXhCN0MsNkNBQXFDOztJQUNyQyw4Q0FBcUM7Ozs7O0lBT3JDLHVEQUEyQjs7Ozs7SUFPM0IsK0NBQW1COzs7OztJQU9uQiw4Q0FBa0I7O0lBRWxCLG9EQUN5Qzs7SUFFekMsOENBQStCOztJQUMvQixnREFBZ0I7O0lBRWhCLGdFQUFvQzs7SUFDcEMsMENBQWM7Ozs7O0lBRWQsZ0RBQWtDOztJQUNsQywyQ0FBbUI7O0lBRW5CLGtEQUtHIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIFZpZXdDaGlsZCwgSW5wdXQsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRXZlbnRFbWl0dGVyIH0gZnJvbSAnZXZlbnRzJztcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgRHhjVGFic0NvbXBvbmVudCB9IGZyb20gJy4uL2R4Yy10YWJzL2R4Yy10YWJzLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBjb2VyY2VBcnJheSwgY29lcmNlTnVtYmVyUHJvcGVydHksIGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy10YWJiZWQtc2VjdGlvbicsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy10YWJiZWQtc2VjdGlvbi5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC5zY3NzJ11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RhYmJlZFNlY3Rpb25Db21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG5cclxuICAvL2lucHV0IGF0dHJpYnV0ZXNcclxuICBASW5wdXQoKSB0YWJzTW9kZTogc3RyaW5nID0gXCJmaWxsZWRcIjs7XHJcbiAgQElucHV0KCkgdGFic1RoZW1lOiBzdHJpbmcgPSBcImxpZ2h0XCI7O1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBkaXNhYmxlVGFic1JpcHBsZSgpOiBib29sZWFuIHsgcmV0dXJuIHRoaXMuX2Rpc2FibGVUYWJzUmlwcGxlOyB9XHJcbiAgc2V0IGRpc2FibGVUYWJzUmlwcGxlKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9kaXNhYmxlVGFic1JpcHBsZSA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2Rpc2FibGVUYWJzUmlwcGxlO1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBzdGlja0F0UHgoKTogbnVtYmVyIHsgcmV0dXJuIHRoaXMuX3N0aWNrQXRQeDsgfVxyXG4gIHNldCBzdGlja0F0UHgodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fc3RpY2tBdFB4ID0gY29lcmNlTnVtYmVyUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9zdGlja0F0UHg7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHNlY3Rpb25zKCk6IEFycmF5PGFueT4geyByZXR1cm4gdGhpcy5fc2VjdGlvbnM7IH1cclxuICBzZXQgc2VjdGlvbnModmFsdWU6IEFycmF5PGFueT4pIHtcclxuICAgIHRoaXMuX3NlY3Rpb25zID0gY29lcmNlQXJyYXkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9zZWN0aW9ucztcclxuICBcclxuICBAVmlld0NoaWxkKER4Y1RhYnNDb21wb25lbnQsIHsgc3RhdGljOiB0cnVlIH0pXHJcbiAgcHVibGljIHNlY3Rpb25UYWJHcm91cDogRHhjVGFic0NvbXBvbmVudDtcclxuICBcclxuICB0YWJDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyKCk7XHJcbiAgc2VsZWN0ZWNUYWIgPSAwOyBcclxuXHJcbiAgc3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwOiBzdHJpbmc7XHJcbiAgdGFiSWQ6IG51bWJlcjtcclxuXHJcbiAgcHJpdmF0ZSBUQUJTX0hFSUdIVCA6IG51bWJlciA9IDU0O1xyXG4gIG9mZnNldDogbnVtYmVyID0gMDtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICB0YWJzTW9kZTogXCJmaWxsZWRcIixcclxuICAgIHRhYnNUaGVtZTogXCJsaWdodFwiLFxyXG4gICAgZGlzYWJsZVRhYnNSaXBwbGU6IFwiZmFsc2VcIixcclxuICAgIHN0aWNrQXRQeDogMCxcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IoKSB7IFxyXG4gICAgdGhpcy5zdGlja0F0UHggPSAwOyAgXHJcbiAgICB0aGlzLmRpc2FibGVUYWJzUmlwcGxlID0gZmFsc2U7IFxyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cCA9IGAke3RoaXMuc2V0U3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5jYWxjdWxhdGVPZmZzZXQodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkuc3RpY2tBdFB4KTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuc3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwID0gYCR7dGhpcy5zZXRTdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXAodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZU9mZnNldCh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKS5zdGlja0F0UHgpO1xyXG4gIH1cclxuXHJcbiAgc2Nyb2xsIChzZWN0aW9uKSB7XHJcbiAgICBjb25zdCB0b3BPZkVsZW1lbnQgPSBkb2N1bWVudC5nZXRFbGVtZW50QnlJZChzZWN0aW9uKS5vZmZzZXRUb3AgIC0gMSA7XHJcbiAgICB3aW5kb3cuc2Nyb2xsKHsgdG9wOiB0b3BPZkVsZW1lbnQgLSB0aGlzLm9mZnNldCArIDEwLCBiZWhhdmlvcjogXCJzbW9vdGhcIiB9KTtcclxuICB9XHJcblxyXG4gIG9uU2VjdGlvbkNoYW5nZShzZWN0aW9uSWQ6IHN0cmluZykge1xyXG4gICAgaWYgKHNlY3Rpb25JZCAhPT0gdW5kZWZpbmVkICYmIHNlY3Rpb25JZCAhPT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnRhYklkID0gK3NlY3Rpb25JZDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMudGFiSWQgPSAwO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlT2Zmc2V0KHN0aWNrQXRQeDogbnVtYmVyKSB7XHJcbiAgICB0aGlzLm9mZnNldCA9ICtzdGlja0F0UHggKyB0aGlzLlRBQlNfSEVJR0hUO1xyXG4gIH1cclxuXHJcbiAgc2V0U3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwKGlucHV0OiBhbnkpe1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAjZHhjVGFiYmVkU2VjdGlvbiAubWF0LXRhYi1ncm91cCB7XHJcbiAgICAgICAgJHtpbnB1dC5zdGlja0F0UHggPyBjc3NgXHJcbiAgICAgICAgICB6LWluZGV4OiA1MDA7XHJcbiAgICAgICAgICBwb3NpdGlvbjogc3RpY2t5O1xyXG4gICAgICAgICAgdG9wOiAkeytpbnB1dC5zdGlja0F0UHh9cHg7YCBcclxuICAgICAgICA6IGNzc2BcclxuICAgICAgICAgIHotaW5kZXg6IDEwO1xyXG4gICAgICAgICAgcG9zaXRpb246IGluaXRpYWw7XHJcbiAgICAgICAgICB0b3A6IHVuc2V0O1xyXG4gICAgICAgIGB9O1xyXG4gICAgICB9YDtcclxuICB9XHJcbiBcclxufSJdfQ==