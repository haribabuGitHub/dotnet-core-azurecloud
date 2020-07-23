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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdGFiYmVkLXNlY3Rpb24vZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLFNBQVMsRUFBRSxLQUFLLEVBQWlCLE1BQU0sZUFBZSxDQUFDO0FBQ25GLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxRQUFRLENBQUM7QUFDdEMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZ0JBQWdCLEVBQUUsTUFBTSxnQ0FBZ0MsQ0FBQztBQUNsRSxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxXQUFXLEVBQUUsb0JBQW9CLEVBQUUscUJBQXFCLEVBQUUsTUFBTSx1QkFBdUIsQ0FBQztBQUVqRztJQW1ERTs7UUEzQ1MsYUFBUSxHQUFXLFFBQVEsQ0FBQztRQUM1QixjQUFTLEdBQVcsT0FBTyxDQUFDO1FBMEJyQyxjQUFTLEdBQUcsSUFBSSxZQUFZLEVBQUUsQ0FBQztRQUMvQixnQkFBVyxHQUFHLENBQUMsQ0FBQztRQUtSLGdCQUFXLEdBQVksRUFBRSxDQUFDO1FBQ2xDLFdBQU0sR0FBVyxDQUFDLENBQUM7UUFFbkIsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxRQUFRLEVBQUUsUUFBUTtZQUNsQixTQUFTLEVBQUUsT0FBTztZQUNsQixpQkFBaUIsRUFBRSxPQUFPO1lBQzFCLFNBQVMsRUFBRSxDQUFDO1NBQ2IsQ0FBQyxDQUFDO1FBR0QsSUFBSSxDQUFDLFNBQVMsR0FBRyxDQUFDLENBQUM7UUFDbkIsSUFBSSxDQUFDLGlCQUFpQixHQUFHLEtBQUssQ0FBQztJQUNqQyxDQUFDO0lBOUNvQyxDQUFDO0lBQ0QsQ0FBQztJQUV0QyxzQkFDSSx3REFBaUI7Ozs7UUFEckIsY0FDbUMsT0FBTyxJQUFJLENBQUMsa0JBQWtCLENBQUMsQ0FBQyxDQUFDOzs7OztRQUNwRSxVQUFzQixLQUFjO1lBQ2xDLElBQUksQ0FBQyxrQkFBa0IsR0FBRyxxQkFBcUIsQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUN6RCxDQUFDOzs7T0FIbUU7SUFNcEUsc0JBQ0ksZ0RBQVM7Ozs7UUFEYixjQUMwQixPQUFPLElBQUksQ0FBQyxVQUFVLENBQUMsQ0FBQyxDQUFDOzs7OztRQUNuRCxVQUFjLEtBQWE7WUFDekIsSUFBSSxDQUFDLFVBQVUsR0FBRyxvQkFBb0IsQ0FBQyxLQUFLLENBQUMsQ0FBQztRQUNoRCxDQUFDOzs7T0FIa0Q7SUFNbkQsc0JBQ0ksK0NBQVE7Ozs7UUFEWixjQUM2QixPQUFPLElBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDOzs7OztRQUNyRCxVQUFhLEtBQWlCO1lBQzVCLElBQUksQ0FBQyxTQUFTLEdBQUcsV0FBVyxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ3RDLENBQUM7OztPQUhvRDs7OztJQThCckQsNENBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLDJCQUEyQixHQUFHLEtBQUcsSUFBSSxDQUFDLDhCQUE4QixDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUcsQ0FBQztRQUMzRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsU0FBUyxDQUFDLENBQUM7SUFDaEUsQ0FBQzs7Ozs7SUFFTSwrQ0FBVzs7OztJQUFsQixVQUFtQixPQUFzQjs7WUFDakMsTUFBTSxHQUFHLE1BQU0sQ0FBQyxJQUFJLENBQUMsT0FBTyxDQUFDLENBQUMsTUFBTTs7Ozs7UUFBQyxVQUFDLE1BQU0sRUFBRSxJQUFJO1lBQ3RELE1BQU0sQ0FBQyxJQUFJLENBQUMsR0FBRyxPQUFPLENBQUMsSUFBSSxDQUFDLENBQUMsWUFBWSxDQUFDO1lBQzFDLE9BQU8sTUFBTSxDQUFDO1FBQ2hCLENBQUMsR0FBRSxFQUFFLENBQUM7UUFDTixJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksc0JBQU0sSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsRUFBSyxNQUFNLEVBQUcsQ0FBQztRQUN6RSxJQUFJLENBQUMsMkJBQTJCLEdBQUcsS0FBRyxJQUFJLENBQUMsOEJBQThCLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBRyxDQUFDO1FBQzNHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxTQUFTLENBQUMsQ0FBQztJQUNoRSxDQUFDOzs7OztJQUVELDBDQUFNOzs7O0lBQU4sVUFBUSxPQUFPOztZQUNQLFlBQVksR0FBRyxRQUFRLENBQUMsY0FBYyxDQUFDLE9BQU8sQ0FBQyxDQUFDLFNBQVMsR0FBSSxDQUFDO1FBQ3BFLE1BQU0sQ0FBQyxNQUFNLENBQUMsRUFBRSxHQUFHLEVBQUUsWUFBWSxHQUFHLElBQUksQ0FBQyxNQUFNLEdBQUcsRUFBRSxFQUFFLFFBQVEsRUFBRSxRQUFRLEVBQUUsQ0FBQyxDQUFDO0lBQzlFLENBQUM7Ozs7O0lBRUQsbURBQWU7Ozs7SUFBZixVQUFnQixTQUFpQjtRQUMvQixJQUFJLFNBQVMsS0FBSyxTQUFTLElBQUksU0FBUyxLQUFLLElBQUksRUFBRTtZQUNqRCxJQUFJLENBQUMsS0FBSyxHQUFHLENBQUMsU0FBUyxDQUFDO1NBQ3pCO2FBQU07WUFDTCxJQUFJLENBQUMsS0FBSyxHQUFHLENBQUMsQ0FBQztTQUNoQjtJQUNILENBQUM7Ozs7O0lBRUQsbURBQWU7Ozs7SUFBZixVQUFnQixTQUFpQjtRQUMvQixJQUFJLENBQUMsTUFBTSxHQUFHLENBQUMsU0FBUyxHQUFHLElBQUksQ0FBQyxXQUFXLENBQUM7SUFDOUMsQ0FBQzs7Ozs7SUFFRCxrRUFBOEI7Ozs7SUFBOUIsVUFBK0IsS0FBVTtRQUN2QyxPQUFPLEdBQUcsOElBQUEscURBRUo7WUFRRCxZQUNELEtBVEUsS0FBSyxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUMsR0FBRywySkFBQSx5RUFHZCxFQUFnQixLQUFLLEtBQXJCLENBQUMsS0FBSyxDQUFDLFNBQVMsRUFDekIsQ0FBQyxDQUFDLEdBQUcsb0tBQUEseUZBSUosSUFBQSxFQUNBO0lBQ1AsQ0FBQzs7Z0JBckdGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsb0JBQW9CO29CQUM5Qix5dUJBQWtEOztpQkFFbkQ7Ozs7OzJCQUlFLEtBQUs7NEJBQ0wsS0FBSztvQ0FFTCxLQUFLOzRCQU9MLEtBQUs7MkJBT0wsS0FBSztrQ0FPTCxTQUFTLFNBQUMsZ0JBQWdCLEVBQUUsRUFBRSxNQUFNLEVBQUUsSUFBSSxFQUFFOztJQXVFL0MsZ0NBQUM7Q0FBQSxBQXZHRCxJQXVHQztTQWxHWSx5QkFBeUI7OztJQUdwQyw2Q0FBcUM7O0lBQ3JDLDhDQUFxQzs7Ozs7SUFPckMsdURBQTJCOzs7OztJQU8zQiwrQ0FBbUI7Ozs7O0lBT25CLDhDQUFrQjs7SUFFbEIsb0RBQ3lDOztJQUV6Qyw4Q0FBK0I7O0lBQy9CLGdEQUFnQjs7SUFFaEIsZ0VBQW9DOztJQUNwQywwQ0FBYzs7Ozs7SUFFZCxnREFBa0M7O0lBQ2xDLDJDQUFtQjs7SUFFbkIsa0RBS0ciLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgVmlld0NoaWxkLCBJbnB1dCwgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBFdmVudEVtaXR0ZXIgfSBmcm9tICdldmVudHMnO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBEeGNUYWJzQ29tcG9uZW50IH0gZnJvbSAnLi4vZHhjLXRhYnMvZHhjLXRhYnMuY29tcG9uZW50JztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IGNvZXJjZUFycmF5LCBjb2VyY2VOdW1iZXJQcm9wZXJ0eSwgY29lcmNlQm9vbGVhblByb3BlcnR5IH0gZnJvbSAnQGFuZ3VsYXIvY2RrL2NvZXJjaW9uJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLXRhYmJlZC1zZWN0aW9uJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZHhjLXRhYmJlZC1zZWN0aW9uLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtdGFiYmVkLXNlY3Rpb24uY29tcG9uZW50LnNjc3MnXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGFiYmVkU2VjdGlvbkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcblxyXG4gIC8vaW5wdXQgYXR0cmlidXRlc1xyXG4gIEBJbnB1dCgpIHRhYnNNb2RlOiBzdHJpbmcgPSBcImZpbGxlZFwiOztcclxuICBASW5wdXQoKSB0YWJzVGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjs7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGRpc2FibGVUYWJzUmlwcGxlKCk6IGJvb2xlYW4geyByZXR1cm4gdGhpcy5fZGlzYWJsZVRhYnNSaXBwbGU7IH1cclxuICBzZXQgZGlzYWJsZVRhYnNSaXBwbGUodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2Rpc2FibGVUYWJzUmlwcGxlID0gY29lcmNlQm9vbGVhblByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfZGlzYWJsZVRhYnNSaXBwbGU7XHJcblxyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IHN0aWNrQXRQeCgpOiBudW1iZXIgeyByZXR1cm4gdGhpcy5fc3RpY2tBdFB4OyB9XHJcbiAgc2V0IHN0aWNrQXRQeCh2YWx1ZTogbnVtYmVyKSB7XHJcbiAgICB0aGlzLl9zdGlja0F0UHggPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3N0aWNrQXRQeDtcclxuXHJcbiAgQElucHV0KClcclxuICBnZXQgc2VjdGlvbnMoKTogQXJyYXk8YW55PiB7IHJldHVybiB0aGlzLl9zZWN0aW9uczsgfVxyXG4gIHNldCBzZWN0aW9ucyh2YWx1ZTogQXJyYXk8YW55Pikge1xyXG4gICAgdGhpcy5fc2VjdGlvbnMgPSBjb2VyY2VBcnJheSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3NlY3Rpb25zO1xyXG4gIFxyXG4gIEBWaWV3Q2hpbGQoRHhjVGFic0NvbXBvbmVudCwgeyBzdGF0aWM6IHRydWUgfSlcclxuICBwdWJsaWMgc2VjdGlvblRhYkdyb3VwOiBEeGNUYWJzQ29tcG9uZW50O1xyXG4gIFxyXG4gIHRhYkNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXIoKTtcclxuICBzZWxlY3RlY1RhYiA9IDA7IFxyXG5cclxuICBzdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXA6IHN0cmluZztcclxuICB0YWJJZDogbnVtYmVyO1xyXG5cclxuICBwcml2YXRlIFRBQlNfSEVJR0hUIDogbnVtYmVyID0gNTQ7XHJcbiAgb2Zmc2V0OiBudW1iZXIgPSAwO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHRhYnNNb2RlOiBcImZpbGxlZFwiLFxyXG4gICAgdGFic1RoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBkaXNhYmxlVGFic1JpcHBsZTogXCJmYWxzZVwiLFxyXG4gICAgc3RpY2tBdFB4OiAwLFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHsgXHJcbiAgICB0aGlzLnN0aWNrQXRQeCA9IDA7ICBcclxuICAgIHRoaXMuZGlzYWJsZVRhYnNSaXBwbGUgPSBmYWxzZTsgXHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuc3R5bGVkRHhjU2VjdGlvblRhYmJlZEdyb3VwID0gYCR7dGhpcy5zZXRTdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXAodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmNhbGN1bGF0ZU9mZnNldCh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKS5zdGlja0F0UHgpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5zdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXAgPSBgJHt0aGlzLnNldFN0eWxlZER4Y1NlY3Rpb25UYWJiZWRHcm91cCh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuY2FsY3VsYXRlT2Zmc2V0KHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLnN0aWNrQXRQeCk7XHJcbiAgfVxyXG5cclxuICBzY3JvbGwgKHNlY3Rpb24pIHtcclxuICAgIGNvbnN0IHRvcE9mRWxlbWVudCA9IGRvY3VtZW50LmdldEVsZW1lbnRCeUlkKHNlY3Rpb24pLm9mZnNldFRvcCAgLSAxIDtcclxuICAgIHdpbmRvdy5zY3JvbGwoeyB0b3A6IHRvcE9mRWxlbWVudCAtIHRoaXMub2Zmc2V0ICsgMTAsIGJlaGF2aW9yOiBcInNtb290aFwiIH0pO1xyXG4gIH1cclxuXHJcbiAgb25TZWN0aW9uQ2hhbmdlKHNlY3Rpb25JZDogc3RyaW5nKSB7XHJcbiAgICBpZiAoc2VjdGlvbklkICE9PSB1bmRlZmluZWQgJiYgc2VjdGlvbklkICE9PSBudWxsKSB7XHJcbiAgICAgIHRoaXMudGFiSWQgPSArc2VjdGlvbklkO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy50YWJJZCA9IDA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVPZmZzZXQoc3RpY2tBdFB4OiBudW1iZXIpIHtcclxuICAgIHRoaXMub2Zmc2V0ID0gK3N0aWNrQXRQeCArIHRoaXMuVEFCU19IRUlHSFQ7XHJcbiAgfVxyXG5cclxuICBzZXRTdHlsZWREeGNTZWN0aW9uVGFiYmVkR3JvdXAoaW5wdXQ6IGFueSl7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICNkeGNUYWJiZWRTZWN0aW9uIC5tYXQtdGFiLWdyb3VwIHtcclxuICAgICAgICAke2lucHV0LnN0aWNrQXRQeCA/IGNzc2BcclxuICAgICAgICAgIHotaW5kZXg6IDUwMDtcclxuICAgICAgICAgIHBvc2l0aW9uOiBzdGlja3k7XHJcbiAgICAgICAgICB0b3A6ICR7K2lucHV0LnN0aWNrQXRQeH1weDtgIFxyXG4gICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgei1pbmRleDogMTA7XHJcbiAgICAgICAgICBwb3NpdGlvbjogaW5pdGlhbDtcclxuICAgICAgICAgIHRvcDogdW5zZXQ7XHJcbiAgICAgICAgYH07XHJcbiAgICAgIH1gO1xyXG4gIH1cclxuIFxyXG59Il19