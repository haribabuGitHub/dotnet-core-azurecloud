/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-footer/dxc-footer.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Component, Input, HostBinding, HostListener } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { responsiveSizes } from "../variables.js";
var DxcFooterComponent = /** @class */ (function () {
    function DxcFooterComponent(utils) {
        this.utils = utils;
        this.defaultInputs = new BehaviorSubject({
            socialLinks: {},
            bottomLinks: {},
            copyright: "",
            logoSrc: null,
            margin: null,
            padding: null
        });
        this.footerHeaderStyle = css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n    display: flex;\n    justify-content: space-between;\n  "], ["\n    display: flex;\n    justify-content: space-between;\n  "])));
        this.socialIconsStyle = css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n    display: flex;\n    align-items: center;\n  "], ["\n    display: flex;\n    align-items: center;\n  "])));
        this.socialIconStyle = css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n    display: inline-flex;\n  "], ["\n    display: inline-flex;\n  "])));
        this.socialIconImageStyle = css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n    display: inline-flex;\n    height: 25px;\n    width: 25px;\n  "], ["\n    display: inline-flex;\n    height: 25px;\n    width: 25px;\n  "])));
        this.socialLinksStyle = css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n    display: inline-flex;\n    margin-left: 15px;\n    &:first-child {\n      margin-left: 0px;\n    }\n  "], ["\n    display: inline-flex;\n    margin-left: 15px;\n    &:first-child {\n      margin-left: 0px;\n    }\n  "])));
        this.bottomLinkStyle = css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["\n    text-decoration: none;\n    color: var(--white);\n    font-size: 12px;\n  "], ["\n    text-decoration: none;\n    color: var(--white);\n    font-size: 12px;\n  "])));
    }
    /**
     * @param {?} event
     * @return {?}
     */
    DxcFooterComponent.prototype.onResize = /**
     * @param {?} event
     * @return {?}
     */
    function (event) {
        this.innerWidth = event.target.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.footerFooterStyle = "" + this.setFooterFooterStyle(this.isResponsive);
    };
    /**
     * @return {?}
     */
    DxcFooterComponent.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.innerWidth = window.innerWidth;
        this.childComponentsStyle = "" + this.setChildComponentsStyle(this.defaultInputs.getValue());
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.footerContainerStyle = "" + this.setFooterContainerStyle(this.defaultInputs.getValue(), this.isResponsive);
        this.footerFooterStyle = "" + this.setFooterFooterStyle(this.isResponsive);
        this.bottomLinksLength = this.bottomLinks.length - 1;
    };
    /**
     * @param {?} changes
     * @return {?}
     */
    DxcFooterComponent.prototype.ngOnChanges = /**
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
        this.footerContainerStyle = "" + this.setFooterContainerStyle(this.defaultInputs.getValue(), this.isResponsive);
        this.childComponentsStyle = "" + this.setChildComponentsStyle(this.defaultInputs.getValue());
        this.footerFooterStyle = "" + this.setFooterFooterStyle(this.isResponsive);
        this.bottomLinksLength = this.bottomLinks.length - 1;
    };
    /**
     * @return {?}
     */
    DxcFooterComponent.prototype.getLogoDxc = /**
     * @return {?}
     */
    function () {
        return "../../assets/dxc_logo_wht.png";
    };
    /**
     * @param {?} input
     * @param {?} responsive
     * @return {?}
     */
    DxcFooterComponent.prototype.setFooterContainerStyle = /**
     * @param {?} input
     * @param {?} responsive
     * @return {?}
     */
    function (input, responsive) {
        return css(templateObject_7 || (templateObject_7 = tslib_1.__makeTemplateObject(["\n      padding: ", ";\n      font-family: \"Open Sans\", sans-serif;\n      background-color: var(--black);\n      ", "\n    "], ["\n      padding: ", ";\n      font-family: \"Open Sans\", sans-serif;\n      background-color: var(--black);\n      ", "\n    "])), responsive ? "20px" : "20px 60px 20px 20px", this.utils.getTopMargin(input.margin));
    };
    /**
     * @return {?}
     */
    DxcFooterComponent.prototype.setFooterHeaderStyle = /**
     * @return {?}
     */
    function () {
        return css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["\n      display: flex;\n      justify-content: space-between;\n    "], ["\n      display: flex;\n      justify-content: space-between;\n    "])));
    };
    /**
     * @param {?} inputs
     * @return {?}
     */
    DxcFooterComponent.prototype.setChildComponentsStyle = /**
     * @param {?} inputs
     * @return {?}
     */
    function (inputs) {
        return css(templateObject_9 || (templateObject_9 = tslib_1.__makeTemplateObject(["\n      min-height: 15px;\n      color: #fff;\n      overflow: hidden;\n      ", "\n    "], ["\n      min-height: 15px;\n      color: #fff;\n      overflow: hidden;\n      ", "\n    "])), this.utils.getPaddings(inputs.padding));
    };
    /**
     * @param {?} responsive
     * @return {?}
     */
    DxcFooterComponent.prototype.setFooterFooterStyle = /**
     * @param {?} responsive
     * @return {?}
     */
    function (responsive) {
        return css(templateObject_10 || (templateObject_10 = tslib_1.__makeTemplateObject(["\n      display: flex;\n      justify-content: space-between;\n      flex-direction: ", ";\n      align-items: ", ";\n\n      .copyrightStyle {\n        color: var(--white);\n        font-size: 12px;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n      }\n\n      .bottomLinksStyle {\n        padding-top: 6px;\n        border-top: 2px solid var(--yellow);\n        display: inline-flex;\n        flex-wrap: wrap;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n        margin: ", ";\n        .point {\n          margin: 0px 10px;\n          color: white;\n        }\n        a {\n          text-decoration: none;\n          color: var(--white);\n          font-size: 12px;\n        }\n      }\n    "], ["\n      display: flex;\n      justify-content: space-between;\n      flex-direction: ", ";\n      align-items: ", ";\n\n      .copyrightStyle {\n        color: var(--white);\n        font-size: 12px;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n      }\n\n      .bottomLinksStyle {\n        padding-top: 6px;\n        border-top: 2px solid var(--yellow);\n        display: inline-flex;\n        flex-wrap: wrap;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n        margin: ", ";\n        .point {\n          margin: 0px 10px;\n          color: white;\n        }\n        a {\n          text-decoration: none;\n          color: var(--white);\n          font-size: 12px;\n        }\n      }\n    "])), responsive ? "column" : "row", responsive ? "center" : "flex-end", responsive ? "100%" : "40%", responsive ? "100%" : "40%", responsive ? "center" : "right", responsive ? "100%" : "60%", responsive ? "100%" : "60%", responsive ? "center" : "", responsive ? "40px 0 40px 0" : "");
    };
    DxcFooterComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-footer",
                    template: "<div theme [class]=\"footerContainerStyle\">\r\n    <div [class]=\"footerHeaderStyle\">\r\n      <img class=\"logo\" [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img class=\"logo\" *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n            <div>\r\n              <div [class]=\"socialLinksStyle\" *ngFor=\"let link of socialLinks; index as i\">\r\n                <a\r\n                  [class]=\"socialIconStyle\"\r\n                  [class.spacing]=\"i != 0\"\r\n                  ngClass\r\n                  *ngIf=\"link.logoSrc\"\r\n                  href=\"{{ link.href }}\"\r\n                >\r\n                  <img [class]=\"socialIconImageStyle\" src=\"{{ link.logoSrc }}\" />\r\n                </a>\r\n              </div>\r\n            </div>\r\n    </div>\r\n    <div>\r\n        <div [class]=\"childComponentsStyle\">\r\n            <ng-content></ng-content>\r\n        </div>\r\n        <div [class]=\"footerFooterStyle\">\r\n                <div class=\"bottomLinksStyle\">\r\n                  <span *ngFor=\"let bottomLink of bottomLinks; index as i\">\r\n                    <a *ngIf=\"bottomLink.text\" href=\"{{ bottomLink.href }}\" [class]=\"bottomLinkStyle\">\r\n                      <span>\r\n                        {{ bottomLink.text }}\r\n                      </span>\r\n                      <span *ngIf=\"i != bottomLinksLength\" class=\"point\">\u00B7</span>\r\n                    </a>\r\n                  </span>\r\n                </div>\r\n                <div class=\"copyrightStyle\">\r\n                  {{ copyright }}\r\n                </div>\r\n        </div>\r\n    </div>\r\n    \r\n</div>\r\n",
                    providers: [CssUtils],
                    styles: [".defaultImgLogo{content:url(../assets/dxc_logo_wht.png)}.logo{height:34px;width:auto}"]
                }] }
    ];
    /** @nocollapse */
    DxcFooterComponent.ctorParameters = function () { return [
        { type: CssUtils }
    ]; };
    DxcFooterComponent.propDecorators = {
        className: [{ type: HostBinding, args: ["class",] }],
        socialLinks: [{ type: Input }],
        bottomLinks: [{ type: Input }],
        copyright: [{ type: Input }],
        margin: [{ type: Input }],
        padding: [{ type: Input }],
        logoSrc: [{ type: Input }],
        onResize: [{ type: HostListener, args: ["window:resize", ["$event"],] }]
    };
    return DxcFooterComponent;
}());
export { DxcFooterComponent };
if (false) {
    /** @type {?} */
    DxcFooterComponent.prototype.className;
    /** @type {?} */
    DxcFooterComponent.prototype.socialLinks;
    /** @type {?} */
    DxcFooterComponent.prototype.bottomLinks;
    /** @type {?} */
    DxcFooterComponent.prototype.copyright;
    /** @type {?} */
    DxcFooterComponent.prototype.margin;
    /** @type {?} */
    DxcFooterComponent.prototype.padding;
    /** @type {?} */
    DxcFooterComponent.prototype.logoSrc;
    /** @type {?} */
    DxcFooterComponent.prototype.defaultImglogo;
    /** @type {?} */
    DxcFooterComponent.prototype.innerWidth;
    /** @type {?} */
    DxcFooterComponent.prototype.isResponsive;
    /** @type {?} */
    DxcFooterComponent.prototype.bottomLinksLength;
    /** @type {?} */
    DxcFooterComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcFooterComponent.prototype.footerContainerStyle;
    /** @type {?} */
    DxcFooterComponent.prototype.footerHeaderStyle;
    /** @type {?} */
    DxcFooterComponent.prototype.socialIconsStyle;
    /** @type {?} */
    DxcFooterComponent.prototype.socialIconStyle;
    /** @type {?} */
    DxcFooterComponent.prototype.socialIconImageStyle;
    /** @type {?} */
    DxcFooterComponent.prototype.childComponentsStyle;
    /** @type {?} */
    DxcFooterComponent.prototype.footerFooterStyle;
    /** @type {?} */
    DxcFooterComponent.prototype.socialLinksStyle;
    /** @type {?} */
    DxcFooterComponent.prototype.bottomLinkStyle;
    /**
     * @type {?}
     * @private
     */
    DxcFooterComponent.prototype.utils;
}
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8, templateObject_9, templateObject_10;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZvb3Rlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWZvb3Rlci9keGMtZm9vdGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxXQUFXLEVBR1gsWUFBWSxFQUNiLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUVsRDtJQW1GRSw0QkFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUE1RG5DLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsV0FBVyxFQUFFLEVBQUU7WUFDZixXQUFXLEVBQUUsRUFBRTtZQUNmLFNBQVMsRUFBRSxFQUFFO1lBQ2IsT0FBTyxFQUFFLElBQUk7WUFDYixNQUFNLEVBQUUsSUFBSTtZQUNaLE9BQU8sRUFBRSxJQUFJO1NBQ2QsQ0FBQyxDQUFDO1FBZ0JILHNCQUFpQixHQUFXLEdBQUcsMElBQUEsK0RBRzlCLEtBQUM7UUFDRixxQkFBZ0IsR0FBVyxHQUFHLCtIQUFBLG9EQUc3QixLQUFDO1FBRUYsb0JBQWUsR0FBVyxHQUFHLDRHQUFBLGlDQUU1QixLQUFDO1FBRUYseUJBQW9CLEdBQVcsR0FBRyxpSkFBQSxzRUFJakMsS0FBQztRQU1GLHFCQUFnQixHQUFXLEdBQUcseUxBQUEsOEdBTTdCLEtBQUM7UUFFRixvQkFBZSxHQUFXLEdBQUcsNkpBQUEsa0ZBSTVCLEtBQUM7SUFFb0MsQ0FBQzs7Ozs7SUFsRHZDLHFDQUFROzs7O0lBRFIsVUFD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Q0osQ0FBQzs7Z0JBdExGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsWUFBWTtvQkFDdEIsb29EQUEwQztvQkFFMUMsU0FBUyxFQUFFLENBQUMsUUFBUSxDQUFDOztpQkFDdEI7Ozs7Z0JBUlEsUUFBUTs7OzRCQVVkLFdBQVcsU0FBQyxPQUFPOzhCQUVuQixLQUFLOzhCQUNMLEtBQUs7NEJBRUwsS0FBSzt5QkFDTCxLQUFLOzBCQUNMLEtBQUs7MEJBQ0wsS0FBSzsyQkFpQkwsWUFBWSxTQUFDLGVBQWUsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7SUF1SjNDLHlCQUFDO0NBQUEsQUF2TEQsSUF1TEM7U0FqTFksa0JBQWtCOzs7SUFDN0IsdUNBQWdDOztJQUVoQyx5Q0FBNEQ7O0lBQzVELHlDQUF5RDs7SUFFekQsdUNBQTJCOztJQUMzQixvQ0FBcUI7O0lBQ3JCLHFDQUFzQjs7SUFDdEIscUNBQXlCOztJQUV6Qiw0Q0FBdUI7O0lBQ3ZCLHdDQUFXOztJQUNYLDBDQUFhOztJQUViLCtDQUFrQjs7SUFFbEIsMkNBT0c7O0lBY0gsa0RBQTZCOztJQUU3QiwrQ0FHRTs7SUFDRiw4Q0FHRTs7SUFFRiw2Q0FFRTs7SUFFRixrREFJRTs7SUFFRixrREFBNkI7O0lBRTdCLCtDQUEwQjs7SUFFMUIsOENBTUU7O0lBRUYsNkNBSUU7Ozs7O0lBRVUsbUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgSG9zdExpc3RlbmVyXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgcmVzcG9uc2l2ZVNpemVzIH0gZnJvbSBcIi4uL3ZhcmlhYmxlcy5qc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWZvb3RlclwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWZvb3Rlci5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtZm9vdGVyLmNvbXBvbmVudC5zY3NzXCJdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjRm9vdGVyQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIEBJbnB1dCgpIHNvY2lhbExpbmtzOiB7IGhyZWY/OiBzdHJpbmc7IGxvZ29TcmM/OiBzdHJpbmcgfVtdO1xyXG4gIEBJbnB1dCgpIGJvdHRvbUxpbmtzOiB7IGhyZWY/OiBzdHJpbmc7IHRleHQ/OiBzdHJpbmcgfVtdO1xyXG5cclxuICBASW5wdXQoKSBjb3B5cmlnaHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XHJcbiAgQElucHV0KCkgbG9nb1NyYzogc3RyaW5nO1xyXG5cclxuICBkZWZhdWx0SW1nbG9nbzogc3RyaW5nO1xyXG4gIGlubmVyV2lkdGg7XHJcbiAgaXNSZXNwb25zaXZlO1xyXG5cclxuICBib3R0b21MaW5rc0xlbmd0aDtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBzb2NpYWxMaW5rczoge30sXHJcbiAgICBib3R0b21MaW5rczoge30sXHJcbiAgICBjb3B5cmlnaHQ6IFwiXCIsXHJcbiAgICBsb2dvU3JjOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgcGFkZGluZzogbnVsbFxyXG4gIH0pO1xyXG5cclxuICBASG9zdExpc3RlbmVyKFwid2luZG93OnJlc2l6ZVwiLCBbXCIkZXZlbnRcIl0pXHJcbiAgb25SZXNpemUoZXZlbnQpIHtcclxuICAgIHRoaXMuaW5uZXJXaWR0aCA9IGV2ZW50LnRhcmdldC5pbm5lcldpZHRoO1xyXG4gICAgaWYgKHRoaXMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMudGFibGV0KSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmZvb3RlckZvb3RlclN0eWxlID0gYCR7dGhpcy5zZXRGb290ZXJGb290ZXJTdHlsZSh0aGlzLmlzUmVzcG9uc2l2ZSl9YDtcclxuICB9XHJcblxyXG4gIC8vIFN0eWxpbmdcclxuICBmb290ZXJDb250YWluZXJTdHlsZTogc3RyaW5nO1xyXG5cclxuICBmb290ZXJIZWFkZXJTdHlsZTogc3RyaW5nID0gY3NzYFxyXG4gICAgZGlzcGxheTogZmxleDtcclxuICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICBgO1xyXG4gIHNvY2lhbEljb25zU3R5bGU6IHN0cmluZyA9IGNzc2BcclxuICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gIGA7XHJcblxyXG4gIHNvY2lhbEljb25TdHlsZTogc3RyaW5nID0gY3NzYFxyXG4gICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgYDtcclxuXHJcbiAgc29jaWFsSWNvbkltYWdlU3R5bGU6IHN0cmluZyA9IGNzc2BcclxuICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgaGVpZ2h0OiAyNXB4O1xyXG4gICAgd2lkdGg6IDI1cHg7XHJcbiAgYDtcclxuXHJcbiAgY2hpbGRDb21wb25lbnRzU3R5bGU6IHN0cmluZztcclxuXHJcbiAgZm9vdGVyRm9vdGVyU3R5bGU6IHN0cmluZztcclxuXHJcbiAgc29jaWFsTGlua3NTdHlsZTogc3RyaW5nID0gY3NzYFxyXG4gICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICBtYXJnaW4tbGVmdDogMTVweDtcclxuICAgICY6Zmlyc3QtY2hpbGQge1xyXG4gICAgICBtYXJnaW4tbGVmdDogMHB4O1xyXG4gICAgfVxyXG4gIGA7XHJcblxyXG4gIGJvdHRvbUxpbmtTdHlsZTogc3RyaW5nID0gY3NzYFxyXG4gICAgdGV4dC1kZWNvcmF0aW9uOiBub25lO1xyXG4gICAgY29sb3I6IHZhcigtLXdoaXRlKTtcclxuICAgIGZvbnQtc2l6ZTogMTJweDtcclxuICBgO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gd2luZG93LmlubmVyV2lkdGg7XHJcbiAgICB0aGlzLmNoaWxkQ29tcG9uZW50c1N0eWxlID0gYCR7dGhpcy5zZXRDaGlsZENvbXBvbmVudHNTdHlsZShcclxuICAgICAgdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKClcclxuICAgICl9YDtcclxuICAgIGlmICh0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCkge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5mb290ZXJDb250YWluZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyQ29udGFpbmVyU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCB0aGlzLmlzUmVzcG9uc2l2ZVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5mb290ZXJGb290ZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyRm9vdGVyU3R5bGUodGhpcy5pc1Jlc3BvbnNpdmUpfWA7XHJcbiAgICB0aGlzLmJvdHRvbUxpbmtzTGVuZ3RoID0gdGhpcy5ib3R0b21MaW5rcy5sZW5ndGggLSAxO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5mb290ZXJDb250YWluZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyQ29udGFpbmVyU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCB0aGlzLmlzUmVzcG9uc2l2ZVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5jaGlsZENvbXBvbmVudHNTdHlsZSA9IGAke3RoaXMuc2V0Q2hpbGRDb21wb25lbnRzU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpXHJcbiAgICApfWA7XHJcbiAgICB0aGlzLmZvb3RlckZvb3RlclN0eWxlID0gYCR7dGhpcy5zZXRGb290ZXJGb290ZXJTdHlsZSh0aGlzLmlzUmVzcG9uc2l2ZSl9YDtcclxuICAgIHRoaXMuYm90dG9tTGlua3NMZW5ndGggPSB0aGlzLmJvdHRvbUxpbmtzLmxlbmd0aCAtIDE7XHJcbiAgfVxyXG5cclxuICBnZXRMb2dvRHhjKCkge1xyXG4gICAgcmV0dXJuIFwiLi4vLi4vYXNzZXRzL2R4Y19sb2dvX3dodC5wbmdcIjtcclxuICB9XHJcblxyXG4gIHNldEZvb3RlckNvbnRhaW5lclN0eWxlKGlucHV0OiBhbnksIHJlc3BvbnNpdmUpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHBhZGRpbmc6ICR7cmVzcG9uc2l2ZSA/IFwiMjBweFwiIDogXCIyMHB4IDYwcHggMjBweCAyMHB4XCJ9O1xyXG4gICAgICBmb250LWZhbWlseTogXCJPcGVuIFNhbnNcIiwgc2Fucy1zZXJpZjtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2spO1xyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0VG9wTWFyZ2luKGlucHV0Lm1hcmdpbil9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgc2V0Rm9vdGVySGVhZGVyU3R5bGUoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWJldHdlZW47XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgc2V0Q2hpbGRDb21wb25lbnRzU3R5bGUoaW5wdXRzOiBhbnkpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIG1pbi1oZWlnaHQ6IDE1cHg7XHJcbiAgICAgIGNvbG9yOiAjZmZmO1xyXG4gICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldEZvb3RlckZvb3RlclN0eWxlKHJlc3BvbnNpdmUpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICAgICAgZmxleC1kaXJlY3Rpb246ICR7cmVzcG9uc2l2ZSA/IFwiY29sdW1uXCIgOiBcInJvd1wifTtcclxuICAgICAgYWxpZ24taXRlbXM6ICR7cmVzcG9uc2l2ZSA/IFwiY2VudGVyXCIgOiBcImZsZXgtZW5kXCJ9O1xyXG5cclxuICAgICAgLmNvcHlyaWdodFN0eWxlIHtcclxuICAgICAgICBjb2xvcjogdmFyKC0td2hpdGUpO1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTJweDtcclxuICAgICAgICBtYXgtd2lkdGg6ICR7cmVzcG9uc2l2ZSA/IFwiMTAwJVwiIDogXCI0MCVcIn07XHJcbiAgICAgICAgd2lkdGg6ICR7cmVzcG9uc2l2ZSA/IFwiMTAwJVwiIDogXCI0MCVcIn07XHJcbiAgICAgICAgdGV4dC1hbGlnbjogJHtyZXNwb25zaXZlID8gXCJjZW50ZXJcIiA6IFwicmlnaHRcIn07XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5ib3R0b21MaW5rc1N0eWxlIHtcclxuICAgICAgICBwYWRkaW5nLXRvcDogNnB4O1xyXG4gICAgICAgIGJvcmRlci10b3A6IDJweCBzb2xpZCB2YXIoLS15ZWxsb3cpO1xyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIGZsZXgtd3JhcDogd3JhcDtcclxuICAgICAgICBtYXgtd2lkdGg6ICR7cmVzcG9uc2l2ZSA/IFwiMTAwJVwiIDogXCI2MCVcIn07XHJcbiAgICAgICAgd2lkdGg6ICR7cmVzcG9uc2l2ZSA/IFwiMTAwJVwiIDogXCI2MCVcIn07XHJcbiAgICAgICAgdGV4dC1hbGlnbjogJHtyZXNwb25zaXZlID8gXCJjZW50ZXJcIiA6IFwiXCJ9O1xyXG4gICAgICAgIG1hcmdpbjogJHtyZXNwb25zaXZlID8gXCI0MHB4IDAgNDBweCAwXCIgOiBcIlwifTtcclxuICAgICAgICAucG9pbnQge1xyXG4gICAgICAgICAgbWFyZ2luOiAwcHggMTBweDtcclxuICAgICAgICAgIGNvbG9yOiB3aGl0ZTtcclxuICAgICAgICB9XHJcbiAgICAgICAgYSB7XHJcbiAgICAgICAgICB0ZXh0LWRlY29yYXRpb246IG5vbmU7XHJcbiAgICAgICAgICBjb2xvcjogdmFyKC0td2hpdGUpO1xyXG4gICAgICAgICAgZm9udC1zaXplOiAxMnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19