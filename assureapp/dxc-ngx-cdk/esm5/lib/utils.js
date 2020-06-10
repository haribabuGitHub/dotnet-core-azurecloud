/**
 * @fileoverview added by tsickle
 * Generated from: lib/utils.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { css } from "emotion";
import { spaces } from "./variables.js";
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXRpbHMuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvdXRpbHMudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7O0FBQUEsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFFeEM7SUFBQTtJQW1LQSxDQUFDOzs7OztJQWxLQyw2QkFBVTs7OztJQUFWLFVBQVcsTUFBTTtRQUNmLE9BQU8sTUFBTSxJQUFJLE9BQU8sTUFBTSxLQUFLLFFBQVE7WUFDekMsQ0FBQyxDQUFDLEdBQUcsZ0hBQUEsc0JBQ1MsRUFBYyxhQUN6QixLQURXLE1BQU0sQ0FBQyxNQUFNLENBQUMsRUFFNUIsQ0FBQyxDQUFDLE1BQU0sSUFBSSxNQUFNLEtBQUssSUFBSTtZQUMzQixDQUFDLENBQUMsR0FBRyxpTkFBQSwyQkFDYyxFQUFzQiwyQkFDdkIsRUFBcUIsNkJBQ25CLEVBQXVCLDhCQUN0QixFQUF3QixhQUMxQyxLQUpnQixNQUFNLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQ3ZCLE1BQU0sQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUMsRUFDbkIsTUFBTSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsQ0FBQyxFQUN0QixNQUFNLENBQUMsTUFBTSxDQUFDLFFBQVEsQ0FBQyxDQUFDLEVBRTdDLENBQUMsQ0FBQyxHQUFHLCtHQUFBLG9DQUVGLElBQUEsQ0FBQztJQUNSLENBQUM7Ozs7O0lBRUQsK0JBQVk7Ozs7SUFBWixVQUFhLE1BQU07UUFDakIsT0FBTyxNQUFNLElBQUksT0FBTyxNQUFNLEtBQUssUUFBUTtZQUN6QyxDQUFDLENBQUMsR0FBRyxvSEFBQSwwQkFDYSxFQUFjLGFBQzdCLEtBRGUsTUFBTSxDQUFDLE1BQU0sQ0FBQyxFQUVoQyxDQUFDLENBQUMsTUFBTSxJQUFJLE1BQU0sS0FBSyxJQUFJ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TUFBTSxDQUFDLE1BQU0sQ0FBQyxDQUFDLEVBQUssTUFBTSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsQ0FBQyxFQUc5RSxDQUFDLENBQUMsR0FBRyw2SEFBQSw2QkFDWSxFQUFjLGlCQUM1QixLQURjLEtBQUssQ0FBQyxPQUFPLENBQUMsQ0FDNUI7WUFDTCxDQUFDLENBQUMsR0FBRyx5SEFBQSwyQkFDWSxFQUFjLGVBQzVCLEtBRGMsS0FBSyxDQUFDLE9BQU8sQ0FBQyxDQUM1QjtRQUNQLE9BQU8sS0FBSyxDQUFDO0lBQ2YsQ0FBQzs7Ozs7SUFFRCwrQkFBWTs7OztJQUFaLFVBQWEsV0FBVztRQUN0QixRQUFRLFdBQVcsRUFBRTtZQUNuQixLQUFLLEdBQUc7Z0JBQ04sT0FBTyxHQUFHLHlQQUFBLDRLQUlULEtBQUM7WUFDSixLQUFLLEdBQUc7Z0JBQ04sT0FBTyxHQUFHLHlQQUFBLDRLQUlULEtBQUM7WUFDSjtnQkFDRSxPQUFPLEdBQUcsc0hBQUEseUNBRVQsS0FBQztTQUNMO0lBQ0gsQ0FBQztJQUNILGVBQUM7QUFBRCxDQUFDLEFBbktELElBbUtDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgc3BhY2VzIH0gZnJvbSBcIi4vdmFyaWFibGVzLmpzXCI7XHJcblxyXG5leHBvcnQgY2xhc3MgQ3NzVXRpbHMge1xyXG4gIGdldE1hcmdpbnMobWFyZ2luKSB7XHJcbiAgICByZXR1cm4gbWFyZ2luICYmIHR5cGVvZiBtYXJnaW4gIT09IFwib2JqZWN0XCJcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW46ICR7c3BhY2VzW21hcmdpbl19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBtYXJnaW4gJiYgbWFyZ2luICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLWxlZnQ6ICR7c3BhY2VzW21hcmdpbltcImxlZnRcIl1dfTtcclxuICAgICAgICAgIG1hcmdpbi10b3A6ICR7c3BhY2VzW21hcmdpbltcInRvcFwiXV19O1xyXG4gICAgICAgICAgbWFyZ2luLXJpZ2h0OiAke3NwYWNlc1ttYXJnaW5bXCJyaWdodFwiXV19O1xyXG4gICAgICAgICAgbWFyZ2luLWJvdHRvbTogJHtzcGFjZXNbbWFyZ2luW1wiYm90dG9tXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIG1hcmdpbjogMHB4O1xyXG4gICAgICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRUb3BNYXJnaW4obWFyZ2luKSB7XHJcbiAgICByZXR1cm4gbWFyZ2luICYmIHR5cGVvZiBtYXJnaW4gIT09IFwib2JqZWN0XCJcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiAke3NwYWNlc1ttYXJnaW5dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogbWFyZ2luICYmIG1hcmdpbiAhPT0gbnVsbFxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi10b3A6ICR7c3BhY2VzW21hcmdpbltcInRvcFwiXV19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBjc3NgXHJcbiAgICAgICAgICBtYXJnaW46IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0UGFkZGluZ3MocGFkZGluZykge1xyXG4gICAgcmV0dXJuIHBhZGRpbmcgJiYgdHlwZW9mIHBhZGRpbmcgIT09IFwib2JqZWN0XCJcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nOiAke3NwYWNlc1twYWRkaW5nXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IHBhZGRpbmcgJiYgcGFkZGluZyAhPT0gbnVsbFxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIHBhZGRpbmctbGVmdDogJHtzcGFjZXNbcGFkZGluZ1tcImxlZnRcIl1dfTtcclxuICAgICAgICAgIHBhZGRpbmctdG9wOiAke3NwYWNlc1twYWRkaW5nW1widG9wXCJdXX07XHJcbiAgICAgICAgICBwYWRkaW5nLXJpZ2h0OiAke3NwYWNlc1twYWRkaW5nW1wicmlnaHRcIl1dfTtcclxuICAgICAgICAgIHBhZGRpbmctYm90dG9tOiAke3NwYWNlc1twYWRkaW5nW1wiYm90dG9tXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIHBhZGRpbmc6IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgoc2l6ZXMsIGlucHV0cykge1xyXG4gICAgY29uc3Qgd2lkdGggPSBzaXplc1tpbnB1dHMuc2l6ZV07XHJcbiAgICBsZXQgbWFyZ2lucyA9IFwiXCI7XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgPT09IFwiZmlsbFBhcmVudFwiICYmIGlucHV0cy5tYXJnaW4pIHtcclxuICAgICAgbWFyZ2lucyA9IHRoaXMuZ2V0UGFkZGluZ09yTWFyZ2luKHNpemVzLCBpbnB1dHMubWFyZ2luKTtcclxuICAgIH1cclxuICAgIGxldCBwYWRkaW5ncyA9IFwiXCI7XHJcbiAgICBpZiAoaW5wdXRzLnBhZGRpbmcpIHtcclxuICAgICAgcGFkZGluZ3MgPSB0aGlzLmdldFBhZGRpbmdPck1hcmdpbihzaXplcywgaW5wdXRzLnBhZGRpbmcpO1xyXG4gICAgfVxyXG4gICAgaWYocGFkZGluZ3MgfHwgbWFyZ2lucykge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIHdpZHRoOiBjYWxjKCR7d2lkdGh9ICR7cGFkZGluZ3N9ICR7bWFyZ2luc30pO1xyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB3aWR0aDogJHt3aWR0aH07XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG4gIGdldFBhZGRpbmdPck1hcmdpbihzaXplLCBwYWRkaW5nT3JNYXJnaW4pIHtcclxuICAgIGxldCBmaW5hbFBhZGRpbmdPck1hcmdpbiA9IFwiXCI7XHJcbiAgICBpZiAocGFkZGluZ09yTWFyZ2luICYmIHR5cGVvZiBwYWRkaW5nT3JNYXJnaW4gIT09IFwib2JqZWN0XCIpIHtcclxuICAgICAgZmluYWxQYWRkaW5nT3JNYXJnaW4gPVxyXG4gICAgICAgIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luXSArIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luXTtcclxuICAgIH0gZWxzZSBpZiAoc2l6ZSkge1xyXG4gICAgICBpZiAoIXBhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdICYmIHBhZGRpbmdPck1hcmdpbltcImxlZnRcIl0pIHtcclxuICAgICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXV07XHJcbiAgICAgIH0gZWxzZSBpZiAoIXBhZGRpbmdPck1hcmdpbltcImxlZnRcIl0gJiYgcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl0pIHtcclxuICAgICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl1dO1xyXG4gICAgICB9IGVsc2UgaWYgKHBhZGRpbmdPck1hcmdpbltcImxlZnRcIl0gJiYgcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl0pIHtcclxuICAgICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9XHJcbiAgICAgICAgICBcIiAtIFwiICtcclxuICAgICAgICAgIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdXSArXHJcbiAgICAgICAgICBcIiAtIFwiICtcclxuICAgICAgICAgIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXV07XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJldHVybiBmaW5hbFBhZGRpbmdPck1hcmdpbjtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoV2l0aFNpemUoc2l6ZSwgcGFkZGluZykge1xyXG4gICAgbGV0IHBhZGRpbmdzID0gXCJcIjtcclxuICAgIGlmIChwYWRkaW5nKSB7XHJcbiAgICAgIHBhZGRpbmdzID1cclxuICAgICAgICBwYWRkaW5nICYmIHR5cGVvZiBwYWRkaW5nICE9PSBcIm9iamVjdFwiXHJcbiAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ10gKyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmddXHJcbiAgICAgICAgICA6IHBhZGRpbmcgJiYgc2l6ZVxyXG4gICAgICAgICAgPyBwYWRkaW5nW1wicmlnaHRcIl0gPT09IHVuZGVmaW5lZCAmJiBwYWRkaW5nW1wibGVmdFwiXVxyXG4gICAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcImxlZnRcIl1dXHJcbiAgICAgICAgICAgIDogcGFkZGluZ1tcImxlZnRcIl0gPT09IHVuZGVmaW5lZCAmJiBwYWRkaW5nW1wicmlnaHRcIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJyaWdodFwiXV1cclxuICAgICAgICAgICAgOiBwYWRkaW5nW1wibGVmdFwiXSAmJiBwYWRkaW5nW1wicmlnaHRcIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJsZWZ0XCJdXSArIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcInJpZ2h0XCJdXVxyXG4gICAgICAgICAgICA6IFwiXCJcclxuICAgICAgICAgIDogXCJcIjtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiBjYWxjKCR7c2l6ZX0gJHtwYWRkaW5nc30pO1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZU1pbldpZHRoKHNpemVzLCBtYXJnaW4pIHtcclxuICAgIGNvbnN0IHZhbHVlID1cclxuICAgICAgbWFyZ2luICYmIHR5cGVvZiBtYXJnaW4gIT09IFwib2JqZWN0XCJcclxuICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgbWluLXdpZHRoOiBjYWxjKFxyXG4gICAgICAgICAgICAgICR7c2l6ZXNbXCJzbWFsbFwiXX0gLSAke3NwYWNlc1ttYXJnaW5dfSAtICR7c3BhY2VzW21hcmdpbl19XHJcbiAgICAgICAgICAgICk7XHJcbiAgICAgICAgICBgXHJcbiAgICAgICAgOiBtYXJnaW5cclxuICAgICAgICA/IG1hcmdpbltcInJpZ2h0XCJdID09PSB1bmRlZmluZWQgJiYgbWFyZ2luW1wibGVmdFwiXVxyXG4gICAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgICAgbWluLXdpZHRoOiBjYWxjKCR7c2l6ZXNbXCJzbWFsbFwiXX0gLSAke3NwYWNlc1ttYXJnaW5bXCJsZWZ0XCJdXX0pO1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgICA6IG1hcmdpbltcImxlZnRcIl0gPT09IHVuZGVmaW5lZCAmJiBtYXJnaW5bXCJyaWdodFwiXVxyXG4gICAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgICAgbWluLXdpZHRoOiBjYWxjKCR7c2l6ZXNbXCJzbWFsbFwiXX0gLSAke3NwYWNlc1ttYXJnaW5bXCJyaWdodFwiXV19KTtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgICAgOiBtYXJnaW5bXCJsZWZ0XCJdICYmIG1hcmdpbltcInJpZ2h0XCJdXHJcbiAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoXHJcbiAgICAgICAgICAgICAgICAke3NpemVzW1wic21hbGxcIl19IC0gJHtzcGFjZXNbbWFyZ2luW1wibGVmdFwiXV19IC0ke3NwYWNlc1ttYXJnaW5bXCJyaWdodFwiXV19XHJcbiAgICAgICAgICAgICAgKTtcclxuICAgICAgICAgICAgYFxyXG4gICAgICAgICAgOiBjc3NgXHJcbiAgICAgICAgICAgICAgbWluLXdpZHRoOiAke3NpemVzW1wic21hbGxcIl19O1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgOiBjc3NgXHJcbiAgICAgICAgICAgIG1pbi13aWR0aDogJHtzaXplc1tcInNtYWxsXCJdfTtcclxuICAgICAgICAgIGA7XHJcbiAgICByZXR1cm4gdmFsdWU7XHJcbiAgfVxyXG5cclxuICBnZXRCb3hTaGFkb3coc2hhZG93RGVwdGgpIHtcclxuICAgIHN3aXRjaCAoc2hhZG93RGVwdGgpIHtcclxuICAgICAgY2FzZSBcIjFcIjpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYm94LXNoYWRvdzogMHB4IDJweCAxcHggLTFweCByZ2JhKDAsIDAsIDAsIDAuMiksXHJcbiAgICAgICAgICAgIDBweCAxcHggMXB4IDBweCByZ2JhKDAsIDAsIDAsIDAuMTQpLFxyXG4gICAgICAgICAgICAwcHggMXB4IDNweCAwcHggcmdiYSgwLCAwLCAwLCAwLjEyKTtcclxuICAgICAgICBgO1xyXG4gICAgICBjYXNlIFwiMlwiOlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBib3gtc2hhZG93OiAwcHggM3B4IDNweCAtMnB4IHJnYmEoMCwgMCwgMCwgMC4yKSxcclxuICAgICAgICAgICAgMHB4IDNweCA0cHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xNCksXHJcbiAgICAgICAgICAgIDBweCAxcHggOHB4IDBweCByZ2JhKDAsIDAsIDAsIDAuMTIpO1xyXG4gICAgICAgIGA7XHJcbiAgICAgIGRlZmF1bHQ6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJveC1zaGFkb3c6IG5vbmU7XHJcbiAgICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19