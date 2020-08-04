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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXRhZy5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtdGFnL2R4Yy10YWcuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBOEIsTUFBTSxlQUFlLENBQUM7QUFDM0csT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFTOUIsTUFBTSxPQUFPLGVBQWU7Ozs7SUFzQzFCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBcENuQyxjQUFTLEdBQUcsS0FBSyxDQUFDO1FBV1IsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFFNUMsbUJBQWMsR0FBRyxLQUFLLENBQUM7UUFVdkIsZUFBVSxHQUFXLEdBQUcsQ0FBQTs7R0FFdkIsQ0FBQztRQUVGLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsSUFBSSxFQUFFLFlBQVk7WUFDbEIsT0FBTyxFQUFFLElBQUk7WUFDYixXQUFXLEVBQUUsT0FBTztZQUNwQixLQUFLLEVBQUUsS0FBSztZQUNaLFFBQVEsRUFBRSxJQUFJO1lBQ2QsYUFBYSxFQUFFLE9BQU87WUFDdEIsTUFBTSxFQUFFLElBQUk7U0FDYixDQUFDLENBQUM7UUFvQ0gsVUFBSyxHQUFHO1lBQ04sS0FBSyxFQUFFLE1BQU07WUFDYixNQUFNLEVBQUUsT0FBTztZQUNmLEtBQUssRUFBRSxPQUFPO1lBQ2QsVUFBVSxFQUFFLE1BQU07WUFDbEIsVUFBVSxFQUFFLE9BQU87U0FDcEIsQ0FBQztRQXFDRixhQUFRLEdBQVcsR0FBRyxDQUFBOzs7Ozs7Ozs7OztHQVdyQixDQUFDO0lBekZxQyxDQUFDOzs7O0lBRXhDLFFBQVE7UUFDTixJQUFJLENBQUMsY0FBYyxHQUFHLElBQUksQ0FBQyxPQUFPLENBQUMsU0FBUyxDQUFDLE1BQU0sR0FBRyxDQUFDLENBQUM7UUFDeEQsSUFBSSxDQUFDLFdBQVcsR0FBRyxHQUFHLElBQUksQ0FBQyxxQkFBcUIsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztRQUNsRixJQUFJLENBQUMsVUFBVSxHQUFHLEdBQUcsSUFBSSxDQUFDLHlCQUF5QixDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsRUFBRSxDQUFDO1FBQ3JGLElBQUksQ0FBQyxhQUFhLEdBQUcsR0FBRyxJQUFJLENBQUMsNEJBQTRCLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxFQUFFLENBQUM7UUFDM0YsSUFBSSxDQUFDLFdBQVcsR0FBRyxJQUFJLENBQUMsY0FBYyxFQUFFLENBQUM7SUFDM0MsQ0FBQzs7Ozs7SUFFRCxXQUFXLENBQUMsT0FBc0I7O2NBRTFCLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU07Ozs7O1FBQUMsQ0FBQyxNQUFNLEVBQUUsSUFBSSxFQUFFLEVBQUU7WUFDMUQsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDMUMsT0FBTyxNQUFNLENBQUM7UUFDaEIsQ0FBQyxHQUFFLEVBQUUsQ0FBQztRQUNOLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxtQkFBTSxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxFQUFLLE1BQU0sRUFBRyxDQUFDO1FBQ3pFLElBQUksQ0FBQyxXQUFXLEdBQUcsR0FBRyxJQUFJLENBQUMscUJBQXFCLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxFQUFFLENBQUM7UUFDbEYsSUFBSSxDQUFDLFVBQVUsR0FBRyxHQUFHLElBQUksQ0FBQyx5QkFBeUIsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztRQUNyRixJQUFJLENBQUMsYUFBYSxHQUFHLEdBQUcsSUFBSSxDQUFDLDRCQUE0QixDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsRUFBRSxDQUFDO1FBQzNGLElBQUksQ0FBQyxXQUFXLEdBQUcsSUFBSSxDQUFDLGNBQWMsRUFBRSxDQUFDO0lBQzNDLENBQUM7Ozs7SUFFRCxVQUFVO1FBQ1IsSUFBSSxDQUFDLFNBQVMsR0FBRyxJQUFJLENBQUM7UUFDdEIsSUFBSSxDQUFDLFdBQVcsR0FBRyxJQUFJLENBQUMsY0FBYyxFQUFFLENBQUM7SUFFM0MsQ0FBQzs7OztJQUVELFVBQVU7UUFDUixJQUFJLENBQUMsU0FBUyxHQUFHLEtBQUssQ0FBQztRQUN2QixJQUFJLENBQUMsV0FBVyxHQUFHLElBQUksQ0FBQyxjQUFjLEVBQUUsQ0FBQztJQUUzQyxDQUFDOzs7OztJQVVNLGNBQWMsQ0FBQyxNQUFXO1FBQy9CLElBQUksQ0FBQyxPQUFPLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBQyxDQUFDO0lBQzVCLENBQUM7Ozs7SUFFRCxjQUFjO1FBQ1osT0FBTyxDQUFFLElBQUksQ0FBQyxTQUFTLElBQUksQ0FBQyxJQUFJLENBQUMsY0FBYyxJQUFJLENBQUMsSUFBSSxDQUFDLFFBQVEsS0FBSyxJQUFJLElBQUksSUFBSSxDQUFDLFFBQVEsS0FBSyxTQUFTLENBQUUsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFDO0lBQzVILENBQUM7Ozs7O0lBRUQscUJBQXFCLENBQUMsS0FBVTtRQUM5QixPQUFPLEdBQUcsQ0FBQTs7UUFFTixJQUFJLENBQUMsY0FBYyxJQUFJLENBQUMsSUFBSSxDQUFDLFFBQVEsS0FBSyxJQUFJLElBQUksSUFBSSxDQUFDLFFBQVEsS0FBSyxTQUFTLENBQUUsQ0FBQyxDQUFDLENBQUMsR0FBRyxDQUFBLGlCQUFpQixDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUEsZUFBZTtRQUMzSCxJQUFJLENBQUMsS0FBSyxDQUFDLFVBQVUsQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDO0tBQ3RDLENBQUM7SUFDSixDQUFDOzs7OztJQUVELHlCQUF5QixDQUFDLEtBQVU7UUFDbEMsT0FBTyxHQUFHLENBQUE7Ozs7UUFJTixJQUFJLENBQUMsS0FBSyxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsS0FBSyxFQUFFLEtBQUssQ0FBQztRQUMzQyxLQUFLLENBQUMsYUFBYSxJQUFLLEtBQUssQ0FBQyxhQUFhLElBQUksSUFBSSxJQUFJLEtBQUssQ0FBQyxhQUFhLEtBQUssUUFBUSxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUEsNkJBQTZCLENBQUMsQ0FBQyxDQUFFLEdBQUcsQ0FBQSxxQkFBc0I7S0FDM0osQ0FBQztJQUNKLENBQUM7Ozs7O0lBRUQsNEJBQTRCLENBQUMsS0FBVTtRQUNuQyxPQUFPLEdBQUcsQ0FBQTs7OztVQUlOLEtBQUssQ0FBQyxXQUFXLENBQUMsQ0FBQyxDQUFDLEdBQUcsQ0FBQSxnQkFBZ0IsS0FBSyxDQUFDLFdBQVcsRUFBRSxDQUFDLENBQUMsQ0FBQyxHQUFHLENBQUEsa0JBQWtCO0tBQ3ZGLENBQUM7SUFDSixDQUFDOzs7WUF4SEYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxTQUFTO2dCQUNuQixveUNBQXVDO2dCQUV2QyxTQUFTLEVBQUUsQ0FBRSxRQUFRLENBQUM7O2FBQ3ZCOzs7O1lBVFEsUUFBUTs7O21CQWNkLEtBQUs7c0JBRUwsS0FBSzswQkFDTCxLQUFLO29CQUNMLEtBQUs7NEJBQ0wsS0FBSzt1QkFDTCxLQUFLO3FCQUNMLEtBQUs7c0JBRUwsTUFBTTs7OztJQVhQLG9DQUFrQjs7SUFFbEIsK0JBQXNCOztJQUV0QixrQ0FBeUI7O0lBQ3pCLHNDQUE0Qjs7SUFDNUIsZ0NBQXVCOztJQUN2Qix3Q0FBK0I7O0lBQy9CLG1DQUEwQjs7SUFDMUIsaUNBQXFCOztJQUVyQixrQ0FBNEM7O0lBRTVDLHlDQUF1Qjs7SUFFdkIsc0NBQW1COztJQUVuQixxQ0FBbUI7O0lBRW5CLHdDQUFzQjs7SUFFdEIsc0NBQW1COztJQUVuQixxQ0FFRTs7SUFFRix3Q0FRRzs7SUFvQ0gsZ0NBTUU7O0lBcUNGLG1DQVdFOzs7OztJQXpGVSxnQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb21wb25lbnQsIE9uSW5pdCwgSW5wdXQsIE91dHB1dCwgRXZlbnRFbWl0dGVyLCBIb3N0QmluZGluZywgU2ltcGxlQ2hhbmdlcyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tICcuLi91dGlscyc7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IHNwYWNlcyB9IGZyb20gJy4uL3ZhcmlhYmxlcyc7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogJ2R4Yy10YWcnLFxyXG4gIHRlbXBsYXRlVXJsOiAnLi9keGMtdGFnLmNvbXBvbmVudC5odG1sJyxcclxuICBzdHlsZVVybHM6IFsnLi9keGMtdGFnLmNvbXBvbmVudC5jc3MnXSxcclxuICBwcm92aWRlcnM6IFsgQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNUYWdDb21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQge1xyXG4gIFxyXG4gIGlzSG92ZXJlZCA9IGZhbHNlO1xyXG4gIFxyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25CZ0NvbG9yOnN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBsaW5rSHJlZjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG5cclxuICBAT3V0cHV0KCkgb25DbGljayA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBpc0NsaWNrRGVmaW5lZCA9IGZhbHNlO1xyXG5cclxuICBzdHlsZUR4Y1RhZzpzdHJpbmc7XHJcblxyXG4gIHRhZ0NvbnRlbnQ6IHN0cmluZztcclxuXHJcbiAgaWNvbkNvbnRhaW5lcjogc3RyaW5nO1xyXG5cclxuICBzaGFkb3dEZXB0aDpzdHJpbmc7XHJcblxyXG4gIHN0eWxlZExpbms6IHN0cmluZyA9IGNzc2BcclxuICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcclxuICBgO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGljb25CZ0NvbG9yOiBcImJsYWNrXCIsXHJcbiAgICBsYWJlbDogZmFsc2UsXHJcbiAgICBsaW5rSHJlZjogbnVsbCxcclxuICAgIGxhYmVsUG9zaXRpb246IFwiYWZ0ZXJcIixcclxuICAgIG1hcmdpbjogbnVsbFxyXG4gIH0pO1xyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7IH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlzQ2xpY2tEZWZpbmVkID0gdGhpcy5vbkNsaWNrLm9ic2VydmVycy5sZW5ndGggPiAwO1xyXG4gICAgdGhpcy5zdHlsZUR4Y1RhZyA9IGAke3RoaXMuc2V0RHhjVGFnRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy50YWdDb250ZW50ID0gYCR7dGhpcy5zZXRUYWdDb250ZW50RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5pY29uQ29udGFpbmVyID0gYCR7dGhpcy5zZXRJY29uQ29udGFpbmVyRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuICB9XHJcbiAgXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG5cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5zdHlsZUR4Y1RhZyA9IGAke3RoaXMuc2V0RHhjVGFnRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy50YWdDb250ZW50ID0gYCR7dGhpcy5zZXRUYWdDb250ZW50RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5pY29uQ29udGFpbmVyID0gYCR7dGhpcy5zZXRJY29uQ29udGFpbmVyRHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5zaGFkb3dEZXB0aCA9IHRoaXMuZ2V0U2hhZG93RGVwdGgoKTtcclxuICB9XHJcblxyXG4gIG1vdXNlRW50ZXIoKXtcclxuICAgIHRoaXMuaXNIb3ZlcmVkID0gdHJ1ZTtcclxuICAgIHRoaXMuc2hhZG93RGVwdGggPSB0aGlzLmdldFNoYWRvd0RlcHRoKCk7XHJcblxyXG4gIH1cclxuXHJcbiAgbW91c2VMZWF2ZSgpe1xyXG4gICAgdGhpcy5pc0hvdmVyZWQgPSBmYWxzZTtcclxuICAgIHRoaXMuc2hhZG93RGVwdGggPSB0aGlzLmdldFNoYWRvd0RlcHRoKCk7XHJcblxyXG4gIH1cclxuXHJcbiAgc2l6ZXMgPSB7XHJcbiAgICBzbWFsbDogXCI0MnB4XCIsXHJcbiAgICBtZWRpdW06IFwiMjQwcHhcIixcclxuICAgIGxhcmdlOiBcIjQ4MHB4XCIsXHJcbiAgICBmaWxsUGFyZW50OiBcIjEwMCVcIixcclxuICAgIGZpdENvbnRlbnQ6IFwidW5zZXRcIlxyXG4gIH07XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIGdldFNoYWRvd0RlcHRoKCk6IHN0cmluZ3tcclxuICAgIHJldHVybiAoIHRoaXMuaXNIb3ZlcmVkICYmICh0aGlzLmlzQ2xpY2tEZWZpbmVkIHx8ICh0aGlzLmxpbmtIcmVmICE9PSBudWxsICYmIHRoaXMubGlua0hyZWYgIT09IHVuZGVmaW5lZCApKSkgPyAnMicgOiAnMSc7XHJcbiAgfVxyXG5cclxuICBzZXREeGNUYWdEeW5hbWljU3R5bGUoaW5wdXQ6IGFueSkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICR7dGhpcy5pc0NsaWNrRGVmaW5lZCB8fCAodGhpcy5saW5rSHJlZiAhPT0gbnVsbCAmJiB0aGlzLmxpbmtIcmVmICE9PSB1bmRlZmluZWQgKSA/IGNzc2BjdXJzb3I6IHBvaW50ZXJgIDogY3NzYGN1cnNvcjogdW5zZXRgfTtcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXQubWFyZ2luKX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgc2V0VGFnQ29udGVudER5bmFtaWNTdHlsZShpbnB1dDogYW55KXtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB3aGl0ZTtcclxuICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0KX07XHJcbiAgICAgICR7IGlucHV0LmxhYmVsUG9zaXRpb24gJiYgIGlucHV0LmxhYmVsUG9zaXRpb24gIT0gbnVsbCAmJiBpbnB1dC5sYWJlbFBvc2l0aW9uID09PSBcImJlZm9yZVwiID8gY3NzYGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZWAgOiAgY3NzYGZsZXgtZGlyZWN0aW9uOiByb3dgIH07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgc2V0SWNvbkNvbnRhaW5lckR5bmFtaWNTdHlsZShpbnB1dDogYW55KXtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICB3aWR0aDogNDhweDtcclxuICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAke2lucHV0Lmljb25CZ0NvbG9yID8gY3NzYGJhY2tncm91bmQ6ICAke2lucHV0Lmljb25CZ0NvbG9yfWAgOiBjc3NgYmFja2dyb3VuZDpibGFja2B9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgdGFnTGFiZWw6IHN0cmluZyA9IGNzc2BcclxuICAgIHBhZGRpbmc6IDBweCAzMHB4O1xyXG4gICAgZm9udC1zaXplOiAxNHB4O1xyXG4gICAgdGV4dC10cmFuc2Zvcm06IHVwcGVyY2FzZTtcclxuICAgIGxldHRlci1zcGFjaW5nOiAxcHg7XHJcbiAgICBjb2xvcjogYmxhY2s7XHJcbiAgICBmbGV4LWdyb3c6IDE7XHJcbiAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XHJcbiAgICB0ZXh0LW92ZXJmbG93OiBlbGxpcHNpcztcclxuICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICB3aGl0ZS1zcGFjZTogbm93cmFwO1xyXG4gIGA7XHJcbn1cclxuIl19