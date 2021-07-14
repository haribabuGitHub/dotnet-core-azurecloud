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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXRpbHMuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtY2xhaW1zLWxpYi8iLCJzb3VyY2VzIjpbImxpYi9zY3NzL3V0aWxzLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLGFBQWEsQ0FBQztBQUVyQztJQUFBO0lBbUtBLENBQUM7Ozs7O0lBbEtDLDZCQUFVOzs7O0lBQVYsVUFBVyxNQUFNO1FBQ2YsT0FBTyxNQUFNLElBQUksT0FBTyxNQUFNLEtBQUssUUFBUTtZQUN6QyxDQUFDLENBQUMsR0FBRyxnSEFBQSxzQkFDUyxFQUFjLGFBQ3pCLEtBRFcsTUFBTSxDQUFDLE1BQU0sQ0FBQyxFQUU1QixDQUFDLENBQUMsTUFBTSxJQUFJLE1BQU0sS0FBSyxJQUFJO1lBQzNCLENBQUMsQ0FBQyxHQUFHLGlOQUFBLDJCQUNjLEVBQXNCLDJCQUN2QixFQUFxQiw2QkFDbkIsRUFBdUIsOEJBQ3RCLEVBQXdCLGFBQzFDLEtBSmdCLE1BQU0sQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLENBQUMsRUFDdkIsTUFBTSxDQUFDLE1BQU0sQ0FBQyxLQUFLLENBQUMsQ0FBQyxFQUNuQixNQUFNLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxDQUFDLEVBQ3RCLE1BQU0sQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLENBQUMsRUFFN0MsQ0FBQyxDQUFDLEdBQUcsK0dBQUEsb0NBRUYsSUFBQSxDQUFDO0lBQ1IsQ0FBQzs7Ozs7SUFFRCwrQkFBWTs7OztJQUFaLFVBQWEsTUFBTTtRQUNqQixPQUFPLE1BQU0sSUFBSSxPQUFPLE1BQU0sS0FBSyxRQUFRO1lBQ3pDLENBQUMsQ0FBQyxHQUFHLG9IQUFBLDBCQUNhLEVBQWMsYUFDN0IsS0FEZSxNQUFNLENBQUMsTUFBTSxDQUFDLEVBRWhDLENBQUMsQ0FBQyxNQUFNLElBQUksTUFBTSxLQUFLLElBQUk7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QUFNLENBQUMsTUFBTSxDQUFDLENBQUMsRUFBSyxNQUFNLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBQyxDQUFDLEVBRzlFLENBQUMsQ0FBQyxHQUFHLDZIQUFBLDZCQUNZLEVBQWMsaUJBQzVCLEtBRGMsS0FBSyxDQUFDLE9BQU8sQ0FBQyxDQUM1QjtZQUNMLENBQUMsQ0FBQyxHQUFHLHlIQUFBLDJCQUNZLEVBQWMsZUFDNUIsS0FEYyxLQUFLLENBQUMsT0FBTyxDQUFDLENBQzVCO1FBQ1AsT0FBTyxLQUFLLENBQUM7SUFDZixDQUFDOzs7OztJQUVELCtCQUFZOzs7O0lBQVosVUFBYSxXQUFXO1FBQ3RCLFFBQVEsV0FBVyxFQUFFO1lBQ25CLEtBQUssR0FBRztnQkFDTixPQUFPLEdBQUcseVBBQUEsNEtBSVQsS0FBQztZQUNKLEtBQUssR0FBRztnQkFDTixPQUFPLEdBQUcseVBBQUEsNEtBSVQsS0FBQztZQUNKO2dCQUNFLE9BQU8sR0FBRyxzSEFBQSx5Q0FFVCxLQUFDO1NBQ0w7SUFDSCxDQUFDO0lBQ0gsZUFBQztBQUFELENBQUMsQUFuS0QsSUFtS0MiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBzcGFjZXMgfSBmcm9tIFwiLi92YXJpYWJsZXNcIjtcclxuXHJcbmV4cG9ydCBjbGFzcyBDc3NVdGlscyB7XHJcbiAgZ2V0TWFyZ2lucyhtYXJnaW4pIHtcclxuICAgIHJldHVybiBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbjogJHtzcGFjZXNbbWFyZ2luXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IG1hcmdpbiAmJiBtYXJnaW4gIT09IG51bGxcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW4tbGVmdDogJHtzcGFjZXNbbWFyZ2luW1wibGVmdFwiXV19O1xyXG4gICAgICAgICAgbWFyZ2luLXRvcDogJHtzcGFjZXNbbWFyZ2luW1widG9wXCJdXX07XHJcbiAgICAgICAgICBtYXJnaW4tcmlnaHQ6ICR7c3BhY2VzW21hcmdpbltcInJpZ2h0XCJdXX07XHJcbiAgICAgICAgICBtYXJnaW4tYm90dG9tOiAke3NwYWNlc1ttYXJnaW5bXCJib3R0b21cIl1dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogY3NzYFxyXG4gICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgYDtcclxuICB9XHJcblxyXG4gIGdldFRvcE1hcmdpbihtYXJnaW4pIHtcclxuICAgIHJldHVybiBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi10b3A6ICR7c3BhY2VzW21hcmdpbl19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBtYXJnaW4gJiYgbWFyZ2luICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLXRvcDogJHtzcGFjZXNbbWFyZ2luW1widG9wXCJdXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IGNzc2BcclxuICAgICAgICAgIG1hcmdpbjogMHB4O1xyXG4gICAgICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXRQYWRkaW5ncyhwYWRkaW5nKSB7XHJcbiAgICByZXR1cm4gcGFkZGluZyAmJiB0eXBlb2YgcGFkZGluZyAhPT0gXCJvYmplY3RcIlxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIHBhZGRpbmc6ICR7c3BhY2VzW3BhZGRpbmddfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogcGFkZGluZyAmJiBwYWRkaW5nICE9PSBudWxsXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgcGFkZGluZy1sZWZ0OiAke3NwYWNlc1twYWRkaW5nW1wibGVmdFwiXV19O1xyXG4gICAgICAgICAgcGFkZGluZy10b3A6ICR7c3BhY2VzW3BhZGRpbmdbXCJ0b3BcIl1dfTtcclxuICAgICAgICAgIHBhZGRpbmctcmlnaHQ6ICR7c3BhY2VzW3BhZGRpbmdbXCJyaWdodFwiXV19O1xyXG4gICAgICAgICAgcGFkZGluZy1ib3R0b206ICR7c3BhY2VzW3BhZGRpbmdbXCJib3R0b21cIl1dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogY3NzYFxyXG4gICAgICAgICAgcGFkZGluZzogMHB4O1xyXG4gICAgICAgIGA7XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChzaXplcywgaW5wdXRzKSB7XHJcbiAgICBjb25zdCB3aWR0aCA9IHNpemVzW2lucHV0cy5zaXplXTtcclxuICAgIGxldCBtYXJnaW5zID0gXCJcIjtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIgJiYgaW5wdXRzLm1hcmdpbikge1xyXG4gICAgICBtYXJnaW5zID0gdGhpcy5nZXRQYWRkaW5nT3JNYXJnaW4oc2l6ZXMsIGlucHV0cy5tYXJnaW4pO1xyXG4gICAgfVxyXG4gICAgbGV0IHBhZGRpbmdzID0gXCJcIjtcclxuICAgIGlmIChpbnB1dHMucGFkZGluZykge1xyXG4gICAgICBwYWRkaW5ncyA9IHRoaXMuZ2V0UGFkZGluZ09yTWFyZ2luKHNpemVzLCBpbnB1dHMucGFkZGluZyk7XHJcbiAgICB9XHJcbiAgICBpZihwYWRkaW5ncyB8fCBtYXJnaW5zKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6IGNhbGMoJHt3aWR0aH0gJHtwYWRkaW5nc30gJHttYXJnaW5zfSk7XHJcbiAgICAgIGA7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIHdpZHRoOiAke3dpZHRofTtcclxuICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcbiAgZ2V0UGFkZGluZ09yTWFyZ2luKHNpemUsIHBhZGRpbmdPck1hcmdpbikge1xyXG4gICAgbGV0IGZpbmFsUGFkZGluZ09yTWFyZ2luID0gXCJcIjtcclxuICAgIGlmIChwYWRkaW5nT3JNYXJnaW4gJiYgdHlwZW9mIHBhZGRpbmdPck1hcmdpbiAhPT0gXCJvYmplY3RcIikge1xyXG4gICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9XHJcbiAgICAgICAgXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5dICsgXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5dO1xyXG4gICAgfSBlbHNlIGlmIChzaXplKSB7XHJcbiAgICAgIGlmICghcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl0gJiYgcGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXSkge1xyXG4gICAgICAgIGZpbmFsUGFkZGluZ09yTWFyZ2luID0gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdXTtcclxuICAgICAgfSBlbHNlIGlmICghcGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXSAmJiBwYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXSkge1xyXG4gICAgICAgIGZpbmFsUGFkZGluZ09yTWFyZ2luID0gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXV07XHJcbiAgICAgIH0gZWxzZSBpZiAocGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXSAmJiBwYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXSkge1xyXG4gICAgICAgIGZpbmFsUGFkZGluZ09yTWFyZ2luID1cclxuICAgICAgICAgIFwiIC0gXCIgK1xyXG4gICAgICAgICAgc3BhY2VzW3BhZGRpbmdPck1hcmdpbltcImxlZnRcIl1dICtcclxuICAgICAgICAgIFwiIC0gXCIgK1xyXG4gICAgICAgICAgc3BhY2VzW3BhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdXTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gICAgcmV0dXJuIGZpbmFsUGFkZGluZ09yTWFyZ2luO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGhXaXRoU2l6ZShzaXplLCBwYWRkaW5nKSB7XHJcbiAgICBsZXQgcGFkZGluZ3MgPSBcIlwiO1xyXG4gICAgaWYgKHBhZGRpbmcpIHtcclxuICAgICAgcGFkZGluZ3MgPVxyXG4gICAgICAgIHBhZGRpbmcgJiYgdHlwZW9mIHBhZGRpbmcgIT09IFwib2JqZWN0XCJcclxuICAgICAgICAgID8gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nXSArIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ11cclxuICAgICAgICAgIDogcGFkZGluZyAmJiBzaXplXHJcbiAgICAgICAgICA/IHBhZGRpbmdbXCJyaWdodFwiXSA9PT0gdW5kZWZpbmVkICYmIHBhZGRpbmdbXCJsZWZ0XCJdXHJcbiAgICAgICAgICAgID8gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nW1wibGVmdFwiXV1cclxuICAgICAgICAgICAgOiBwYWRkaW5nW1wibGVmdFwiXSA9PT0gdW5kZWZpbmVkICYmIHBhZGRpbmdbXCJyaWdodFwiXVxyXG4gICAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcInJpZ2h0XCJdXVxyXG4gICAgICAgICAgICA6IHBhZGRpbmdbXCJsZWZ0XCJdICYmIHBhZGRpbmdbXCJyaWdodFwiXVxyXG4gICAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcImxlZnRcIl1dICsgXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nW1wicmlnaHRcIl1dXHJcbiAgICAgICAgICAgIDogXCJcIlxyXG4gICAgICAgICAgOiBcIlwiO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6IGNhbGMoJHtzaXplfSAke3BhZGRpbmdzfSk7XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlTWluV2lkdGgoc2l6ZXMsIG1hcmdpbikge1xyXG4gICAgY29uc3QgdmFsdWUgPVxyXG4gICAgICBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoXHJcbiAgICAgICAgICAgICAgJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbl19IC0gJHtzcGFjZXNbbWFyZ2luXX1cclxuICAgICAgICAgICAgKTtcclxuICAgICAgICAgIGBcclxuICAgICAgICA6IG1hcmdpblxyXG4gICAgICAgID8gbWFyZ2luW1wicmlnaHRcIl0gPT09IHVuZGVmaW5lZCAmJiBtYXJnaW5bXCJsZWZ0XCJdXHJcbiAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbltcImxlZnRcIl1dfSk7XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICAgIDogbWFyZ2luW1wibGVmdFwiXSA9PT0gdW5kZWZpbmVkICYmIG1hcmdpbltcInJpZ2h0XCJdXHJcbiAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbltcInJpZ2h0XCJdXX0pO1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgICA6IG1hcmdpbltcImxlZnRcIl0gJiYgbWFyZ2luW1wicmlnaHRcIl1cclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIG1pbi13aWR0aDogY2FsYyhcclxuICAgICAgICAgICAgICAgICR7c2l6ZXNbXCJzbWFsbFwiXX0gLSAke3NwYWNlc1ttYXJnaW5bXCJsZWZ0XCJdXX0gLSR7c3BhY2VzW21hcmdpbltcInJpZ2h0XCJdXX1cclxuICAgICAgICAgICAgICApO1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgICA6IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6ICR7c2l6ZXNbXCJzbWFsbFwiXX07XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICA6IGNzc2BcclxuICAgICAgICAgICAgbWluLXdpZHRoOiAke3NpemVzW1wic21hbGxcIl19O1xyXG4gICAgICAgICAgYDtcclxuICAgIHJldHVybiB2YWx1ZTtcclxuICB9XHJcblxyXG4gIGdldEJveFNoYWRvdyhzaGFkb3dEZXB0aCkge1xyXG4gICAgc3dpdGNoIChzaGFkb3dEZXB0aCkge1xyXG4gICAgICBjYXNlIFwiMVwiOlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBib3gtc2hhZG93OiAwcHggMnB4IDFweCAtMXB4IHJnYmEoMCwgMCwgMCwgMC4yKSxcclxuICAgICAgICAgICAgMHB4IDFweCAxcHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xNCksXHJcbiAgICAgICAgICAgIDBweCAxcHggM3B4IDBweCByZ2JhKDAsIDAsIDAsIDAuMTIpO1xyXG4gICAgICAgIGA7XHJcbiAgICAgIGNhc2UgXCIyXCI6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJveC1zaGFkb3c6IDBweCAzcHggM3B4IC0ycHggcmdiYSgwLCAwLCAwLCAwLjIpLFxyXG4gICAgICAgICAgICAwcHggM3B4IDRweCAwcHggcmdiYSgwLCAwLCAwLCAwLjE0KSxcclxuICAgICAgICAgICAgMHB4IDFweCA4cHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xMik7XHJcbiAgICAgICAgYDtcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYm94LXNoYWRvdzogbm9uZTtcclxuICAgICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=