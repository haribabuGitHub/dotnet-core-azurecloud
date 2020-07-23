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
import { responsiveSizes } from "../variables";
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
        this.bottomLinkStyle = css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["\n    text-decoration: none;\n    color: var(--white, white);\n    font-size: 12px;\n  "], ["\n    text-decoration: none;\n    color: var(--white, white);\n    font-size: 12px;\n  "])));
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
        return css(templateObject_7 || (templateObject_7 = tslib_1.__makeTemplateObject(["\n      padding: ", ";\n      font-family: \"Open Sans\", sans-serif;\n      background-color: var(--black, black);\n      ", "\n    "], ["\n      padding: ", ";\n      font-family: \"Open Sans\", sans-serif;\n      background-color: var(--black, black);\n      ", "\n    "])), responsive ? "20px" : "20px 60px 20px 20px", this.utils.getTopMargin(input.margin));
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
        return css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["\n      min-height: 15px;\n      color: #fff;\n      overflow: hidden;\n      ", "\n    "], ["\n      min-height: 15px;\n      color: #fff;\n      overflow: hidden;\n      ", "\n    "])), this.utils.getPaddings(inputs.padding));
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
        return css(templateObject_9 || (templateObject_9 = tslib_1.__makeTemplateObject(["\n      display: flex;\n      justify-content: space-between;\n      flex-direction: ", ";\n      align-items: ", ";\n\n      .copyrightStyle {\n        color: var(--white, white);\n        font-size: 12px;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n      }\n\n      .bottomLinksStyle {\n        padding-top: 6px;\n        border-top: 2px solid var(--yellow, #FFED00);\n        display: inline-flex;\n        flex-wrap: wrap;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n        margin: ", ";\n        .point {\n          margin: 0px 10px;\n          color: white;\n        }\n        a {\n          text-decoration: none;\n          color: var(--white, white);\n          font-size: 12px;\n        }\n      }\n    "], ["\n      display: flex;\n      justify-content: space-between;\n      flex-direction: ", ";\n      align-items: ", ";\n\n      .copyrightStyle {\n        color: var(--white, white);\n        font-size: 12px;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n      }\n\n      .bottomLinksStyle {\n        padding-top: 6px;\n        border-top: 2px solid var(--yellow, #FFED00);\n        display: inline-flex;\n        flex-wrap: wrap;\n        max-width: ", ";\n        width: ", ";\n        text-align: ", ";\n        margin: ", ";\n        .point {\n          margin: 0px 10px;\n          color: white;\n        }\n        a {\n          text-decoration: none;\n          color: var(--white, white);\n          font-size: 12px;\n        }\n      }\n    "])), responsive ? "column" : "row", responsive ? "center" : "flex-end", responsive ? "100%" : "40%", responsive ? "100%" : "40%", responsive ? "center" : "right", responsive ? "100%" : "60%", responsive ? "100%" : "60%", responsive ? "center" : "", responsive ? "40px 0 40px 0" : "");
    };
    DxcFooterComponent.decorators = [
        { type: Component, args: [{
                    selector: "dxc-footer",
                    template: "<div [class]=\"footerContainerStyle\">\r\n    <div [class]=\"footerHeaderStyle\">\r\n      <img class=\"logo\" [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img class=\"logo\" *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n            <div>\r\n              <div [class]=\"socialLinksStyle\" *ngFor=\"let link of socialLinks; index as i\">\r\n                <a\r\n                  [class]=\"socialIconStyle\"\r\n                  [class.spacing]=\"i != 0\"\r\n                  ngClass\r\n                  *ngIf=\"link.logoSrc\"\r\n                  href=\"{{ link.href }}\"\r\n                >\r\n                  <img [class]=\"socialIconImageStyle\" src=\"{{ link.logoSrc }}\" />\r\n                </a>\r\n              </div>\r\n            </div>\r\n    </div>\r\n    <div>\r\n        <div [class]=\"childComponentsStyle\">\r\n            <ng-content></ng-content>\r\n        </div>\r\n        <div [class]=\"footerFooterStyle\">\r\n                <div class=\"bottomLinksStyle\">\r\n                  <span *ngFor=\"let bottomLink of bottomLinks; index as i\">\r\n                    <a *ngIf=\"bottomLink.text\" href=\"{{ bottomLink.href }}\" [class]=\"bottomLinkStyle\">\r\n                      <span>\r\n                        {{ bottomLink.text }}\r\n                      </span>\r\n                      <span *ngIf=\"i != bottomLinksLength\" class=\"point\">\u00B7</span>\r\n                    </a>\r\n                  </span>\r\n                </div>\r\n                <div class=\"copyrightStyle\">\r\n                  {{ copyright }}\r\n                </div>\r\n        </div>\r\n    </div>\r\n    \r\n</div>\r\n",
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
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8, templateObject_9;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZvb3Rlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWZvb3Rlci9keGMtZm9vdGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQ0wsU0FBUyxFQUNULEtBQUssRUFDTCxXQUFXLEVBR1gsWUFBWSxFQUNiLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxjQUFjLENBQUM7QUFFL0M7SUFtRkUsNEJBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBNURuQyxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFdBQVcsRUFBRSxFQUFFO1lBQ2YsV0FBVyxFQUFFLEVBQUU7WUFDZixTQUFTLEVBQUUsRUFBRTtZQUNiLE9BQU8sRUFBRSxJQUFJO1lBQ2IsTUFBTSxFQUFFLElBQUk7WUFDWixPQUFPLEVBQUUsSUFBSTtTQUNkLENBQUMsQ0FBQztRQWdCSCxzQkFBaUIsR0FBVyxHQUFHLDBJQUFBLCtEQUc5QixLQUFDO1FBQ0YscUJBQWdCLEdBQVcsR0FBRywrSEFBQSxvREFHN0IsS0FBQztRQUVGLG9CQUFlLEdBQVcsR0FBRyw0R0FBQSxpQ0FFNUIsS0FBQztRQUVGLHlCQUFvQixHQUFXLEdBQUcsaUpBQUEsc0VBSWpDLEtBQUM7UUFNRixxQkFBZ0IsR0FBVyxHQUFHLHlMQUFBLDhHQU03QixLQUFDO1FBRUYsb0JBQWUsR0FBVyxHQUFHLG9LQUFBLHlGQUk1QixLQUFDO0lBRW9DLENBQUM7Ozs7O0lBbER2QyxxQ0FBUTs7OztJQURSLFVBQ1Ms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QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2lCQUN0Qjs7OztnQkFSUSxRQUFROzs7NEJBVWQsV0FBVyxTQUFDLE9BQU87OEJBRW5CLEtBQUs7OEJBQ0wsS0FBSzs0QkFFTCxLQUFLO3lCQUNMLEtBQUs7MEJBQ0wsS0FBSzswQkFDTCxLQUFLOzJCQWlCTCxZQUFZLFNBQUMsZUFBZSxFQUFFLENBQUMsUUFBUSxDQUFDOztJQWdKM0MseUJBQUM7Q0FBQSxBQWhMRCxJQWdMQztTQTFLWSxrQkFBa0I7OztJQUM3Qix1Q0FBZ0M7O0lBRWhDLHlDQUE0RDs7SUFDNUQseUNBQXlEOztJQUV6RCx1Q0FBMkI7O0lBQzNCLG9DQUFxQjs7SUFDckIscUNBQXNCOztJQUN0QixxQ0FBeUI7O0lBRXpCLDRDQUF1Qjs7SUFDdkIsd0NBQVc7O0lBQ1gsMENBQWE7O0lBRWIsK0NBQWtCOztJQUVsQiwyQ0FPRzs7SUFjSCxrREFBNkI7O0lBRTdCLCtDQUdFOztJQUNGLDhDQUdFOztJQUVGLDZDQUVFOztJQUVGLGtEQUlFOztJQUVGLGtEQUE2Qjs7SUFFN0IsK0NBQTBCOztJQUUxQiw4Q0FNRTs7SUFFRiw2Q0FJRTs7Ozs7SUFFVSxtQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBIb3N0TGlzdGVuZXJcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyByZXNwb25zaXZlU2l6ZXMgfSBmcm9tIFwiLi4vdmFyaWFibGVzXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZm9vdGVyXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZm9vdGVyLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1mb290ZXIuY29tcG9uZW50LnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNGb290ZXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgQElucHV0KCkgc29jaWFsTGlua3M6IHsgaHJlZj86IHN0cmluZzsgbG9nb1NyYz86IHN0cmluZyB9W107XHJcbiAgQElucHV0KCkgYm90dG9tTGlua3M6IHsgaHJlZj86IHN0cmluZzsgdGV4dD86IHN0cmluZyB9W107XHJcblxyXG4gIEBJbnB1dCgpIGNvcHlyaWdodDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHBhZGRpbmc6IGFueTtcclxuICBASW5wdXQoKSBsb2dvU3JjOiBzdHJpbmc7XHJcblxyXG4gIGRlZmF1bHRJbWdsb2dvOiBzdHJpbmc7XHJcbiAgaW5uZXJXaWR0aDtcclxuICBpc1Jlc3BvbnNpdmU7XHJcblxyXG4gIGJvdHRvbUxpbmtzTGVuZ3RoO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHNvY2lhbExpbmtzOiB7fSxcclxuICAgIGJvdHRvbUxpbmtzOiB7fSxcclxuICAgIGNvcHlyaWdodDogXCJcIixcclxuICAgIGxvZ29TcmM6IG51bGwsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBwYWRkaW5nOiBudWxsXHJcbiAgfSk7XHJcblxyXG4gIEBIb3N0TGlzdGVuZXIoXCJ3aW5kb3c6cmVzaXplXCIsIFtcIiRldmVudFwiXSlcclxuICBvblJlc2l6ZShldmVudCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gZXZlbnQudGFyZ2V0LmlubmVyV2lkdGg7XHJcbiAgICBpZiAodGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQpIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuZm9vdGVyRm9vdGVyU3R5bGUgPSBgJHt0aGlzLnNldEZvb3RlckZvb3RlclN0eWxlKHRoaXMuaXNSZXNwb25zaXZlKX1gO1xyXG4gIH1cclxuXHJcbiAgLy8gU3R5bGluZ1xyXG4gIGZvb3RlckNvbnRhaW5lclN0eWxlOiBzdHJpbmc7XHJcblxyXG4gIGZvb3RlckhlYWRlclN0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xyXG4gIGA7XHJcbiAgc29jaWFsSWNvbnNTdHlsZTogc3RyaW5nID0gY3NzYFxyXG4gICAgZGlzcGxheTogZmxleDtcclxuICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgYDtcclxuXHJcbiAgc29jaWFsSWNvblN0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICBgO1xyXG5cclxuICBzb2NpYWxJY29uSW1hZ2VTdHlsZTogc3RyaW5nID0gY3NzYFxyXG4gICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICBoZWlnaHQ6IDI1cHg7XHJcbiAgICB3aWR0aDogMjVweDtcclxuICBgO1xyXG5cclxuICBjaGlsZENvbXBvbmVudHNTdHlsZTogc3RyaW5nO1xyXG5cclxuICBmb290ZXJGb290ZXJTdHlsZTogc3RyaW5nO1xyXG5cclxuICBzb2NpYWxMaW5rc1N0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgIG1hcmdpbi1sZWZ0OiAxNXB4O1xyXG4gICAgJjpmaXJzdC1jaGlsZCB7XHJcbiAgICAgIG1hcmdpbi1sZWZ0OiAwcHg7XHJcbiAgICB9XHJcbiAgYDtcclxuXHJcbiAgYm90dG9tTGlua1N0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICB0ZXh0LWRlY29yYXRpb246IG5vbmU7XHJcbiAgICBjb2xvcjogdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgIGZvbnQtc2l6ZTogMTJweDtcclxuICBgO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gd2luZG93LmlubmVyV2lkdGg7XHJcbiAgICB0aGlzLmNoaWxkQ29tcG9uZW50c1N0eWxlID0gYCR7dGhpcy5zZXRDaGlsZENvbXBvbmVudHNTdHlsZShcclxuICAgICAgdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKClcclxuICAgICl9YDtcclxuICAgIGlmICh0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCkge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5mb290ZXJDb250YWluZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyQ29udGFpbmVyU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCB0aGlzLmlzUmVzcG9uc2l2ZVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5mb290ZXJGb290ZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyRm9vdGVyU3R5bGUodGhpcy5pc1Jlc3BvbnNpdmUpfWA7XHJcbiAgICB0aGlzLmJvdHRvbUxpbmtzTGVuZ3RoID0gdGhpcy5ib3R0b21MaW5rcy5sZW5ndGggLSAxO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5mb290ZXJDb250YWluZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyQ29udGFpbmVyU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCB0aGlzLmlzUmVzcG9uc2l2ZVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5jaGlsZENvbXBvbmVudHNTdHlsZSA9IGAke3RoaXMuc2V0Q2hpbGRDb21wb25lbnRzU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpXHJcbiAgICApfWA7XHJcbiAgICB0aGlzLmZvb3RlckZvb3RlclN0eWxlID0gYCR7dGhpcy5zZXRGb290ZXJGb290ZXJTdHlsZSh0aGlzLmlzUmVzcG9uc2l2ZSl9YDtcclxuICAgIHRoaXMuYm90dG9tTGlua3NMZW5ndGggPSB0aGlzLmJvdHRvbUxpbmtzLmxlbmd0aCAtIDE7XHJcbiAgfVxyXG5cclxuICBnZXRMb2dvRHhjKCkge1xyXG4gICAgcmV0dXJuIFwiLi4vLi4vYXNzZXRzL2R4Y19sb2dvX3dodC5wbmdcIjtcclxuICB9XHJcblxyXG4gIHNldEZvb3RlckNvbnRhaW5lclN0eWxlKGlucHV0OiBhbnksIHJlc3BvbnNpdmUpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHBhZGRpbmc6ICR7cmVzcG9uc2l2ZSA/IFwiMjBweFwiIDogXCIyMHB4IDYwcHggMjBweCAyMHB4XCJ9O1xyXG4gICAgICBmb250LWZhbWlseTogXCJPcGVuIFNhbnNcIiwgc2Fucy1zZXJpZjtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldFRvcE1hcmdpbihpbnB1dC5tYXJnaW4pfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldENoaWxkQ29tcG9uZW50c1N0eWxlKGlucHV0czogYW55KSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBtaW4taGVpZ2h0OiAxNXB4O1xyXG4gICAgICBjb2xvcjogI2ZmZjtcclxuICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBzZXRGb290ZXJGb290ZXJTdHlsZShyZXNwb25zaXZlKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWJldHdlZW47XHJcbiAgICAgIGZsZXgtZGlyZWN0aW9uOiAke3Jlc3BvbnNpdmUgPyBcImNvbHVtblwiIDogXCJyb3dcIn07XHJcbiAgICAgIGFsaWduLWl0ZW1zOiAke3Jlc3BvbnNpdmUgPyBcImNlbnRlclwiIDogXCJmbGV4LWVuZFwifTtcclxuXHJcbiAgICAgIC5jb3B5cmlnaHRTdHlsZSB7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgZm9udC1zaXplOiAxMnB4O1xyXG4gICAgICAgIG1heC13aWR0aDogJHtyZXNwb25zaXZlID8gXCIxMDAlXCIgOiBcIjQwJVwifTtcclxuICAgICAgICB3aWR0aDogJHtyZXNwb25zaXZlID8gXCIxMDAlXCIgOiBcIjQwJVwifTtcclxuICAgICAgICB0ZXh0LWFsaWduOiAke3Jlc3BvbnNpdmUgPyBcImNlbnRlclwiIDogXCJyaWdodFwifTtcclxuICAgICAgfVxyXG5cclxuICAgICAgLmJvdHRvbUxpbmtzU3R5bGUge1xyXG4gICAgICAgIHBhZGRpbmctdG9wOiA2cHg7XHJcbiAgICAgICAgYm9yZGVyLXRvcDogMnB4IHNvbGlkIHZhcigtLXllbGxvdywgI0ZGRUQwMCk7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgZmxleC13cmFwOiB3cmFwO1xyXG4gICAgICAgIG1heC13aWR0aDogJHtyZXNwb25zaXZlID8gXCIxMDAlXCIgOiBcIjYwJVwifTtcclxuICAgICAgICB3aWR0aDogJHtyZXNwb25zaXZlID8gXCIxMDAlXCIgOiBcIjYwJVwifTtcclxuICAgICAgICB0ZXh0LWFsaWduOiAke3Jlc3BvbnNpdmUgPyBcImNlbnRlclwiIDogXCJcIn07XHJcbiAgICAgICAgbWFyZ2luOiAke3Jlc3BvbnNpdmUgPyBcIjQwcHggMCA0MHB4IDBcIiA6IFwiXCJ9O1xyXG4gICAgICAgIC5wb2ludCB7XHJcbiAgICAgICAgICBtYXJnaW46IDBweCAxMHB4O1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgIH1cclxuICAgICAgICBhIHtcclxuICAgICAgICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgICAgZm9udC1zaXplOiAxMnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19