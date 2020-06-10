/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-tag/dxc-tag.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { CssUtils } from '../utils';
import { css } from "emotion";
export class DxcTagComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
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
        this.tagLabel = css `
    padding: 0px 30px;
    font-size: 14px;
    text-transform: uppercase;
    letter-spacing: 1px;
    color: black;
    flex-grow: 1;
    text-align: center;
    text-overflow: ellipsis;
    overflow: hidden;
    white-space: nowrap;
  `;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.isClickDefined = this.onClick.observers.length > 0;
        this.styleDxcTag = `${this.setDxcTagDynamicStyle(this.defaultInputs.getValue())}`;
        this.tagContent = `${this.setTagContentDynamicStyle(this.defaultInputs.getValue())}`;
        this.iconContainer = `${this.setIconContainerDynamicStyle(this.defaultInputs.getValue())}`;
        this.shadowDepth = this.getShadowDepth();
        this.styledLink = this.getStyledLink();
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
        this.styleDxcTag = `${this.setDxcTagDynamicStyle(this.defaultInputs.getValue())}`;
        this.tagContent = `${this.setTagContentDynamicStyle(this.defaultInputs.getValue())}`;
        this.iconContainer = `${this.setIconContainerDynamicStyle(this.defaultInputs.getValue())}`;
        this.shadowDepth = this.getShadowDepth();
    }
    /**
     * @return {?}
     */
    mouseEnter() {
        this.isHovered = true;
        this.shadowDepth = this.getShadowDepth();
    }
    /**
     * @return {?}
     */
    mouseLeave() {
        this.isHovered = false;
        this.shadowDepth = this.getShadowDepth();
    }
    /**
     * @param {?} $event
     * @return {?}
     */
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    /**
     * @return {?}
     */
    getShadowDepth() {
        return (this.isHovered && (this.isClickDefined || (this.linkHref !== null && this.linkHref !== undefined))) ? '2' : '1';
    }
    /**
     * @return {?}
     */
    getStyledLink() {
        return css `text-decoration: none`;
    }
    /**
     * @param {?} input
     * @return {?}
     */
    setDxcTagDynamicStyle(input) {
        return css `
      display: inline-flex;
      ${this.isClickDefined || (this.linkHref !== null && this.linkHref !== undefined) ? css `cursor: pointer` : css `cursor: unset`};
      ${this.utils.getMargins(input.margin)};
    `;
    }
    /**
     * @param {?} input
     * @return {?}
     */
    setTagContentDynamicStyle(input) {
        return css `
      display: inline-flex;
      align-items: center;
      background-color: white;
      ${this.utils.calculateWidth(this.sizes, input)};
      ${input.labelPosition && input.labelPosition != null && input.labelPosition === "before" ? css `flex-direction: row-reverse` : css `flex-direction: row`};
    `;
    }
    /**
     * @param {?} input
     * @return {?}
     */
    setIconContainerDynamicStyle(input) {
        return css `
        display: inline-flex;
        width: 48px;
        justify-content: center;
        ${input.iconBgColor ? css `background:  ${input.iconBgColor}` : css `background:black`}
    `;
    }
}
DxcTagComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-tag',
                template: "<div [class]=\"styleDxcTag\" (mouseenter) =\"mouseEnter()\"  (mouseleave) =\"mouseLeave()\" \r\n      (click)=\"onClickHandler($event)\">\r\n    <dxc-box *ngIf=\"linkHref == null\" [size]=\"size\" [shadowDepth]=\"shadowDepth\" >   \r\n        <div [class]=\"tagContent\">\r\n                <div [class]=\"iconContainer\">\r\n                    <img src=\"{{iconSrc}}\" class=\"tagIcon\">\r\n                </div>\r\n                <div [class]=\"tagLabel\" *ngIf=\"size !== 'small' && (label!== undefined || label !== null)\">\r\n                    {{label}}\r\n                </div>\r\n        </div>\r\n    </dxc-box>\r\n    <div *ngIf=\"linkHref!=null\">\r\n        <a [class]=\"styledLink\" href=\"{{linkHref}}\">\r\n            <dxc-box [size]=\"size\" [shadowDepth]=\"shadowDepth\" >   \r\n                <div [class]=\"tagContent\">\r\n                        <div [class]=\"iconContainer\">\r\n                            <img src=\"{{iconSrc}}\" class=\"tagIcon\">\r\n                        </div>\r\n                        <div [class]=\"tagLabel\" *ngIf=\"size !== 'small' && (label!== undefined || label !== null)\">\r\n                            {{label}}\r\n                        </div>\r\n                </div>\r\n            </dxc-box>\r\n        </a>\r\n    </div>\r\n</div>",
                providers: [CssUtils],
                styles: [".tagIcon{padding:10px 12px;height:23px}"]
            }] }
];
/** @nocollapse */
DxcTagComponent.ctorParameters = () => [
    { type: CssUtils }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhZy9keGMtdGFnLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQThCLE1BQU0sZUFBZSxDQUFDO0FBQzNHLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBUzlCLE1BQU0sT0FBTyxlQUFlOzs7O0lBb0MxQixZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQWxDbkMsY0FBUyxHQUFHLEtBQUssQ0FBQztRQVdSLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVDLG1CQUFjLEdBQUcsS0FBSyxDQUFDO1FBWXZCLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLFlBQVk7WUFDbEIsT0FBTyxFQUFFLElBQUk7WUFDYixXQUFXLEVBQUUsT0FBTztZQUNwQixLQUFLLEVBQUUsS0FBSztZQUNaLFFBQVEsRUFBRSxJQUFJO1lBQ2QsYUFBYSxFQUFFLE9BQU87WUFDdEIsTUFBTSxFQUFFLElBQUk7U0FDYixDQUFDLENBQUM7UUFxQ0gsVUFBSyxHQUFHO1lBQ04sS0FBSyxFQUFFLE1BQU07WUFDYixNQUFNLEVBQUUsT0FBTztZQUNmLEtBQUssRUFBRSxPQUFPO1lBQ2QsVUFBVSxFQUFFLE1BQU07WUFDbEIsVUFBVSxFQUFFLE9BQU87U0FDcEIsQ0FBQztRQXlDRixhQUFRLEdBQVcsR0FBRyxDQUFBOzs7Ozs7Ozs7OztHQVdyQixDQUFDO0lBOUZxQyxDQUFDOzs7O0lBRXhDLFFBQVE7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ekIsc0NBQTRCOztJQUM1QixnQ0FBdUI7O0lBQ3ZCLHdDQUErQjs7SUFDL0IsbUNBQTBCOztJQUMxQixpQ0FBcUI7O0lBRXJCLGtDQUE0Qzs7SUFFNUMseUNBQXVCOztJQUV2QixzQ0FBbUI7O0lBRW5CLHFDQUFtQjs7SUFFbkIsd0NBQXNCOztJQUV0QixzQ0FBbUI7O0lBRW5CLHFDQUFtQjs7SUFFbkIsd0NBUUc7O0lBcUNILGdDQU1FOztJQXlDRixtQ0FXRTs7Ozs7SUE5RlUsZ0NBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgSG9zdEJpbmRpbmcsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSAnLi4vdXRpbHMnO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBzcGFjZXMgfSBmcm9tICcuLi92YXJpYWJsZXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtdGFnJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZHhjLXRhZy5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLXRhZy5jb21wb25lbnQuY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbIENzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGFnQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBcclxuICBpc0hvdmVyZWQgPSBmYWxzZTtcclxuICBcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uQmdDb2xvcjpzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbFBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGlua0hyZWY6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgaXNDbGlja0RlZmluZWQgPSBmYWxzZTtcclxuXHJcbiAgc3R5bGVEeGNUYWc6c3RyaW5nO1xyXG5cclxuICB0YWdDb250ZW50OiBzdHJpbmc7XHJcblxyXG4gIGljb25Db250YWluZXI6IHN0cmluZztcclxuXHJcbiAgc2hhZG93RGVwdGg6c3RyaW5nO1xyXG5cclxuICBzdHlsZWRMaW5rOiBzdHJpbmc7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgc2l6ZTogXCJmaXRDb250ZW50XCIsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgaWNvbkJnQ29sb3I6IFwiYmxhY2tcIixcclxuICAgIGxhYmVsOiBmYWxzZSxcclxuICAgIGxpbmtIcmVmOiBudWxsLFxyXG4gICAgbGFiZWxQb3NpdGlvbjogXCJhZnRlclwiLFxyXG4gICAgbWFyZ2luOiBudWxsXHJcbiAgfSk7XHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuaXNDbGlja0RlZmluZWQgPSB0aGlzLm9uQ2xpY2sub2JzZXJ2ZXJzLmxlbmd0aCA+IDA7XHJcbiAgICB0aGlzLnN0eWxlRHhjVGFnID0gYCR7dGhpcy5zZXREeGNUYWdEeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLnRhZ0NvbnRlbnQgPSBgJHt0aGlzLnNldFRhZ0NvbnRlbnREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLmljb25Db250YWluZXIgPSBgJHt0aGlzLnNldEljb25Db250YWluZXJEeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLnNoYWRvd0RlcHRoID0gdGhpcy5nZXRTaGFkb3dEZXB0aCgpO1xyXG4gICAgdGhpcy5zdHlsZWRMaW5rID0gdGhpcy5nZXRTdHlsZWRMaW5rKCk7XHJcbiAgfVxyXG4gIFxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuc3R5bGVEeGNUYWcgPSBgJHt0aGlzLnNldER4Y1RhZ0R5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMudGFnQ29udGVudCA9IGAke3RoaXMuc2V0VGFnQ29udGVudER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuaWNvbkNvbnRhaW5lciA9IGAke3RoaXMuc2V0SWNvbkNvbnRhaW5lckR5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuc2hhZG93RGVwdGggPSB0aGlzLmdldFNoYWRvd0RlcHRoKCk7XHJcbiAgfVxyXG5cclxuICBtb3VzZUVudGVyKCl7XHJcbiAgICB0aGlzLmlzSG92ZXJlZCA9IHRydWU7XHJcbiAgICB0aGlzLnNoYWRvd0RlcHRoID0gdGhpcy5nZXRTaGFkb3dEZXB0aCgpO1xyXG5cclxuICB9XHJcblxyXG4gIG1vdXNlTGVhdmUoKXtcclxuICAgIHRoaXMuaXNIb3ZlcmVkID0gZmFsc2U7XHJcbiAgICB0aGlzLnNoYWRvd0RlcHRoID0gdGhpcy5nZXRTaGFkb3dEZXB0aCgpO1xyXG5cclxuICB9XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCJcclxuICB9O1xyXG5cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGljay5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBnZXRTaGFkb3dEZXB0aCgpOiBzdHJpbmd7XHJcbiAgICByZXR1cm4gKCB0aGlzLmlzSG92ZXJlZCAmJiAodGhpcy5pc0NsaWNrRGVmaW5lZCB8fCAodGhpcy5saW5rSHJlZiAhPT0gbnVsbCAmJiB0aGlzLmxpbmtIcmVmICE9PSB1bmRlZmluZWQgKSkpID8gJzInIDogJzEnO1xyXG4gIH1cclxuXHJcbiAgZ2V0U3R5bGVkTGluaygpe1xyXG4gICAgcmV0dXJuIGNzc2B0ZXh0LWRlY29yYXRpb246IG5vbmVgO1xyXG4gIH1cclxuXHJcbiAgc2V0RHhjVGFnRHluYW1pY1N0eWxlKGlucHV0OiBhbnkpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAke3RoaXMuaXNDbGlja0RlZmluZWQgfHwgKHRoaXMubGlua0hyZWYgIT09IG51bGwgJiYgdGhpcy5saW5rSHJlZiAhPT0gdW5kZWZpbmVkICkgPyBjc3NgY3Vyc29yOiBwb2ludGVyYCA6IGNzc2BjdXJzb3I6IHVuc2V0YH07XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0Lm1hcmdpbil9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldFRhZ0NvbnRlbnREeW5hbWljU3R5bGUoaW5wdXQ6IGFueSl7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogd2hpdGU7XHJcbiAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dCl9O1xyXG4gICAgICAkeyBpbnB1dC5sYWJlbFBvc2l0aW9uICYmICBpbnB1dC5sYWJlbFBvc2l0aW9uICE9IG51bGwgJiYgaW5wdXQubGFiZWxQb3NpdGlvbiA9PT0gXCJiZWZvcmVcIiA/IGNzc2BmbGV4LWRpcmVjdGlvbjogcm93LXJldmVyc2VgIDogIGNzc2BmbGV4LWRpcmVjdGlvbjogcm93YCB9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldEljb25Db250YWluZXJEeW5hbWljU3R5bGUoaW5wdXQ6IGFueSl7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgd2lkdGg6IDQ4cHg7XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgJHtpbnB1dC5pY29uQmdDb2xvciA/IGNzc2BiYWNrZ3JvdW5kOiAgJHtpbnB1dC5pY29uQmdDb2xvcn1gIDogY3NzYGJhY2tncm91bmQ6YmxhY2tgfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHRhZ0xhYmVsOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBwYWRkaW5nOiAwcHggMzBweDtcclxuICAgIGZvbnQtc2l6ZTogMTRweDtcclxuICAgIHRleHQtdHJhbnNmb3JtOiB1cHBlcmNhc2U7XHJcbiAgICBsZXR0ZXItc3BhY2luZzogMXB4O1xyXG4gICAgY29sb3I6IGJsYWNrO1xyXG4gICAgZmxleC1ncm93OiAxO1xyXG4gICAgdGV4dC1hbGlnbjogY2VudGVyO1xyXG4gICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgd2hpdGUtc3BhY2U6IG5vd3JhcDtcclxuICBgO1xyXG59XHJcbiJdfQ==