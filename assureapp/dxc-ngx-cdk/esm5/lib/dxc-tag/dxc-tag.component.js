/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tag/dxc-tag.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { CssUtils } from '../utils';
import { css } from "emotion";
var DxcTagComponent = /** @class */ (function () {
    function DxcTagComponent(utils) {
        this.utils = utils;
        this.isHovered = false;
        this.onClick = new EventEmitter();
        this.isClickDefined = false;
        this.defaultInputs = new BehaviorSubject({
            size: "fitContent",
            iconSrc: null,
            iconBgColor: "black",
            label: false,
            linkHref: null,
            labelPosition: "after",
            margin: null
        });
        this.sizes = {
            small: "42px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
        this.tagLabel = css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n    padding: 0px 30px;\n    font-size: 14px;\n    text-transform: uppercase;\n    letter-spacing: 1px;\n    color: black;\n    flex-grow: 1;\n    text-align: center;\n    text-overflow: ellipsis;\n    overflow: hidden;\n    white-space: nowrap;\n  "], ["\n    padding: 0px 30px;\n    font-size: 14px;\n    text-transform: uppercase;\n    letter-spacing: 1px;\n    color: black;\n    flex-grow: 1;\n    text-align: center;\n    text-overflow: ellipsis;\n    overflow: hidden;\n    white-space: nowrap;\n  "])));
    }
    /**
     * @return {?}
     */
    DxcTagComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.isClickDefined = this.onClick.observers.length > 0;
        this.styleDxcTag = "" + this.setDxcTagDynamicStyle(this.defaultInputs.getValue());
        this.tagContent = "" + this.setTagContentDynamicStyle(this.defaultInputs.getValue());
        this.iconContainer = "" + this.setIconContainerDynamicStyle(this.defaultInputs.getValue());
        this.shadowDepth = this.getShadowDepth();
        this.styledLink = this.getStyledLink();
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcTagComponent.prototype.ngOnChanges = /**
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
        this.styleDxcTag = "" + this.setDxcTagDynamicStyle(this.defaultInputs.getValue());
        this.tagContent = "" + this.setTagContentDynamicStyle(this.defaultInputs.getValue());
        this.iconContainer = "" + this.setIconContainerDynamicStyle(this.defaultInputs.getValue());
        this.shadowDepth = this.getShadowDepth();
    };
    /**
     * @return {?}
     */
    DxcTagComponent.prototype.mouseEnter = /**
     * @return {?}
     */
    function () {
        this.isHovered = true;
        this.shadowDepth = this.getShadowDepth();
    };
    /**
     * @return {?}
     */
    DxcTagComponent.prototype.mouseLeave = /**
     * @return {?}
     */
    function () {
        this.isHovered = false;
        this.shadowDepth = this.getShadowDepth();
    };
    /**
     * @param {?} $event
     * @return {?}
     */
    DxcTagComponent.prototype.onClickHandler = /**
     * @param {?} $event
     * @return {?}
     */
    function ($event) {
        this.onClick.emit($event);
    };
    /**
     * @return {?}
     */
    DxcTagComponent.prototype.getShadowDepth = /**
     * @return {?}
     */
    function () {
        return (this.isHovered && (this.isClickDefined || (this.linkHref !== null && this.linkHref !== undefined))) ? '2' : '1';
    };
    /**
     * @return {?}
     */
    DxcTagComponent.prototype.getStyledLink = /**
     * @return {?}
     */
    function () {
        return css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["text-decoration: none"], ["text-decoration: none"])));
    };
    /**
     * @param {?} input
     * @return {?}
     */
    DxcTagComponent.prototype.setDxcTagDynamicStyle = /**
     * @param {?} input
     * @return {?}
     */
    function (input) {
        return css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n      display: inline-flex;\n      ", ";\n      ", ";\n    "], ["\n      display: inline-flex;\n      ", ";\n      ", ";\n    "])), this.isClickDefined || (this.linkHref !== null && this.linkHref !== undefined) ? css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["cursor: pointer"], ["cursor: pointer"]))) : css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["cursor: unset"], ["cursor: unset"]))), this.utils.getMargins(input.margin));
    };
    /**
     * @param {?} input
     * @return {?}
     */
    DxcTagComponent.prototype.setTagContentDynamicStyle = /**
     * @param {?} input
     * @return {?}
     */
    function (input) {
        return css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["\n      display: inline-flex;\n      align-items: center;\n      background-color: white;\n      ", ";\n      ", ";\n    "], ["\n      display: inline-flex;\n      align-items: center;\n      background-color: white;\n      ", ";\n      ", ";\n    "])), this.utils.calculateWidth(this.sizes, input), input.labelPosition && input.labelPosition != null && input.labelPosition === "before" ? css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["flex-direction: row-reverse"], ["flex-direction: row-reverse"]))) : css(templateObject_7 || (templateObject_7 = tslib_1.__makeTemplateObject(["flex-direction: row"], ["flex-direction: row"]))));
    };
    /**
     * @param {?} input
     * @return {?}
     */
    DxcTagComponent.prototype.setIconContainerDynamicStyle = /**
     * @param {?} input
     * @return {?}
     */
    function (input) {
        return css(templateObject_11 || (templateObject_11 = tslib_1.__makeTemplateObject(["\n        display: inline-flex;\n        width: 48px;\n        justify-content: center;\n        ", "\n    "], ["\n        display: inline-flex;\n        width: 48px;\n        justify-content: center;\n        ", "\n    "])), input.iconBgColor ? css(templateObject_9 || (templateObject_9 = tslib_1.__makeTemplateObject(["background:  ", ""], ["background:  ", ""])), input.iconBgColor) : css(templateObject_10 || (templateObject_10 = tslib_1.__makeTemplateObject(["background:black"], ["background:black"]))));
    };
    DxcTagComponent.decorators = [
        { type: Component, args: [{
                    selector: 'dxc-tag',
                    template: "<div [class]=\"styleDxcTag\" (mouseenter) =\"mouseEnter()\"  (mouseleave) =\"mouseLeave()\" \r\n      (click)=\"onClickHandler($event)\">\r\n    <dxc-box *ngIf=\"linkHref == null\" [size]=\"size\" [shadowDepth]=\"shadowDepth\" >   \r\n        <div [class]=\"tagContent\">\r\n                <div [class]=\"iconContainer\">\r\n                    <img src=\"{{iconSrc}}\" class=\"tagIcon\">\r\n                </div>\r\n                <div [class]=\"tagLabel\" *ngIf=\"size !== 'small' && (label!== undefined || label !== null)\">\r\n                    {{label}}\r\n                </div>\r\n        </div>\r\n    </dxc-box>\r\n    <div *ngIf=\"linkHref!=null\">\r\n        <a [class]=\"styledLink\" href=\"{{linkHref}}\">\r\n            <dxc-box [size]=\"size\" [shadowDepth]=\"shadowDepth\" >   \r\n                <div [class]=\"tagContent\">\r\n                        <div [class]=\"iconContainer\">\r\n                            <img src=\"{{iconSrc}}\" class=\"tagIcon\">\r\n                        </div>\r\n                        <div [class]=\"tagLabel\" *ngIf=\"size !== 'small' && (label!== undefined || label !== null)\">\r\n                            {{label}}\r\n                        </div>\r\n                </div>\r\n            </dxc-box>\r\n        </a>\r\n    </div>\r\n</div>",
                    providers: [CssUtils],
                    styles: [".tagIcon{padding:10px 12px;height:23px}"]
                }] }
    ];
    /** @nocollapse */
    DxcTagComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcTagComponent.propDecorators = {
        size: [{ type: Input }],
        iconSrc: [{ type: Input }],
        iconBgColor: [{ type: Input }],
        label: [{ type: Input }],
        labelPosition: [{ type: Input }],
        linkHref: [{ type: Input }],
        margin: [{ type: Input }],
        onClick: [{ type: Output }]
    };
    return DxcTagComponent;
}());
export { DxcTagComponent };
if (false) {
    /** @type {?} */
    DxcTagComponent.prototype.isHovered;
    /** @type {?} */
    DxcTagComponent.prototype.size;
    /** @type {?} */
    DxcTagComponent.prototype.iconSrc;
    /** @type {?} */
    DxcTagComponent.prototype.iconBgColor;
    /** @type {?} */
    DxcTagComponent.prototype.label;
    /** @type {?} */
    DxcTagComponent.prototype.labelPosition;
    /** @type {?} */
    DxcTagComponent.prototype.linkHref;
    /** @type {?} */
    DxcTagComponent.prototype.margin;
    /** @type {?} */
    DxcTagComponent.prototype.onClick;
    /** @type {?} */
    DxcTagComponent.prototype.isClickDefined;
    /** @type {?} */
    DxcTagComponent.prototype.styleDxcTag;
    /** @type {?} */
    DxcTagComponent.prototype.tagContent;
    /** @type {?} */
    DxcTagComponent.prototype.iconContainer;
    /** @type {?} */
    DxcTagComponent.prototype.shadowDepth;
    /** @type {?} */
    DxcTagComponent.prototype.styledLink;
    /** @type {?} */
    DxcTagComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcTagComponent.prototype.sizes;
    /** @type {?} */
    DxcTagComponent.prototype.tagLabel;
    /**
     * @type {?}
     * @private
     */
    DxcTagComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8, templateObject_9, templateObject_10, templateObject_11;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhZy9keGMtdGFnLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUE4QixNQUFNLGVBQWUsQ0FBQztBQUMzRyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUc5QjtJQTBDRSx5QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFsQ25DLGNBQVMsR0FBRyxLQUFLLENBQUM7UUFXUixZQUFPLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUU1QyxtQkFBYyxHQUFHLEtBQUssQ0FBQztRQVl2QixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLElBQUksRUFBRSxZQUFZO1lBQ2xCLE9BQU8sRUFBRSxJQUFJO1lBQ2IsV0FBVyxFQUFFLE9BQU87WUFDcEIsS0FBSyxFQUFFLEtBQUs7WUFDWixRQUFRLEVBQUUsSUFBSTtZQUNkLGFBQWEsRUFBRSxPQUFPO1lBQ3RCLE1BQU0sRUFBRSxJQUFJO1NBQ2IsQ0FBQyxDQUFDO1FBcUNILFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxNQUFNO1lBQ2IsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxNQUFNO1lBQ2xCLFVBQVUsRUFBRSxPQUFPO1NBQ3BCLENBQUM7UUF5Q0YsYUFBUSxHQUFXLEdBQUcsdVVBQUEsNFBBV3JCLEtBQUM7SUE5RnFDLENBQUM7Ozs7SUFFeEMsa0NBQVE7OztJQUFSO1FBQ0UsSUFBSSxDQUFDLGNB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LEtBQUs7OEJBQ0wsS0FBSzt3QkFDTCxLQUFLO2dDQUNMLEtBQUs7MkJBQ0wsS0FBSzt5QkFDTCxLQUFLOzBCQUVMLE1BQU07O0lBc0hULHNCQUFDO0NBQUEsQUF6SUQsSUF5SUM7U0FuSVksZUFBZTs7O0lBRTFCLG9DQUFrQjs7SUFFbEIsK0JBQXNCOztJQUV0QixrQ0FBeUI7O0lBQ3pCLHNDQUE0Qjs7SUFDNUIsZ0NBQXVCOztJQUN2Qix3Q0FBK0I7O0lBQy9CLG1DQUEwQjs7SUFDMUIsaUNBQXFCOztJQUVyQixrQ0FBNEM7O0lBRTVDLHlDQUF1Qjs7SUFFdkIsc0NBQW1COztJQUVuQixxQ0FBbUI7O0lBRW5CLHdDQUFzQjs7SUFFdEIsc0NBQW1COztJQUVuQixxQ0FBbUI7O0lBRW5CLHdDQVFHOztJQXFDSCxnQ0FNRTs7SUF5Q0YsbUNBV0U7Ozs7O0lBOUZVLGdDQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbXBvbmVudCwgT25Jbml0LCBJbnB1dCwgT3V0cHV0LCBFdmVudEVtaXR0ZXIsIEhvc3RCaW5kaW5nLCBTaW1wbGVDaGFuZ2VzIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gJy4uL3V0aWxzJztcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgc3BhY2VzIH0gZnJvbSAnLi4vdmFyaWFibGVzJztcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLXRhZycsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy10YWcuY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy10YWcuY29tcG9uZW50LmNzcyddLFxyXG4gIHByb3ZpZGVyczogWyBDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y1RhZ0NvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgXHJcbiAgaXNIb3ZlcmVkID0gZmFsc2U7XHJcbiAgXHJcbiAgQElucHV0KCkgc2l6ZTogc3RyaW5nO1xyXG5cclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvbkJnQ29sb3I6c3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWxQb3NpdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxpbmtIcmVmOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNsaWNrID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIGlzQ2xpY2tEZWZpbmVkID0gZmFsc2U7XHJcblxyXG4gIHN0eWxlRHhjVGFnOnN0cmluZztcclxuXHJcbiAgdGFnQ29udGVudDogc3RyaW5nO1xyXG5cclxuICBpY29uQ29udGFpbmVyOiBzdHJpbmc7XHJcblxyXG4gIHNoYWRvd0RlcHRoOnN0cmluZztcclxuXHJcbiAgc3R5bGVkTGluazogc3RyaW5nO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGljb25CZ0NvbG9yOiBcImJsYWNrXCIsXHJcbiAgICBsYWJlbDogZmFsc2UsXHJcbiAgICBsaW5rSHJlZjogbnVsbCxcclxuICAgIGxhYmVsUG9zaXRpb246IFwiYWZ0ZXJcIixcclxuICAgIG1hcmdpbjogbnVsbFxyXG4gIH0pO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzQ2xpY2tEZWZpbmVkID0gdGhpcy5vbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPiAwO1xyXG4gICAgdGhpcy5zdHlsZUR4Y1RhZyA9IGAke3RoaXMuc2V0RHhjVGFnRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy50YWdDb250ZW50ID0gYCR7dGhpcy5zZXRUYWdDb250ZW50RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5pY29uQ29udGFpbmVyID0gYCR7dGhpcy5zZXRJY29uQ29udGFpbmVyRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuICAgIHRoaXMuc3R5bGVkTGluayA9IHRoaXMuZ2V0U3R5bGVkTGluaygpO1xyXG4gIH1cclxuICBcclxuICBuZ09uQ2hhbmdlcyhjaGFuZ2VzOiBTaW1wbGVDaGFuZ2VzKTogdm9pZCB7XHJcblxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLnN0eWxlRHhjVGFnID0gYCR7dGhpcy5zZXREeGNUYWdEeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLnRhZ0NvbnRlbnQgPSBgJHt0aGlzLnNldFRhZ0NvbnRlbnREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmljb25Db250YWluZXIgPSBgJHt0aGlzLnNldEljb25Db250YWluZXJEeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLnNoYWRvd0RlcHRoID0gdGhpcy5nZXRTaGFkb3dEZXB0aCgpO1xyXG4gIH1cclxuXHJcbiAgbW91c2VFbnRlcigpe1xyXG4gICAgdGhpcy5pc0hvdmVyZWQgPSB0cnVlO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuXHJcbiAgfVxyXG5cclxuICBtb3VzZUxlYXZlKCl7XHJcbiAgICB0aGlzLmlzSG92ZXJlZCA9IGZhbHNlO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuXHJcbiAgfVxyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjQycHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIG9uQ2xpY2tIYW5kbGVyKCRldmVudDogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gIH1cclxuXHJcbiAgZ2V0U2hhZG93RGVwdGgoKTogc3RyaW5ne1xyXG4gICAgcmV0dXJuICggdGhpcy5pc0hvdmVyZWQgJiYgKHRoaXMuaXNDbGlja0RlZmluZWQgfHwgKHRoaXMubGlua0hyZWYgIT09IG51bGwgJiYgdGhpcy5saW5rSHJlZiAhPT0gdW5kZWZpbmVkICkpKSA/ICcyJyA6ICcxJztcclxuICB9XHJcblxyXG4gIGdldFN0eWxlZExpbmsoKXtcclxuICAgIHJldHVybiBjc3NgdGV4dC1kZWNvcmF0aW9uOiBub25lYDtcclxuICB9XHJcblxyXG4gIHNldER4Y1RhZ0R5bmFtaWNTdHlsZShpbnB1dDogYW55KSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgJHt0aGlzLmlzQ2xpY2tEZWZpbmVkIHx8ICh0aGlzLmxpbmtIcmVmICE9PSBudWxsICYmIHRoaXMubGlua0hyZWYgIT09IHVuZGVmaW5lZCApID8gY3NzYGN1cnNvcjogcG9pbnRlcmAgOiBjc3NgY3Vyc29yOiB1bnNldGB9O1xyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dC5tYXJnaW4pfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBzZXRUYWdDb250ZW50RHluYW1pY1N0eWxlKGlucHV0OiBhbnkpe1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6IHdoaXRlO1xyXG4gICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXQpfTtcclxuICAgICAgJHsgaW5wdXQubGFiZWxQb3NpdGlvbiAmJiAgaW5wdXQubGFiZWxQb3NpdGlvbiAhPSBudWxsICYmIGlucHV0LmxhYmVsUG9zaXRpb24gPT09IFwiYmVmb3JlXCIgPyBjc3NgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlYCA6ICBjc3NgZmxleC1kaXJlY3Rpb246IHJvd2AgfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBzZXRJY29uQ29udGFpbmVyRHluYW1pY1N0eWxlKGlucHV0OiBhbnkpe1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIHdpZHRoOiA0OHB4O1xyXG4gICAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xyXG4gICAgICAgICR7aW5wdXQuaWNvbkJnQ29sb3IgPyBjc3NgYmFja2dyb3VuZDogICR7aW5wdXQuaWNvbkJnQ29sb3J9YCA6IGNzc2BiYWNrZ3JvdW5kOmJsYWNrYH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICB0YWdMYWJlbDogc3RyaW5nID0gY3NzYFxyXG4gICAgcGFkZGluZzogMHB4IDMwcHg7XHJcbiAgICBmb250LXNpemU6IDE0cHg7XHJcbiAgICB0ZXh0LXRyYW5zZm9ybTogdXBwZXJjYXNlO1xyXG4gICAgbGV0dGVyLXNwYWNpbmc6IDFweDtcclxuICAgIGNvbG9yOiBibGFjaztcclxuICAgIGZsZXgtZ3JvdzogMTtcclxuICAgIHRleHQtYWxpZ246IGNlbnRlcjtcclxuICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgIHdoaXRlLXNwYWNlOiBub3dyYXA7XHJcbiAgYDtcclxufVxyXG4iXX0=