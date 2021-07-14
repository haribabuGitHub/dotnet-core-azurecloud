import { Component, Input, HostBinding, Output, EventEmitter, ContentChildren, QueryList, ChangeDetectorRef, } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { coerceBooleanProperty, coerceNumberProperty, } from "@angular/cdk/coercion";
import { DxcButtonIconComponent } from "./dxc-button-icon/dxc-button-icon.component";
export class DxcButtonComponent {
    constructor(utils, cdRef) {
        this.utils = utils;
        this.cdRef = cdRef;
        this.border = true;
        this.type = 'button';
        this.onClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            mode: "primary",
            disabled: false,
            label: null,
            iconSrc: null,
            iconPosition: "before",
            margin: null,
            size: "fitContent",
            tabIndexValue: 0
        });
        this.sizes = {
            small: "42px",
            medium: "120px",
            large: "240px",
            fillParent: "100%",
            fitContent: "unset",
        };
    }
    get disabled() {
        return this._disabled;
    }
    set disabled(value) {
        this._disabled = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngAfterViewChecked() {
        if (this.dxcButtonIcon.length !== 0) {
            this.iconSrc = "";
        }
        this.cdRef.detectChanges();
    }
    ngOnChanges(changes) {
        if (this.iconPosition !== "after") {
            this.iconPosition = "before";
        }
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    onClickHandler($event) {
        this.onClick.emit($event);
    }
    setPadding(size) {
        if (size === "small") {
            return css `
        padding: 11px 11px 6px;
        min-width: calc(100% - 22px);
      `;
        }
        return css `
      padding: 12px 30px;
      min-width: unset;
    `;
    }
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;
      vertical-align: middle;
      ${this.utils.calculateWidth(this.sizes, inputs)}
      button {
        padding: 12px 30px;
        ${this.setPadding(inputs.size)}
        border-radius: 4px;
        width: 100%;
        min-height: 43px;
        line-height: 19px;
        font-family: var(--fontFamily);
        font-size: 14px;
        font-weight: 500;
        white-space: normal;
        letter-spacing: 1px;
        ${this.getModeStyle()}
        span.mat-button-wrapper {
          text-transform: uppercase;
          display: flex;
          align-items: center;
          justify-content: center;
          ${this.iconPosition === "after"
            ? "flex-direction: row-reverse;"
            : "flex-direction: row;"}

          & > span {
            display: block;
            width: 100%;
            z-index: 20;
            white-space: normal;
            overflow: hidden;
            text-overflow: ellipsis;
            text-align: center;
          }
          dxc-button-icon {
            display: flex;
          }
          img,
          svg {
            ${this.iconPosition === "before"
            ? "margin-right: 10px;"
            : "margin-left: 10px;"}
            height: 15px;
            width: 15px;
            z-index: 20;
          }
          mat-icon {
            font-size: 20px;
            width: auto;
            height: auto;
            margin-bottom: -2.5px;
            margin-top: -2.5px;
          }

          i {
            font-size: 18px;
            margin-bottom: -2.5px;
            margin-top: -2.5px;
          }

          mat-icon:first-child,
          i:first-child {
            margin-right: 6px;

            &:last-child {
              margin-right: 6px;
              margin-left: 6px;
            }
          }

          span + mat-icon,
          span + i {
            margin-left: 6px;
          }
        }

        &:attr(disabled) {
          cursor: not-allowed;
        }

        &:disabled {
          cursor: not-allowed;
        }
      }
    `;
    }
    getModeStyle() {
        if (this.mode === "secondary") {
            return this.getSecondaryStyle();
        }
        else if (this.mode === "text") {
            return this.getTextStyle();
        }
        else {
            return this.getPrimaryStyle();
        }
    }
    getPrimaryStyle() {
        return css `
      background: var(--button-primaryBackgroundColor);
      color: var(--button-primaryFontColor);
      ${this.border == true ? `span.mat-button-ripple { border: 2px solid transparent;}` : ``}
      &:hover:not([disabled]) {
        background: var(--button-primaryHoverBackgroundColor);
        color: var(--button-primaryHoverFontColor);
      }
      &:disabled {
        background: var(--button-disabledPrimaryBackgroundColor);
        color: var(--button-disabledPrimaryFontColor) !important;
      }
      &:focus:not([disabled]) {
        outline: -webkit-focus-ring-color auto 1px;
        outline-color: var(--button-focusColor);
      }
      &:active:not([disabled]) {
        background: var(--button-primaryActiveBackgroundColor);
      }
    `;
    }
    getSecondaryStyle() {
        return css `
      color: var(--button-secondaryFontColor);
      background-color: var(--button-secondaryBackgroundColor);
      ${this.border == true ? `span.mat-button-ripple {
        border: 2px solid var(--button-secondaryOutlinedColor);
      }` : ``}
      &:hover:not([disabled]) {
        border-color: var(--button-hoverOutlinedColor);
        background: var(--button-secondaryHoverBackgroundColor);
        color: var(--button-secondaryHoverFontColor);
      }
      &:disabled {
        border-color: var(--button-disabledSecondaryOutlinedColor);
        color: var(--button-disabledSecondaryFontColor) !important;
        ${this.border == true ? `span.mat-button-ripple {
          border: 2px solid var(--button-disabledSecondaryOutlinedColor);
        }` : ``}
      }
      &:focus {
        outline: -webkit-focus-ring-color auto 1px;
        outline-color: var(--button-focusColor);
        background-color: var(--button-secondaryBackgroundColor);
        color: var(--button-secondaryHoverFontColor);
      }
      &:active:not([disabled]) {
        background: var(--button-secondaryActiveBackgroundColor);
        border-color: var(--button-secondaryOutlinedColor);
        color: var(--button-secondaryHoverFontColor);
      }
    `;
    }
    getTextStyle() {
        return css `
      background-color: var(--button-textBackgroundColor);
      color: var(--button-textFontColor);
      ${this.border == true ? `span.mat-button-ripple {
        border: 2px solid transparent;
      }` : ``}
      &:hover:not([disabled]) {
        background: var(--button-textHoverBackgroundColor);
        color: var(--button-textHoverFontColor);
      }
      &:disabled {
        color: var(--button-disabledTextFontColor) !important;
      }
      &:focus {
        outline: -webkit-focus-ring-color auto 1px;
        outline-color: var(--button-focusColor);
        background-color: var(--button-textBackgroundColor);
        color: var(--button-textFontColor);
      }
      &:active:not([disabled]) {
        background-color: var(--button-textActiveBackgroundColor);
        color: var(--button-textHoverFontColor);
      }
    `;
    }
}
DxcButtonComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-button",
                template: "<button\r\n  disableRipple\r\n  mat-button\r\n  [disabled]=\"disabled\"\r\n  (click)=\"onClickHandler($event)\"\r\n  [tabindex]=\"disabled ? -1 : tabIndexValue\"\r\n  [type]=\"type\"\r\n>\r\n  <img\r\n    src=\"{{ iconSrc }}\"\r\n    *ngIf=\"iconSrc\"\r\n  />\r\n  <ng-content select=\"dxc-button-icon\"></ng-content>\r\n  <span *ngIf=\"label\">{{ label }}</span>\r\n</button>\r\n",
                providers: [CssUtils]
            },] }
];
DxcButtonComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef }
];
DxcButtonComponent.propDecorators = {
    mode: [{ type: Input }],
    disabled: [{ type: Input }],
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    border: [{ type: Input }],
    type: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onClick: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    dxcButtonIcon: [{ type: ContentChildren, args: [DxcButtonIconComponent,] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWJ1dHRvbi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1idXR0b24vZHhjLWJ1dHRvbi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUNYLE1BQU0sRUFDTixZQUFZLEVBRVosZUFBZSxFQUNmLFNBQVMsRUFDVCxpQkFBaUIsR0FDbEIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUNMLHFCQUFxQixFQUNyQixvQkFBb0IsR0FDckIsTUFBTSx1QkFBdUIsQ0FBQztBQUMvQixPQUFPLEVBQUUsc0JBQXNCLEVBQUUsTUFBTSw2Q0FBNkMsQ0FBQztBQU9yRixNQUFNLE9BQU8sa0JBQWtCO0lBNEM3QixZQUFvQixLQUFlLEVBQVUsS0FBd0I7UUFBakQsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQUFVLFVBQUssR0FBTCxLQUFLLENBQW1CO1FBN0I1RCxXQUFNLEdBQVcsSUFBSSxDQUFDO1FBQ3RCLFNBQUksR0FBVSxRQUFRLENBQUM7UUFVdEIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUFPNUMsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxJQUFJLEVBQUUsU0FBUztZQUNmLFFBQVEsRUFBRSxLQUFLO1lBQ2YsS0FBSyxFQUFFLElBQUk7WUFDWCxPQUFPLEVBQUUsSUFBSTtZQUNiLFlBQVksRUFBRSxRQUFRO1lBQ3RCLE1BQU0sRUFBRSxJQUFJO1lBQ1osSUFBSSxFQUFFLFlBQVk7WUFDbEIsYUFBYSxFQUFFLENBQUM7U0FDakIsQ0FBQyxDQUFDO1FBK0JILFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxNQUFNO1lBQ2IsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxNQUFNO1lBQ2xCLFVBQVUsRUFBRSxPQUFPO1NBQ3BCLENBQUM7SUFuQ3NFLENBQUM7SUExQ3pFLElBQ0ksUUFBUTtRQUNWLE9BQU8sSUFBSSxDQUFDLFNBQVMsQ0FBQztJQUN4QixDQUFDO0lBQ0QsSUFBSSxRQUFRLENBQUMsS0FBYztRQUN6QixJQUFJLENBQUMsU0FBUyxHQUFHLHFCQUFxQixDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ2hELENBQUM7SUFTRCxJQUNJLGFBQWE7UUFDZixPQUFPLElBQUksQ0FBQyxjQUFjLENBQUM7SUFDN0IsQ0FBQztJQUNELElBQUksYUFBYSxDQUFDLEtBQWE7UUFDN0IsSUFBSSxDQUFDLGNBQWMsR0FBRyxvQkFBb0IsQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNwRCxDQUFDO0lBdUJELGtCQUFrQjtRQUNoQixJQUFJLElBQUksQ0FBQyxhQUFhLENBQUMsTUFBTSxLQUFLLENBQUMsRUFBRTtZQUNuQyxJQUFJLENBQUMsT0FBTyxHQUFHLEVBQUUsQ0FBQztTQUNuQjtRQUNELElBQUksQ0FBQyxLQUFLLENBQUMsYUFBYSxFQUFFLENBQUM7SUFDN0IsQ0FBQztJQUVNLFdBQVcsQ0FBQyxPQUFzQjtRQUN2QyxJQUFJLElBQUksQ0FBQyxZQUFZLEtBQUssT0FBTyxFQUFFO1lBQ2pDLElBQUksQ0FBQyxZQUFZLEdBQUcsUUFBUSxDQUFDO1NBQzlCO1FBQ0QsTUFBTSxNQUFNLEdBQUcsTUFBTSxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsQ0FBQyxNQUFNLENBQUMsQ0FBQyxNQUFNLEVBQUUsSUFBSSxFQUFFLEVBQUU7WUFDMUQsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDMUMsT0FBTyxNQUFNLENBQUM7UUFDaEIsQ0FBQyxFQUFFLEVBQUUsQ0FBQyxDQUFDO1FBQ1AsSUFBSSxDQUFDLGFBQWEsQ0FBQyxJQUFJLGlDQUFNLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLEdBQUssTUFBTSxFQUFHLENBQUM7UUFDekUsSUFBSSxDQUFDLFNBQVMsR0FBRyxHQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxFQUFFLENBQUM7SUFDNUUsQ0FBQztJQUVELFFBQVE7UUFDTixJQUFJLENBQUMsU0FBUyxHQUFHLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztJQUM1RSxDQUFDO0lBRU0sY0FBYyxDQUFDLE1BQVc7UUFDL0IsSUFBSSxDQUFDLE9BQU8sQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLENBQUM7SUFDNUIsQ0FBQztJQVVELFVBQVUsQ0FBQyxJQUFJO1FBQ2IsSUFBSSxJQUFJLEtBQUssT0FBTyxFQUFFO1lBQ3BCLE9BQU8sR0FBRyxDQUFBOzs7T0FHVCxDQUFDO1NBQ0g7UUFDRCxPQUFPLEdBQUcsQ0FBQTs7O0tBR1QsQ0FBQztJQUNKLENBQUM7SUFFRCxlQUFlLENBQUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTtRQUNOLElBQUksQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUM7OztRQUdwQyxJQUFJLENBQUMsS0FBSyxDQUFDLGNBQWMsQ0FBQyxJQUFJLENBQUMsS0FBSyxFQUFFLE1BQU0sQ0FBQzs7O1VBRzNDLElBQUksQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQzs7Ozs7Ozs7OztVQVU1QixJQUFJLENBQUMsWUFBWSxFQUFFOzs7Ozs7WUFNakIsSUFBSSxDQUFDLFlBQVksS0FBSyxPQUFPO1lBQzdCLENBQUMsQ0FBQyw4QkFBOEI7WUFDaEMsQ0FBQyxDQUFDLHNCQUFzQjs7Ozs7Ozs7Ozs7Ozs7OztjQWdCdEIsSUFBSSxDQUFDLFlBQVksS0FBSyxRQUFRO1lBQzlCLENBQUMsQ0FBQyxxQkFBcUI7WUFDdkIsQ0FBQyxDQUFDLG9CQUFvQjs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7OztLQTJDL0IsQ0FBQztJQUNKLENBQUM7SUFFRCxZQUFZO1FBQ1YsSUFBSSxJQUFJLENBQUMsSUFBSSxLQUFLLFdBQVcsRUFBRTtZQUM3QixPQUFPLElBQUksQ0FBQyxpQkFBaUIsRUFBRSxDQUFDO1NBQ2pDO2FBQU0sSUFBSSxJQUFJLENBQUMsSUFBSSxLQUFLLE1BQU0sRUFBRTtZQUMvQixPQUFPLElBQUksQ0FBQyxZQUFZLEVBQUUsQ0FBQztTQUM1QjthQUFNO1lBQ0wsT0FBTyxJQUFJLENBQUMsZUFBZSxFQUFFLENBQUM7U0FDL0I7SUFDSCxDQUFDO0lBRUQsZUFBZTtRQUNiLE9BQU8sR0FBRyxDQUFBOzs7UUFHTixJQUFJLENBQUMsTUFBTSxJQUFJLElBQUksQ0FBQyxDQUFDLENBQUMsMERBQTBELENBQUMsQ0FBQyxDQUFDLEVBQUU7Ozs7Ozs7Ozs7Ozs7Ozs7S0FnQnhGLENBQUM7SUFDSixDQUFDO0lBQ0QsaUJBQWlCO1FBQ2YsT0FBTyxHQUFHLENBQUE7OztRQUdOLElBQUksQ0FBQyxNQUFNLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQzs7UUFFdEIsQ0FBQyxDQUFDLENBQUMsRUFBRTs7Ozs7Ozs7O1VBU0gsSUFBSSxDQUFDLE1BQU0sSUFBSSxJQUFJLENBQUMsQ0FBQyxDQUFDOztVQUV0QixDQUFDLENBQUMsQ0FBQyxFQUFFOzs7Ozs7Ozs7Ozs7O0tBYVYsQ0FBQztJQUNKLENBQUM7SUFDRCxZQUFZO1FBQ1YsT0FBTyxHQUFHLENBQUE7OztRQUdOLElBQUksQ0FBQyxNQUFNLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQzs7UUFFdEIsQ0FBQyxDQUFDLENBQUMsRUFBRTs7Ozs7Ozs7Ozs7Ozs7Ozs7O0tBa0JSLENBQUM7SUFDSixDQUFDOzs7WUF0UkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxZQUFZO2dCQUN0Qix3WUFBMEM7Z0JBQzFDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzthQUN0Qjs7O1lBWFEsUUFBUTtZQUpmLGlCQUFpQjs7O21CQWlCaEIsS0FBSzt1QkFDTCxLQUFLO29CQVFMLEtBQUs7c0JBQ0wsS0FBSzsyQkFDTCxLQUFLO3FCQUNMLEtBQUs7bUJBQ0wsS0FBSztxQkFDTCxLQUFLO21CQUNMLEtBQUs7NEJBQ0wsS0FBSztzQkFTTCxNQUFNO3dCQUVOLFdBQVcsU0FBQyxPQUFPOzRCQUVuQixlQUFlLFNBQUMsc0JBQXNCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIENvbnRlbnRDaGlsZHJlbixcclxuICBRdWVyeUxpc3QsXHJcbiAgQ2hhbmdlRGV0ZWN0b3JSZWYsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHtcclxuICBjb2VyY2VCb29sZWFuUHJvcGVydHksXHJcbiAgY29lcmNlTnVtYmVyUHJvcGVydHksXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2Nkay9jb2VyY2lvblwiO1xyXG5pbXBvcnQgeyBEeGNCdXR0b25JY29uQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWJ1dHRvbi1pY29uL2R4Yy1idXR0b24taWNvbi5jb21wb25lbnRcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1idXR0b25cIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1idXR0b24uY29tcG9uZW50Lmh0bWxcIixcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc10sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNCdXR0b25Db21wb25lbnQge1xyXG4gIEBJbnB1dCgpIG1vZGU6IHN0cmluZztcclxuICBASW5wdXQoKVxyXG4gIGdldCBkaXNhYmxlZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9kaXNhYmxlZDtcclxuICB9XHJcbiAgc2V0IGRpc2FibGVkKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9kaXNhYmxlZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2Rpc2FibGVkO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGljb25Qb3NpdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuICBASW5wdXQoKSBib3JkZXI6Ym9vbGVhbiA9IHRydWU7XHJcbiAgQElucHV0KCkgdHlwZTpzdHJpbmcgPSAnYnV0dG9uJztcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG5cclxuICBAQ29udGVudENoaWxkcmVuKER4Y0J1dHRvbkljb25Db21wb25lbnQpXHJcbiAgZHhjQnV0dG9uSWNvbjogUXVlcnlMaXN0PER4Y0J1dHRvbkljb25Db21wb25lbnQ+O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIG1vZGU6IFwicHJpbWFyeVwiLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgbGFiZWw6IG51bGwsXHJcbiAgICBpY29uU3JjOiBudWxsLFxyXG4gICAgaWNvblBvc2l0aW9uOiBcImJlZm9yZVwiLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJmaXRDb250ZW50XCIsXHJcbiAgICB0YWJJbmRleFZhbHVlOiAwXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLCBwcml2YXRlIGNkUmVmOiBDaGFuZ2VEZXRlY3RvclJlZikge31cclxuXHJcbiAgbmdBZnRlclZpZXdDaGVja2VkKCkge1xyXG4gICAgaWYgKHRoaXMuZHhjQnV0dG9uSWNvbi5sZW5ndGggIT09IDApIHtcclxuICAgICAgdGhpcy5pY29uU3JjID0gXCJcIjtcclxuICAgIH1cclxuICAgIHRoaXMuY2RSZWYuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLmljb25Qb3NpdGlvbiAhPT0gXCJhZnRlclwiKSB7XHJcbiAgICAgIHRoaXMuaWNvblBvc2l0aW9uID0gXCJiZWZvcmVcIjtcclxuICAgIH1cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBvbkNsaWNrSGFuZGxlcigkZXZlbnQ6IGFueSk6IHZvaWQge1xyXG4gICAgdGhpcy5vbkNsaWNrLmVtaXQoJGV2ZW50KTtcclxuICB9XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNDJweFwiLFxyXG4gICAgbWVkaXVtOiBcIjEyMHB4XCIsXHJcbiAgICBsYXJnZTogXCIyNDBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCIsXHJcbiAgfTtcclxuXHJcbiAgc2V0UGFkZGluZyhzaXplKSB7XHJcbiAgICBpZiAoc2l6ZSA9PT0gXCJzbWFsbFwiKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgcGFkZGluZzogMTFweCAxMXB4IDZweDtcclxuICAgICAgICBtaW4td2lkdGg6IGNhbGMoMTAwJSAtIDIycHgpO1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgcGFkZGluZzogMTJweCAzMHB4O1xyXG4gICAgICBtaW4td2lkdGg6IHVuc2V0O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTtcclxuICAgICAgJHt0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyl9XHJcbiAgICAgIGJ1dHRvbiB7XHJcbiAgICAgICAgcGFkZGluZzogMTJweCAzMHB4O1xyXG4gICAgICAgICR7dGhpcy5zZXRQYWRkaW5nKGlucHV0cy5zaXplKX1cclxuICAgICAgICBib3JkZXItcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgbWluLWhlaWdodDogNDNweDtcclxuICAgICAgICBsaW5lLWhlaWdodDogMTlweDtcclxuICAgICAgICBmb250LWZhbWlseTogdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgZm9udC1zaXplOiAxNHB4O1xyXG4gICAgICAgIGZvbnQtd2VpZ2h0OiA1MDA7XHJcbiAgICAgICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMXB4O1xyXG4gICAgICAgICR7dGhpcy5nZXRNb2RlU3R5bGUoKX1cclxuICAgICAgICBzcGFuLm1hdC1idXR0b24td3JhcHBlciB7XHJcbiAgICAgICAgICB0ZXh0LXRyYW5zZm9ybTogdXBwZXJjYXNlO1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcclxuICAgICAgICAgICR7dGhpcy5pY29uUG9zaXRpb24gPT09IFwiYWZ0ZXJcIlxyXG4gICAgICAgICAgICA/IFwiZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1wiXHJcbiAgICAgICAgICAgIDogXCJmbGV4LWRpcmVjdGlvbjogcm93O1wifVxyXG5cclxuICAgICAgICAgICYgPiBzcGFuIHtcclxuICAgICAgICAgICAgZGlzcGxheTogYmxvY2s7XHJcbiAgICAgICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgICAgICB6LWluZGV4OiAyMDtcclxuICAgICAgICAgICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcclxuICAgICAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICAgICAgICAgIHRleHQtYWxpZ246IGNlbnRlcjtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGR4Yy1idXR0b24taWNvbiB7XHJcbiAgICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpbWcsXHJcbiAgICAgICAgICBzdmcge1xyXG4gICAgICAgICAgICAke3RoaXMuaWNvblBvc2l0aW9uID09PSBcImJlZm9yZVwiXHJcbiAgICAgICAgICAgICAgPyBcIm1hcmdpbi1yaWdodDogMTBweDtcIlxyXG4gICAgICAgICAgICAgIDogXCJtYXJnaW4tbGVmdDogMTBweDtcIn1cclxuICAgICAgICAgICAgaGVpZ2h0OiAxNXB4O1xyXG4gICAgICAgICAgICB3aWR0aDogMTVweDtcclxuICAgICAgICAgICAgei1pbmRleDogMjA7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBtYXQtaWNvbiB7XHJcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMjBweDtcclxuICAgICAgICAgICAgd2lkdGg6IGF1dG87XHJcbiAgICAgICAgICAgIGhlaWdodDogYXV0bztcclxuICAgICAgICAgICAgbWFyZ2luLWJvdHRvbTogLTIuNXB4O1xyXG4gICAgICAgICAgICBtYXJnaW4tdG9wOiAtMi41cHg7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgaSB7XHJcbiAgICAgICAgICAgIGZvbnQtc2l6ZTogMThweDtcclxuICAgICAgICAgICAgbWFyZ2luLWJvdHRvbTogLTIuNXB4O1xyXG4gICAgICAgICAgICBtYXJnaW4tdG9wOiAtMi41cHg7XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgbWF0LWljb246Zmlyc3QtY2hpbGQsXHJcbiAgICAgICAgICBpOmZpcnN0LWNoaWxkIHtcclxuICAgICAgICAgICAgbWFyZ2luLXJpZ2h0OiA2cHg7XHJcblxyXG4gICAgICAgICAgICAmOmxhc3QtY2hpbGQge1xyXG4gICAgICAgICAgICAgIG1hcmdpbi1yaWdodDogNnB4O1xyXG4gICAgICAgICAgICAgIG1hcmdpbi1sZWZ0OiA2cHg7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICBzcGFuICsgbWF0LWljb24sXHJcbiAgICAgICAgICBzcGFuICsgaSB7XHJcbiAgICAgICAgICAgIG1hcmdpbi1sZWZ0OiA2cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAmOmF0dHIoZGlzYWJsZWQpIHtcclxuICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAmOmRpc2FibGVkIHtcclxuICAgICAgICAgIGN1cnNvcjogbm90LWFsbG93ZWQ7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgZ2V0TW9kZVN0eWxlKCkge1xyXG4gICAgaWYgKHRoaXMubW9kZSA9PT0gXCJzZWNvbmRhcnlcIikge1xyXG4gICAgICByZXR1cm4gdGhpcy5nZXRTZWNvbmRhcnlTdHlsZSgpO1xyXG4gICAgfSBlbHNlIGlmICh0aGlzLm1vZGUgPT09IFwidGV4dFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLmdldFRleHRTdHlsZSgpO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIHRoaXMuZ2V0UHJpbWFyeVN0eWxlKCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBnZXRQcmltYXJ5U3R5bGUoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1idXR0b24tcHJpbWFyeUJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgIGNvbG9yOiB2YXIoLS1idXR0b24tcHJpbWFyeUZvbnRDb2xvcik7XHJcbiAgICAgICR7dGhpcy5ib3JkZXIgPT0gdHJ1ZSA/IGBzcGFuLm1hdC1idXR0b24tcmlwcGxlIHsgYm9yZGVyOiAycHggc29saWQgdHJhbnNwYXJlbnQ7fWAgOiBgYH1cclxuICAgICAgJjpob3Zlcjpub3QoW2Rpc2FibGVkXSkge1xyXG4gICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWJ1dHRvbi1wcmltYXJ5SG92ZXJCYWNrZ3JvdW5kQ29sb3IpO1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS1idXR0b24tcHJpbWFyeUhvdmVyRm9udENvbG9yKTtcclxuICAgICAgfVxyXG4gICAgICAmOmRpc2FibGVkIHtcclxuICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1idXR0b24tZGlzYWJsZWRQcmltYXJ5QmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICBjb2xvcjogdmFyKC0tYnV0dG9uLWRpc2FibGVkUHJpbWFyeUZvbnRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgfVxyXG4gICAgICAmOmZvY3VzOm5vdChbZGlzYWJsZWRdKSB7XHJcbiAgICAgICAgb3V0bGluZTogLXdlYmtpdC1mb2N1cy1yaW5nLWNvbG9yIGF1dG8gMXB4O1xyXG4gICAgICAgIG91dGxpbmUtY29sb3I6IHZhcigtLWJ1dHRvbi1mb2N1c0NvbG9yKTtcclxuICAgICAgfVxyXG4gICAgICAmOmFjdGl2ZTpub3QoW2Rpc2FibGVkXSkge1xyXG4gICAgICAgIGJhY2tncm91bmQ6IHZhcigtLWJ1dHRvbi1wcmltYXJ5QWN0aXZlQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbiAgZ2V0U2Vjb25kYXJ5U3R5bGUoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBjb2xvcjogdmFyKC0tYnV0dG9uLXNlY29uZGFyeUZvbnRDb2xvcik7XHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWJ1dHRvbi1zZWNvbmRhcnlCYWNrZ3JvdW5kQ29sb3IpO1xyXG4gICAgICAke3RoaXMuYm9yZGVyID09IHRydWUgPyBgc3Bhbi5tYXQtYnV0dG9uLXJpcHBsZSB7XHJcbiAgICAgICAgYm9yZGVyOiAycHggc29saWQgdmFyKC0tYnV0dG9uLXNlY29uZGFyeU91dGxpbmVkQ29sb3IpO1xyXG4gICAgICB9YCA6IGBgfVxyXG4gICAgICAmOmhvdmVyOm5vdChbZGlzYWJsZWRdKSB7XHJcbiAgICAgICAgYm9yZGVyLWNvbG9yOiB2YXIoLS1idXR0b24taG92ZXJPdXRsaW5lZENvbG9yKTtcclxuICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1idXR0b24tc2Vjb25kYXJ5SG92ZXJCYWNrZ3JvdW5kQ29sb3IpO1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS1idXR0b24tc2Vjb25kYXJ5SG92ZXJGb250Q29sb3IpO1xyXG4gICAgICB9XHJcbiAgICAgICY6ZGlzYWJsZWQge1xyXG4gICAgICAgIGJvcmRlci1jb2xvcjogdmFyKC0tYnV0dG9uLWRpc2FibGVkU2Vjb25kYXJ5T3V0bGluZWRDb2xvcik7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWJ1dHRvbi1kaXNhYmxlZFNlY29uZGFyeUZvbnRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICAke3RoaXMuYm9yZGVyID09IHRydWUgPyBgc3Bhbi5tYXQtYnV0dG9uLXJpcHBsZSB7XHJcbiAgICAgICAgICBib3JkZXI6IDJweCBzb2xpZCB2YXIoLS1idXR0b24tZGlzYWJsZWRTZWNvbmRhcnlPdXRsaW5lZENvbG9yKTtcclxuICAgICAgICB9YCA6IGBgfVxyXG4gICAgICB9XHJcbiAgICAgICY6Zm9jdXMge1xyXG4gICAgICAgIG91dGxpbmU6IC13ZWJraXQtZm9jdXMtcmluZy1jb2xvciBhdXRvIDFweDtcclxuICAgICAgICBvdXRsaW5lLWNvbG9yOiB2YXIoLS1idXR0b24tZm9jdXNDb2xvcik7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYnV0dG9uLXNlY29uZGFyeUJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWJ1dHRvbi1zZWNvbmRhcnlIb3ZlckZvbnRDb2xvcik7XHJcbiAgICAgIH1cclxuICAgICAgJjphY3RpdmU6bm90KFtkaXNhYmxlZF0pIHtcclxuICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1idXR0b24tc2Vjb25kYXJ5QWN0aXZlQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICBib3JkZXItY29sb3I6IHZhcigtLWJ1dHRvbi1zZWNvbmRhcnlPdXRsaW5lZENvbG9yKTtcclxuICAgICAgICBjb2xvcjogdmFyKC0tYnV0dG9uLXNlY29uZGFyeUhvdmVyRm9udENvbG9yKTtcclxuICAgICAgfVxyXG4gICAgYDtcclxuICB9XHJcbiAgZ2V0VGV4dFN0eWxlKCkge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYnV0dG9uLXRleHRCYWNrZ3JvdW5kQ29sb3IpO1xyXG4gICAgICBjb2xvcjogdmFyKC0tYnV0dG9uLXRleHRGb250Q29sb3IpO1xyXG4gICAgICAke3RoaXMuYm9yZGVyID09IHRydWUgPyBgc3Bhbi5tYXQtYnV0dG9uLXJpcHBsZSB7XHJcbiAgICAgICAgYm9yZGVyOiAycHggc29saWQgdHJhbnNwYXJlbnQ7XHJcbiAgICAgIH1gIDogYGB9XHJcbiAgICAgICY6aG92ZXI6bm90KFtkaXNhYmxlZF0pIHtcclxuICAgICAgICBiYWNrZ3JvdW5kOiB2YXIoLS1idXR0b24tdGV4dEhvdmVyQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICBjb2xvcjogdmFyKC0tYnV0dG9uLXRleHRIb3ZlckZvbnRDb2xvcik7XHJcbiAgICAgIH1cclxuICAgICAgJjpkaXNhYmxlZCB7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWJ1dHRvbi1kaXNhYmxlZFRleHRGb250Q29sb3IpICFpbXBvcnRhbnQ7XHJcbiAgICAgIH1cclxuICAgICAgJjpmb2N1cyB7XHJcbiAgICAgICAgb3V0bGluZTogLXdlYmtpdC1mb2N1cy1yaW5nLWNvbG9yIGF1dG8gMXB4O1xyXG4gICAgICAgIG91dGxpbmUtY29sb3I6IHZhcigtLWJ1dHRvbi1mb2N1c0NvbG9yKTtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1idXR0b24tdGV4dEJhY2tncm91bmRDb2xvcik7XHJcbiAgICAgICAgY29sb3I6IHZhcigtLWJ1dHRvbi10ZXh0Rm9udENvbG9yKTtcclxuICAgICAgfVxyXG4gICAgICAmOmFjdGl2ZTpub3QoW2Rpc2FibGVkXSkge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWJ1dHRvbi10ZXh0QWN0aXZlQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICBjb2xvcjogdmFyKC0tYnV0dG9uLXRleHRIb3ZlckZvbnRDb2xvcik7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==