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
import { coerceArray, coerceNumberProperty, coerceBooleanProperty } from '@angular/cdk/coercion';
var DxcTabbedSectionComponent = /** @class */ (function () {
    function DxcTabbedSectionComponent() {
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
    Object.defineProperty(DxcTabbedSectionComponent.prototype, "disableTabsRipple", {
        get: /**
         * @return {?}
         */
        function () { return this._disableTabsRipple; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._disableTabsRipple = coerceBooleanProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DxcTabbedSectionComponent.prototype, "stickAtPx", {
        get: /**
         * @return {?}
         */
        function () { return this._stickAtPx; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._stickAtPx = coerceNumberProperty(value);
        },
        enumerable: true,
        configurable: true
    });
    Object.defineProperty(DxcTabbedSectionComponent.prototype, "sections", {
        get: /**
         * @return {?}
         */
        function () { return this._sections; },
        set: /**
         * @param {?} value
         * @return {?}
         */
        function (value) {
            this._sections = coerceArray(value);
        },
        enumerable: true,
        configurable: true
    });
    /**
     * @return {?}
     */
    DxcTabbedSectionComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.styledDxcSectionTabbedGroup = "" + this.setStyledDxcSectionTabbedGroup(this.defaultInputs.getValue());
        this.calculateOffset(this.defaultInputs.getValue().stickAtPx);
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
            this.tabId = +sectionId;
        }
        else {
            this.tabId = 0;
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
                    template: "<div [class]=\"styledDxcSectionTabbedGroup\">\r\n    <dxc-tabs \r\n        [mode]=\"tabsMode\" \r\n        [theme]=\"tabsTheme\" \r\n        [disableRipple] =\"disableTabsRipple\"\r\n        id=\"dxcTabbedSection\"\r\n        [activeTabIndex]=\"tabId\"\r\n        >\r\n        <dxc-tab \r\n            *ngFor=\"let currentSection of sections; let i = index\" \r\n            [label]=\"currentSection.label\" \r\n            (onClick)=\"scroll(currentSection.selector + i)\">\r\n        </dxc-tab>\r\n    </dxc-tabs>\r\n    <div id=\"parentTabbedContainer\" scroll-spy [spiedTags]=\"['DIV']\" \r\n        (sectionChange)=\"onSectionChange($event)\" [offset]=\"offset\">\r\n            <ng-content></ng-content>\r\n    </div>\r\n</div>",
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
var templateObject_1, templateObject_2, templateObject_3;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy10YWJiZWQtc2VjdGlvbi9keGMtdGFiYmVkLXNlY3Rpb24uY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsU0FBUyxFQUFFLEtBQUssRUFBaUIsTUFBTSxlQUFlLENBQUM7QUFDbkYsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLFFBQVEsQ0FBQztBQUN0QyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxnQkFBZ0IsRUFBRSxNQUFNLGdDQUFnQyxDQUFDO0FBQ2xFLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFdBQVcsRUFBRSxvQkFBb0IsRUFBRSxxQkFBcUIsRUFBRSxNQUFNLHVCQUF1QixDQUFDO0FBRWpHO0lBbURFOztRQTNDUyxhQUFRLEdBQVcsUUFBUSxDQUFDO1FBQzVCLGNBQVMsR0FBVyxPQUFPLENBQUM7UUEwQnJDLGNBQVMsR0FBRyxJQUFJLFlBQVksRUFBRSxDQUFDO1FBQy9CLGdCQUFXLEdBQUcsQ0FBQyxDQUFDO1FBS1IsZ0JBQVcsR0FBWSxFQUFFLENBQUM7UUFDbEMsV0FBTSxHQUFXLENBQUMsQ0FBQztRQUVuQixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFFBQVEsRUFBRSxRQUFRO1lBQ2xCLFNBQVMsRUFBRSxPQUFPO1lBQ2xCLGlCQUFpQixFQUFFLE9BQU87WUFDMUIsU0FBUyxFQUFFLENBQUM7U0FDYixDQUFDLENBQUM7UUFHRCxJQUFJLENBQUMsU0FBUyxHQUFHLENBQUMsQ0FBQztRQUNuQixJQUFJLENBQUMsaUJBQWlCLEdBQUcsS0FBSyxDQUFDO0lBQ2pDLENBQUM7SUE5Q29DLENBQUM7SUFDRCxDQUFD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UyxDQUFDLENBQUMsQ0FBQyxHQUFHLDJKQUFBLHlFQUdkLEVBQWdCLEtBQUssS0FBckIsQ0FBQyxLQUFLLENBQUMsU0FBUyxFQUN6QixDQUFDLENBQUMsR0FBRyxvS0FBQSx5RkFJSixJQUFBLEVBQ0E7SUFDUCxDQUFDOztnQkFyR0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxvQkFBb0I7b0JBQzlCLHl1QkFBa0Q7O2lCQUVuRDs7Ozs7MkJBSUUsS0FBSzs0QkFDTCxLQUFLO29DQUVMLEtBQUs7NEJBT0wsS0FBSzsyQkFPTCxLQUFLO2tDQU9MLFNBQVMsU0FBQyxnQkFBZ0IsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUU7O0lBdUUvQyxnQ0FBQztDQUFBLEFBdkdELElBdUdDO1NBbEdZLHlCQUF5Qjs7O0lBR3BDLDZDQUFxQzs7SUFDckMsOENBQXFDOzs7OztJQU9yQyx1REFBMkI7Ozs7O0lBTzNCLCtDQUFtQjs7Ozs7SUFPbkIsOENBQWtCOztJQUVsQixvREFDeUM7O0lBRXpDLDhDQUErQjs7SUFDL0IsZ0RBQWdCOztJQUVoQixnRUFBb0M7O0lBQ3BDLDBDQUFjOzs7OztJQUVkLGdEQUFrQzs7SUFDbEMsMkNBQW1COztJQUVuQixrREFLRyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBWaWV3Q2hpbGQsIElucHV0LCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEV2ZW50RW1pdHRlciB9IGZyb20gJ2V2ZW50cyc7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IER4Y1RhYnNDb21wb25lbnQgfSBmcm9tICcuLi9keGMtdGFicy9keGMtdGFicy5jb21wb25lbnQnO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgY29lcmNlQXJyYXksIGNvZXJjZU51bWJlclByb3BlcnR5LCBjb2VyY2VCb29sZWFuUHJvcGVydHkgfSBmcm9tICdAYW5ndWxhci9jZGsvY29lcmNpb24nO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtdGFiYmVkLXNlY3Rpb24nLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtdGFiYmVkLXNlY3Rpb24uY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy10YWJiZWQtc2VjdGlvbi5jb21wb25lbnQuc2NzcyddXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUYWJiZWRTZWN0aW9uQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuXHJcbiAgLy9pbnB1dCBhdHRyaWJ1dGVzXHJcbiAgQElucHV0KCkgdGFic01vZGU6IHN0cmluZyA9IFwiZmlsbGVkXCI7O1xyXG4gIEBJbnB1dCgpIHRhYnNUaGVtZTogc3RyaW5nID0gXCJsaWdodFwiOztcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgZGlzYWJsZVRhYnNSaXBwbGUoKTogYm9vbGVhbiB7IHJldHVybiB0aGlzLl9kaXNhYmxlVGFic1JpcHBsZTsgfVxyXG4gIHNldCBkaXNhYmxlVGFic1JpcHBsZSh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fZGlzYWJsZVRhYnNSaXBwbGUgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9kaXNhYmxlVGFic1JpcHBsZTtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgc3RpY2tBdFB4KCk6IG51bWJlciB7IHJldHVybiB0aGlzLl9zdGlja0F0UHg7IH1cclxuICBzZXQgc3RpY2tBdFB4KHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX3N0aWNrQXRQeCA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfc3RpY2tBdFB4O1xyXG5cclxuICBASW5wdXQoKVxyXG4gIGdldCBzZWN0aW9ucygpOiBBcnJheTxhbnk+IHsgcmV0dXJuIHRoaXMuX3NlY3Rpb25zOyB9XHJcbiAgc2V0IHNlY3Rpb25zKHZhbHVlOiBBcnJheTxhbnk+KSB7XHJcbiAgICB0aGlzLl9zZWN0aW9ucyA9IGNvZXJjZUFycmF5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfc2VjdGlvbnM7XHJcbiAgXHJcbiAgQFZpZXdDaGlsZChEeGNUYWJzQ29tcG9uZW50LCB7IHN0YXRpYzogdHJ1ZSB9KVxyXG4gIHB1YmxpYyBzZWN0aW9uVGFiR3JvdXA6IER4Y1RhYnNDb21wb25lbnQ7XHJcbiAgXHJcbiAgdGFiQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcigpO1xyXG4gIHNlbGVjdGVjVGFiID0gMDsgXHJcblxyXG4gIHN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cDogc3RyaW5nO1xyXG4gIHRhYklkOiBudW1iZXI7XHJcblxyXG4gIHByaXZhdGUgVEFCU19IRUlHSFQgOiBudW1iZXIgPSA1NDtcclxuICBvZmZzZXQ6IG51bWJlciA9IDA7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGFic01vZGU6IFwiZmlsbGVkXCIsXHJcbiAgICB0YWJzVGhlbWU6IFwibGlnaHRcIixcclxuICAgIGRpc2FibGVUYWJzUmlwcGxlOiBcImZhbHNlXCIsXHJcbiAgICBzdGlja0F0UHg6IDAsXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkgeyBcclxuICAgIHRoaXMuc3RpY2tBdFB4ID0gMDsgIFxyXG4gICAgdGhpcy5kaXNhYmxlVGFic1JpcHBsZSA9IGZhbHNlOyBcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5zdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXAgPSBgJHt0aGlzLnNldFN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cCh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuY2FsY3VsYXRlT2Zmc2V0KHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLnN0aWNrQXRQeCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLnN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cCA9IGAke3RoaXMuc2V0U3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5jYWxjdWxhdGVPZmZzZXQodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkuc3RpY2tBdFB4KTtcclxuICB9XHJcblxyXG4gIHNjcm9sbCAoc2VjdGlvbikge1xyXG4gICAgY29uc3QgdG9wT2ZFbGVtZW50ID0gZG9jdW1lbnQuZ2V0RWxlbWVudEJ5SWQoc2VjdGlvbikub2Zmc2V0VG9wICAtIDEgO1xyXG4gICAgd2luZG93LnNjcm9sbCh7IHRvcDogdG9wT2ZFbGVtZW50IC0gdGhpcy5vZmZzZXQgKyAxMCwgYmVoYXZpb3I6IFwic21vb3RoXCIgfSk7XHJcbiAgfVxyXG5cclxuICBvblNlY3Rpb25DaGFuZ2Uoc2VjdGlvbklkOiBzdHJpbmcpIHtcclxuICAgIGlmIChzZWN0aW9uSWQgIT09IHVuZGVmaW5lZCAmJiBzZWN0aW9uSWQgIT09IG51bGwpIHtcclxuICAgICAgdGhpcy50YWJJZCA9ICtzZWN0aW9uSWQ7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnRhYklkID0gMDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZU9mZnNldChzdGlja0F0UHg6IG51bWJlcikge1xyXG4gICAgdGhpcy5vZmZzZXQgPSArc3RpY2tBdFB4ICsgdGhpcy5UQUJTX0hFSUdIVDtcclxuICB9XHJcblxyXG4gIHNldFN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cChpbnB1dDogYW55KXtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgI2R4Y1RhYmJlZFNlY3Rpb24gLm1hdC10YWItZ3JvdXAge1xyXG4gICAgICAgICR7aW5wdXQuc3RpY2tBdFB4ID8gY3NzYFxyXG4gICAgICAgICAgei1pbmRleDogNTAwO1xyXG4gICAgICAgICAgcG9zaXRpb246IHN0aWNreTtcclxuICAgICAgICAgIHRvcDogJHsraW5wdXQuc3RpY2tBdFB4fXB4O2AgXHJcbiAgICAgICAgOiBjc3NgXHJcbiAgICAgICAgICB6LWluZGV4OiAxMDtcclxuICAgICAgICAgIHBvc2l0aW9uOiBpbml0aWFsO1xyXG4gICAgICAgICAgdG9wOiB1bnNldDtcclxuICAgICAgICBgfTtcclxuICAgICAgfWA7XHJcbiAgfVxyXG4gXHJcbn0iXX0=