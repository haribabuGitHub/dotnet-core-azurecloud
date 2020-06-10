/**
 * @fileoverview added by tsickle
 * Generated from: lib/utils.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { css } from "emotion";
import { spaces } from "./variables.js";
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXRpbHMuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvdXRpbHMudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUV4QyxNQUFNLE9BQU8sUUFBUTs7Ozs7SUFDbkIsVUFBVSxDQUFDLE1BQU07UUFDZixPQUFPLE1BQU0sSUFBSSxPQUFPLE1BQU0sS0FBSyxRQUFRO1lBQ3pDLENBQUMsQ0FBQyxHQUFHLENBQUE7b0JBQ1MsTUFBTSxDQUFDLE1BQU0sQ0FBQztTQUN6QjtZQUNILENBQUMsQ0FBQyxNQUFNLElBQUksTUFBTSxLQUFLLElBQUk7Z0JBQzNCLENBQUMsQ0FBQyxHQUFHLENBQUE7eUJBQ2MsTUFBTSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUMsQ0FBQzt3QkFDdkIsTUFBTSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQzswQkFDbkIsTUFBTSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsQ0FBQzsyQkFDdEIsTUFBTSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsQ0FBQztTQUMxQztnQkFDSCxDQUFDLENBQUMsR0FBRyxDQUFBOztTQUVGLENBQUM7SUFDUixDQUFDOzs7OztJQUVELFlBQVksQ0FBQyxNQUFNO1FBQ2pCLE9BQU8sTUFBTSxJQUFJLE9BQU8sTUFBTSxLQUFLLFFBQVE7WUFDekMsQ0FBQyxDQUFDLEdBQUcsQ0FBQTt3QkFDYSxNQUFNLENBQUMsTUFBTSxDQUFDO1NBQzdCO1lBQ0gsQ0FBQyxDQUFDLE1BQU0sSUFBSSxNQUFNLEtBQUssSUFBSTtnQkFDM0IsQ0FBQyxDQUFDLEdBQUcsQ0FBQTt3QkFDYSxNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDO1NBQ3BDO2dCQUNILENBQUMsQ0FBQyxHQUFHLENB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QUNGIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgc3BhY2VzIH0gZnJvbSBcIi4vdmFyaWFibGVzLmpzXCI7XHJcblxyXG5leHBvcnQgY2xhc3MgQ3NzVXRpbHMge1xyXG4gIGdldE1hcmdpbnMobWFyZ2luKSB7XHJcbiAgICByZXR1cm4gbWFyZ2luICYmIHR5cGVvZiBtYXJnaW4gIT09IFwib2JqZWN0XCJcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW46ICR7c3BhY2VzW21hcmdpbl19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBtYXJnaW4gJiYgbWFyZ2luICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLWxlZnQ6ICR7c3BhY2VzW21hcmdpbltcImxlZnRcIl1dfTtcclxuICAgICAgICAgIG1hcmdpbi10b3A6ICR7c3BhY2VzW21hcmdpbltcInRvcFwiXV19O1xyXG4gICAgICAgICAgbWFyZ2luLXJpZ2h0OiAke3NwYWNlc1ttYXJnaW5bXCJyaWdodFwiXV19O1xyXG4gICAgICAgICAgbWFyZ2luLWJvdHRvbTogJHtzcGFjZXNbbWFyZ2luW1wiYm90dG9tXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIG1hcmdpbjogMHB4O1xyXG4gICAgICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRUb3BNYXJnaW4obWFyZ2luKSB7XHJcbiAgICByZXR1cm4gbWFyZ2luICYmIHR5cGVvZiBtYXJnaW4gIT09IFwib2JqZWN0XCJcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiAke3NwYWNlc1ttYXJnaW5dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogbWFyZ2luICYmIG1hcmdpbiAhPT0gbnVsbFxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi10b3A6ICR7c3BhY2VzW21hcmdpbltcInRvcFwiXV19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBjc3NgXHJcbiAgICAgICAgICBtYXJnaW46IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0UGFkZGluZ3MocGFkZGluZykge1xyXG4gICAgcmV0dXJuIHBhZGRpbmcgJiYgdHlwZW9mIHBhZGRpbmcgIT09IFwib2JqZWN0XCJcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nOiAke3NwYWNlc1twYWRkaW5nXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IHBhZGRpbmcgJiYgcGFkZGluZyAhPT0gbnVsbFxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIHBhZGRpbmctbGVmdDogJHtzcGFjZXNbcGFkZGluZ1tcImxlZnRcIl1dfTtcclxuICAgICAgICAgIHBhZGRpbmctdG9wOiAke3NwYWNlc1twYWRkaW5nW1widG9wXCJdXX07XHJcbiAgICAgICAgICBwYWRkaW5nLXJpZ2h0OiAke3NwYWNlc1twYWRkaW5nW1wicmlnaHRcIl1dfTtcclxuICAgICAgICAgIHBhZGRpbmctYm90dG9tOiAke3NwYWNlc1twYWRkaW5nW1wiYm90dG9tXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgoc2l6ZXMsIGlucHV0cykge1xyXG4gICAgY29uc3Qgd2lkdGggPSBzaXplc1tpbnB1dHMuc2l6ZV07XHJcbiAgICBsZXQgbWFyZ2lucyA9IFwiXCI7XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgPT09IFwiZmlsbFBhcmVudFwiICYmIGlucHV0cy5tYXJnaW4pIHtcclxuICAgICAgbWFyZ2lucyA9IHRoaXMuZ2V0UGFkZGluZ09yTWFyZ2luKHNpemVzLCBpbnB1dHMubWFyZ2luKTtcclxuICAgIH1cclxuICAgIGxldCBwYWRkaW5ncyA9IFwiXCI7XHJcbiAgICBpZiAoaW5wdXRzLnBhZGRpbmcpIHtcclxuICAgICAgcGFkZGluZ3MgPSB0aGlzLmdldFBhZGRpbmdPck1hcmdpbihzaXplcywgaW5wdXRzLnBhZGRpbmcpO1xyXG4gICAgfVxyXG4gICAgaWYocGFkZGluZ3MgfHwgbWFyZ2lucykge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIHdpZHRoOiBjYWxjKCR7d2lkdGh9ICR7cGFkZGluZ3N9ICR7bWFyZ2luc30pO1xyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB3aWR0aDogJHt3aWR0aH07XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG4gIGdldFBhZGRpbmdPck1hcmdpbihzaXplLCBwYWRkaW5nT3JNYXJnaW4pIHtcclxuICAgIGxldCBmaW5hbFBhZGRpbmdPck1hcmdpbiA9IFwiXCI7XHJcbiAgICBpZiAocGFkZGluZ09yTWFyZ2luICYmIHR5cGVvZiBwYWRkaW5nT3JNYXJnaW4gIT09IFwib2JqZWN0XCIpIHtcclxuICAgICAgZmluYWxQYWRkaW5nT3JNYXJnaW4gPVxyXG4gICAgICAgIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luXSArIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luXTtcclxuICAgIH0gZWxzZSBpZiAoc2l6ZSkge1xyXG4gICAgICBpZiAoIXBhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdICYmIHBhZGRpbmdPck1hcmdpbltcImxlZnRcIl0pIHtcclxuICAgICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXV07XHJcbiAgICAgIH0gZWxzZSBpZiAoIXBhZGRpbmdPck1hcmdpbltcImxlZnRcIl0gJiYgcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl0pIHtcclxuICAgICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl1dO1xyXG4gICAgICB9IGVsc2UgaWYgKHBhZGRpbmdPck1hcmdpbltcImxlZnRcIl0gJiYgcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl0pIHtcclxuICAgICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9XHJcbiAgICAgICAgICBcIiAtIFwiICtcclxuICAgICAgICAgIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdXSArXHJcbiAgICAgICAgICBcIiAtIFwiICtcclxuICAgICAgICAgIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXV07XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJldHVybiBmaW5hbFBhZGRpbmdPck1hcmdpbjtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoV2l0aFNpemUoc2l6ZSwgcGFkZGluZykge1xyXG4gICAgbGV0IHBhZGRpbmdzID0gXCJcIjtcclxuICAgIGlmIChwYWRkaW5nKSB7XHJcbiAgICAgIHBhZGRpbmdzID1cclxuICAgICAgICBwYWRkaW5nICYmIHR5cGVvZiBwYWRkaW5nICE9PSBcIm9iamVjdFwiXHJcbiAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ10gKyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmddXHJcbiAgICAgICAgICA6IHBhZGRpbmcgJiYgc2l6ZVxyXG4gICAgICAgICAgPyBwYWRkaW5nW1wicmlnaHRcIl0gPT09IHVuZGVmaW5lZCAmJiBwYWRkaW5nW1wibGVmdFwiXVxyXG4gICAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcImxlZnRcIl1dXHJcbiAgICAgICAgICAgIDogcGFkZGluZ1tcImxlZnRcIl0gPT09IHVuZGVmaW5lZCAmJiBwYWRkaW5nW1wicmlnaHRcIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJyaWdodFwiXV1cclxuICAgICAgICAgICAgOiBwYWRkaW5nW1wibGVmdFwiXSAmJiBwYWRkaW5nW1wicmlnaHRcIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJsZWZ0XCJdXSArIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcInJpZ2h0XCJdXVxyXG4gICAgICAgICAgICA6IFwiXCJcclxuICAgICAgICAgIDogXCJcIjtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiBjYWxjKCR7c2l6ZX0gJHtwYWRkaW5nc30pO1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZU1pbldpZHRoKHNpemVzLCBtYXJnaW4pIHtcclxuICAgIGNvbnN0IHZhbHVlID1cclxuICAgICAgbWFyZ2luICYmIHR5cGVvZiBtYXJnaW4gIT09IFwib2JqZWN0XCJcclxuICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgbWluLXdpZHRoOiBjYWxjKFxyXG4gICAgICAgICAgICAgICR7c2l6ZXNbXCJzbWFsbFwiXX0gLSAke3NwYWNlc1ttYXJnaW5dfSAtICR7c3BhY2VzW21hcmdpbl19XHJcbiAgICAgICAgICAgICk7XHJcbiAgICAgICAgICBgXHJcbiAgICAgICAgOiBtYXJnaW5cclxuICAgICAgICA/IG1hcmdpbltcInJpZ2h0XCJdID09PSB1bmRlZmluZWQgJiYgbWFyZ2luW1wibGVmdFwiXVxyXG4gICAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgICAgbWluLXdpZHRoOiBjYWxjKCR7c2l6ZXNbXCJzbWFsbFwiXX0gLSAke3NwYWNlc1ttYXJnaW5bXCJsZWZ0XCJdXX0pO1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgICA6IG1hcmdpbltcImxlZnRcIl0gPT09IHVuZGVmaW5lZCAmJiBtYXJnaW5bXCJyaWdodFwiXVxyXG4gICAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgICAgbWluLXdpZHRoOiBjYWxjKCR7c2l6ZXNbXCJzbWFsbFwiXX0gLSAke3NwYWNlc1ttYXJnaW5bXCJyaWdodFwiXV19KTtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgICAgOiBtYXJnaW5bXCJsZWZ0XCJdICYmIG1hcmdpbltcInJpZ2h0XCJdXHJcbiAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoXHJcbiAgICAgICAgICAgICAgICAke3NpemVzW1wic21hbGxcIl19IC0gJHtzcGFjZXNbbWFyZ2luW1wibGVmdFwiXV19IC0ke3NwYWNlc1ttYXJnaW5bXCJyaWdodFwiXV19XHJcbiAgICAgICAgICAgICAgKTtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgICAgOiBjc3NgXHJcbiAgICAgICAgICAgICAgbWluLXdpZHRoOiAke3NpemVzW1wic21hbGxcIl19O1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgOiBjc3NgXHJcbiAgICAgICAgICAgIG1pbi13aWR0aDogJHtzaXplc1tcInNtYWxsXCJdfTtcclxuICAgICAgICAgIGA7XHJcbiAgICByZXR1cm4gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBnZXRCb3hTaGFkb3coc2hhZG93RGVwdGgpIHtcclxuICAgIHN3aXRjaCAoc2hhZG93RGVwdGgpIHtcclxuICAgICAgY2FzZSBcIjFcIjpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYm94LXNoYWRvdzogMHB4IDJweCAxcHggLTFweCByZ2JhKDAsIDAsIDAsIDAuMiksXHJcbiAgICAgICAgICAgIDBweCAxcHggMXB4IDBweCByZ2JhKDAsIDAsIDAsIDAuMTQpLFxyXG4gICAgICAgICAgICAwcHggMXB4IDNweCAwcHggcmdiYSgwLCAwLCAwLCAwLjEyKTtcclxuICAgICAgICBgO1xyXG4gICAgICBjYXNlIFwiMlwiOlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBib3gtc2hhZG93OiAwcHggM3B4IDNweCAtMnB4IHJnYmEoMCwgMCwgMCwgMC4yKSxcclxuICAgICAgICAgICAgMHB4IDNweCA0cHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xNCksXHJcbiAgICAgICAgICAgIDBweCAxcHggOHB4IDBweCByZ2JhKDAsIDAsIDAsIDAuMTIpO1xyXG4gICAgICAgIGA7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJveC1zaGFkb3c6IG5vbmU7XHJcbiAgICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19