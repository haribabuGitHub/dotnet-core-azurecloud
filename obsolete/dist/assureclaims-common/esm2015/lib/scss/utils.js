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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXRpbHMuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL3Njc3MvdXRpbHMudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxhQUFhLENBQUM7QUFFckMsTUFBTSxPQUFPLFFBQVE7Ozs7O0lBQ25CLFVBQVUsQ0FBQyxNQUFNO1FBQ2YsT0FBTyxNQUFNLElBQUksT0FBTyxNQUFNLEtBQUssUUFBUTtZQUN6QyxDQUFDLENBQUMsR0FBRyxDQUFBO29CQUNTLE1BQU0sQ0FBQyxNQUFNLENBQUM7U0FDekI7WUFDSCxDQUFDLENBQUMsTUFBTSxJQUFJLE1BQU0sS0FBSyxJQUFJO2dCQUMzQixDQUFDLENBQUMsR0FBRyxDQUFBO3lCQUNjLE1BQU0sQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLENBQUM7d0JBQ3ZCLE1BQU0sQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUM7MEJBQ25CLE1BQU0sQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLENBQUM7MkJBQ3RCLE1BQU0sQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLENBQUM7U0FDMUM7Z0JBQ0gsQ0FBQyxDQUFDLEdBQUcsQ0FBQTs7U0FFRixDQUFDO0lBQ1IsQ0FBQzs7Ozs7SUFFRCxZQUFZLENBQUMsTUFBTTtRQUNqQixPQUFPLE1BQU0sSUFBSSxPQUFPLE1BQU0sS0FBSyxRQUFRO1lBQ3pDLENBQUMsQ0FBQyxHQUFHLENBQUE7d0JBQ2EsTUFBTSxDQUFDLE1BQU0sQ0FBQztTQUM3QjtZQUNILENBQUMsQ0FBQyxNQUFNLElBQUksTUFBTSxLQUFLLElBQUk7Z0JBQzNCLENBQUMsQ0FBQyxHQUFHLENBQUE7d0JBQ2EsTUFBTSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQztTQUNwQztnQkFDSCxDQUFDLENBQUMsR0FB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QUM7Q0FDRiIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IHNwYWNlcyB9IGZyb20gXCIuL3ZhcmlhYmxlc1wiO1xyXG5cclxuZXhwb3J0IGNsYXNzIENzc1V0aWxzIHtcclxuICBnZXRNYXJnaW5zKG1hcmdpbikge1xyXG4gICAgcmV0dXJuIG1hcmdpbiAmJiB0eXBlb2YgbWFyZ2luICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luOiAke3NwYWNlc1ttYXJnaW5dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogbWFyZ2luICYmIG1hcmdpbiAhPT0gbnVsbFxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1sZWZ0OiAke3NwYWNlc1ttYXJnaW5bXCJsZWZ0XCJdXX07XHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiAke3NwYWNlc1ttYXJnaW5bXCJ0b3BcIl1dfTtcclxuICAgICAgICAgIG1hcmdpbi1yaWdodDogJHtzcGFjZXNbbWFyZ2luW1wicmlnaHRcIl1dfTtcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206ICR7c3BhY2VzW21hcmdpbltcImJvdHRvbVwiXV19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBjc3NgXHJcbiAgICAgICAgICBtYXJnaW46IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0VG9wTWFyZ2luKG1hcmdpbikge1xyXG4gICAgcmV0dXJuIG1hcmdpbiAmJiB0eXBlb2YgbWFyZ2luICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLXRvcDogJHtzcGFjZXNbbWFyZ2luXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IG1hcmdpbiAmJiBtYXJnaW4gIT09IG51bGxcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiAke3NwYWNlc1ttYXJnaW5bXCJ0b3BcIl1dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogY3NzYFxyXG4gICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgYDtcclxuICB9XHJcblxyXG4gIGdldFBhZGRpbmdzKHBhZGRpbmcpIHtcclxuICAgIHJldHVybiBwYWRkaW5nICYmIHR5cGVvZiBwYWRkaW5nICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgcGFkZGluZzogJHtzcGFjZXNbcGFkZGluZ119O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBwYWRkaW5nICYmIHBhZGRpbmcgIT09IG51bGxcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nLWxlZnQ6ICR7c3BhY2VzW3BhZGRpbmdbXCJsZWZ0XCJdXX07XHJcbiAgICAgICAgICBwYWRkaW5nLXRvcDogJHtzcGFjZXNbcGFkZGluZ1tcInRvcFwiXV19O1xyXG4gICAgICAgICAgcGFkZGluZy1yaWdodDogJHtzcGFjZXNbcGFkZGluZ1tcInJpZ2h0XCJdXX07XHJcbiAgICAgICAgICBwYWRkaW5nLWJvdHRvbTogJHtzcGFjZXNbcGFkZGluZ1tcImJvdHRvbVwiXV19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgYDtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKHNpemVzLCBpbnB1dHMpIHtcclxuICAgIGNvbnN0IHdpZHRoID0gc2l6ZXNbaW5wdXRzLnNpemVdO1xyXG4gICAgbGV0IG1hcmdpbnMgPSBcIlwiO1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIiAmJiBpbnB1dHMubWFyZ2luKSB7XHJcbiAgICAgIG1hcmdpbnMgPSB0aGlzLmdldFBhZGRpbmdPck1hcmdpbihzaXplcywgaW5wdXRzLm1hcmdpbik7XHJcbiAgICB9XHJcbiAgICBsZXQgcGFkZGluZ3MgPSBcIlwiO1xyXG4gICAgaWYgKGlucHV0cy5wYWRkaW5nKSB7XHJcbiAgICAgIHBhZGRpbmdzID0gdGhpcy5nZXRQYWRkaW5nT3JNYXJnaW4oc2l6ZXMsIGlucHV0cy5wYWRkaW5nKTtcclxuICAgIH1cclxuICAgIGlmKHBhZGRpbmdzIHx8IG1hcmdpbnMpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB3aWR0aDogY2FsYygke3dpZHRofSAke3BhZGRpbmdzfSAke21hcmdpbnN9KTtcclxuICAgICAgYDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6ICR7d2lkdGh9O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuICBnZXRQYWRkaW5nT3JNYXJnaW4oc2l6ZSwgcGFkZGluZ09yTWFyZ2luKSB7XHJcbiAgICBsZXQgZmluYWxQYWRkaW5nT3JNYXJnaW4gPSBcIlwiO1xyXG4gICAgaWYgKHBhZGRpbmdPck1hcmdpbiAmJiB0eXBlb2YgcGFkZGluZ09yTWFyZ2luICE9PSBcIm9iamVjdFwiKSB7XHJcbiAgICAgIGZpbmFsUGFkZGluZ09yTWFyZ2luID1cclxuICAgICAgICBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdPck1hcmdpbl0gKyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdPck1hcmdpbl07XHJcbiAgICB9IGVsc2UgaWYgKHNpemUpIHtcclxuICAgICAgaWYgKCFwYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXSAmJiBwYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdKSB7XHJcbiAgICAgICAgZmluYWxQYWRkaW5nT3JNYXJnaW4gPSBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdPck1hcmdpbltcImxlZnRcIl1dO1xyXG4gICAgICB9IGVsc2UgaWYgKCFwYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdICYmIHBhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdKSB7XHJcbiAgICAgICAgZmluYWxQYWRkaW5nT3JNYXJnaW4gPSBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdXTtcclxuICAgICAgfSBlbHNlIGlmIChwYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdICYmIHBhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdKSB7XHJcbiAgICAgICAgZmluYWxQYWRkaW5nT3JNYXJnaW4gPVxyXG4gICAgICAgICAgXCIgLSBcIiArXHJcbiAgICAgICAgICBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXV0gK1xyXG4gICAgICAgICAgXCIgLSBcIiArXHJcbiAgICAgICAgICBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl1dO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gZmluYWxQYWRkaW5nT3JNYXJnaW47XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aFdpdGhTaXplKHNpemUsIHBhZGRpbmcpIHtcclxuICAgIGxldCBwYWRkaW5ncyA9IFwiXCI7XHJcbiAgICBpZiAocGFkZGluZykge1xyXG4gICAgICBwYWRkaW5ncyA9XHJcbiAgICAgICAgcGFkZGluZyAmJiB0eXBlb2YgcGFkZGluZyAhPT0gXCJvYmplY3RcIlxyXG4gICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmddICsgXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nXVxyXG4gICAgICAgICAgOiBwYWRkaW5nICYmIHNpemVcclxuICAgICAgICAgID8gcGFkZGluZ1tcInJpZ2h0XCJdID09PSB1bmRlZmluZWQgJiYgcGFkZGluZ1tcImxlZnRcIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJsZWZ0XCJdXVxyXG4gICAgICAgICAgICA6IHBhZGRpbmdbXCJsZWZ0XCJdID09PSB1bmRlZmluZWQgJiYgcGFkZGluZ1tcInJpZ2h0XCJdXHJcbiAgICAgICAgICAgID8gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nW1wicmlnaHRcIl1dXHJcbiAgICAgICAgICAgIDogcGFkZGluZ1tcImxlZnRcIl0gJiYgcGFkZGluZ1tcInJpZ2h0XCJdXHJcbiAgICAgICAgICAgID8gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nW1wibGVmdFwiXV0gKyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJyaWdodFwiXV1cclxuICAgICAgICAgICAgOiBcIlwiXHJcbiAgICAgICAgICA6IFwiXCI7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogY2FsYygke3NpemV9ICR7cGFkZGluZ3N9KTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVNaW5XaWR0aChzaXplcywgbWFyZ2luKSB7XHJcbiAgICBjb25zdCB2YWx1ZSA9XHJcbiAgICAgIG1hcmdpbiAmJiB0eXBlb2YgbWFyZ2luICE9PSBcIm9iamVjdFwiXHJcbiAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgIG1pbi13aWR0aDogY2FsYyhcclxuICAgICAgICAgICAgICAke3NpemVzW1wic21hbGxcIl19IC0gJHtzcGFjZXNbbWFyZ2luXX0gLSAke3NwYWNlc1ttYXJnaW5dfVxyXG4gICAgICAgICAgICApO1xyXG4gICAgICAgICAgYFxyXG4gICAgICAgIDogbWFyZ2luXHJcbiAgICAgICAgPyBtYXJnaW5bXCJyaWdodFwiXSA9PT0gdW5kZWZpbmVkICYmIG1hcmdpbltcImxlZnRcIl1cclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIG1pbi13aWR0aDogY2FsYygke3NpemVzW1wic21hbGxcIl19IC0gJHtzcGFjZXNbbWFyZ2luW1wibGVmdFwiXV19KTtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgICAgOiBtYXJnaW5bXCJsZWZ0XCJdID09PSB1bmRlZmluZWQgJiYgbWFyZ2luW1wicmlnaHRcIl1cclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIG1pbi13aWR0aDogY2FsYygke3NpemVzW1wic21hbGxcIl19IC0gJHtzcGFjZXNbbWFyZ2luW1wicmlnaHRcIl1dfSk7XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICAgIDogbWFyZ2luW1wibGVmdFwiXSAmJiBtYXJnaW5bXCJyaWdodFwiXVxyXG4gICAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgICAgbWluLXdpZHRoOiBjYWxjKFxyXG4gICAgICAgICAgICAgICAgJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbltcImxlZnRcIl1dfSAtJHtzcGFjZXNbbWFyZ2luW1wicmlnaHRcIl1dfVxyXG4gICAgICAgICAgICAgICk7XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICAgIG1pbi13aWR0aDogJHtzaXplc1tcInNtYWxsXCJdfTtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICBtaW4td2lkdGg6ICR7c2l6ZXNbXCJzbWFsbFwiXX07XHJcbiAgICAgICAgICBgO1xyXG4gICAgcmV0dXJuIHZhbHVlO1xyXG4gIH1cclxuXHJcbiAgZ2V0Qm94U2hhZG93KHNoYWRvd0RlcHRoKSB7XHJcbiAgICBzd2l0Y2ggKHNoYWRvd0RlcHRoKSB7XHJcbiAgICAgIGNhc2UgXCIxXCI6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJveC1zaGFkb3c6IDBweCAycHggMXB4IC0xcHggcmdiYSgwLCAwLCAwLCAwLjIpLFxyXG4gICAgICAgICAgICAwcHggMXB4IDFweCAwcHggcmdiYSgwLCAwLCAwLCAwLjE0KSxcclxuICAgICAgICAgICAgMHB4IDFweCAzcHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xMik7XHJcbiAgICAgICAgYDtcclxuICAgICAgY2FzZSBcIjJcIjpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYm94LXNoYWRvdzogMHB4IDNweCAzcHggLTJweCByZ2JhKDAsIDAsIDAsIDAuMiksXHJcbiAgICAgICAgICAgIDBweCAzcHggNHB4IDBweCByZ2JhKDAsIDAsIDAsIDAuMTQpLFxyXG4gICAgICAgICAgICAwcHggMXB4IDhweCAwcHggcmdiYSgwLCAwLCAwLCAwLjEyKTtcclxuICAgICAgICBgO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBib3gtc2hhZG93OiBub25lO1xyXG4gICAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==