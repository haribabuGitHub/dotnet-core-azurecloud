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
                styles: [".defaultImgLogo{content:url(../assets/dxc_logo_wht.png)}.logo{height:34px;width:auto}"]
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWZvb3Rlci5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWZvb3Rlci9keGMtZm9vdGVyLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBQ1QsS0FBSyxFQUNMLFdBQVcsRUFHWCxZQUFZLEVBQ2IsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLGNBQWMsQ0FBQztBQVEvQyxNQUFNLE9BQU8sa0JBQWtCOzs7O0lBNkU3QixZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQTVEbkMsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxXQUFXLEVBQUUsRUFBRTtZQUNmLFdBQVcsRUFBRSxFQUFFO1lBQ2YsU0FBUyxFQUFFLEVBQUU7WUFDYixPQUFPLEVBQUUsSUFBSTtZQUNiLE1BQU0sRUFBRSxJQUFJO1lBQ1osT0FBTyxFQUFFLElBQUk7U0FDZCxDQUFDLENBQUM7UUFnQkgsc0JBQWlCLEdBQVcsR0FBRyxDQUFBOzs7R0FHOUIsQ0FBQztRQUNGLHFCQUFnQixHQUFXLEdBQUcsQ0FBQTs7O0dBRzdCLENBQUM7UUFFRixvQkFBZSxHQUFXLEdBQUcsQ0FBQTs7R0FFNUIsQ0FBQztRQUVGLHlCQUFvQixHQUFXLEdBQUcsQ0FBQTs7OztHQUlqQyxDQUFDO1FBTUYscUJBQWdCLEdBQVcsR0FBRyxDQUFBOzs7Ozs7R0FNN0IsQ0FBQztRQUVGLG9CQUFlLEdBQVcsR0FBRyxDQUFBOzs7O0dBSTVCLENBQUM7SUFFb0MsQ0FBQzs7Ozs7SUFsRHZDLFFBQVEsQ0FBQyxLQUFLO1FBQ1osSUFBSSxDQUFDLFVBQVUsR0FBRyxLQUFLLENBQUMsTUFBTSxDQUFDLFVBQVUsQ0FBQztRQUMxQyxJQUFJLElBQUksQ0FBQyxVQUFVLElBQUksZUFBZSxDQUFDLE1BQU0sRUFBRTtZQUM3QyxJQUFJLENBQUMsWUFBWSxHQUFHLElBQUksQ0FBQztTQUMxQjthQUFNO1lBQ0wsSUFBSSxDQUFDLFlBQVksR0FBRyxLQUFLLENBQUM7U0FDM0I7UUFDRCxJQUFJLENBQUMsaUJBQWlCLEdBQUcsR0FBRyxJQUFJLENBQUMsb0JBQW9CLENBQUMsSUFBSSxDQUFDLFlBQVksQ0FBQyxFQUFFLENBQUM7SUFDN0UsQ0FBQzs7OztJQTRDTSxRQUFRO1FBQ2IsSUFBSSxDQUFDLFVBQVUsR0FBRyxNQUFNLENBQUMsVUFBVSxDQUFDO1FBQ3BDLElBQUksQ0FBQyxvQkFBb0IsR0FBRyxHQUFHLElBQUksQ0FBQyx1QkFBdUIsQ0FDekQsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FDOUIsRUFBRSxDQUFDO1FBQ0osSUFBSSxJQUFJLENBQUMsVUFBVSxJQUFJLGVBQWUsQ0FBQyxNQUFNLEVBQUU7WUFDN0MsSUFBSSxDQUFDLFlBQVksR0FBRyxJQUFJLENBQUM7U0FDMUI7YUFBTTtZQUNMLElBQUksQ0FBQyxZQUFZLEdBQUcsS0FBSyxDQUFDO1NBQzNCO1FBQ0QsSUFBSSxDQUFDLG9CQUFvQixHQUFHLEdBQUcsSUFBSSxDQUFDLHVCQUF1QixDQUN6RCxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxFQUFFLElBQUksQ0FBQyxZQUFZLENBQ2pELEVBQUUsQ0FBQztRQUNKLElBQUksQ0FBQyxpQkFBaUIsR0FBRyxHQUFHLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxJQUFJLENBQUMsWUFBWSxDQUFDLEVBQUUsQ0FBQztRQUMzRSxJQUFJLENBQUMsaUJBQWlCLEdBQUcsSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLEdBQUcsQ0FBQyxDQUFDO0lBQ3ZELENBQUM7Ozs7O0lBRU0sV0FBVyxDQUFDLE9BQXNCOztjQUNqQyxNQUFNLEdBQUcsTUFBTSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQyxNQUFNOzs7OztRQUFDLENBQUMsTUFBTSxFQUFFLElBQUksRUFBRSxFQUFFO1lBQzFELE1BQU0sQ0FBQyxJQUFJLENBQUMsR0FBRyxPQUFPLENBQUMsSUFBSSxDQUFDLENBQUMsWUFBWSxDQUFDO1lBQzFDLE9BQU8sTUFBTSxDQUFDO1FBQ2hCLENBQUMsR0FBRSxFQUFFLENBQUM7UUFDTixJQUFJLENBQUMsYUFBYSxDQUFDLElBQUksbUJBQU0sSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsRUFBSyxNQUFNLEVBQUcsQ0FBQztRQUN6RSxJQUFJLENBQUMsb0JBQW9CLEdBQUcsR0FBRyxJQUFJLENBQUMsdUJBQXVCLENBQ3pELElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEVBQUUsSUFBSSxDQUFDLFlBQVksQ0FDakQsRUFBRSxDQUFDO1FBQ0osSUFBSSxDQUFDLG9CQUFvQixHQUFHLEdBQUcsSUFBSSxDQUFDLHVCQUF1QixDQUN6RCxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUM5QixFQUFFLENBQUM7UUFDSixJQUFJLENBQUMsaUJBQWlCLEdBQUcsR0FBRyxJQUFJLENBQUMsb0JBQW9CLENBQUMsSUFBSSxDQUFDLFlBQVksQ0FBQyxFQUFFLENBQUM7UUFDM0UsSUFBSSxDQUFDLGlCQUFpQixHQUFHLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxHQUFHLENBQUMsQ0FBQztJQUN2RCxDQUFDOzs7O0lBRUQsVUFBVTtRQUNSLE9BQU8sK0JBQStCLENBQUM7SUFDekMsQ0FBQzs7Ozs7O0lBRUQsdUJBQXVCLENBQUMsS0FBVSxFQUFFLFVBQVU7UUFDNUMsT0FBTyxHQUFHLENBQUE7aUJBQ0csVUFBVSxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLHFCQUFxQjs7O1FBR3BELElBQUksQ0FBQyxLQUFLLENBQUMsWUFBWSxDQUFDLEtBQUssQ0FBQyxNQUFNLENBQUM7S0FDeEMsQ0FBQztJQUNKLENBQUM7Ozs7O0lBRUQsdUJBQXVCLENBQUMsTUFBVztRQUNqQyxPQUFPLEdBQUcsQ0FBQTs7OztRQUlOLElBQUksQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUM7S0FDekMsQ0FBQztJQUNKLENBQUM7Ozs7O0lBRUQsb0JBQW9CLENBQUMsVUFBVTtRQUM3QixPQUFPLEdBQUcsQ0FBQTs7O3dCQUdVLFVBQVUsQ0FBQyxDQUFDLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxLQUFLO3FCQUNoQyxVQUFVLENBQUMsQ0FBQyxDQUFDLFFBQVEsQ0FBQyxDQUFDLENBQUMsVUFBVTs7Ozs7cUJBS2xDLFVBQVUsQ0FBQyxDQUFDLENBQUMsTUFBTSxDQUFDLENBQUMsQ0FBQyxLQUFLO2lCQUMvQixVQUFVLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxDQUFDLENBQUMsS0FBSztzQkFDdEIsVUFBVSxDQUFDLENBQUMsQ0FBQyxRQUFRLENBQUMsQ0FBQyxDQUFDLE9BQU87Ozs7Ozs7O3FCQVFoQyxVQUFVLENBQUMsQ0FBQyxDQUFDLE1BQU0sQ0FBQyxDQUFDLENBQUMsS0FBSztpQkFDL0IsVUFBVSxDQUFDLENBQUMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxDQUFDLEtBQUs7c0JBQ3RCLFVBQVUsQ0FBQyxDQUFDLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxFQUFFO2tCQUM5QixVQUFVLENBQUMsQ0FBQyxDQUFDLGVBQWUsQ0FBQyxDQUFDLENBQUMsRUFBRTs7Ozs7Ozs7Ozs7S0FXOUMsQ0FBQztJQUNKLENBQUM7OztZQS9LRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLFlBQVk7Z0JBQ3RCLDhuREFBMEM7Z0JBRTFDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7YUFDdEI7Ozs7WUFSUSxRQUFROzs7d0JBVWQsV0FBVyxTQUFDLE9BQU87MEJBRW5CLEtBQUs7MEJBQ0wsS0FBSzt3QkFFTCxLQUFLO3FCQUNMLEtBQUs7c0JBQ0wsS0FBSztzQkFDTCxLQUFLO3VCQWlCTCxZQUFZLFNBQUMsZUFBZSxFQUFFLENBQUMsUUFBUSxDQUFDOzs7O0lBekJ6Qyx1Q0FBZ0M7O0lBRWhDLHlDQUE0RDs7SUFDNUQseUNBQXlEOztJQUV6RCx1Q0FBMkI7O0lBQzNCLG9DQUFxQjs7SUFDckIscUNBQXNCOztJQUN0QixxQ0FBeUI7O0lBRXpCLDRDQUF1Qjs7SUFDdkIsd0NBQVc7O0lBQ1gsMENBQWE7O0lBRWIsK0NBQWtCOztJQUVsQiwyQ0FPRzs7SUFjSCxrREFBNkI7O0lBRTdCLCtDQUdFOztJQUNGLDhDQUdFOztJQUVGLDZDQUVFOztJQUVGLGtEQUlFOztJQUVGLGtEQUE2Qjs7SUFFN0IsK0NBQTBCOztJQUUxQiw4Q0FNRTs7SUFFRiw2Q0FJRTs7Ozs7SUFFVSxtQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBJbnB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBIb3N0TGlzdGVuZXJcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5pbXBvcnQgeyByZXNwb25zaXZlU2l6ZXMgfSBmcm9tIFwiLi4vdmFyaWFibGVzXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZm9vdGVyXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtZm9vdGVyLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXCIuL2R4Yy1mb290ZXIuY29tcG9uZW50LnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNGb290ZXJDb21wb25lbnQgaW1wbGVtZW50cyBPbkNoYW5nZXMge1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgQElucHV0KCkgc29jaWFsTGlua3M6IHsgaHJlZj86IHN0cmluZzsgbG9nb1NyYz86IHN0cmluZyB9W107XHJcbiAgQElucHV0KCkgYm90dG9tTGlua3M6IHsgaHJlZj86IHN0cmluZzsgdGV4dD86IHN0cmluZyB9W107XHJcblxyXG4gIEBJbnB1dCgpIGNvcHlyaWdodDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHBhZGRpbmc6IGFueTtcclxuICBASW5wdXQoKSBsb2dvU3JjOiBzdHJpbmc7XHJcblxyXG4gIGRlZmF1bHRJbWdsb2dvOiBzdHJpbmc7XHJcbiAgaW5uZXJXaWR0aDtcclxuICBpc1Jlc3BvbnNpdmU7XHJcblxyXG4gIGJvdHRvbUxpbmtzTGVuZ3RoO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHNvY2lhbExpbmtzOiB7fSxcclxuICAgIGJvdHRvbUxpbmtzOiB7fSxcclxuICAgIGNvcHlyaWdodDogXCJcIixcclxuICAgIGxvZ29TcmM6IG51bGwsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBwYWRkaW5nOiBudWxsXHJcbiAgfSk7XHJcblxyXG4gIEBIb3N0TGlzdGVuZXIoXCJ3aW5kb3c6cmVzaXplXCIsIFtcIiRldmVudFwiXSlcclxuICBvblJlc2l6ZShldmVudCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gZXZlbnQudGFyZ2V0LmlubmVyV2lkdGg7XHJcbiAgICBpZiAodGhpcy5pbm5lcldpZHRoIDw9IHJlc3BvbnNpdmVTaXplcy50YWJsZXQpIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc1Jlc3BvbnNpdmUgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMuZm9vdGVyRm9vdGVyU3R5bGUgPSBgJHt0aGlzLnNldEZvb3RlckZvb3RlclN0eWxlKHRoaXMuaXNSZXNwb25zaXZlKX1gO1xyXG4gIH1cclxuXHJcbiAgLy8gU3R5bGluZ1xyXG4gIGZvb3RlckNvbnRhaW5lclN0eWxlOiBzdHJpbmc7XHJcblxyXG4gIGZvb3RlckhlYWRlclN0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xyXG4gIGA7XHJcbiAgc29jaWFsSWNvbnNTdHlsZTogc3RyaW5nID0gY3NzYFxyXG4gICAgZGlzcGxheTogZmxleDtcclxuICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgYDtcclxuXHJcbiAgc29jaWFsSWNvblN0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICBgO1xyXG5cclxuICBzb2NpYWxJY29uSW1hZ2VTdHlsZTogc3RyaW5nID0gY3NzYFxyXG4gICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICBoZWlnaHQ6IDI1cHg7XHJcbiAgICB3aWR0aDogMjVweDtcclxuICBgO1xyXG5cclxuICBjaGlsZENvbXBvbmVudHNTdHlsZTogc3RyaW5nO1xyXG5cclxuICBmb290ZXJGb290ZXJTdHlsZTogc3RyaW5nO1xyXG5cclxuICBzb2NpYWxMaW5rc1N0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgIG1hcmdpbi1sZWZ0OiAxNXB4O1xyXG4gICAgJjpmaXJzdC1jaGlsZCB7XHJcbiAgICAgIG1hcmdpbi1sZWZ0OiAwcHg7XHJcbiAgICB9XHJcbiAgYDtcclxuXHJcbiAgYm90dG9tTGlua1N0eWxlOiBzdHJpbmcgPSBjc3NgXHJcbiAgICB0ZXh0LWRlY29yYXRpb246IG5vbmU7XHJcbiAgICBjb2xvcjogdmFyKC0td2hpdGUsIHdoaXRlKTtcclxuICAgIGZvbnQtc2l6ZTogMTJweDtcclxuICBgO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscykge31cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pbm5lcldpZHRoID0gd2luZG93LmlubmVyV2lkdGg7XHJcbiAgICB0aGlzLmNoaWxkQ29tcG9uZW50c1N0eWxlID0gYCR7dGhpcy5zZXRDaGlsZENvbXBvbmVudHNTdHlsZShcclxuICAgICAgdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKClcclxuICAgICl9YDtcclxuICAgIGlmICh0aGlzLmlubmVyV2lkdGggPD0gcmVzcG9uc2l2ZVNpemVzLnRhYmxldCkge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzUmVzcG9uc2l2ZSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgdGhpcy5mb290ZXJDb250YWluZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyQ29udGFpbmVyU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCB0aGlzLmlzUmVzcG9uc2l2ZVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5mb290ZXJGb290ZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyRm9vdGVyU3R5bGUodGhpcy5pc1Jlc3BvbnNpdmUpfWA7XHJcbiAgICB0aGlzLmJvdHRvbUxpbmtzTGVuZ3RoID0gdGhpcy5ib3R0b21MaW5rcy5sZW5ndGggLSAxO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5mb290ZXJDb250YWluZXJTdHlsZSA9IGAke3RoaXMuc2V0Rm9vdGVyQ29udGFpbmVyU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCB0aGlzLmlzUmVzcG9uc2l2ZVxyXG4gICAgKX1gO1xyXG4gICAgdGhpcy5jaGlsZENvbXBvbmVudHNTdHlsZSA9IGAke3RoaXMuc2V0Q2hpbGRDb21wb25lbnRzU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpXHJcbiAgICApfWA7XHJcbiAgICB0aGlzLmZvb3RlckZvb3RlclN0eWxlID0gYCR7dGhpcy5zZXRGb290ZXJGb290ZXJTdHlsZSh0aGlzLmlzUmVzcG9uc2l2ZSl9YDtcclxuICAgIHRoaXMuYm90dG9tTGlua3NMZW5ndGggPSB0aGlzLmJvdHRvbUxpbmtzLmxlbmd0aCAtIDE7XHJcbiAgfVxyXG5cclxuICBnZXRMb2dvRHhjKCkge1xyXG4gICAgcmV0dXJuIFwiLi4vLi4vYXNzZXRzL2R4Y19sb2dvX3dodC5wbmdcIjtcclxuICB9XHJcblxyXG4gIHNldEZvb3RlckNvbnRhaW5lclN0eWxlKGlucHV0OiBhbnksIHJlc3BvbnNpdmUpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHBhZGRpbmc6ICR7cmVzcG9uc2l2ZSA/IFwiMjBweFwiIDogXCIyMHB4IDYwcHggMjBweCAyMHB4XCJ9O1xyXG4gICAgICBmb250LWZhbWlseTogXCJPcGVuIFNhbnNcIiwgc2Fucy1zZXJpZjtcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYmxhY2ssIGJsYWNrKTtcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldFRvcE1hcmdpbihpbnB1dC5tYXJnaW4pfVxyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldENoaWxkQ29tcG9uZW50c1N0eWxlKGlucHV0czogYW55KSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBtaW4taGVpZ2h0OiAxNXB4O1xyXG4gICAgICBjb2xvcjogI2ZmZjtcclxuICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldFBhZGRpbmdzKGlucHV0cy5wYWRkaW5nKX1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBzZXRGb290ZXJGb290ZXJTdHlsZShyZXNwb25zaXZlKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWJldHdlZW47XHJcbiAgICAgIGZsZXgtZGlyZWN0aW9uOiAke3Jlc3BvbnNpdmUgPyBcImNvbHVtblwiIDogXCJyb3dcIn07XHJcbiAgICAgIGFsaWduLWl0ZW1zOiAke3Jlc3BvbnNpdmUgPyBcImNlbnRlclwiIDogXCJmbGV4LWVuZFwifTtcclxuXHJcbiAgICAgIC5jb3B5cmlnaHRTdHlsZSB7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLXdoaXRlLCB3aGl0ZSk7XHJcbiAgICAgICAgZm9udC1zaXplOiAxMnB4O1xyXG4gICAgICAgIG1heC13aWR0aDogJHtyZXNwb25zaXZlID8gXCIxMDAlXCIgOiBcIjQwJVwifTtcclxuICAgICAgICB3aWR0aDogJHtyZXNwb25zaXZlID8gXCIxMDAlXCIgOiBcIjQwJVwifTtcclxuICAgICAgICB0ZXh0LWFsaWduOiAke3Jlc3BvbnNpdmUgPyBcImNlbnRlclwiIDogXCJyaWdodFwifTtcclxuICAgICAgfVxyXG5cclxuICAgICAgLmJvdHRvbUxpbmtzU3R5bGUge1xyXG4gICAgICAgIHBhZGRpbmctdG9wOiA2cHg7XHJcbiAgICAgICAgYm9yZGVyLXRvcDogMnB4IHNvbGlkIHZhcigtLXllbGxvdywgI0ZGRUQwMCk7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgZmxleC13cmFwOiB3cmFwO1xyXG4gICAgICAgIG1heC13aWR0aDogJHtyZXNwb25zaXZlID8gXCIxMDAlXCIgOiBcIjYwJVwifTtcclxuICAgICAgICB3aWR0aDogJHtyZXNwb25zaXZlID8gXCIxMDAlXCIgOiBcIjYwJVwifTtcclxuICAgICAgICB0ZXh0LWFsaWduOiAke3Jlc3BvbnNpdmUgPyBcImNlbnRlclwiIDogXCJcIn07XHJcbiAgICAgICAgbWFyZ2luOiAke3Jlc3BvbnNpdmUgPyBcIjQwcHggMCA0MHB4IDBcIiA6IFwiXCJ9O1xyXG4gICAgICAgIC5wb2ludCB7XHJcbiAgICAgICAgICBtYXJnaW46IDBweCAxMHB4O1xyXG4gICAgICAgICAgY29sb3I6IHdoaXRlO1xyXG4gICAgICAgIH1cclxuICAgICAgICBhIHtcclxuICAgICAgICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcclxuICAgICAgICAgIGNvbG9yOiB2YXIoLS13aGl0ZSwgd2hpdGUpO1xyXG4gICAgICAgICAgZm9udC1zaXplOiAxMnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbn1cclxuIl19