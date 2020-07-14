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
        this.styledLink = css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n    text-decoration: none;\n  "], ["\n    text-decoration: none;\n  "])));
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
        this.tagLabel = css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n    padding: 0px 30px;\n    font-size: 14px;\n    text-transform: uppercase;\n    letter-spacing: 1px;\n    color: black;\n    flex-grow: 1;\n    text-align: center;\n    text-overflow: ellipsis;\n    overflow: hidden;\n    white-space: nowrap;\n  "], ["\n    padding: 0px 30px;\n    font-size: 14px;\n    text-transform: uppercase;\n    letter-spacing: 1px;\n    color: black;\n    flex-grow: 1;\n    text-align: center;\n    text-overflow: ellipsis;\n    overflow: hidden;\n    white-space: nowrap;\n  "])));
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhZy9keGMtdGFnLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFVLEtBQUssRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUE4QixNQUFNLGVBQWUsQ0FBQztBQUMzRyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUc5QjtJQTRDRSx5QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUFwQ25DLGNBQVMsR0FBRyxLQUFLLENBQUM7UUFXUixZQUFPLEdBQUcsSUFBSSxZQUFZLEVBQU8sQ0FBQztRQUU1QyxtQkFBYyxHQUFHLEtBQUssQ0FBQztRQVV2QixlQUFVLEdBQVcsR0FBRyw2R0FBQSxrQ0FFdkIsS0FBQztRQUVGLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLFlBQVk7WUFDbEIsT0FBTyxFQUFFLElBQUk7WUFDYixXQUFXLEVBQUUsT0FBTztZQUNwQixLQUFLLEVBQUUsS0FBSztZQUNaLFFBQVEsRUFBRSxJQUFJO1lBQ2QsYUFBYSxFQUFFLE9BQU87WUFDdEIsTUFBTSxFQUFFLElBQUk7U0FDYixDQUFDLENBQUM7UUFvQ0gsVUFBSyxHQUFHO1lBQ04sS0FBSyxFQUFFLE1BQU07WUFDYixNQUFNLEVBQUUsT0FBTztZQUNmLEtBQUssRUFBRSxPQUFPO1lBQ2QsVUFBVSxFQUFFLE1BQU07WUFDbEIsVUFBVSxFQUFFLE9BQU87U0FDcEIsQ0FBQztRQXFDRixhQUFRLEdBQVcsR0FBRyx1VUFBQSw0UEFXckIsS0FBQztJQXpGcUMsQ0FBQzs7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LHNCQUFDO0NBQUEsQUF0SUQsSUFzSUM7U0FoSVksZUFBZTs7O0lBRTFCLG9DQUFrQjs7SUFFbEIsK0JBQXNCOztJQUV0QixrQ0FBeUI7O0lBQ3pCLHNDQUE0Qjs7SUFDNUIsZ0NBQXVCOztJQUN2Qix3Q0FBK0I7O0lBQy9CLG1DQUEwQjs7SUFDMUIsaUNBQXFCOztJQUVyQixrQ0FBNEM7O0lBRTVDLHlDQUF1Qjs7SUFFdkIsc0NBQW1COztJQUVuQixxQ0FBbUI7O0lBRW5CLHdDQUFzQjs7SUFFdEIsc0NBQW1COztJQUVuQixxQ0FFRTs7SUFFRix3Q0FRRzs7SUFvQ0gsZ0NBTUU7O0lBcUNGLG1DQVdFOzs7OztJQXpGVSxnQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBIb3N0QmluZGluZywgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tICcuLi91dGlscyc7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IHNwYWNlcyB9IGZyb20gJy4uL3ZhcmlhYmxlcyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy10YWcnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtdGFnLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtdGFnLmNvbXBvbmVudC5jc3MnXSxcclxuICBwcm92aWRlcnM6IFsgQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUYWdDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIFxyXG4gIGlzSG92ZXJlZCA9IGZhbHNlO1xyXG4gIFxyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25CZ0NvbG9yOnN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBsaW5rSHJlZjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG5cclxuICBAT3V0cHV0KCkgb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBpc0NsaWNrRGVmaW5lZCA9IGZhbHNlO1xyXG5cclxuICBzdHlsZUR4Y1RhZzpzdHJpbmc7XHJcblxyXG4gIHRhZ0NvbnRlbnQ6IHN0cmluZztcclxuXHJcbiAgaWNvbkNvbnRhaW5lcjogc3RyaW5nO1xyXG5cclxuICBzaGFkb3dEZXB0aDpzdHJpbmc7XHJcblxyXG4gIHN0eWxlZExpbms6IHN0cmluZyA9IGNzc2BcclxuICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcclxuICBgO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGljb25CZ0NvbG9yOiBcImJsYWNrXCIsXHJcbiAgICBsYWJlbDogZmFsc2UsXHJcbiAgICBsaW5rSHJlZjogbnVsbCxcclxuICAgIGxhYmVsUG9zaXRpb246IFwiYWZ0ZXJcIixcclxuICAgIG1hcmdpbjogbnVsbFxyXG4gIH0pO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzQ2xpY2tEZWZpbmVkID0gdGhpcy5vbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPiAwO1xyXG4gICAgdGhpcy5zdHlsZUR4Y1RhZyA9IGAke3RoaXMuc2V0RHhjVGFnRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy50YWdDb250ZW50ID0gYCR7dGhpcy5zZXRUYWdDb250ZW50RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5pY29uQ29udGFpbmVyID0gYCR7dGhpcy5zZXRJY29uQ29udGFpbmVyRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuICB9XHJcbiAgXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5zdHlsZUR4Y1RhZyA9IGAke3RoaXMuc2V0RHhjVGFnRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy50YWdDb250ZW50ID0gYCR7dGhpcy5zZXRUYWdDb250ZW50RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5pY29uQ29udGFpbmVyID0gYCR7dGhpcy5zZXRJY29uQ29udGFpbmVyRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuICB9XHJcblxyXG4gIG1vdXNlRW50ZXIoKXtcclxuICAgIHRoaXMuaXNIb3ZlcmVkID0gdHJ1ZTtcclxuICAgIHRoaXMuc2hhZG93RGVwdGggPSB0aGlzLmdldFNoYWRvd0RlcHRoKCk7XHJcblxyXG4gIH1cclxuXHJcbiAgbW91c2VMZWF2ZSgpe1xyXG4gICAgdGhpcy5pc0hvdmVyZWQgPSBmYWxzZTtcclxuICAgIHRoaXMuc2hhZG93RGVwdGggPSB0aGlzLmdldFNoYWRvd0RlcHRoKCk7XHJcblxyXG4gIH1cclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBzbWFsbDogXCI0MnB4XCIsXHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIlxyXG4gIH07XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIGdldFNoYWRvd0RlcHRoKCk6IHN0cmluZ3tcclxuICAgIHJldHVybiAoIHRoaXMuaXNIb3ZlcmVkICYmICh0aGlzLmlzQ2xpY2tEZWZpbmVkIHx8ICh0aGlzLmxpbmtIcmVmICE9PSBudWxsICYmIHRoaXMubGlua0hyZWYgIT09IHVuZGVmaW5lZCApKSkgPyAnMicgOiAnMSc7XHJcbiAgfVxyXG5cclxuICBzZXREeGNUYWdEeW5hbWljU3R5bGUoaW5wdXQ6IGFueSkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICR7dGhpcy5pc0NsaWNrRGVmaW5lZCB8fCAodGhpcy5saW5rSHJlZiAhPT0gbnVsbCAmJiB0aGlzLmxpbmtIcmVmICE9PSB1bmRlZmluZWQgKSA/IGNzc2BjdXJzb3I6IHBvaW50ZXJgIDogY3NzYGN1cnNvcjogdW5zZXRgfTtcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXQubWFyZ2luKX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgc2V0VGFnQ29udGVudER5bmFtaWNTdHlsZShpbnB1dDogYW55KXtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB3aGl0ZTtcclxuICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0KX07XHJcbiAgICAgICR7IGlucHV0LmxhYmVsUG9zaXRpb24gJiYgIGlucHV0LmxhYmVsUG9zaXRpb24gIT0gbnVsbCAmJiBpbnB1dC5sYWJlbFBvc2l0aW9uID09PSBcImJlZm9yZVwiID8gY3NzYGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZWAgOiAgY3NzYGZsZXgtZGlyZWN0aW9uOiByb3dgIH07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgc2V0SWNvbkNvbnRhaW5lckR5bmFtaWNTdHlsZShpbnB1dDogYW55KXtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICB3aWR0aDogNDhweDtcclxuICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAke2lucHV0Lmljb25CZ0NvbG9yID8gY3NzYGJhY2tncm91bmQ6ICAke2lucHV0Lmljb25CZ0NvbG9yfWAgOiBjc3NgYmFja2dyb3VuZDpibGFja2B9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgdGFnTGFiZWw6IHN0cmluZyA9IGNzc2BcclxuICAgIHBhZGRpbmc6IDBweCAzMHB4O1xyXG4gICAgZm9udC1zaXplOiAxNHB4O1xyXG4gICAgdGV4dC10cmFuc2Zvcm06IHVwcGVyY2FzZTtcclxuICAgIGxldHRlci1zcGFjaW5nOiAxcHg7XHJcbiAgICBjb2xvcjogYmxhY2s7XHJcbiAgICBmbGV4LWdyb3c6IDE7XHJcbiAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XHJcbiAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcclxuICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICB3aGl0ZS1zcGFjZTogbm93cmFwO1xyXG4gIGA7XHJcbn1cclxuIl19