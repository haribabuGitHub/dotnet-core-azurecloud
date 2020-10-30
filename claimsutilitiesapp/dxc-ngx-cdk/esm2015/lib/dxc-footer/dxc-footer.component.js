/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-footer/dxc-footer.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostBinding, HostListener } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { responsiveSizes } from "../variables";
export class DxcFooterComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.defaultInputs = new BehaviorSubject({
            socialLinks: {},
            bottomLinks: {},
            copyright: "",
            logoSrc: null,
            margin: null,
            padding: null
        });
        this.footerHeaderStyle = css `
    display: flex;
    justify-content: space-between;
  `;
        this.socialIconsStyle = css `
    display: flex;
    align-items: center;
  `;
        this.socialIconStyle = css `
    display: inline-flex;
  `;
        this.socialIconImageStyle = css `
    display: inline-flex;
    height: 25px;
    width: 25px;
  `;
        this.socialLinksStyle = css `
    display: inline-flex;
    margin-left: 15px;
    &:first-child {
      margin-left: 0px;
    }
  `;
        this.bottomLinkStyle = css `
    text-decoration: none;
    color: var(--white, white);
    font-size: 12px;
  `;
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onResize(event) {
        this.innerWidth = event.target.innerWidth;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.footerFooterStyle = `${this.setFooterFooterStyle(this.isResponsive)}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.innerWidth = window.innerWidth;
        this.childComponentsStyle = `${this.setChildComponentsStyle(this.defaultInputs.getValue())}`;
        if (this.innerWidth <= responsiveSizes.tablet) {
            this.isResponsive = true;
        }
        else {
            this.isResponsive = false;
        }
        this.footerContainerStyle = `${this.setFooterContainerStyle(this.defaultInputs.getValue(), this.isResponsive)}`;
        this.footerFooterStyle = `${this.setFooterFooterStyle(this.isResponsive)}`;
        this.bottomLinksLength = this.bottomLinks.length - 1;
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
        this.footerContainerStyle = `${this.setFooterContainerStyle(this.defaultInputs.getValue(), this.isResponsive)}`;
        this.childComponentsStyle = `${this.setChildComponentsStyle(this.defaultInputs.getValue())}`;
        this.footerFooterStyle = `${this.setFooterFooterStyle(this.isResponsive)}`;
        this.bottomLinksLength = this.bottomLinks.length - 1;
    }
    /**
     * @return {?}
     */
    getLogoDxc() {
        return "../../assets/dxc_logo_wht.png";
    }
    /**
     * @param {?} input
     * @param {?} responsive
     * @return {?}
     */
    setFooterContainerStyle(input, responsive) {
        return css `
      padding: ${responsive ? "20px" : "20px 60px 20px 20px"};
      font-family: "Open Sans", sans-serif;
      background-color: var(--black, black);
      ${this.utils.getTopMargin(input.margin)}
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    setChildComponentsStyle(inputs) {
        return css `
      min-height: 15px;
      color: #fff;
      overflow: hidden;
      ${this.utils.getPaddings(inputs.padding)}
    `;
    }
    /**
     * @param {?} responsive
     * @return {?}
     */
    setFooterFooterStyle(responsive) {
        return css `
      display: flex;
      justify-content: space-between;
      flex-direction: ${responsive ? "column" : "row"};
      align-items: ${responsive ? "center" : "flex-end"};

      .copyrightStyle {
        color: var(--white, white);
        font-size: 12px;
        max-width: ${responsive ? "100%" : "40%"};
        width: ${responsive ? "100%" : "40%"};
        text-align: ${responsive ? "center" : "right"};
      }

      .bottomLinksStyle {
        padding-top: 6px;
        border-top: 2px solid var(--yellow, #FFED00);
        display: inline-flex;
        flex-wrap: wrap;
        max-width: ${responsive ? "100%" : "60%"};
        width: ${responsive ? "100%" : "60%"};
        text-align: ${responsive ? "center" : ""};
        margin: ${responsive ? "40px 0 40px 0" : ""};
        .point {
          margin: 0px 10px;
          color: white;
        }
        a {
          text-decoration: none;
          color: var(--white, white);
          font-size: 12px;
        }
      }
    `;
    }
}
DxcFooterComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-footer",
                template: "<div [class]=\"footerContainerStyle\">\r\n    <div [class]=\"footerHeaderStyle\">\r\n      <img class=\"logo\" [src]=\"getLogoDxc()\" *ngIf=\"!logoSrc\"/>\r\n      <img class=\"logo\" *ngIf=\"logoSrc\" src=\"{{ logoSrc }}\" />\r\n            <div>\r\n              <div [class]=\"socialLinksStyle\" *ngFor=\"let link of socialLinks; index as i\">\r\n                <a\r\n                  [class]=\"socialIconStyle\"\r\n                  [class.spacing]=\"i != 0\"\r\n                  ngClass\r\n                  *ngIf=\"link.logoSrc\"\r\n                  href=\"{{ link.href }}\"\r\n                >\r\n                  <img [class]=\"socialIconImageStyle\" src=\"{{ link.logoSrc }}\" />\r\n                </a>\r\n              </div>\r\n            </div>\r\n    </div>\r\n    <div>\r\n        <div [class]=\"childComponentsStyle\">\r\n            <ng-content></ng-content>\r\n        </div>\r\n        <div [class]=\"footerFooterStyle\">\r\n                <div class=\"bottomLinksStyle\">\r\n                  <span *ngFor=\"let bottomLink of bottomLinks; index as i\">\r\n                    <a *ngIf=\"bottomLink.text\" href=\"{{ bottomLink.href }}\" [class]=\"bottomLinkStyle\">\r\n                      <span>\r\n                        {{ bottomLink.text }}\r\n                      </span>\r\n                      <span *ngIf=\"i != bottomLinksLength\" class=\"point\">\u00B7</span>\r\n                    </a>\r\n                  </span>\r\n                </div>\r\n                <div class=\"copyrightStyle\">\r\n                  {{ copyright }}\r\n                </div>\r\n        </div>\r\n    </div>\r\n    \r\n</div>\r\n",
                providers: [CssUtils],
                styles: [".defaultImgLogo{content:url(../../assets/dxc_logo_wht.png)}.logo{height:34px;width:auto}"]
            }] }
];
/** @nocollapse */
DxcFooterComponent.ctorParameters = () => [
    { type: CssUtils }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZvb3Rlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtZm9vdGVyL2R4Yy1mb290ZXIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUdYLFlBQVksRUFDYixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sY0FBYyxDQUFDO0FBUS9DLE1BQU0sT0FBTyxrQkFBa0I7Ozs7SUE2RTdCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBNURuQyxrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFdBQVcsRUFBRSxFQUFFO1lBQ2YsV0FBVyxFQUFFLEVBQUU7WUFDZixTQUFTLEVBQUUsRUFBRTtZQUNiLE9BQU8sRUFBRSxJQUFJO1lBQ2IsTUFBTSxFQUFFLElBQUk7WUFDWixPQUFPLEVBQUUsSUFBSTtTQUNkLENBQUMsQ0FBQztRQWdCSCxzQkFBaUIsR0FBVyxHQUFHLENBQUE7OztHQUc5QixDQUFDO1FBQ0YscUJBQWdCLEdBQVcsR0FBRyxDQUFBOzs7R0FHN0IsQ0FBQztRQUVGLG9CQUFlLEdBQVcsR0FBRyxDQUFBOztHQUU1QixDQUFDO1FBRUYseUJBQW9CLEdBQVcsR0FBRyxDQUFBOzs7O0dBSWpDLENBQUM7UUFNRixxQkFBZ0IsR0FBVyxHQUFHLENBQUE7Ozs7OztHQU03QixDQUFDO1FBRUYsb0JBQWUsR0FBVyxHQUFHLENBQUE7Ozs7R0FJNUIsQ0FBQztJQUVvQyxDQUFDOzs7OztJQWxEdkMsUUFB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LEtBQUs7dUJBaUJMLFlBQVksU0FBQyxlQUFlLEVBQUUsQ0FBQyxRQUFRLENBQUM7Ozs7SUF6QnpDLHVDQUFnQzs7SUFFaEMseUNBQTREOztJQUM1RCx5Q0FBeUQ7O0lBRXpELHVDQUEyQjs7SUFDM0Isb0NBQXFCOztJQUNyQixxQ0FBc0I7O0lBQ3RCLHFDQUF5Qjs7SUFFekIsNENBQXVCOztJQUN2Qix3Q0FBVzs7SUFDWCwwQ0FBYTs7SUFFYiwrQ0FBa0I7O0lBRWxCLDJDQU9HOztJQWNILGtEQUE2Qjs7SUFFN0IsK0NBR0U7O0lBQ0YsOENBR0U7O0lBRUYsNkNBRUU7O0lBRUYsa0RBSUU7O0lBRUYsa0RBQTZCOztJQUU3QiwrQ0FBMEI7O0lBRTFCLDhDQU1FOztJQUVGLDZDQUlFOzs7OztJQUVVLG1DQUF1QiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIE9uQ2hhbmdlcyxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIEhvc3RMaXN0ZW5lclxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IHJlc3BvbnNpdmVTaXplcyB9IGZyb20gXCIuLi92YXJpYWJsZXNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1mb290ZXJcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1mb290ZXIuY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcIi4vZHhjLWZvb3Rlci5jb21wb25lbnQuc2Nzc1wiXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0Zvb3RlckNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG5cclxuICBASW5wdXQoKSBzb2NpYWxMaW5rczogeyBocmVmPzogc3RyaW5nOyBsb2dvU3JjPzogc3RyaW5nIH1bXTtcclxuICBASW5wdXQoKSBib3R0b21MaW5rczogeyBocmVmPzogc3RyaW5nOyB0ZXh0Pzogc3RyaW5nIH1bXTtcclxuXHJcbiAgQElucHV0KCkgY29weXJpZ2h0OiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcGFkZGluZzogYW55O1xyXG4gIEBJbnB1dCgpIGxvZ29TcmM6IHN0cmluZztcclxuXHJcbiAgZGVmYXVsdEltZ2xvZ286IHN0cmluZztcclxuICBpbm5lcldpZHRoO1xyXG4gIGlzUmVzcG9uc2l2ZTtcclxuXHJcbiAgYm90dG9tTGlua3NMZW5ndGg7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgc29jaWFsTGlua3M6IHt9LFxyXG4gICAgYm90dG9tTGlua3M6IHt9LFxyXG4gICAgY29weXJpZ2h0OiBcIlwiLFxyXG4gICAgbG9nb1NyYzogbnVsbCxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHBhZGRpbmc6IG51bGxcclxuICB9KTtcclxuXHJcbiAgQEhvc3RMaXN0ZW5lcihcIndpbmRvdzpyZXNpemVcIiwgW1wiJGV2ZW50XCJdKVxyXG4gIG9uUmVzaXplKGV2ZW50KSB7XHJcbiAgICB0aGlzLmlubmVyV2lkdGggPSBldmVudC50YXJnZXQuaW5uZXJXaWR0aDtcclxuICAgIGlmICh0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCkge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5mb290ZXJGb290ZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyRm9vdGVyU3R5bGUodGhpcy5pc1Jlc3BvbnNpdmUpfWA7XHJcbiAgfVxyXG5cclxuICAvLyBTdHlsaW5nXHJcbiAgZm9vdGVyQ29udGFpbmVyU3R5bGU6IHN0cmluZztcclxuXHJcbiAgZm9vdGVySGVhZGVyU3R5bGU6IHN0cmluZyA9IGNzc2BcclxuICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWJldHdlZW47XHJcbiAgYDtcclxuICBzb2NpYWxJY29uc1N0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICBgO1xyXG5cclxuICBzb2NpYWxJY29uU3R5bGU6IHN0cmluZyA9IGNzc2BcclxuICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gIGA7XHJcblxyXG4gIHNvY2lhbEljb25JbWFnZVN0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgIGhlaWdodDogMjVweDtcclxuICAgIHdpZHRoOiAyNXB4O1xyXG4gIGA7XHJcblxyXG4gIGNoaWxkQ29tcG9uZW50c1N0eWxlOiBzdHJpbmc7XHJcblxyXG4gIGZvb3RlckZvb3RlclN0eWxlOiBzdHJpbmc7XHJcblxyXG4gIHNvY2lhbExpbmtzU3R5bGU6IHN0cmluZyA9IGNzc2BcclxuICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgbWFyZ2luLWxlZnQ6IDE1cHg7XHJcbiAgICAmOmZpcnN0LWNoaWxkIHtcclxuICAgICAgbWFyZ2luLWxlZnQ6IDBweDtcclxuICAgIH1cclxuICBgO1xyXG5cclxuICBib3R0b21MaW5rU3R5bGU6IHN0cmluZyA9IGNzc2BcclxuICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcclxuICAgIGNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgZm9udC1zaXplOiAxMnB4O1xyXG4gIGA7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmlubmVyV2lkdGggPSB3aW5kb3cuaW5uZXJXaWR0aDtcclxuICAgIHRoaXMuY2hpbGRDb21wb25lbnRzU3R5bGUgPSBgJHt0aGlzLnNldENoaWxkQ29tcG9uZW50c1N0eWxlKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKX1gO1xyXG4gICAgaWYgKHRoaXMuaW5uZXJXaWR0aCA8PSByZXNwb25zaXZlU2l6ZXMudGFibGV0KSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNSZXNwb25zaXZlID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgICB0aGlzLmZvb3RlckNvbnRhaW5lclN0eWxlID0gYCR7dGhpcy5zZXRGb290ZXJDb250YWluZXJTdHlsZShcclxuICAgICAgdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIHRoaXMuaXNSZXNwb25zaXZlXHJcbiAgICApfWA7XHJcbiAgICB0aGlzLmZvb3RlckZvb3RlclN0eWxlID0gYCR7dGhpcy5zZXRGb290ZXJGb290ZXJTdHlsZSh0aGlzLmlzUmVzcG9uc2l2ZSl9YDtcclxuICAgIHRoaXMuYm90dG9tTGlua3NMZW5ndGggPSB0aGlzLmJvdHRvbUxpbmtzLmxlbmd0aCAtIDE7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmZvb3RlckNvbnRhaW5lclN0eWxlID0gYCR7dGhpcy5zZXRGb290ZXJDb250YWluZXJTdHlsZShcclxuICAgICAgdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIHRoaXMuaXNSZXNwb25zaXZlXHJcbiAgICApfWA7XHJcbiAgICB0aGlzLmNoaWxkQ29tcG9uZW50c1N0eWxlID0gYCR7dGhpcy5zZXRDaGlsZENvbXBvbmVudHNTdHlsZShcclxuICAgICAgdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKClcclxuICAgICl9YDtcclxuICAgIHRoaXMuZm9vdGVyRm9vdGVyU3R5bGUgPSBgJHt0aGlzLnNldEZvb3RlckZvb3RlclN0eWxlKHRoaXMuaXNSZXNwb25zaXZlKX1gO1xyXG4gICAgdGhpcy5ib3R0b21MaW5rc0xlbmd0aCA9IHRoaXMuYm90dG9tTGlua3MubGVuZ3RoIC0gMTtcclxuICB9XHJcblxyXG4gIGdldExvZ29EeGMoKSB7XHJcbiAgICByZXR1cm4gXCIuLi8uLi9hc3NldHMvZHhjX2xvZ29fd2h0LnBuZ1wiO1xyXG4gIH1cclxuXHJcbiAgc2V0Rm9vdGVyQ29udGFpbmVyU3R5bGUoaW5wdXQ6IGFueSwgcmVzcG9uc2l2ZSkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgcGFkZGluZzogJHtyZXNwb25zaXZlID8gXCIyMHB4XCIgOiBcIjIwcHggNjBweCAyMHB4IDIwcHhcIn07XHJcbiAgICAgIGZvbnQtZmFtaWx5OiBcIk9wZW4gU2Fuc1wiLCBzYW5zLXNlcmlmO1xyXG4gICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1ibGFjaywgYmxhY2spO1xyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0VG9wTWFyZ2luKGlucHV0Lm1hcmdpbil9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgc2V0Q2hpbGRDb21wb25lbnRzU3R5bGUoaW5wdXRzOiBhbnkpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIG1pbi1oZWlnaHQ6IDE1cHg7XHJcbiAgICAgIGNvbG9yOiAjZmZmO1xyXG4gICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0UGFkZGluZ3MoaW5wdXRzLnBhZGRpbmcpfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldEZvb3RlckZvb3RlclN0eWxlKHJlc3BvbnNpdmUpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcclxuICAgICAgZmxleC1kaXJlY3Rpb246ICR7cmVzcG9uc2l2ZSA/IFwiY29sdW1uXCIgOiBcInJvd1wifTtcclxuICAgICAgYWxpZ24taXRlbXM6ICR7cmVzcG9uc2l2ZSA/IFwiY2VudGVyXCIgOiBcImZsZXgtZW5kXCJ9O1xyXG5cclxuICAgICAgLmNvcHlyaWdodFN0eWxlIHtcclxuICAgICAgICBjb2xvcjogdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgICAgICBmb250LXNpemU6IDEycHg7XHJcbiAgICAgICAgbWF4LXdpZHRoOiAke3Jlc3BvbnNpdmUgPyBcIjEwMCVcIiA6IFwiNDAlXCJ9O1xyXG4gICAgICAgIHdpZHRoOiAke3Jlc3BvbnNpdmUgPyBcIjEwMCVcIiA6IFwiNDAlXCJ9O1xyXG4gICAgICAgIHRleHQtYWxpZ246ICR7cmVzcG9uc2l2ZSA/IFwiY2VudGVyXCIgOiBcInJpZ2h0XCJ9O1xyXG4gICAgICB9XHJcblxyXG4gICAgICAuYm90dG9tTGlua3NTdHlsZSB7XHJcbiAgICAgICAgcGFkZGluZy10b3A6IDZweDtcclxuICAgICAgICBib3JkZXItdG9wOiAycHggc29saWQgdmFyKC0teWVsbG93LCAjRkZFRDAwKTtcclxuICAgICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgICBmbGV4LXdyYXA6IHdyYXA7XHJcbiAgICAgICAgbWF4LXdpZHRoOiAke3Jlc3BvbnNpdmUgPyBcIjEwMCVcIiA6IFwiNjAlXCJ9O1xyXG4gICAgICAgIHdpZHRoOiAke3Jlc3BvbnNpdmUgPyBcIjEwMCVcIiA6IFwiNjAlXCJ9O1xyXG4gICAgICAgIHRleHQtYWxpZ246ICR7cmVzcG9uc2l2ZSA/IFwiY2VudGVyXCIgOiBcIlwifTtcclxuICAgICAgICBtYXJnaW46ICR7cmVzcG9uc2l2ZSA/IFwiNDBweCAwIDQwcHggMFwiIDogXCJcIn07XHJcbiAgICAgICAgLnBvaW50IHtcclxuICAgICAgICAgIG1hcmdpbjogMHB4IDEwcHg7XHJcbiAgICAgICAgICBjb2xvcjogd2hpdGU7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGEge1xyXG4gICAgICAgICAgdGV4dC1kZWNvcmF0aW9uOiBub25lO1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgICBmb250LXNpemU6IDEycHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=