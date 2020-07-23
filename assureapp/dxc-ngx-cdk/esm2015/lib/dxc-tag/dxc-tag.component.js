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
        this.styledLink = css `
    text-decoration: none;
  `;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXRhZy9keGMtdGFnLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQVUsS0FBSyxFQUFFLE1BQU0sRUFBRSxZQUFZLEVBQThCLE1BQU0sZUFBZSxDQUFDO0FBQzNHLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBUzlCLE1BQU0sT0FBTyxlQUFlOzs7O0lBc0MxQixZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQXBDbkMsY0FBUyxHQUFHLEtBQUssQ0FBQztRQVdSLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBRTVDLG1CQUFjLEdBQUcsS0FBSyxDQUFDO1FBVXZCLGVBQVUsR0FBVyxHQUFHLENBQUE7O0dBRXZCLENBQUM7UUFFRixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLElBQUksRUFBRSxZQUFZO1lBQ2xCLE9BQU8sRUFBRSxJQUFJO1lBQ2IsV0FBVyxFQUFFLE9BQU87WUFDcEIsS0FBSyxFQUFFLEtBQUs7WUFDWixRQUFRLEVBQUUsSUFBSTtZQUNkLGFBQWEsRUFBRSxPQUFPO1lBQ3RCLE1BQU0sRUFBRSxJQUFJO1NBQ2IsQ0FBQyxDQUFDO1FBb0NILFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxNQUFNO1lBQ2IsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxNQUFNO1lBQ2xCLFVBQVUsRUFBRSxPQUFPO1NBQ3BCLENBQUM7UUFxQ0YsYUFBUSxHQUFXLEdBQUcsQ0FBQTs7Ozs7Ozs7Ozs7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ckIsa0NBQTRDOztJQUU1Qyx5Q0FBdUI7O0lBRXZCLHNDQUFtQjs7SUFFbkIscUNBQW1COztJQUVuQix3Q0FBc0I7O0lBRXRCLHNDQUFtQjs7SUFFbkIscUNBRUU7O0lBRUYsd0NBUUc7O0lBb0NILGdDQU1FOztJQXFDRixtQ0FXRTs7Ozs7SUF6RlUsZ0NBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBPdXRwdXQsIEV2ZW50RW1pdHRlciwgSG9zdEJpbmRpbmcsIFNpbXBsZUNoYW5nZXMgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSAnLi4vdXRpbHMnO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBzcGFjZXMgfSBmcm9tICcuLi92YXJpYWJsZXMnO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6ICdkeGMtdGFnJyxcclxuICB0ZW1wbGF0ZVVybDogJy4vZHhjLXRhZy5jb21wb25lbnQuaHRtbCcsXHJcbiAgc3R5bGVVcmxzOiBbJy4vZHhjLXRhZy5jb21wb25lbnQuY3NzJ10sXHJcbiAgcHJvdmlkZXJzOiBbIENzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjVGFnQ29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBcclxuICBpc0hvdmVyZWQgPSBmYWxzZTtcclxuICBcclxuICBASW5wdXQoKSBzaXplOiBzdHJpbmc7XHJcblxyXG4gIEBJbnB1dCgpIGljb25TcmM6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uQmdDb2xvcjpzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWw6IHN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbFBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGlua0hyZWY6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgaXNDbGlja0RlZmluZWQgPSBmYWxzZTtcclxuXHJcbiAgc3R5bGVEeGNUYWc6c3RyaW5nO1xyXG5cclxuICB0YWdDb250ZW50OiBzdHJpbmc7XHJcblxyXG4gIGljb25Db250YWluZXI6IHN0cmluZztcclxuXHJcbiAgc2hhZG93RGVwdGg6c3RyaW5nO1xyXG5cclxuICBzdHlsZWRMaW5rOiBzdHJpbmcgPSBjc3NgXHJcbiAgICB0ZXh0LWRlY29yYXRpb246IG5vbmU7XHJcbiAgYDtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBzaXplOiBcImZpdENvbnRlbnRcIixcclxuICAgIGljb25TcmM6IG51bGwsXHJcbiAgICBpY29uQmdDb2xvcjogXCJibGFja1wiLFxyXG4gICAgbGFiZWw6IGZhbHNlLFxyXG4gICAgbGlua0hyZWY6IG51bGwsXHJcbiAgICBsYWJlbFBvc2l0aW9uOiBcImFmdGVyXCIsXHJcbiAgICBtYXJnaW46IG51bGxcclxuICB9KTtcclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykgeyB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pc0NsaWNrRGVmaW5lZCA9IHRoaXMub25DbGljay5vYnNlcnZlcnMubGVuZ3RoID4gMDtcclxuICAgIHRoaXMuc3R5bGVEeGNUYWcgPSBgJHt0aGlzLnNldER4Y1RhZ0R5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMudGFnQ29udGVudCA9IGAke3RoaXMuc2V0VGFnQ29udGVudER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuaWNvbkNvbnRhaW5lciA9IGAke3RoaXMuc2V0SWNvbkNvbnRhaW5lckR5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuc2hhZG93RGVwdGggPSB0aGlzLmdldFNoYWRvd0RlcHRoKCk7XHJcbiAgfVxyXG4gIFxyXG4gIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuXHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuc3R5bGVEeGNUYWcgPSBgJHt0aGlzLnNldER4Y1RhZ0R5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMudGFnQ29udGVudCA9IGAke3RoaXMuc2V0VGFnQ29udGVudER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuaWNvbkNvbnRhaW5lciA9IGAke3RoaXMuc2V0SWNvbkNvbnRhaW5lckR5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIHRoaXMuc2hhZG93RGVwdGggPSB0aGlzLmdldFNoYWRvd0RlcHRoKCk7XHJcbiAgfVxyXG5cclxuICBtb3VzZUVudGVyKCl7XHJcbiAgICB0aGlzLmlzSG92ZXJlZCA9IHRydWU7XHJcbiAgICB0aGlzLnNoYWRvd0RlcHRoID0gdGhpcy5nZXRTaGFkb3dEZXB0aCgpO1xyXG5cclxuICB9XHJcblxyXG4gIG1vdXNlTGVhdmUoKXtcclxuICAgIHRoaXMuaXNIb3ZlcmVkID0gZmFsc2U7XHJcbiAgICB0aGlzLnNoYWRvd0RlcHRoID0gdGhpcy5nZXRTaGFkb3dEZXB0aCgpO1xyXG5cclxuICB9XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCJcclxuICB9O1xyXG5cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIHRoaXMub25DbGljay5lbWl0KCRldmVudCk7XHJcbiAgfVxyXG5cclxuICBnZXRTaGFkb3dEZXB0aCgpOiBzdHJpbmd7XHJcbiAgICByZXR1cm4gKCB0aGlzLmlzSG92ZXJlZCAmJiAodGhpcy5pc0NsaWNrRGVmaW5lZCB8fCAodGhpcy5saW5rSHJlZiAhPT0gbnVsbCAmJiB0aGlzLmxpbmtIcmVmICE9PSB1bmRlZmluZWQgKSkpID8gJzInIDogJzEnO1xyXG4gIH1cclxuXHJcbiAgc2V0RHhjVGFnRHluYW1pY1N0eWxlKGlucHV0OiBhbnkpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAke3RoaXMuaXNDbGlja0RlZmluZWQgfHwgKHRoaXMubGlua0hyZWYgIT09IG51bGwgJiYgdGhpcy5saW5rSHJlZiAhPT0gdW5kZWZpbmVkICkgPyBjc3NgY3Vyc29yOiBwb2ludGVyYCA6IGNzc2BjdXJzb3I6IHVuc2V0YH07XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0Lm1hcmdpbil9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldFRhZ0NvbnRlbnREeW5hbWljU3R5bGUoaW5wdXQ6IGFueSl7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogd2hpdGU7XHJcbiAgICAgICR7dGhpcy51dGlscy5jYWxjdWxhdGVXaWR0aCh0aGlzLnNpemVzLCBpbnB1dCl9O1xyXG4gICAgICAkeyBpbnB1dC5sYWJlbFBvc2l0aW9uICYmICBpbnB1dC5sYWJlbFBvc2l0aW9uICE9IG51bGwgJiYgaW5wdXQubGFiZWxQb3NpdGlvbiA9PT0gXCJiZWZvcmVcIiA/IGNzc2BmbGV4LWRpcmVjdGlvbjogcm93LXJldmVyc2VgIDogIGNzc2BmbGV4LWRpcmVjdGlvbjogcm93YCB9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldEljb25Db250YWluZXJEeW5hbWljU3R5bGUoaW5wdXQ6IGFueSl7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgd2lkdGg6IDQ4cHg7XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XHJcbiAgICAgICAgJHtpbnB1dC5pY29uQmdDb2xvciA/IGNzc2BiYWNrZ3JvdW5kOiAgJHtpbnB1dC5pY29uQmdDb2xvcn1gIDogY3NzYGJhY2tncm91bmQ6YmxhY2tgfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHRhZ0xhYmVsOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBwYWRkaW5nOiAwcHggMzBweDtcclxuICAgIGZvbnQtc2l6ZTogMTRweDtcclxuICAgIHRleHQtdHJhbnNmb3JtOiB1cHBlcmNhc2U7XHJcbiAgICBsZXR0ZXItc3BhY2luZzogMXB4O1xyXG4gICAgY29sb3I6IGJsYWNrO1xyXG4gICAgZmxleC1ncm93OiAxO1xyXG4gICAgdGV4dC1hbGlnbjogY2VudGVyO1xyXG4gICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgd2hpdGUtc3BhY2U6IG5vd3JhcDtcclxuICBgO1xyXG59XHJcbiJdfQ==