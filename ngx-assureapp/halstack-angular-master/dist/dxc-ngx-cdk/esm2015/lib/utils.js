import { css } from "emotion";
import { spaces } from "./variables";
import { Injectable } from "@angular/core";
export class CssUtils {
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
    calculateWidth(sizes, inputs) {
        const width = sizes[inputs.size];
        let margins = "";
        if (inputs.size === "fillParent" && inputs.margin) {
            margins = this.getPaddingOrMargin(sizes, inputs.margin);
        }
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
    getPaddingOrMargin(size, paddingOrMargin) {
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
    calculateWidthWithSize(size, padding) {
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
    calculateHeightWithSize(size, padding) {
        let paddings = "";
        if (padding) {
            paddings =
                padding && typeof padding !== "object"
                    ? " - " + spaces[padding] + " - " + spaces[padding]
                    : padding && size
                        ? padding["top"] === undefined && padding["bottom"]
                            ? " - " + spaces[padding["bottom"]]
                            : padding["bottom"] === undefined && padding["top"]
                                ? " - " + spaces[padding["top"]]
                                : padding["bottom"] && padding["top"]
                                    ? " - " + spaces[padding["bottom"]] + " - " + spaces[padding["top"]]
                                    : ""
                        : "";
        }
        return css `
      height: calc(${size} ${paddings});
    `;
    }
    calculateMinWidth(sizes, margin) {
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
CssUtils.decorators = [
    { type: Injectable }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidXRpbHMuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL3V0aWxzLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLE1BQU0sRUFBRSxNQUFNLGFBQWEsQ0FBQztBQUNyQyxPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBRzNDLE1BQU0sT0FBTyxRQUFRO0lBQ25CLFVBQVUsQ0FBQyxNQUFNO1FBQ2YsT0FBTyxNQUFNLElBQUksT0FBTyxNQUFNLEtBQUssUUFBUTtZQUN6QyxDQUFDLENBQUMsR0FBRyxDQUFBO29CQUNTLE1BQU0sQ0FBQyxNQUFNLENBQUM7U0FDekI7WUFDSCxDQUFDLENBQUMsTUFBTSxJQUFJLE1BQU0sS0FBSyxJQUFJO2dCQUMzQixDQUFDLENBQUMsR0FBRyxDQUFBO3lCQUNjLE1BQU0sQ0FBQyxNQUFNLENBQUMsTUFBTSxDQUFDLENBQUM7d0JBQ3ZCLE1BQU0sQ0FBQyxNQUFNLENBQUMsS0FBSyxDQUFDLENBQUM7MEJBQ25CLE1BQU0sQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDLENBQUM7MkJBQ3RCLE1BQU0sQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUFDLENBQUM7U0FDMUM7Z0JBQ0gsQ0FBQyxDQUFDLEdBQUcsQ0FBQTs7U0FFRixDQUFDO0lBQ1IsQ0FBQztJQUVELFlBQVksQ0FBQyxNQUFNO1FBQ2pCLE9BQU8sTUFBTSxJQUFJLE9BQU8sTUFBTSxLQUFLLFFBQVE7WUFDekMsQ0FBQyxDQUFDLEdBQUcsQ0FBQTt3QkFDYSxNQUFNLENBQUMsTUFBTSxDQUFDO1NBQzdCO1lBQ0gsQ0FBQyxDQUFDLE1BQU0sSUFBSSxNQUFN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QUcsQ0FBQTs7U0FFVCxDQUFDO1NBQ0w7SUFDSCxDQUFDOzs7WUF6TEYsVUFBVSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IHNwYWNlcyB9IGZyb20gXCIuL3ZhcmlhYmxlc1wiO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuXHJcbkBJbmplY3RhYmxlKClcclxuZXhwb3J0IGNsYXNzIENzc1V0aWxzIHtcclxuICBnZXRNYXJnaW5zKG1hcmdpbikge1xyXG4gICAgcmV0dXJuIG1hcmdpbiAmJiB0eXBlb2YgbWFyZ2luICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luOiAke3NwYWNlc1ttYXJnaW5dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogbWFyZ2luICYmIG1hcmdpbiAhPT0gbnVsbFxyXG4gICAgICA/IGNzc2BcclxuICAgICAgICAgIG1hcmdpbi1sZWZ0OiAke3NwYWNlc1ttYXJnaW5bXCJsZWZ0XCJdXX07XHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiAke3NwYWNlc1ttYXJnaW5bXCJ0b3BcIl1dfTtcclxuICAgICAgICAgIG1hcmdpbi1yaWdodDogJHtzcGFjZXNbbWFyZ2luW1wicmlnaHRcIl1dfTtcclxuICAgICAgICAgIG1hcmdpbi1ib3R0b206ICR7c3BhY2VzW21hcmdpbltcImJvdHRvbVwiXV19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBjc3NgXHJcbiAgICAgICAgICBtYXJnaW46IDBweDtcclxuICAgICAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0VG9wTWFyZ2luKG1hcmdpbikge1xyXG4gICAgcmV0dXJuIG1hcmdpbiAmJiB0eXBlb2YgbWFyZ2luICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgbWFyZ2luLXRvcDogJHtzcGFjZXNbbWFyZ2luXX07XHJcbiAgICAgICAgYFxyXG4gICAgICA6IG1hcmdpbiAmJiBtYXJnaW4gIT09IG51bGxcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBtYXJnaW4tdG9wOiAke3NwYWNlc1ttYXJnaW5bXCJ0b3BcIl1dfTtcclxuICAgICAgICBgXHJcbiAgICAgIDogY3NzYFxyXG4gICAgICAgICAgbWFyZ2luOiAwcHg7XHJcbiAgICAgICAgYDtcclxuICB9XHJcblxyXG4gIGdldFBhZGRpbmdzKHBhZGRpbmcpIHtcclxuICAgIHJldHVybiBwYWRkaW5nICYmIHR5cGVvZiBwYWRkaW5nICE9PSBcIm9iamVjdFwiXHJcbiAgICAgID8gY3NzYFxyXG4gICAgICAgICAgcGFkZGluZzogJHtzcGFjZXNbcGFkZGluZ119O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBwYWRkaW5nICYmIHBhZGRpbmcgIT09IG51bGxcclxuICAgICAgPyBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nLWxlZnQ6ICR7c3BhY2VzW3BhZGRpbmdbXCJsZWZ0XCJdXX07XHJcbiAgICAgICAgICBwYWRkaW5nLXRvcDogJHtzcGFjZXNbcGFkZGluZ1tcInRvcFwiXV19O1xyXG4gICAgICAgICAgcGFkZGluZy1yaWdodDogJHtzcGFjZXNbcGFkZGluZ1tcInJpZ2h0XCJdXX07XHJcbiAgICAgICAgICBwYWRkaW5nLWJvdHRvbTogJHtzcGFjZXNbcGFkZGluZ1tcImJvdHRvbVwiXV19O1xyXG4gICAgICAgIGBcclxuICAgICAgOiBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nOiAwcHg7XHJcbiAgICAgICAgYDtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKHNpemVzLCBpbnB1dHMpIHtcclxuICAgIGNvbnN0IHdpZHRoID0gc2l6ZXNbaW5wdXRzLnNpemVdO1xyXG4gICAgbGV0IG1hcmdpbnMgPSBcIlwiO1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSBcImZpbGxQYXJlbnRcIiAmJiBpbnB1dHMubWFyZ2luKSB7XHJcbiAgICAgIG1hcmdpbnMgPSB0aGlzLmdldFBhZGRpbmdPck1hcmdpbihzaXplcywgaW5wdXRzLm1hcmdpbik7XHJcbiAgICB9XHJcbiAgICBsZXQgcGFkZGluZ3MgPSBcIlwiO1xyXG4gICAgaWYgKGlucHV0cy5wYWRkaW5nKSB7XHJcbiAgICAgIHBhZGRpbmdzID0gdGhpcy5nZXRQYWRkaW5nT3JNYXJnaW4oc2l6ZXMsIGlucHV0cy5wYWRkaW5nKTtcclxuICAgIH1cclxuICAgIGlmKHBhZGRpbmdzIHx8IG1hcmdpbnMpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB3aWR0aDogY2FsYygke3dpZHRofSAke3BhZGRpbmdzfSAke21hcmdpbnN9KTtcclxuICAgICAgYDtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6ICR7d2lkdGh9O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuIFxyXG4gIGdldFBhZGRpbmdPck1hcmdpbihzaXplLCBwYWRkaW5nT3JNYXJnaW4pIHtcclxuICAgIGxldCBmaW5hbFBhZGRpbmdPck1hcmdpbiA9IFwiXCI7XHJcbiAgICBpZiAocGFkZGluZ09yTWFyZ2luICYmIHR5cGVvZiBwYWRkaW5nT3JNYXJnaW4gIT09IFwib2JqZWN0XCIpIHtcclxuICAgICAgZmluYWxQYWRkaW5nT3JNYXJnaW4gPVxyXG4gICAgICAgIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luXSArIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luXTtcclxuICAgIH0gZWxzZSBpZiAoc2l6ZSkge1xyXG4gICAgICBpZiAoIXBhZGRpbmdPck1hcmdpbltcInJpZ2h0XCJdICYmIHBhZGRpbmdPck1hcmdpbltcImxlZnRcIl0pIHtcclxuICAgICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wibGVmdFwiXV07XHJcbiAgICAgIH0gZWxzZSBpZiAoIXBhZGRpbmdPck1hcmdpbltcImxlZnRcIl0gJiYgcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl0pIHtcclxuICAgICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl1dO1xyXG4gICAgICB9IGVsc2UgaWYgKHBhZGRpbmdPck1hcmdpbltcImxlZnRcIl0gJiYgcGFkZGluZ09yTWFyZ2luW1wicmlnaHRcIl0pIHtcclxuICAgICAgICBmaW5hbFBhZGRpbmdPck1hcmdpbiA9XHJcbiAgICAgICAgICBcIiAtIFwiICtcclxuICAgICAgICAgIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJsZWZ0XCJdXSArXHJcbiAgICAgICAgICBcIiAtIFwiICtcclxuICAgICAgICAgIHNwYWNlc1twYWRkaW5nT3JNYXJnaW5bXCJyaWdodFwiXV07XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHJldHVybiBmaW5hbFBhZGRpbmdPck1hcmdpbjtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoV2l0aFNpemUoc2l6ZSwgcGFkZGluZykge1xyXG4gICAgbGV0IHBhZGRpbmdzID0gXCJcIjtcclxuICAgIGlmIChwYWRkaW5nKSB7XHJcbiAgICAgIHBhZGRpbmdzID1cclxuICAgICAgICBwYWRkaW5nICYmIHR5cGVvZiBwYWRkaW5nICE9PSBcIm9iamVjdFwiXHJcbiAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ10gKyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmddXHJcbiAgICAgICAgICA6IHBhZGRpbmcgJiYgc2l6ZVxyXG4gICAgICAgICAgPyBwYWRkaW5nW1wicmlnaHRcIl0gPT09IHVuZGVmaW5lZCAmJiBwYWRkaW5nW1wibGVmdFwiXVxyXG4gICAgICAgICAgICA/IFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcImxlZnRcIl1dXHJcbiAgICAgICAgICAgIDogcGFkZGluZ1tcImxlZnRcIl0gPT09IHVuZGVmaW5lZCAmJiBwYWRkaW5nW1wicmlnaHRcIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJyaWdodFwiXV1cclxuICAgICAgICAgICAgOiBwYWRkaW5nW1wibGVmdFwiXSAmJiBwYWRkaW5nW1wicmlnaHRcIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJsZWZ0XCJdXSArIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcInJpZ2h0XCJdXVxyXG4gICAgICAgICAgICA6IFwiXCJcclxuICAgICAgICAgIDogXCJcIjtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiBjYWxjKCR7c2l6ZX0gJHtwYWRkaW5nc30pO1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZUhlaWdodFdpdGhTaXplKHNpemUsIHBhZGRpbmcpIHtcclxuICAgIGxldCBwYWRkaW5ncyA9IFwiXCI7XHJcbiAgICBpZiAocGFkZGluZykge1xyXG4gICAgICBwYWRkaW5ncyA9XHJcbiAgICAgICAgcGFkZGluZyAmJiB0eXBlb2YgcGFkZGluZyAhPT0gXCJvYmplY3RcIlxyXG4gICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmddICsgXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nXVxyXG4gICAgICAgICAgOiBwYWRkaW5nICYmIHNpemVcclxuICAgICAgICAgID8gcGFkZGluZ1tcInRvcFwiXSA9PT0gdW5kZWZpbmVkICYmIHBhZGRpbmdbXCJib3R0b21cIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJib3R0b21cIl1dXHJcbiAgICAgICAgICAgIDogcGFkZGluZ1tcImJvdHRvbVwiXSA9PT0gdW5kZWZpbmVkICYmIHBhZGRpbmdbXCJ0b3BcIl1cclxuICAgICAgICAgICAgPyBcIiAtIFwiICsgc3BhY2VzW3BhZGRpbmdbXCJ0b3BcIl1dXHJcbiAgICAgICAgICAgIDogcGFkZGluZ1tcImJvdHRvbVwiXSAmJiBwYWRkaW5nW1widG9wXCJdXHJcbiAgICAgICAgICAgID8gXCIgLSBcIiArIHNwYWNlc1twYWRkaW5nW1wiYm90dG9tXCJdXSArIFwiIC0gXCIgKyBzcGFjZXNbcGFkZGluZ1tcInRvcFwiXV1cclxuICAgICAgICAgICAgOiBcIlwiXHJcbiAgICAgICAgICA6IFwiXCI7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBoZWlnaHQ6IGNhbGMoJHtzaXplfSAke3BhZGRpbmdzfSk7XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlTWluV2lkdGgoc2l6ZXMsIG1hcmdpbikge1xyXG4gICAgY29uc3QgdmFsdWUgPVxyXG4gICAgICBtYXJnaW4gJiYgdHlwZW9mIG1hcmdpbiAhPT0gXCJvYmplY3RcIlxyXG4gICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoXHJcbiAgICAgICAgICAgICAgJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbl19IC0gJHtzcGFjZXNbbWFyZ2luXX1cclxuICAgICAgICAgICAgKTtcclxuICAgICAgICAgIGBcclxuICAgICAgICA6IG1hcmdpblxyXG4gICAgICAgID8gbWFyZ2luW1wicmlnaHRcIl0gPT09IHVuZGVmaW5lZCAmJiBtYXJnaW5bXCJsZWZ0XCJdXHJcbiAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbltcImxlZnRcIl1dfSk7XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICAgIDogbWFyZ2luW1wibGVmdFwiXSA9PT0gdW5kZWZpbmVkICYmIG1hcmdpbltcInJpZ2h0XCJdXHJcbiAgICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6IGNhbGMoJHtzaXplc1tcInNtYWxsXCJdfSAtICR7c3BhY2VzW21hcmdpbltcInJpZ2h0XCJdXX0pO1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgICA6IG1hcmdpbltcImxlZnRcIl0gJiYgbWFyZ2luW1wicmlnaHRcIl1cclxuICAgICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAgIG1pbi13aWR0aDogY2FsYyhcclxuICAgICAgICAgICAgICAgICR7c2l6ZXNbXCJzbWFsbFwiXX0gLSAke3NwYWNlc1ttYXJnaW5bXCJsZWZ0XCJdXX0gLSR7c3BhY2VzW21hcmdpbltcInJpZ2h0XCJdXX1cclxuICAgICAgICAgICAgICApO1xyXG4gICAgICAgICAgICBgXHJcbiAgICAgICAgICA6IGNzc2BcclxuICAgICAgICAgICAgICBtaW4td2lkdGg6ICR7c2l6ZXNbXCJzbWFsbFwiXX07XHJcbiAgICAgICAgICAgIGBcclxuICAgICAgICA6IGNzc2BcclxuICAgICAgICAgICAgbWluLXdpZHRoOiAke3NpemVzW1wic21hbGxcIl19O1xyXG4gICAgICAgICAgYDtcclxuICAgIHJldHVybiB2YWx1ZTtcclxuICB9XHJcblxyXG4gIGdldEJveFNoYWRvdyhzaGFkb3dEZXB0aCkge1xyXG4gICAgc3dpdGNoIChzaGFkb3dEZXB0aCkge1xyXG4gICAgICBjYXNlIFwiMVwiOlxyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBib3gtc2hhZG93OiAwcHggMnB4IDFweCAtMXB4IHJnYmEoMCwgMCwgMCwgMC4yKSxcclxuICAgICAgICAgICAgMHB4IDFweCAxcHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xNCksXHJcbiAgICAgICAgICAgIDBweCAxcHggM3B4IDBweCByZ2JhKDAsIDAsIDAsIDAuMTIpO1xyXG4gICAgICAgIGA7XHJcbiAgICAgIGNhc2UgXCIyXCI6XHJcbiAgICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICAgIGJveC1zaGFkb3c6IDBweCAzcHggM3B4IC0ycHggcmdiYSgwLCAwLCAwLCAwLjIpLFxyXG4gICAgICAgICAgICAwcHggM3B4IDRweCAwcHggcmdiYSgwLCAwLCAwLCAwLjE0KSxcclxuICAgICAgICAgICAgMHB4IDFweCA4cHggMHB4IHJnYmEoMCwgMCwgMCwgMC4xMik7XHJcbiAgICAgICAgYDtcclxuICAgICAgZGVmYXVsdDpcclxuICAgICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgICAgYm94LXNoYWRvdzogbm9uZTtcclxuICAgICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=