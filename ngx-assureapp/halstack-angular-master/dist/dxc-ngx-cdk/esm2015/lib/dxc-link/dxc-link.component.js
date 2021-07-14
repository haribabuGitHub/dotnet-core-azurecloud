import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { CssUtils } from "../utils";
import { coerceBooleanProperty, coerceNumberProperty } from '@angular/cdk/coercion';
import { Component, Input, HostBinding, Output, EventEmitter, ChangeDetectorRef, ContentChildren, QueryList, } from "@angular/core";
import { DxcLinkIconComponent } from "./dxc-link-icon/dxc-link-icon.component";
export class DxcLinkComponent {
    constructor(utils, cdRef) {
        this.utils = utils;
        this.cdRef = cdRef;
        this._underlined = true;
        this.onClick = new EventEmitter();
        this.isClickDefined = false;
        this.styledLink = css `
    display: inline;
  `;
        this.defaultInputs = new BehaviorSubject({
            underlined: true,
            inheritColor: false,
            disabled: false,
            text: null,
            iconSrc: null,
            iconPosition: "before",
            href: null,
            newWindow: false,
            margin: null,
            tabIndexValue: 0
        });
    }
    get underlined() {
        return this._underlined;
    }
    set underlined(value) {
        this._underlined = coerceBooleanProperty(value);
    }
    get inheritColor() {
        return this._inheritColor;
    }
    set inheritColor(value) {
        this._inheritColor = coerceBooleanProperty(value);
    }
    get disabled() {
        return this._disabled;
    }
    set disabled(value) {
        this._disabled = coerceBooleanProperty(value);
    }
    get newWindow() {
        return this._newWindow;
    }
    set newWindow(value) {
        this._newWindow = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    ngOnInit() {
        this.isClickDefined = this.onClick.observers.length > 0;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.styledButton = `${this.getDynamicStyledButton(this.defaultInputs.getValue())}`;
    }
    ngAfterViewChecked() {
        if (this.dxcLinkIcon.length !== 0) {
            this.iconSrc = "";
        }
        this.cdRef.detectChanges();
    }
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.styledButton = `${this.getDynamicStyledButton(this.defaultInputs.getValue())}`;
    }
    onClickHandler($event) {
        if (!this.disabled) {
            this.onClick.emit($event);
        }
    }
    getDynamicStyle(inputs) {
        return css `
      a {
        ${this.utils.getMargins(inputs.margin)}

        display: inline-flex;
        align-items: center;
        max-width: 100%;
        font-size: 16px;
        padding-bottom: 2px;
        text-decoration: none;
        ${inputs.iconPosition === "before"
            ? ""
            : "flex-direction: row-reverse;"}

        ${this.getUnderlineStyles(inputs)}

        ${inputs.disabled ? "pointer-events: none;" : ""}

        color: ${inputs.disabled
            ? "var(--link-disabledColor)"
            : !inputs.inheritColor
                ? "var(--link-fontColor)"
                : `inherit`} !important;

        ${this.getStateStyles(inputs)}

        img,svg {
          width: 16px;
          height: 16px;
          ${inputs.iconPosition === "before"
            ? "margin-right: 6px;"
            : "margin-left: 6px;"}
        }
      }
    `;
    }
    getDynamicStyledButton(inputs) {
        return css `
      background: none;
      border: none;
      padding: 0;
      cursor: ${inputs.disabled ? "default" : "pointer"};
      outline: 0;
      font-family: var(--fontFamily);
    `;
    }
    getUnderlineStyles(inputs) {
        if (inputs.underlined) {
            if (!inputs.disabled) {
                return css `
          padding-bottom: 1px !important;
          border-bottom: 1px solid var(--link-underlinedBackgroundColor);
        `;
            }
            else {
                return css `
          padding-bottom: 1px !important;
          border-bottom: 1px solid var(--link-disabledUnderlinedBackgroundColor);
        `;
            }
        }
        else {
            return css ``;
        }
    }
    getStateStyles(inputs) {
        return css `
      &:hover {
        color: var(--link-hoverFontColor) !important;
        text-decoration: none;
        padding-bottom: 1px !important;
        border-bottom: 1px solid;
        cursor: pointer;
      }

      &:visited {
        ${inputs.underlined
            ? `padding-bottom: 1px !important;
            border-bottom: 1px solid var(--link-visitedUnderlinedBackgroundColor);`
            : ``}
        ${inputs.disabled
            ? `color: var(--link-disabledColor) !important;
            border-bottom: 1px solid var(--link-disabledUnderlinedBackgroundColor);`
            : `color: var(--link-visitedFontColor) !important;`}
      }
    `;
    }
}
DxcLinkComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-link",
                template: "<div [class]=\"styledLink\" (click)=\"onClickHandler($event)\">\r\n  <button *ngIf=\"isClickDefined == true\" [class]=\"styledButton\">\r\n    <a [href]=\"href\" [target]=\"newWindow ? '_blank' : '_self'\"  [tabindex]=\"disabled ? -1 : tabIndexValue\">\r\n      <img\r\n        src=\"{{ iconSrc }}\"\r\n        *ngIf=\"iconSrc\"\r\n        class=\"icon\"\r\n      />\r\n      <ng-content></ng-content>\r\n      {{ text }}\r\n    </a>\r\n  </button>\r\n\r\n  <a\r\n    [href]=\"href\"\r\n    [target]=\"newWindow ? '_blank' : '_self'\"\r\n    *ngIf=\"isClickDefined == false\"\r\n    [tabindex]=\"disabled ? -1 : tabIndexValue\"\r\n  >\r\n    <img\r\n      src=\"{{ iconSrc }}\"\r\n      *ngIf=\"iconSrc\"\r\n      class=\"icon\"\r\n    />\r\n    <ng-content></ng-content>\r\n    {{ text }}\r\n  </a>\r\n</div>\r\n",
                providers: [CssUtils]
            },] }
];
DxcLinkComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef }
];
DxcLinkComponent.propDecorators = {
    underlined: [{ type: Input }],
    inheritColor: [{ type: Input }],
    disabled: [{ type: Input }],
    text: [{ type: Input }],
    iconSrc: [{ type: Input }],
    iconPosition: [{ type: Input }],
    href: [{ type: Input }],
    newWindow: [{ type: Input }],
    margin: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    onClick: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    dxcLinkIcon: [{ type: ContentChildren, args: [DxcLinkIconComponent,] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWxpbmsuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi9keGMtbGluay9keGMtbGluay5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLHFCQUFxQixFQUFFLG9CQUFvQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDcEYsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsV0FBVyxFQUVYLE1BQU0sRUFDTixZQUFZLEVBQ1osaUJBQWlCLEVBQ2pCLGVBQWUsRUFDZixTQUFTLEdBQ1YsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLG9CQUFvQixFQUFFLE1BQU0seUNBQXlDLENBQUM7QUFPL0UsTUFBTSxPQUFPLGdCQUFnQjtJQTJFM0IsWUFBb0IsS0FBZSxFQUFVLEtBQXdCO1FBQWpELFVBQUssR0FBTCxLQUFLLENBQVU7UUFBVSxVQUFLLEdBQUwsS0FBSyxDQUFtQjtRQW5FN0QsZ0JBQVcsR0FBRyxJQUFJLENBQUM7UUF1Q2pCLFlBQU8sR0FBRyxJQUFJLFlBQVksRUFBTyxDQUFDO1FBSTVDLG1CQUFjLEdBQUcsS0FBSyxDQUFDO1FBS3ZCLGVBQVUsR0FBVyxHQUFHLENBQUE7O0dBRXZCLENBQUM7UUFJRixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLFVBQVUsRUFBRSxJQUFJO1lBQ2hCLFlBQVksRUFBRSxLQUFLO1lBQ25CLFFBQVEsRUFBRSxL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QUMvQixJQUFJLE1BQU0sQ0FBQyxVQUFVLEVBQUU7WUFDckIsSUFBSSxDQUFDLE1BQU0sQ0FBQyxRQUFRLEVBQUU7Z0JBQ3BCLE9BQU8sR0FBRyxDQUFBOzs7U0FHVCxDQUFDO2FBQ0g7aUJBQU07Z0JBQ0wsT0FBTyxHQUFHLENBQUE7OztTQUdULENBQUM7YUFDSDtTQUNGO2FBQU07WUFDTCxPQUFPLEdBQUcsQ0FBQSxFQUFFLENBQUM7U0FDZDtJQUNILENBQUM7SUFFTyxjQUFjLENBQUMsTUFBTTtRQUMzQixPQUFPLEdBQUcsQ0FBQTs7Ozs7Ozs7OztVQVVKLE1BQU0sQ0FBQyxVQUFVO1lBQ2pCLENBQUMsQ0FBQzttRkFDdUU7WUFDekUsQ0FBQyxDQUFDLEVBQUU7VUFDSixNQUFNLENBQUMsUUFBUTtZQUNmLENBQUMsQ0FBQztvRkFDd0U7WUFDMUUsQ0FBQyxDQUFDLGlEQUFpRDs7S0FFeEQsQ0FBQztJQUNKLENBQUM7OztZQTNNRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLFVBQVU7Z0JBQ3BCLHl6QkFBd0M7Z0JBQ3hDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzthQUN0Qjs7O1lBbkJRLFFBQVE7WUFTZixpQkFBaUI7Ozt5QkFZaEIsS0FBSzsyQkFRTCxLQUFLO3VCQVFMLEtBQUs7bUJBUUwsS0FBSztzQkFDTCxLQUFLOzJCQUNMLEtBQUs7bUJBQ0wsS0FBSzt3QkFDTCxLQUFLO3FCQVFMLEtBQUs7NEJBQ0wsS0FBSztzQkFTTCxNQUFNO3dCQUVOLFdBQVcsU0FBQyxPQUFPOzBCQUluQixlQUFlLFNBQUMsb0JBQW9CIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5LCBjb2VyY2VOdW1iZXJQcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIElucHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFNpbXBsZUNoYW5nZXMsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBDaGFuZ2VEZXRlY3RvclJlZixcclxuICBDb250ZW50Q2hpbGRyZW4sXHJcbiAgUXVlcnlMaXN0LFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IER4Y0xpbmtJY29uQ29tcG9uZW50IH0gZnJvbSBcIi4vZHhjLWxpbmstaWNvbi9keGMtbGluay1pY29uLmNvbXBvbmVudFwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWxpbmtcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1saW5rLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjTGlua0NvbXBvbmVudCB7XHJcbiAgQElucHV0KClcclxuICBnZXQgdW5kZXJsaW5lZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl91bmRlcmxpbmVkO1xyXG4gIH1cclxuICBzZXQgdW5kZXJsaW5lZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fdW5kZXJsaW5lZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3VuZGVybGluZWQgPSB0cnVlO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IGluaGVyaXRDb2xvcigpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9pbmhlcml0Q29sb3I7XHJcbiAgfVxyXG4gIHNldCBpbmhlcml0Q29sb3IodmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX2luaGVyaXRDb2xvciA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2luaGVyaXRDb2xvcjtcclxuICBASW5wdXQoKVxyXG4gIGdldCBkaXNhYmxlZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9kaXNhYmxlZDtcclxuICB9XHJcbiAgc2V0IGRpc2FibGVkKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9kaXNhYmxlZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2Rpc2FibGVkO1xyXG4gIEBJbnB1dCgpIHRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBpY29uU3JjOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblBvc2l0aW9uOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaHJlZjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpXHJcbiAgZ2V0IG5ld1dpbmRvdygpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9uZXdXaW5kb3c7XHJcbiAgfVxyXG4gIHNldCBuZXdXaW5kb3codmFsdWU6IGJvb2xlYW4pIHtcclxuICAgIHRoaXMuX25ld1dpbmRvdyA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX25ld1dpbmRvdztcclxuICBASW5wdXQoKSBtYXJnaW46IHN0cmluZztcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG5cclxuICBpc0NsaWNrRGVmaW5lZCA9IGZhbHNlO1xyXG5cclxuICBAQ29udGVudENoaWxkcmVuKER4Y0xpbmtJY29uQ29tcG9uZW50KVxyXG4gIGR4Y0xpbmtJY29uOiBRdWVyeUxpc3Q8RHhjTGlua0ljb25Db21wb25lbnQ+O1xyXG5cclxuICBzdHlsZWRMaW5rOiBzdHJpbmcgPSBjc3NgXHJcbiAgICBkaXNwbGF5OiBpbmxpbmU7XHJcbiAgYDtcclxuXHJcbiAgc3R5bGVkQnV0dG9uOiBzdHJpbmc7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdW5kZXJsaW5lZDogdHJ1ZSxcclxuICAgIGluaGVyaXRDb2xvcjogZmFsc2UsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICB0ZXh0OiBudWxsLFxyXG4gICAgaWNvblNyYzogbnVsbCxcclxuICAgIGljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIGhyZWY6IG51bGwsXHJcbiAgICBuZXdXaW5kb3c6IGZhbHNlLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgdGFiSW5kZXhWYWx1ZTogMFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3Rvcihwcml2YXRlIHV0aWxzOiBDc3NVdGlscywgcHJpdmF0ZSBjZFJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5pc0NsaWNrRGVmaW5lZCA9IHRoaXMub25DbGljay5vYnNlcnZlcnMubGVuZ3RoID4gMDtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICB0aGlzLnN0eWxlZEJ1dHRvbiA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlZEJ1dHRvbihcclxuICAgICAgdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKClcclxuICAgICl9YDtcclxuICB9XHJcblxyXG4gIG5nQWZ0ZXJWaWV3Q2hlY2tlZCgpIHtcclxuICAgIGlmICh0aGlzLmR4Y0xpbmtJY29uLmxlbmd0aCAhPT0gMCkge1xyXG4gICAgICB0aGlzLmljb25TcmMgPSBcIlwiO1xyXG4gICAgfVxyXG4gICAgdGhpcy5jZFJlZi5kZXRlY3RDaGFuZ2VzKCk7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy5zdHlsZWRCdXR0b24gPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZWRCdXR0b24oXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpXHJcbiAgICApfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICghdGhpcy5kaXNhYmxlZCkge1xyXG4gICAgICB0aGlzLm9uQ2xpY2suZW1pdCgkZXZlbnQpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgYSB7XHJcbiAgICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcblxyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgbWF4LXdpZHRoOiAxMDAlO1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMTZweDtcclxuICAgICAgICBwYWRkaW5nLWJvdHRvbTogMnB4O1xyXG4gICAgICAgIHRleHQtZGVjb3JhdGlvbjogbm9uZTtcclxuICAgICAgICAke2lucHV0cy5pY29uUG9zaXRpb24gPT09IFwiYmVmb3JlXCJcclxuICAgICAgICAgID8gXCJcIlxyXG4gICAgICAgICAgOiBcImZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcIn1cclxuXHJcbiAgICAgICAgJHt0aGlzLmdldFVuZGVybGluZVN0eWxlcyhpbnB1dHMpfVxyXG5cclxuICAgICAgICAke2lucHV0cy5kaXNhYmxlZCA/IFwicG9pbnRlci1ldmVudHM6IG5vbmU7XCIgOiBcIlwifVxyXG5cclxuICAgICAgICBjb2xvcjogJHtpbnB1dHMuZGlzYWJsZWRcclxuICAgICAgICAgID8gXCJ2YXIoLS1saW5rLWRpc2FibGVkQ29sb3IpXCJcclxuICAgICAgICAgIDogIWlucHV0cy5pbmhlcml0Q29sb3JcclxuICAgICAgICAgID8gXCJ2YXIoLS1saW5rLWZvbnRDb2xvcilcIlxyXG4gICAgICAgICAgOiBgaW5oZXJpdGB9ICFpbXBvcnRhbnQ7XHJcblxyXG4gICAgICAgICR7dGhpcy5nZXRTdGF0ZVN0eWxlcyhpbnB1dHMpfVxyXG5cclxuICAgICAgICBpbWcsc3ZnIHtcclxuICAgICAgICAgIHdpZHRoOiAxNnB4O1xyXG4gICAgICAgICAgaGVpZ2h0OiAxNnB4O1xyXG4gICAgICAgICAgJHtpbnB1dHMuaWNvblBvc2l0aW9uID09PSBcImJlZm9yZVwiXHJcbiAgICAgICAgICAgID8gXCJtYXJnaW4tcmlnaHQ6IDZweDtcIlxyXG4gICAgICAgICAgICA6IFwibWFyZ2luLWxlZnQ6IDZweDtcIn1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGVkQnV0dG9uKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgYmFja2dyb3VuZDogbm9uZTtcclxuICAgICAgYm9yZGVyOiBub25lO1xyXG4gICAgICBwYWRkaW5nOiAwO1xyXG4gICAgICBjdXJzb3I6ICR7aW5wdXRzLmRpc2FibGVkID8gXCJkZWZhdWx0XCIgOiBcInBvaW50ZXJcIn07XHJcbiAgICAgIG91dGxpbmU6IDA7XHJcbiAgICAgIGZvbnQtZmFtaWx5OiB2YXIoLS1mb250RmFtaWx5KTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldFVuZGVybGluZVN0eWxlcyhpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMudW5kZXJsaW5lZCkge1xyXG4gICAgICBpZiAoIWlucHV0cy5kaXNhYmxlZCkge1xyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nLWJvdHRvbTogMXB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tOiAxcHggc29saWQgdmFyKC0tbGluay11bmRlcmxpbmVkQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICBgO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgICBwYWRkaW5nLWJvdHRvbTogMXB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tOiAxcHggc29saWQgdmFyKC0tbGluay1kaXNhYmxlZFVuZGVybGluZWRCYWNrZ3JvdW5kQ29sb3IpO1xyXG4gICAgICAgIGA7XHJcbiAgICAgIH1cclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHJldHVybiBjc3NgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2V0U3RhdGVTdHlsZXMoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAmOmhvdmVyIHtcclxuICAgICAgICBjb2xvcjogdmFyKC0tbGluay1ob3ZlckZvbnRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICB0ZXh0LWRlY29yYXRpb246IG5vbmU7XHJcbiAgICAgICAgcGFkZGluZy1ib3R0b206IDFweCAhaW1wb3J0YW50O1xyXG4gICAgICAgIGJvcmRlci1ib3R0b206IDFweCBzb2xpZDtcclxuICAgICAgICBjdXJzb3I6IHBvaW50ZXI7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgICY6dmlzaXRlZCB7XHJcbiAgICAgICAgJHtpbnB1dHMudW5kZXJsaW5lZFxyXG4gICAgICAgICAgPyBgcGFkZGluZy1ib3R0b206IDFweCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgICBib3JkZXItYm90dG9tOiAxcHggc29saWQgdmFyKC0tbGluay12aXNpdGVkVW5kZXJsaW5lZEJhY2tncm91bmRDb2xvcik7YFxyXG4gICAgICAgICAgOiBgYH1cclxuICAgICAgICAke2lucHV0cy5kaXNhYmxlZFxyXG4gICAgICAgICAgPyBgY29sb3I6IHZhcigtLWxpbmstZGlzYWJsZWRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICAgICAgYm9yZGVyLWJvdHRvbTogMXB4IHNvbGlkIHZhcigtLWxpbmstZGlzYWJsZWRVbmRlcmxpbmVkQmFja2dyb3VuZENvbG9yKTtgXHJcbiAgICAgICAgICA6IGBjb2xvcjogdmFyKC0tbGluay12aXNpdGVkRm9udENvbG9yKSAhaW1wb3J0YW50O2B9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==