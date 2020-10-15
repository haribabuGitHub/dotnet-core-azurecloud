/**
 * @fileoverview added by tsickle
 * Generated from: lib/scss/utils.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { css } from "emotion";
import { spaces } from "./variables";
export class CssUtils {
    /**
     * @param {?} margin
     * @return {?}
     */
    getMargins(margin) {
        return margin && typeof margin !== "object"
            ? css `
          margin: ${spaces[margin]};
        `
            : margin && margin !== null
                ? css `
          margin-left: ${spaces[margin["left"]]};
          margin-top: ${spaces[margin["top"]]};
          margin-right: ${spaces[margin["right"]]};
          margin-bottom: ${spaces[margin["bottom"]]};
        `
                : css `
          margin: 0px;
        `;
    }
    /**
     * @param {?} margin
     * @return {?}
     */
    getTopMargin(margin) {
        return margin && typeof margin !== "object"
            ? css `
          margin-top: ${spaces[margin]};
        `
            : margin && margin !== null
                ? css `
          margin-top: ${spaces[margin["top"]]};
        `
                : css `
          margin: 0px;
        `;
    }
    /**
     * @param {?} padding
     * @return {?}
     */
    getPaddings(padding) {
        return padding && typeof padding !== "object"
            ? css `
          padding: ${spaces[padding]};
        `
            : padding && padding !== null
                ? css `
          padding-left: ${spaces[padding["left"]]};
          padding-top: ${spaces[padding["top"]]};
          padding-right: ${spaces[padding["right"]]};
          padding-bottom: ${spaces[padding["bottom"]]};
        `
                : css `
          padding: 0px;
        `;
    }
    /**
     * @param {?} sizes
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(sizes, inputs) {
        /** @type {?} */
        const width = sizes[inputs.size];
        /** @type {?} */
        let margins = "";
        if (inputs.size === "fillParent" && inputs.margin) {
            margins = this.getPaddingOrMargin(sizes, inputs.margin);
        }
        /** @type {?} */
        let paddings = "";
        if (inputs.padding) {
            paddings = this.getPaddingOrMargin(sizes, inputs.padding);
        }
        if (paddings || margins) {
            return css `
        width: calc(${width} ${paddings} ${margins});
      `;
        }
        else {
            return css `
        width: ${width};
      `;
        }
    }
    /**
     * @param {?} size
     * @param {?} paddingOrMargin
     * @return {?}
     */
    getPaddingOrMargin(size, paddingOrMargin) {
        /** @type {?} */
        let finalPaddingOrMargin = "";
        if (paddingOrMargin && typeof paddingOrMargin !== "object") {
            finalPaddingOrMargin =
                " - " + spaces[paddingOrMargin] + " - " + spaces[paddingOrMargin];
        }
        else if (size) {
            if (!paddingOrMargin["right"] && paddingOrMargin["left"]) {
                finalPaddingOrMargin = " - " + spaces[paddingOrMargin["left"]];
            }
            else if (!paddingOrMargin["left"] && paddingOrMargin["right"]) {
                finalPaddingOrMargin = " - " + spaces[paddingOrMargin["right"]];
            }
            else if (paddingOrMargin["left"] && paddingOrMargin["right"]) {
                finalPaddingOrMargin =
                    " - " +
                        spaces[paddingOrMargin["left"]] +
                        " - " +
                        spaces[paddingOrMargin["right"]];
            }
        }
        return finalPaddingOrMargin;
    }
    /**
     * @param {?} size
     * @param {?} padding
     * @return {?}
     */
    calculateWidthWithSize(size, padding) {
        /** @type {?} */
        let paddings = "";
        if (padding) {
            paddings =
                padding && typeof padding !== "object"
                    ? " - " + spaces[padding] + " - " + spaces[padding]
                    : padding && size
                        ? padding["right"] === undefined && padding["left"]
                            ? " - " + spaces[padding["left"]]
                            : padding["left"] === undefined && padding["right"]
                                ? " - " + spaces[padding["right"]]
                                : padding["left"] && padding["right"]
                                    ? " - " + spaces[padding["left"]] + " - " + spaces[padding["right"]]
                                    : ""
                        : "";
        }
        return css `
      width: calc(${size} ${paddings});
    `;
    }
    /**
     * @param {?} sizes
     * @param {?} margin
     * @return {?}
     */
    calculateMinWidth(sizes, margin) {
        /** @type {?} */
        const value = margin && typeof margin !== "object"
            ? css `
            min-width: calc(
              ${sizes["small"]} - ${spaces[margin]} - ${spaces[margin]}
            );
          `
            : margin
                ? margin["right"] === undefined && margin["left"]
                    ? css `
              min-width: calc(${sizes["small"]} - ${spaces[margin["left"]]});
            `
                    : margin["left"] === undefined && margin["right"]
                        ? css `
              min-width: calc(${sizes["small"]} - ${spaces[margin["right"]]});
            `
                        : margin["left"] && margin["right"]
                            ? css `
              min-width: calc(
                ${sizes["small"]} - ${spaces[margin["left"]]} -${spaces[margin["right"]]}
              );
            `
                            : css `
              min-width: ${sizes["small"]};
            `
                : css `
            min-width: ${sizes["small"]};
          `;
        return value;
    }
    /**
     * @param {?} shadowDepth
     * @return {?}
     */
    getBoxShadow(shadowDepth) {
        switch (shadowDepth) {
            case "1":
                return css `
          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),
            0px 1px 1px 0px rgba(0, 0, 0, 0.14),
            0px 1px 3px 0px rgba(0, 0, 0, 0.12);
        `;
            case "2":
                return css `
          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),
            0px 3px 4px 0px rgba(0, 0, 0, 0.14),
            0px 1px 8px 0px rgba(0, 0, 0, 0.12);
        `;
            default:
                return css `
          box-shadow: none;
        `;
        }
    }
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXRpbHMuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zY3NzL3V0aWxzLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sYUFBYSxDQUFDO0FBRXJDLE1BQU0sT0FBTyxRQUFROzs7OztJQUNuQixVQUFVLENBQUMsTUFBTTtRQUNmLE9BQU8sTUFBTSxJQUFJLE9BQU8sTUFBTSxLQUFLLFFBQVE7WUFDekMsQ0FBQyxDQUFDLEdBQUcsQ0FBQTtvQkFDUyxNQUFNLENBQUMsTUFBTSxDQUFDO1NBQ3pCO1lBQ0gsQ0FBQyxDQUFDLE1BQU0sSUFBSSxNQUFNLEtBQUssSUFBSTtnQkFDM0IsQ0FBQyxDQUFDLEdBQUcsQ0FBQTt5QkFDYyxNQUFNLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxDQUFDO3dCQUN2QixNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDOzBCQUNuQixNQUFNLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxDQUFDOzJCQUN0QixNQUFNLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxDQUFDO1NBQzFDO2dCQUNILENBQUMsQ0FBQyxHQUFHLENBQUE7O1NBRUYsQ0FBQztJQUNSLENBQUM7Ozs7O0lBRUQsWUFBWSxDQUFDLE1BQU07UUFDakIsT0FBTyxNQUFNLElBQUksT0FBTyxNQUFNLEtBQUssUUFBUTtZQUN6QyxDQUFDLENBQUMsR0FBRyxDQUFBO3dCQUNhLE1BQU0sQ0FBQyxNQUFNLENBQUM7U0FDN0I7WUFDSCxDQUFDLENBQUMsTUFBTSxJQUFJLE1BQU0sS0FBSyxJQUFJO2dCQUMzQixDQUFDLENBQUMsR0FBRyxDQUFBO3dCQUNhLE1BQU0sQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUM7U0FDcEM7Z0JBQ0gsQ0FBQyxDQUFDLEdBQUcsQ0FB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Q0YiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBzcGFjZXMgfSBmcm9tIFwiLi92YXJpYWJsZXNcIjtcclxuXHJcbmV4cG9ydCBjbGFzcyBDc3NVdGlscyB7XHJcbiAgZ2V0TWFyZ2lucyhtYXJnaW4pIHtcclxuICAgIHJldHVybiBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbjogJHtzcGFjZXNbbWFyZ2luXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IG1hcmdpbiAmJiBtYXJnaW4gIT09IG51bGxcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW4tbGVmdDogJHtzcGFjZXNbbWFyZ2luW1wibGVmdFwiXV19O1xyXG4gICAgICAgICAgbWFyZ2luLXRvcDogJHtzcGFjZXNbbWFyZ2luW1widG9wXCJdXX07XHJcbiAgICAgICAgICBtYXJnaW4tcmlnaHQ6ICR7c3BhY2VzW21hcmdpbltcInJpZ2h0XCJdXX07XHJcbiAgICAgICAgICBtYXJnaW4tYm90dG9tOiAke3NwYWNlc1ttYXJnaW5bXCJib3R0b21cIl1dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogY3NzYFxyXG4gICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgYDtcclxuICB9XHJcblxyXG4gIGdldFRvcE1hcmdpbihtYXJnaW4pIHtcclxuICAgIHJldHVybiBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi10b3A6ICR7c3BhY2VzW21hcmdpbl19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBtYXJnaW4gJiYgbWFyZ2luICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLXRvcDogJHtzcGFjZXNbbWFyZ2luW1widG9wXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIG1hcmdpbjogMHB4O1xyXG4gICAgICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRQYWRkaW5ncyhwYWRkaW5nKSB7XHJcbiAgICByZXR1cm4gcGFkZGluZyAmJiB0eXBlb2YgcGFkZGluZyAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIHBhZGRpbmc6ICR7c3BhY2VzW3BhZGRpbmddfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogcGFkZGluZyAmJiBwYWRkaW5nICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgcGFkZGluZy1sZWZ0OiAke3NwYWNlc1twYWRkaW5nW1wibGVmdFwiXV19O1xyXG4gICAgICAgICAgcGFkZGluZy10b3A6ICR7c3BhY2VzW3BhZGRpbmdbXCJ0b3BcIl1dfTtcclxuICAgICAgICAgIHBhZGRpbmctcmlnaHQ6ICR7c3BhY2VzW3BhZGRpbmdbXCJyaWdodFwiXV19O1xyXG4gICAgICAgICAgcGFkZGluZy1ib3R0b206ICR7c3BhY2VzW3BhZGRpbmdbXCJib3R0b21cIl1dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogY3NzYFxyXG4gICAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgIGA7XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChzaXplcywgaW5wdXRzKSB7XHJcbiAgICBjb25zdCB3aWR0aCA9IHNpemVzW2lucHV0cy5zaXplXTtcclxuICAgIGxldCBtYXJnaW5zID0gXCJcIjtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIgJiYgaW5wdXRzLm1hcmdpbikge1xyXG4gICAgICBtYXJnaW5zID0gdGhpcy5nZXRQYWRkaW5nT3JNYXJnaW4oc2l6ZXMsIGlucHV0cy5tYXJnaW4pO1xyXG4gICAgfVxyXG4gICAgbGV0IHBhZGRpbmdzID0gXCJcIjtcclxuICAgIGlmIChpbnB1dHMucGFkZGluZykge1xyXG4gICAgICBwYWRkaW5ncyA9IHRoaXMuZ2V0UGFkZGluZ09yTWFyZ2luKHNpemVzLCBpbnB1dHMucGFkZGluZyk7XHJcbiAgICB9XHJcbiAgICBpZihwYWRkaW5ncyB8fCBtYXJnaW5zKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6IGNhbGMoJHt3aWR0aH0gJHtwYWRkaW5nc30gJHttYXJnaW5zfSk7XHJcbiAgICAgIGA7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIHdpZHRoOiAke3dpZHRofTtcclxuICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcbiAgZ2V0UGFkZGluZ09yTWFyZ2luKHNpemUsIHBhZGRpbmdPck1hcmdpbikge1xyXG4gICAgbGV0IGZpbmFsUGFkZGluZ09yTWFyZ2luID0gXCJcIjtcclxuICAgIGlmIChwYWRkaW5nT3JNYXJnaW4gJiYgdHlwZW9mIHBhZGRpbmdPck1hcmdpbiAhPT0gXCJvYmplY3RcIikge1xyXG4gICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9XHJcbiAgICAgICAgXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5dICsgXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5dO1xyXG4gICAgfSBlbHNlIGlmIChzaXplKSB7XHJcbiAgICAgIGlmICghcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl0gJiYgcGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXSkge1xyXG4gICAgICAgIGZpbmFsUGFkZGluZ09yTWFyZ2luID0gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdXTtcclxuICAgICAgfSBlbHNlIGlmICghcGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXSAmJiBwYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXSkge1xyXG4gICAgICAgIGZpbmFsUGFkZGluZ09yTWFyZ2luID0gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXV07XHJcbiAgICAgIH0gZWxzZSBpZiAocGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXSAmJiBwYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXSkge1xyXG4gICAgICAgIGZpbmFsUGFkZGluZ09yTWFyZ2luID1cclxuICAgICAgICAgIFwiIC0gXCIgK1xyXG4gICAgICAgICAgc3BhY2VzW3BhZGRpbmdPck1hcmdpbltcImxlZnRcIl1dICtcclxuICAgICAgICAgIFwiIC0gXCIgK1xyXG4gICAgICAgICAgc3BhY2VzW3BhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdXTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIGZpbmFsUGFkZGluZ09yTWFyZ2luO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGhXaXRoU2l6ZShzaXplLCBwYWRkaW5nKSB7XHJcbiAgICBsZXQgcGFkZGluZ3MgPSBcIlwiO1xyXG4gICAgaWYgKHBhZGRpbmcpIHtcclxuICAgICAgcGFkZGluZ3MgPVxyXG4gICAgICAgIHBhZGRpbmcgJiYgdHlwZW9mIHBhZGRpbmcgIT09IFwib2JqZWN0XCJcclxuICAgICAgICAgID8gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nXSArIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ11cclxuICAgICAgICAgIDogcGFkZGluZyAmJiBzaXplXHJcbiAgICAgICAgICA/IHBhZGRpbmdbXCJyaWdodFwiXSA9PT0gdW5kZWZpbmVkICYmIHBhZGRpbmdbXCJsZWZ0XCJdXHJcbiAgICAgICAgICAgID8gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nW1wibGVmdFwiXV1cclxuICAgICAgICAgICAgOiBwYWRkaW5nW1wibGVmdFwiXSA9PT0gdW5kZWZpbmVkICYmIHBhZGRpbmdbXCJyaWdodFwiXVxyXG4gICAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcInJpZ2h0XCJdXVxyXG4gICAgICAgICAgICA6IHBhZGRpbmdbXCJsZWZ0XCJdICYmIHBhZGRpbmdbXCJyaWdodFwiXVxyXG4gICAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcImxlZnRcIl1dICsgXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nW1wicmlnaHRcIl1dXHJcbiAgICAgICAgICAgIDogXCJcIlxyXG4gICAgICAgICAgOiBcIlwiO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6IGNhbGMoJHtzaXplfSAke3BhZGRpbmdzfSk7XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlTWluV2lkdGgoc2l6ZXMsIG1hcmdpbikge1xyXG4gICAgY29uc3QgdmFsdWUgPVxyXG4gICAgICBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoXHJcbiAgICAgICAgICAgICAgJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbl19IC0gJHtzcGFjZXNbbWFyZ2luXX1cclxuICAgICAgICAgICAgKTtcclxuICAgICAgICAgIGBcclxuICAgICAgICA6IG1hcmdpblxyXG4gICAgICAgID8gbWFyZ2luW1wicmlnaHRcIl0gPT09IHVuZGVmaW5lZCAmJiBtYXJnaW5bXCJsZWZ0XCJdXHJcbiAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbltcImxlZnRcIl1dfSk7XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICAgIDogbWFyZ2luW1wibGVmdFwiXSA9PT0gdW5kZWZpbmVkICYmIG1hcmdpbltcInJpZ2h0XCJdXHJcbiAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbltcInJpZ2h0XCJdXX0pO1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgICA6IG1hcmdpbltcImxlZnRcIl0gJiYgbWFyZ2luW1wicmlnaHRcIl1cclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIG1pbi13aWR0aDogY2FsYyhcclxuICAgICAgICAgICAgICAgICR7c2l6ZXNbXCJzbWFsbFwiXX0gLSAke3NwYWNlc1ttYXJnaW5bXCJsZWZ0XCJdXX0gLSR7c3BhY2VzW21hcmdpbltcInJpZ2h0XCJdXX1cclxuICAgICAgICAgICAgICApO1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgICA6IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6ICR7c2l6ZXNbXCJzbWFsbFwiXX07XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICA6IGNzc2BcclxuICAgICAgICAgICAgbWluLXdpZHRoOiAke3NpemVzW1wic21hbGxcIl19O1xyXG4gICAgICAgICAgYDtcclxuICAgIHJldHVybiB2YWx1ZTtcclxuICB9XHJcblxyXG4gIGdldEJveFNoYWRvdyhzaGFkb3dEZXB0aCkge1xyXG4gICAgc3dpdGNoIChzaGFkb3dEZXB0aCkge1xyXG4gICAgICBjYXNlIFwiMVwiOlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBib3gtc2hhZG93OiAwcHggMnB4IDFweCAtMXB4IHJnYmEoMCwgMCwgMCwgMC4yKSxcclxuICAgICAgICAgICAgMHB4IDFweCAxcHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xNCksXHJcbiAgICAgICAgICAgIDBweCAxcHggM3B4IDBweCByZ2JhKDAsIDAsIDAsIDAuMTIpO1xyXG4gICAgICAgIGA7XHJcbiAgICAgIGNhc2UgXCIyXCI6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJveC1zaGFkb3c6IDBweCAzcHggM3B4IC0ycHggcmdiYSgwLCAwLCAwLCAwLjIpLFxyXG4gICAgICAgICAgICAwcHggM3B4IDRweCAwcHggcmdiYSgwLCAwLCAwLCAwLjE0KSxcclxuICAgICAgICAgICAgMHB4IDFweCA4cHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xMik7XHJcbiAgICAgICAgYDtcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYm94LXNoYWRvdzogbm9uZTtcclxuICAgICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=