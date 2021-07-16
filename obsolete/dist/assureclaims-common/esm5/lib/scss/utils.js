/**
 * @fileoverview added by tsickle
 * Generated from: lib/scss/utils.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { css } from "emotion";
import { spaces } from "./variables";
var CssUtils = /** @class */ (function () {
    function CssUtils() {
    }
    /**
     * @param {?} margin
     * @return {?}
     */
    CssUtils.prototype.getMargins = /**
     * @param {?} margin
     * @return {?}
     */
    function (margin) {
        return margin && typeof margin !== "object"
            ? css(templateObject_1 || (templateObject_1 = tslib_1.__makeTemplateObject(["\n          margin: ", ";\n        "], ["\n          margin: ", ";\n        "])), spaces[margin]) : margin && margin !== null
            ? css(templateObject_2 || (templateObject_2 = tslib_1.__makeTemplateObject(["\n          margin-left: ", ";\n          margin-top: ", ";\n          margin-right: ", ";\n          margin-bottom: ", ";\n        "], ["\n          margin-left: ", ";\n          margin-top: ", ";\n          margin-right: ", ";\n          margin-bottom: ", ";\n        "])), spaces[margin["left"]], spaces[margin["top"]], spaces[margin["right"]], spaces[margin["bottom"]]) : css(templateObject_3 || (templateObject_3 = tslib_1.__makeTemplateObject(["\n          margin: 0px;\n        "], ["\n          margin: 0px;\n        "])));
    };
    /**
     * @param {?} margin
     * @return {?}
     */
    CssUtils.prototype.getTopMargin = /**
     * @param {?} margin
     * @return {?}
     */
    function (margin) {
        return margin && typeof margin !== "object"
            ? css(templateObject_4 || (templateObject_4 = tslib_1.__makeTemplateObject(["\n          margin-top: ", ";\n        "], ["\n          margin-top: ", ";\n        "])), spaces[margin]) : margin && margin !== null
            ? css(templateObject_5 || (templateObject_5 = tslib_1.__makeTemplateObject(["\n          margin-top: ", ";\n        "], ["\n          margin-top: ", ";\n        "])), spaces[margin["top"]]) : css(templateObject_6 || (templateObject_6 = tslib_1.__makeTemplateObject(["\n          margin: 0px;\n        "], ["\n          margin: 0px;\n        "])));
    };
    /**
     * @param {?} padding
     * @return {?}
     */
    CssUtils.prototype.getPaddings = /**
     * @param {?} padding
     * @return {?}
     */
    function (padding) {
        return padding && typeof padding !== "object"
            ? css(templateObject_7 || (templateObject_7 = tslib_1.__makeTemplateObject(["\n          padding: ", ";\n        "], ["\n          padding: ", ";\n        "])), spaces[padding]) : padding && padding !== null
            ? css(templateObject_8 || (templateObject_8 = tslib_1.__makeTemplateObject(["\n          padding-left: ", ";\n          padding-top: ", ";\n          padding-right: ", ";\n          padding-bottom: ", ";\n        "], ["\n          padding-left: ", ";\n          padding-top: ", ";\n          padding-right: ", ";\n          padding-bottom: ", ";\n        "])), spaces[padding["left"]], spaces[padding["top"]], spaces[padding["right"]], spaces[padding["bottom"]]) : css(templateObject_9 || (templateObject_9 = tslib_1.__makeTemplateObject(["\n          padding: 0px;\n        "], ["\n          padding: 0px;\n        "])));
    };
    /**
     * @param {?} sizes
     * @param {?} inputs
     * @return {?}
     */
    CssUtils.prototype.calculateWidth = /**
     * @param {?} sizes
     * @param {?} inputs
     * @return {?}
     */
    function (sizes, inputs) {
        /** @type {?} */
        var width = sizes[inputs.size];
        /** @type {?} */
        var margins = "";
        if (inputs.size === "fillParent" && inputs.margin) {
            margins = this.getPaddingOrMargin(sizes, inputs.margin);
        }
        /** @type {?} */
        var paddings = "";
        if (inputs.padding) {
            paddings = this.getPaddingOrMargin(sizes, inputs.padding);
        }
        if (paddings || margins) {
            return css(templateObject_10 || (templateObject_10 = tslib_1.__makeTemplateObject(["\n        width: calc(", " ", " ", ");\n      "], ["\n        width: calc(", " ", " ", ");\n      "])), width, paddings, margins);
        }
        else {
            return css(templateObject_11 || (templateObject_11 = tslib_1.__makeTemplateObject(["\n        width: ", ";\n      "], ["\n        width: ", ";\n      "])), width);
        }
    };
    /**
     * @param {?} size
     * @param {?} paddingOrMargin
     * @return {?}
     */
    CssUtils.prototype.getPaddingOrMargin = /**
     * @param {?} size
     * @param {?} paddingOrMargin
     * @return {?}
     */
    function (size, paddingOrMargin) {
        /** @type {?} */
        var finalPaddingOrMargin = "";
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
    };
    /**
     * @param {?} size
     * @param {?} padding
     * @return {?}
     */
    CssUtils.prototype.calculateWidthWithSize = /**
     * @param {?} size
     * @param {?} padding
     * @return {?}
     */
    function (size, padding) {
        /** @type {?} */
        var paddings = "";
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
        return css(templateObject_12 || (templateObject_12 = tslib_1.__makeTemplateObject(["\n      width: calc(", " ", ");\n    "], ["\n      width: calc(", " ", ");\n    "])), size, paddings);
    };
    /**
     * @param {?} sizes
     * @param {?} margin
     * @return {?}
     */
    CssUtils.prototype.calculateMinWidth = /**
     * @param {?} sizes
     * @param {?} margin
     * @return {?}
     */
    function (sizes, margin) {
        /** @type {?} */
        var value = margin && typeof margin !== "object"
            ? css(templateObject_13 || (templateObject_13 = tslib_1.__makeTemplateObject(["\n            min-width: calc(\n              ", " - ", " - ", "\n            );\n          "], ["\n            min-width: calc(\n              ", " - ", " - ", "\n            );\n          "])), sizes["small"], spaces[margin], spaces[margin]) : margin
            ? margin["right"] === undefined && margin["left"]
                ? css(templateObject_14 || (templateObject_14 = tslib_1.__makeTemplateObject(["\n              min-width: calc(", " - ", ");\n            "], ["\n              min-width: calc(", " - ", ");\n            "])), sizes["small"], spaces[margin["left"]]) : margin["left"] === undefined && margin["right"]
                ? css(templateObject_15 || (templateObject_15 = tslib_1.__makeTemplateObject(["\n              min-width: calc(", " - ", ");\n            "], ["\n              min-width: calc(", " - ", ");\n            "])), sizes["small"], spaces[margin["right"]]) : margin["left"] && margin["right"]
                ? css(templateObject_16 || (templateObject_16 = tslib_1.__makeTemplateObject(["\n              min-width: calc(\n                ", " - ", " -", "\n              );\n            "], ["\n              min-width: calc(\n                ", " - ", " -", "\n              );\n            "])), sizes["small"], spaces[margin["left"]], spaces[margin["right"]]) : css(templateObject_17 || (templateObject_17 = tslib_1.__makeTemplateObject(["\n              min-width: ", ";\n            "], ["\n              min-width: ", ";\n            "])), sizes["small"])
            : css(templateObject_18 || (templateObject_18 = tslib_1.__makeTemplateObject(["\n            min-width: ", ";\n          "], ["\n            min-width: ", ";\n          "])), sizes["small"]);
        return value;
    };
    /**
     * @param {?} shadowDepth
     * @return {?}
     */
    CssUtils.prototype.getBoxShadow = /**
     * @param {?} shadowDepth
     * @return {?}
     */
    function (shadowDepth) {
        switch (shadowDepth) {
            case "1":
                return css(templateObject_19 || (templateObject_19 = tslib_1.__makeTemplateObject(["\n          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),\n            0px 1px 1px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 3px 0px rgba(0, 0, 0, 0.12);\n        "], ["\n          box-shadow: 0px 2px 1px -1px rgba(0, 0, 0, 0.2),\n            0px 1px 1px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 3px 0px rgba(0, 0, 0, 0.12);\n        "])));
            case "2":
                return css(templateObject_20 || (templateObject_20 = tslib_1.__makeTemplateObject(["\n          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),\n            0px 3px 4px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 8px 0px rgba(0, 0, 0, 0.12);\n        "], ["\n          box-shadow: 0px 3px 3px -2px rgba(0, 0, 0, 0.2),\n            0px 3px 4px 0px rgba(0, 0, 0, 0.14),\n            0px 1px 8px 0px rgba(0, 0, 0, 0.12);\n        "])));
            default:
                return css(templateObject_21 || (templateObject_21 = tslib_1.__makeTemplateObject(["\n          box-shadow: none;\n        "], ["\n          box-shadow: none;\n        "])));
        }
    };
    return CssUtils;
}());
export { CssUtils };
var templateObject_1, templateObject_2, templateObject_3, templateObject_4, templateObject_5, templateObject_6, templateObject_7, templateObject_8, templateObject_9, templateObject_10, templateObject_11, templateObject_12, templateObject_13, templateObject_14, templateObject_15, templateObject_16, templateObject_17, templateObject_18, templateObject_19, templateObject_20, templateObject_21;
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXRpbHMuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9hc3N1cmVjbGFpbXMtY29tbW9uLyIsInNvdXJjZXMiOlsibGliL3Njc3MvdXRpbHMudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sYUFBYSxDQUFDO0FBRXJDO0lBQUE7SUFtS0EsQ0FBQzs7Ozs7SUFsS0MsNkJBQVU7Ozs7SUFBVixVQUFXLE1BQU07UUFDZixPQUFPLE1BQU0sSUFBSSxPQUFPLE1BQU0sS0FBSyxRQUFRO1lBQ3pDLENBQUMsQ0FBQyxHQUFHLGdIQUFBLHNCQUNTLEVBQWMsYUFDekIsS0FEVyxNQUFNLENBQUMsTUFBTSxDQUFDLEVBRTVCLENBQUMsQ0FBQyxNQUFNLElBQUksTUFBTSxLQUFLLElBQUk7WUFDM0IsQ0FBQyxDQUFDLEdBQUcsaU5BQUEsMkJBQ2MsRUFBc0IsMkJBQ3ZCLEVBQXFCLDZCQUNuQixFQUF1Qiw4QkFDdEIsRUFBd0IsYUFDMUMsS0FKZ0IsTUFBTSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUN2QixNQUFNLENBQUMsTUFBTSxDQUFDLEtBQUssQ0FBQyxDQUFDLEVBQ25CLE1BQU0sQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLENBQUMsRUFDdEIsTUFBTSxDQUFDLE1BQU0sQ0FBQyxRQUFRLENBQUMsQ0FBQyxFQUU3QyxDQUFDLENBQUMsR0FBRywrR0FBQSxvQ0FFRixJQUFBLENBQUM7SUFDUixDQUFDOzs7OztJQUVELCtCQUFZOzs7O0lBQVosVUFBYSxNQUFNO1FBQ2pCLE9BQU8sTUFBTSxJQUFJLE9BQU8sTUFBTSxLQUFLLFFBQVE7WUFDekMsQ0FBQyxDQUFDLEdBQUcsb0hBQUEsMEJBQ2EsRUFBYyxhQUM3QixLQURlLE1BQU0sQ0FBQyxNQUFNLENBQUMsRUFFaEMsQ0FBQyxDQUFDLE1BQU0sSUFBSSxNQUFNLEtBQUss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QUFDLE1BQU0sQ0FBQyxNQUFNLENBQUMsQ0FBQyxFQUFLLE1BQU0sQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLENBQUMsRUFHOUUsQ0FBQyxDQUFDLEdBQUcsNkhBQUEsNkJBQ1ksRUFBYyxpQkFDNUIsS0FEYyxLQUFLLENBQUMsT0FBTyxDQUFDLENBQzVCO1lBQ0wsQ0FBQyxDQUFDLEdBQUcseUhBQUEsMkJBQ1ksRUFBYyxlQUM1QixLQURjLEtBQUssQ0FBQyxPQUFPLENBQUMsQ0FDNUI7UUFDUCxPQUFPLEtBQUssQ0FBQztJQUNmLENBQUM7Ozs7O0lBRUQsK0JBQVk7Ozs7SUFBWixVQUFhLFdBQVc7UUFDdEIsUUFBUSxXQUFXLEVBQUU7WUFDbkIsS0FBSyxHQUFHO2dCQUNOLE9BQU8sR0FBRyx5UEFBQSw0S0FJVCxLQUFDO1lBQ0osS0FBSyxHQUFHO2dCQUNOLE9BQU8sR0FBRyx5UEFBQSw0S0FJVCxLQUFDO1lBQ0o7Z0JBQ0UsT0FBTyxHQUFHLHNIQUFBLHlDQUVULEtBQUM7U0FDTDtJQUNILENBQUM7SUFDSCxlQUFDO0FBQUQsQ0FBQyxBQW5LRCxJQW1LQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IHNwYWNlcyB9IGZyb20gXCIuL3ZhcmlhYmxlc1wiO1xyXG5cclxuZXhwb3J0IGNsYXNzIENzc1V0aWxzIHtcclxuICBnZXRNYXJnaW5zKG1hcmdpbikge1xyXG4gICAgcmV0dXJuIG1hcmdpbiAmJiB0eXBlb2YgbWFyZ2luICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luOiAke3NwYWNlc1ttYXJnaW5dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogbWFyZ2luICYmIG1hcmdpbiAhPT0gbnVsbFxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1sZWZ0OiAke3NwYWNlc1ttYXJnaW5bXCJsZWZ0XCJdXX07XHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiAke3NwYWNlc1ttYXJnaW5bXCJ0b3BcIl1dfTtcclxuICAgICAgICAgIG1hcmdpbi1yaWdodDogJHtzcGFjZXNbbWFyZ2luW1wicmlnaHRcIl1dfTtcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206ICR7c3BhY2VzW21hcmdpbltcImJvdHRvbVwiXV19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBjc3NgXHJcbiAgICAgICAgICBtYXJnaW46IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0VG9wTWFyZ2luKG1hcmdpbikge1xyXG4gICAgcmV0dXJuIG1hcmdpbiAmJiB0eXBlb2YgbWFyZ2luICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLXRvcDogJHtzcGFjZXNbbWFyZ2luXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IG1hcmdpbiAmJiBtYXJnaW4gIT09IG51bGxcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiAke3NwYWNlc1ttYXJnaW5bXCJ0b3BcIl1dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogY3NzYFxyXG4gICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgYDtcclxuICB9XHJcblxyXG4gIGdldFBhZGRpbmdzKHBhZGRpbmcpIHtcclxuICAgIHJldHVybiBwYWRkaW5nICYmIHR5cGVvZiBwYWRkaW5nICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgcGFkZGluZzogJHtzcGFjZXNbcGFkZGluZ119O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBwYWRkaW5nICYmIHBhZGRpbmcgIT09IG51bGxcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nLWxlZnQ6ICR7c3BhY2VzW3BhZGRpbmdbXCJsZWZ0XCJdXX07XHJcbiAgICAgICAgICBwYWRkaW5nLXRvcDogJHtzcGFjZXNbcGFkZGluZ1tcInRvcFwiXV19O1xyXG4gICAgICAgICAgcGFkZGluZy1yaWdodDogJHtzcGFjZXNbcGFkZGluZ1tcInJpZ2h0XCJdXX07XHJcbiAgICAgICAgICBwYWRkaW5nLWJvdHRvbTogJHtzcGFjZXNbcGFkZGluZ1tcImJvdHRvbVwiXV19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgYDtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKHNpemVzLCBpbnB1dHMpIHtcclxuICAgIGNvbnN0IHdpZHRoID0gc2l6ZXNbaW5wdXRzLnNpemVdO1xyXG4gICAgbGV0IG1hcmdpbnMgPSBcIlwiO1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIiAmJiBpbnB1dHMubWFyZ2luKSB7XHJcbiAgICAgIG1hcmdpbnMgPSB0aGlzLmdldFBhZGRpbmdPck1hcmdpbihzaXplcywgaW5wdXRzLm1hcmdpbik7XHJcbiAgICB9XHJcbiAgICBsZXQgcGFkZGluZ3MgPSBcIlwiO1xyXG4gICAgaWYgKGlucHV0cy5wYWRkaW5nKSB7XHJcbiAgICAgIHBhZGRpbmdzID0gdGhpcy5nZXRQYWRkaW5nT3JNYXJnaW4oc2l6ZXMsIGlucHV0cy5wYWRkaW5nKTtcclxuICAgIH1cclxuICAgIGlmKHBhZGRpbmdzIHx8IG1hcmdpbnMpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB3aWR0aDogY2FsYygke3dpZHRofSAke3BhZGRpbmdzfSAke21hcmdpbnN9KTtcclxuICAgICAgYDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6ICR7d2lkdGh9O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuICBnZXRQYWRkaW5nT3JNYXJnaW4oc2l6ZSwgcGFkZGluZ09yTWFyZ2luKSB7XHJcbiAgICBsZXQgZmluYWxQYWRkaW5nT3JNYXJnaW4gPSBcIlwiO1xyXG4gICAgaWYgKHBhZGRpbmdPck1hcmdpbiAmJiB0eXBlb2YgcGFkZGluZ09yTWFyZ2luICE9PSBcIm9iamVjdFwiKSB7XHJcbiAgICAgIGZpbmFsUGFkZGluZ09yTWFyZ2luID1cclxuICAgICAgICBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdPck1hcmdpbl0gKyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdPck1hcmdpbl07XHJcbiAgICB9IGVsc2UgaWYgKHNpemUpIHtcclxuICAgICAgaWYgKCFwYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXSAmJiBwYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdKSB7XHJcbiAgICAgICAgZmluYWxQYWRkaW5nT3JNYXJnaW4gPSBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdPck1hcmdpbltcImxlZnRcIl1dO1xyXG4gICAgICB9IGVsc2UgaWYgKCFwYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdICYmIHBhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdKSB7XHJcbiAgICAgICAgZmluYWxQYWRkaW5nT3JNYXJnaW4gPSBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdXTtcclxuICAgICAgfSBlbHNlIGlmIChwYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdICYmIHBhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdKSB7XHJcbiAgICAgICAgZmluYWxQYWRkaW5nT3JNYXJnaW4gPVxyXG4gICAgICAgICAgXCIgLSBcIiArXHJcbiAgICAgICAgICBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXV0gK1xyXG4gICAgICAgICAgXCIgLSBcIiArXHJcbiAgICAgICAgICBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl1dO1xyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgICByZXR1cm4gZmluYWxQYWRkaW5nT3JNYXJnaW47XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aFdpdGhTaXplKHNpemUsIHBhZGRpbmcpIHtcclxuICAgIGxldCBwYWRkaW5ncyA9IFwiXCI7XHJcbiAgICBpZiAocGFkZGluZykge1xyXG4gICAgICBwYWRkaW5ncyA9XHJcbiAgICAgICAgcGFkZGluZyAmJiB0eXBlb2YgcGFkZGluZyAhPT0gXCJvYmplY3RcIlxyXG4gICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmddICsgXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nXVxyXG4gICAgICAgICAgOiBwYWRkaW5nICYmIHNpemVcclxuICAgICAgICAgID8gcGFkZGluZ1tcInJpZ2h0XCJdID09PSB1bmRlZmluZWQgJiYgcGFkZGluZ1tcImxlZnRcIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJsZWZ0XCJdXVxyXG4gICAgICAgICAgICA6IHBhZGRpbmdbXCJsZWZ0XCJdID09PSB1bmRlZmluZWQgJiYgcGFkZGluZ1tcInJpZ2h0XCJdXHJcbiAgICAgICAgICAgID8gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nW1wicmlnaHRcIl1dXHJcbiAgICAgICAgICAgIDogcGFkZGluZ1tcImxlZnRcIl0gJiYgcGFkZGluZ1tcInJpZ2h0XCJdXHJcbiAgICAgICAgICAgID8gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nW1wibGVmdFwiXV0gKyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJyaWdodFwiXV1cclxuICAgICAgICAgICAgOiBcIlwiXHJcbiAgICAgICAgICA6IFwiXCI7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogY2FsYygke3NpemV9ICR7cGFkZGluZ3N9KTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVNaW5XaWR0aChzaXplcywgbWFyZ2luKSB7XHJcbiAgICBjb25zdCB2YWx1ZSA9XHJcbiAgICAgIG1hcmdpbiAmJiB0eXBlb2YgbWFyZ2luICE9PSBcIm9iamVjdFwiXHJcbiAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgIG1pbi13aWR0aDogY2FsYyhcclxuICAgICAgICAgICAgICAke3NpemVzW1wic21hbGxcIl19IC0gJHtzcGFjZXNbbWFyZ2luXX0gLSAke3NwYWNlc1ttYXJnaW5dfVxyXG4gICAgICAgICAgICApO1xyXG4gICAgICAgICAgYFxyXG4gICAgICAgIDogbWFyZ2luXHJcbiAgICAgICAgPyBtYXJnaW5bXCJyaWdodFwiXSA9PT0gdW5kZWZpbmVkICYmIG1hcmdpbltcImxlZnRcIl1cclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIG1pbi13aWR0aDogY2FsYygke3NpemVzW1wic21hbGxcIl19IC0gJHtzcGFjZXNbbWFyZ2luW1wibGVmdFwiXV19KTtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgICAgOiBtYXJnaW5bXCJsZWZ0XCJdID09PSB1bmRlZmluZWQgJiYgbWFyZ2luW1wicmlnaHRcIl1cclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIG1pbi13aWR0aDogY2FsYygke3NpemVzW1wic21hbGxcIl19IC0gJHtzcGFjZXNbbWFyZ2luW1wicmlnaHRcIl1dfSk7XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICAgIDogbWFyZ2luW1wibGVmdFwiXSAmJiBtYXJnaW5bXCJyaWdodFwiXVxyXG4gICAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgICAgbWluLXdpZHRoOiBjYWxjKFxyXG4gICAgICAgICAgICAgICAgJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbltcImxlZnRcIl1dfSAtJHtzcGFjZXNbbWFyZ2luW1wicmlnaHRcIl1dfVxyXG4gICAgICAgICAgICAgICk7XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICAgIG1pbi13aWR0aDogJHtzaXplc1tcInNtYWxsXCJdfTtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICBtaW4td2lkdGg6ICR7c2l6ZXNbXCJzbWFsbFwiXX07XHJcbiAgICAgICAgICBgO1xyXG4gICAgcmV0dXJuIHZhbHVlO1xyXG4gIH1cclxuXHJcbiAgZ2V0Qm94U2hhZG93KHNoYWRvd0RlcHRoKSB7XHJcbiAgICBzd2l0Y2ggKHNoYWRvd0RlcHRoKSB7XHJcbiAgICAgIGNhc2UgXCIxXCI6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJveC1zaGFkb3c6IDBweCAycHggMXB4IC0xcHggcmdiYSgwLCAwLCAwLCAwLjIpLFxyXG4gICAgICAgICAgICAwcHggMXB4IDFweCAwcHggcmdiYSgwLCAwLCAwLCAwLjE0KSxcclxuICAgICAgICAgICAgMHB4IDFweCAzcHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xMik7XHJcbiAgICAgICAgYDtcclxuICAgICAgY2FzZSBcIjJcIjpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYm94LXNoYWRvdzogMHB4IDNweCAzcHggLTJweCByZ2JhKDAsIDAsIDAsIDAuMiksXHJcbiAgICAgICAgICAgIDBweCAzcHggNHB4IDBweCByZ2JhKDAsIDAsIDAsIDAuMTQpLFxyXG4gICAgICAgICAgICAwcHggMXB4IDhweCAwcHggcmdiYSgwLCAwLCAwLCAwLjEyKTtcclxuICAgICAgICBgO1xyXG4gICAgICBkZWZhdWx0OlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBib3gtc2hhZG93OiBub25lO1xyXG4gICAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==