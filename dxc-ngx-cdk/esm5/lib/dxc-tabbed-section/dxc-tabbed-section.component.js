/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tabbed-section/dxc-tabbed-section.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, ViewChild, Input } from '@angular/core';
import { EventEmitter } from 'events';
import { css } from "emotion";
import { DxcTabsComponent } from '../dxc-tabs/dxc-tabs.component';
import { BehaviorSubject } from 'rxjs';
var DxcTabbedSectionComponent = /** @class */ (function () {
    function DxcTabbedSectionComponent() {
        //input attributes
        this.tabsMode = "filled";
        this.tabsTheme = "light";
        this.disableTabsRipple = false;
        this.stickAtPx = 0;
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
    }
    ;
    ;
    /**
     * @return {?}
     */
    DxcTabbedSectionComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        var _this = this;
        this.styledDxcSectionTabbedGroup = "" + this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue());
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
        this.sectionTabGroup.activeTabIndexChange.subscribe((/**
         * @param {?} sectionId
         * @return {?}
         */
        function (sectionId) { return _this.selectecTab = sectionId; }));
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcTabbedSectionComponent.prototype.ngOnChanges = /**
     * @param {?} changes
     * @return {?}
     */
    function (changes) {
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
        this.styledDxcSectionTabbedGroup = "" + this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue());
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
    };
    /**
     * @param {?} section
     * @return {?}
     */
    DxcTabbedSectionComponent.prototype.scroll = /**
     * @param {?} section
     * @return {?}
     */
    function (section) {
        /** @type {?} */
        var topOfElement = document.getElementById(section).offsetTop - 1;
        window.scroll({ top: topOfElement - this.offset + 10, behavior: "smooth" });
    };
    /**
     * @param {?} sectionId
     * @return {?}
     */
    DxcTabbedSectionComponent.prototype.onSectionChange = /**
     * @param {?} sectionId
     * @return {?}
     */
    function (sectionId) {
        if (sectionId !== undefined && sectionId !== null) {
            this.sectionTabGroup.selectedIndex = +sectionId;
        }
        else {
            this.sectionTabGroup.selectedIndex = 0;
        }
    };
    /**
     * @param {?} stickAtPx
     * @return {?}
     */
    DxcTabbedSectionComponent.prototype.calculateOffset = /**
     * @param {?} stickAtPx
     * @return {?}
     */
    function (stickAtPx) {
        this.offset = +stickAtPx + this.TABS_HEIGHT;
    };
    /**
     * @param {?} input
     * @return {?}
     */
    DxcTabbedSectionComponent.prototype.setStyledDxcSectionTabbedGroup = /**
     * @param {?} input
     * @return {?}
     */
    function (input) {
        return css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n     #dxcTabbedSection .mat-tab-group {\n        ", ";\n      }"], ["\n     #dxcTabbedSection .mat-tab-group {\n        ",
            ";\n      }"])), input.stickAtPx ? css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n          z-index: 500;\n          position: sticky;\n          top: ", "px;"], ["\n          z-index: 500;\n          position: sticky;\n          top: ", "px;"])), +input.stickAtPx) : css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n          z-index: 10;\n          position: initial;\n          top: unset;\n        "], ["\n          z-index: 10;\n          position: initial;\n          top: unset;\n        "]))));
    };
    DxcTabbedSectionComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-tabbed-section',
                    template: "<div [class]=\"styledDxcSectionTabbedGroup\">\r\n    <dxc-tabs \r\n        [mode]=\"tabsMode\" \r\n        [theme]=\"tabsTheme\" \r\n        [disableRipple] =\"disableTabsRipple\"\r\n        id=\"dxcTabbedSection\">\r\n        <dxc-tab \r\n            *ngFor=\"let currentSection of sections; let i = index\" \r\n            [label]=\"currentSection.label\" \r\n            (onClick)=\"scroll(currentSection.selector + i)\">\r\n        </dxc-tab>\r\n    </dxc-tabs>\r\n    <div id=\"parentTabbedContainer\" scroll-spy [spiedTags]=\"['DIV']\" \r\n        (sectionChange)=\"onSectionChange($event)\" [offset]=\"offset\">\r\n            <ng-content></ng-content>\r\n    </div>\r\n</div>",
                    styles: [""]
                }] }
    ];
    /** @nocollapse */
    DxcTabbedSectionComponent.ctorParameters = function () { return []; };
    DxcTabbedSectionComponent.propDecorators = {
        tabsMode: [{ type: Input }],
        tabsTheme: [{ type: Input }],
        disableTabsRipple: [{ type: Input }],
        stickAtPx: [{ type: Input }],
        sections: [{ type: Input }],
        sectionTabGroup: [{ type: ViewChild, args: [DxcTabsComponent, { static: true },] }]
    };
    return DxcTabbedSectionComponent;
}());
export { DxcTabbedSectionComponent };
if (false) {
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.tabsMode;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.tabsTheme;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.disableTabsRipple;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.stickAtPx;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.sections;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.sectionTabGroup;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.tabChange;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.selectecTab;
    /** @type {?} */
    DxcTabbedSectionComponent.prototype.styledDxcSectionTabbedGroup;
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
var templateObject_1, templateObject_2, templateObject_3;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdGFiYmVkLXNlY3Rpb24vZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLFNBQVMsRUFBRSxLQUFLLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQ25GLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxRQUFRLENBQUM7QUFDdEMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBRXZDO0lBZ0NFOztRQXhCUyxhQUFRLEdBQVcsUUFBUSxDQUFDO1FBQzVCLGNBQVMsR0FBVyxPQUFPLENBQUM7UUFDNUIsc0JBQWlCLEdBQVksS0FBSyxDQUFDO1FBQ25DLGNBQVMsR0FBVyxDQUFDLENBQUM7UUFNL0IsY0FBUyxHQUFHLElBQUksWUFBWSxFQUFFLENBQUM7UUFDL0IsZ0JBQVcsR0FBRyxDQUFDLENBQUM7UUFJUixnQkFBVyxHQUFZLEVBQUUsQ0FBQztRQUNsQyxXQUFNLEdBQVcsQ0FBQyxDQUFDO1FBRW5CLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsUUFBUSxFQUFFLFFBQVE7WUFDbEIsU0FBUyxFQUFFLE9BQU87WUFDbEIsaUJBQWlCLEVBQUUsT0FBTztZQUMxQixTQUFTLEVBQUUsQ0FBQztTQUNiLENBQUMsQ0FBQztJQUdILENBQUM7SUF6Qm9DLENBQUM7SUFDRCxDQUFDOzs7O0lBMEJ0Qyw0Q0FBUTs7O0lBQVI7UUFBQSxpQkFJQztRQUhDLElBQUksQ0FBQywyQkFBMkIsR0FBRyxLQUFHLElBQUksQ0FBQyw4QkFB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O0lBRS9CLG9EQUN5Qzs7SUFFekMsOENBQStCOztJQUMvQixnREFBZ0I7O0lBRWhCLGdFQUFvQzs7Ozs7SUFFcEMsZ0RBQWtDOztJQUNsQywyQ0FBbUI7O0lBRW5CLGtEQUtHIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIFZpZXdDaGlsZCwgSW5wdXQsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgRXZlbnRFbWl0dGVyIH0gZnJvbSAnZXZlbnRzJztcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgRHhjVGFic0NvbXBvbmVudCB9IGZyb20gJy4uL2R4Yy10YWJzL2R4Yy10YWJzLmNvbXBvbmVudCc7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtdGFiYmVkLXNlY3Rpb24nLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtdGFiYmVkLXNlY3Rpb24uY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy10YWJiZWQtc2VjdGlvbi5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUYWJiZWRTZWN0aW9uQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuXHJcbiAgLy9pbnB1dCBhdHRyaWJ1dGVzXHJcbiAgQElucHV0KCkgdGFic01vZGU6IHN0cmluZyA9IFwiZmlsbGVkXCI7O1xyXG4gIEBJbnB1dCgpIHRhYnNUaGVtZTogc3RyaW5nID0gXCJsaWdodFwiOztcclxuICBASW5wdXQoKSBkaXNhYmxlVGFic1JpcHBsZTogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIEBJbnB1dCgpIHN0aWNrQXRQeDogbnVtYmVyID0gMDtcclxuICBASW5wdXQoKSBzZWN0aW9ucyA6IEFycmF5PGFueT47XHJcbiAgXHJcbiAgQFZpZXdDaGlsZChEeGNUYWJzQ29tcG9uZW50LCB7IHN0YXRpYzogdHJ1ZSB9KVxyXG4gIHB1YmxpYyBzZWN0aW9uVGFiR3JvdXA6IER4Y1RhYnNDb21wb25lbnQ7XHJcbiAgXHJcbiAgdGFiQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcigpO1xyXG4gIHNlbGVjdGVjVGFiID0gMDsgXHJcblxyXG4gIHN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cDogc3RyaW5nO1xyXG4gIFxyXG4gIHByaXZhdGUgVEFCU19IRUlHSFQgOiBudW1iZXIgPSA1NDtcclxuICBvZmZzZXQ6IG51bWJlciA9IDA7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGFic01vZGU6IFwiZmlsbGVkXCIsXHJcbiAgICB0YWJzVGhlbWU6IFwibGlnaHRcIixcclxuICAgIGRpc2FibGVUYWJzUmlwcGxlOiBcImZhbHNlXCIsXHJcbiAgICBzdGlja0F0UHg6IDAsXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyAgICAgXHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuc3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwID0gYCR7dGhpcy5zZXRTdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXAodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZU9mZnNldCh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKS5zdGlja0F0UHgpO1xyXG4gICAgdGhpcy5zZWN0aW9uVGFiR3JvdXAuYWN0aXZlVGFiSW5kZXhDaGFuZ2Uuc3Vic2NyaWJlKHNlY3Rpb25JZCA9PiB0aGlzLnNlbGVjdGVjVGFiID0gc2VjdGlvbklkKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuc3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwID0gYCR7dGhpcy5zZXRTdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXAodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZU9mZnNldCh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKS5zdGlja0F0UHgpO1xyXG4gIH1cclxuXHJcbiAgc2Nyb2xsIChzZWN0aW9uKSB7XHJcbiAgICBjb25zdCB0b3BPZkVsZW1lbnQgPSBkb2N1bWVudC5nZXRFbGVtZW50QnlJZChzZWN0aW9uKS5vZmZzZXRUb3AgIC0gMSA7XHJcbiAgICB3aW5kb3cuc2Nyb2xsKHsgdG9wOiB0b3BPZkVsZW1lbnQgLSB0aGlzLm9mZnNldCArIDEwLCBiZWhhdmlvcjogXCJzbW9vdGhcIiB9KTtcclxuICB9XHJcblxyXG4gIG9uU2VjdGlvbkNoYW5nZShzZWN0aW9uSWQ6IHN0cmluZykge1xyXG4gICAgaWYgKHNlY3Rpb25JZCAhPT0gdW5kZWZpbmVkICYmIHNlY3Rpb25JZCAhPT0gbnVsbCkge1xyXG4gICAgICB0aGlzLnNlY3Rpb25UYWJHcm91cC5zZWxlY3RlZEluZGV4ID0gK3NlY3Rpb25JZDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuc2VjdGlvblRhYkdyb3VwLnNlbGVjdGVkSW5kZXggPSAwO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlT2Zmc2V0KHN0aWNrQXRQeDogbnVtYmVyKSB7XHJcbiAgICB0aGlzLm9mZnNldCA9ICtzdGlja0F0UHggKyB0aGlzLlRBQlNfSEVJR0hUO1xyXG4gIH1cclxuXHJcbiAgc2V0U3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwKGlucHV0OiBhbnkpe1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAjZHhjVGFiYmVkU2VjdGlvbiAubWF0LXRhYi1ncm91cCB7XHJcbiAgICAgICAgJHtpbnB1dC5zdGlja0F0UHggPyBjc3NgXHJcbiAgICAgICAgICB6LWluZGV4OiA1MDA7XHJcbiAgICAgICAgICBwb3NpdGlvbjogc3RpY2t5O1xyXG4gICAgICAgICAgdG9wOiAkeytpbnB1dC5zdGlja0F0UHh9cHg7YCBcclxuICAgICAgICA6IGNzc2BcclxuICAgICAgICAgIHotaW5kZXg6IDEwO1xyXG4gICAgICAgICAgcG9zaXRpb246IGluaXRpYWw7XHJcbiAgICAgICAgICB0b3A6IHVuc2V0O1xyXG4gICAgICAgIGB9O1xyXG4gICAgICB9YDtcclxuICB9XHJcbiBcclxufSJdfQ==