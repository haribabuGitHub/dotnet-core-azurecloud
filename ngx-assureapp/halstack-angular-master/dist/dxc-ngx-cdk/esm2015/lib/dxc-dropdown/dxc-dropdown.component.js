import { Component, Input, Output, EventEmitter, HostBinding, ViewChild, ChangeDetectionStrategy, Renderer2, } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { ElementRef, HostListener } from "@angular/core";
import { MatMenuTrigger } from "@angular/material/menu";
import { coerceBooleanProperty, coerceNumberProperty, } from "@angular/cdk/coercion";
import { DropdownService } from "./services/dropdown.service";
export class DxcDropdownComponent {
    constructor(utils, ren, _element, service) {
        this.utils = utils;
        this.ren = ren;
        this._element = _element;
        this.service = service;
        this.iconPosition = "before";
        this.optionsIconPosition = "before";
        this.label = "";
        this.onSelectOption = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            disableRipple: false,
            name: null,
            iconPosition: "before",
            optionsIconPosition: "before",
            mode: "basic",
            caretHidden: false,
            label: null,
            margin: null,
            size: "fitContent",
            expandOnHover: false,
            tabIndexValue: 0,
        });
        this.arrowClass = "down";
        this.menuOpened = "closed";
        this.enterButton = false;
        this.menuOpen = false;
        this.width = "";
        this.sizes = {
            small: "60px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset",
        };
    }
    get expandOnHover() {
        return this._expandOnHover;
    }
    set expandOnHover(value) {
        this._expandOnHover = coerceBooleanProperty(value);
    }
    get caretHidden() {
        return this._caretHidden;
    }
    set caretHidden(value) {
        this._caretHidden = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    clickout(event) {
        if (!this._element.nativeElement.contains(event.target)) {
            if (this.menuOpened === "opened") {
                this.menu.closeMenu();
            }
        }
    }
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngAfterViewInit() {
        if (this.dropdownButton &&
            this.dropdownButton._elementRef &&
            this.dropdownButton._elementRef.nativeElement &&
            this.dropdownButton._elementRef.nativeElement.offsetWidth) {
            this.width = this.dropdownButton._elementRef.nativeElement.offsetWidth;
            this.menuOptions = `${this.setDxcMenuOptionsStyle()}`;
        }
        this.service.selected.subscribe((value) => {
            if (value) {
                this.onSelectOption.emit(value);
            }
        });
    }
    iconPositionAfter(iconPositionAfter) {
        if (iconPositionAfter) {
            return css `
        div {
          display: flex;
          flex-grow: unset;
          width: fit-content;
          flex-direction: row-reverse;
          align-items: center;
        }
      `;
        }
        else {
            return css `
        div {
          display: flex;
          flex-grow: unset;
          width: fit-content;
          align-items: center;
        }
      `;
        }
    }
    setDxcMenuOptionsStyle() {
        return css `
      border-color: var(--dropdown-dropdownBackgroundColor);
      margin-top: -2px;
      border-top-left-radius: 0px !important;
      border-top-right-radius: 0px !important;
      border-bottom-left-radius: 4px !important;
      border-bottom-right-radius: 4px !important;
      overflow-x: hidden;
      &::-webkit-scrollbar {
        width: 3px;
      }
      &::-webkit-scrollbar-track {
        background-color: var(--dropdown-scrollBarTrackColor);
        border-radius: 3px;
      }
      &::-webkit-scrollbar-thumb {
        background-color: var(--dropdown-scrollBarThumbColor);
        border-radius: 3px;
      }
      img,
      svg {
        width: 20px;
        height: 20px;
        vertical-align: middle;
      }
      ${this.optionsIconPosition === "after"
            ? css `
            dxc-dropdown-icon {
              margin-left: 10px;
            }
          `
            : css `
            dxc-dropdown-icon {
              margin-right: 10px;
            }
          `}

      .mat-menu-content {
        margin-top: "2px";
        font-family: var(--fontFamily);
        .mat-menu-item {
          color: var(--dropdown-dropdownFontColor);
          background-color: var(--dropdown-dropdownBackgroundColor);
          border-color: var(--dropdown-dropdownBackgroundColor);
        }
        .mat-menu-item {
          &:hover {
            color: var(--dropdown-dropdownFontColor);
            background-color: var(--dropdown-hoverBackgroundOption);
            border-color: var(--dropdown-hoverBackgroundOption);
          }
        }
        padding-top: 0px !important;
        padding-bottom: 0px !important;
        width: ${this.width + "px"};
      }
      .mat-menu-item {
        ${this.iconPositionAfter(this.optionsIconPosition === "after")}
        padding-left: 18px;
        padding-right: 13px;
        span {
          text-overflow: ellipsis;
          vertical-align: middle;
          font-size: 16px;
        }
      }
      max-width: none;
    `;
    }
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        if (this.dropdownButton &&
            this.dropdownButton._elementRef &&
            this.dropdownButton._elementRef.nativeElement &&
            this.dropdownButton._elementRef.nativeElement.offsetWidth) {
            this.width = this.dropdownButton._elementRef.nativeElement.offsetWidth;
            this.menuOptions = `${this.setDxcMenuOptionsStyle()}`;
        }
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        this.triggerStyles = this.triggerButtonStyles(this.defaultInputs.getValue());
    }
    isMenuOpened() {
        this.arrowClass = this.arrowClass === "down" ? "up" : "down";
        this.menuOpened = this.menuOpened === "opened" ? "closed" : "opened";
    }
    selectedOption(option) {
        this.onSelectOption.emit(option.value);
    }
    calculateWidth(inputs) {
        if (inputs.size === undefined || inputs.size === null) {
            return css `
        width: unset;
      `;
        }
        if (inputs.size !== "fitContent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    triggerButtonStyles(inputs) {
        return css `
      ${this.calculateWidth(inputs)}
      min-height: 46px;
      padding-left: 13px;
      padding-right: 13px;
      display: inline-flex;
      align-items: center;
      border-radius: 2px;
      &:hover {
        cursor: pointer;
        background-color: var(--dropdown-hoverBackgroundColor) !important;
      }
      ${this.label === "" && this.caretHidden
            ? css `
            padding: 10px 15px;
          `
            : ""};
      border: none;
      .menu-buttom-label {
        color: var(--dropdown-fontColor);
      }
      .arrow-down {
        border-top: 5px solid var(--dropdown-fontColor);
      }
      .arrow-up {
        border-bottom: 5px solid var(--dropdown-fontColor);
      }

      ${this.menuOpened === "opened"
            ? css `
            border-bottom-left-radius: 0px;
            border-bottom-right-radius: 0px;
            background-color: var(--dropdown-hoverBackgroundColor);
          `
            : css `
            background-color: var(--dropdown-backgroundColor);
          `}
    `;
    }
    updateCss() {
        this.triggerStyles = this.triggerButtonStyles(this.defaultInputs.getValue());
    }
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      display: inline-flex;
      ${this.calculateWidth(inputs)}
      align-items: center;
      opacity: 1;
      .cdk-focused {
        outline: -webkit-focus-ring-color auto 1px !important;
        outline-color: var(--dropdown-focusColor) !important;
      }
      .cdk-keyboard-focused {
        .mat-button-focus-overlay {
          background: var(--dropdown-backgroundColor);
          opacity: 0;
        }
      }
      .menu-buttom-label {
        font-size: 16px;
        text-overflow: ellipsis;
        overflow: hidden;
        text-align: left;
        letter-spacing: 0.49px;
        flex-grow: 1;
        opacity: 1;
        vertical-align: middle;
        ${this.calculateWidth(inputs)}
      }
      .dxc-arrow {
        width: 0;
        height: 0;
        border-left: 5px solid transparent;
        border-right: 5px solid transparent;
        margin: 0 4px;
      }
      .mat-button-wrapper {
        display: flex;
        align-items: center;
        justify-content: space-between;
        width: 100%;
        & > div:first-child {
          overflow: hidden;
          text-overflow: ellipsis;
          align-items: center;
          display: flex;
          width: 100%;
        }
      }
      .icon-after span.mat-button-wrapper > div:first-child {
        display: flex;
        flex-grow: unset;
        flex-direction: row-reverse;
        align-items: center;
        width: 100%;
      }
      .mat-select-arrow-wrapper {
        vertical-align: middle;
        display: inline-flex;
        margin-left: 10px;
        margin-right: 10px;
      }

      .buttonContent {
        display: flex;
        flex-grow: unset;
        width: fit-content;
        align-items: center;
      }
      img,
      svg {
        width: 20px;
        height: 20px;
        vertical-align: middle;
      }

      ${this.iconPosition === "after"
            ? css `
            .buttonContent {
              flex-direction: row-reverse;
            }
            dxc-dropdown-icon {
              margin-left: 10px;
            }
          `
            : css `
            dxc-dropdown-icon {
              margin-right: 10px;
            }
          `}
    `;
    }
    buttonEnter(trigger) {
        if (this.expandOnHover) {
            setTimeout(() => {
                if (this.btnTrigger && this.btnTrigger != trigger) {
                    this.btnTrigger.closeMenu();
                    this.btnTrigger = trigger;
                    this.menuOpen = false;
                    trigger.openMenu();
                }
                else if (!this.menuOpen) {
                    this.enterButton = true;
                    this.btnTrigger = trigger;
                    trigger.openMenu();
                }
                else {
                    this.enterButton = true;
                    this.btnTrigger = trigger;
                }
            });
        }
    }
    buttonLeave(trigger, button) {
        if (this.expandOnHover) {
            setTimeout(() => {
                if (this.enterButton && !this.menuOpen) {
                    trigger.closeMenu();
                    this.ren.removeClass(button["_elementRef"].nativeElement, "cdk-focused");
                    this.ren.removeClass(button["_elementRef"].nativeElement, "cdk-program-focused");
                }
                if (!this.menuOpen) {
                    trigger.closeMenu();
                    this.ren.removeClass(button["_elementRef"].nativeElement, "cdk-focused");
                    this.ren.removeClass(button["_elementRef"].nativeElement, "cdk-program-focused");
                }
                else {
                    this.enterButton = false;
                }
            }, 100);
        }
    }
    menuenter() {
        if (this.expandOnHover) {
            this.menuOpen = true;
        }
    }
    menuLeave(trigger, button) {
        if (this.expandOnHover) {
            setTimeout(() => {
                if (!this.enterButton) {
                    this.menuOpen = false;
                    trigger.closeMenu();
                    this.ren.removeClass(button["_elementRef"].nativeElement, "cdk-focused");
                    this.ren.removeClass(button["_elementRef"].nativeElement, "cdk-program-focused");
                }
                else {
                    this.menuOpen = false;
                }
            }, 80);
        }
    }
}
DxcDropdownComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-dropdown",
                changeDetection: ChangeDetectionStrategy.OnPush,
                template: "<button\r\n  disableRipple\r\n  #dropdownButton\r\n  mat-button\r\n  (menuClosed)=\"isMenuOpened()\"\r\n  (menuOpened)=\"isMenuOpened()\"\r\n  [matMenuTriggerFor]=\"menu\"\r\n  [class]=\"triggerStyles\"\r\n  #menuTrigger=\"matMenuTrigger\"\r\n  (mouseenter)=\"buttonEnter(menuTrigger)\"\r\n  (mouseleave)=\"buttonLeave(menuTrigger, dropdownButton)\"\r\n  (click)=\"updateCss()\"\r\n  [tabindex]=\"tabIndexValue\"\r\n>\r\n  <div class=\"buttonContent\">\r\n    <ng-content select=\"dxc-dropdown-icon\"></ng-content>\r\n    <span class=\"menu-buttom-label\" *ngIf=\"label\">{{ label }}</span>\r\n  </div>\r\n\r\n  <div class=\"mat-select-arrow-wrapper\" *ngIf=\"!caretHidden\">\r\n    <div class=\"dxc-arrow arrow-{{ arrowClass }}\"></div>\r\n  </div>\r\n</button>\r\n\r\n<mat-menu\r\n  disableRipple\r\n  #menu=\"matMenu\"\r\n  [class]=\"menuOptions\"\r\n  [hasBackdrop]=\"false\"\r\n>\r\n  <span\r\n    (mouseenter)=\"menuenter()\"\r\n    (mouseleave)=\"menuLeave(menuTrigger, dropdownButton)\"\r\n  >\r\n    <ng-content></ng-content>\r\n  </span>\r\n</mat-menu>\r\n",
                providers: [CssUtils, DropdownService],
                styles: ["::ng-deep .cdk-overlay-pane{max-height:200px}::ng-deep .cdk-overlay-pane .mat-menu-panel{border-radius:unset}"]
            },] }
];
DxcDropdownComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: Renderer2 },
    { type: ElementRef },
    { type: DropdownService }
];
DxcDropdownComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    name: [{ type: Input }],
    iconPosition: [{ type: Input }],
    optionsIconPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    expandOnHover: [{ type: Input }],
    caretHidden: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    label: [{ type: Input }],
    onSelectOption: [{ type: Output }],
    dropdownButton: [{ type: ViewChild, args: ["dropdownButton", { static: true },] }],
    menu: [{ type: ViewChild, args: [MatMenuTrigger, { static: false },] }],
    clickout: [{ type: HostListener, args: ["document:click", ["$event"],] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWRyb3Bkb3duLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWRyb3Bkb3duL2R4Yy1kcm9wZG93bi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFDVCxLQUFLLEVBQ0wsTUFBTSxFQUNOLFlBQVksRUFDWixXQUFXLEVBR1gsU0FBUyxFQUNULHVCQUF1QixFQUN2QixTQUFTLEdBQ1YsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLFVBQVUsRUFBRSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDekQsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBQ3hELE9BQU8sRUFDTCxxQkFBcUIsRUFDckIsb0JBQW9CLEdBQ3JCLE1BQU0sdUJBQXVCLENBQUM7QUFDL0IsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLDZCQUE2QixDQUFDO0FBUzlELE1BQU0sT0FBTyxvQkFBb0I7SUF3RS9CLFlBQ1UsS0FBZSxFQUNmLEdBQWMsRUFDZCxRQUFvQixFQUNwQixPQUF3QjtRQUh4QixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBQ2YsUUFBRyxHQUFILEdBQUcsQ0FBVztRQUNkLGFBQVEsR0FBUixRQUFRLENBQVk7UUFDcEIsWUFBTyxHQUFQLE9BQU8sQ0FBaUI7UUF4RWxCLGlCQUFZLEdBQVcsUUFBUSxDQUFDO1FBQ2hDLHdCQUFtQixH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QkFDTCxJQUFJLENBQUMsUUFBUSxHQUFHLEtBQUssQ0FBQztpQkFDdkI7WUFDSCxDQUFDLEVBQUUsRUFBRSxDQUFDLENBQUM7U0FDUjtJQUNILENBQUM7OztZQXBkRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGNBQWM7Z0JBQ3hCLGVBQWUsRUFBRSx1QkFBdUIsQ0FBQyxNQUFNO2dCQUMvQyxzakNBQTRDO2dCQUU1QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLEVBQUUsZUFBZSxDQUFDOzthQUN2Qzs7O1lBZlEsUUFBUTtZQUpmLFNBQVM7WUFLRixVQUFVO1lBTVYsZUFBZTs7O3dCQVVyQixXQUFXLFNBQUMsT0FBTzttQkFFbkIsS0FBSzsyQkFDTCxLQUFLO2tDQUNMLEtBQUs7cUJBQ0wsS0FBSzttQkFDTCxLQUFLOzRCQUNMLEtBQUs7MEJBUUwsS0FBSzs0QkFRTCxLQUFLO29CQVNMLEtBQUs7NkJBQ0wsTUFBTTs2QkFFTixTQUFTLFNBQUMsZ0JBQWdCLEVBQUUsRUFBRSxNQUFNLEVBQUUsSUFBSSxFQUFFO21CQUM1QyxTQUFTLFNBQUMsY0FBYyxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssRUFBRTt1QkFFM0MsWUFBWSxTQUFDLGdCQUFnQixFQUFFLENBQUMsUUFBUSxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBIb3N0QmluZGluZyxcclxuICBPbkNoYW5nZXMsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxuICBWaWV3Q2hpbGQsXHJcbiAgQ2hhbmdlRGV0ZWN0aW9uU3RyYXRlZ3ksXHJcbiAgUmVuZGVyZXIyLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IEVsZW1lbnRSZWYsIEhvc3RMaXN0ZW5lciB9IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IE1hdE1lbnVUcmlnZ2VyIH0gZnJvbSBcIkBhbmd1bGFyL21hdGVyaWFsL21lbnVcIjtcclxuaW1wb3J0IHtcclxuICBjb2VyY2VCb29sZWFuUHJvcGVydHksXHJcbiAgY29lcmNlTnVtYmVyUHJvcGVydHksXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2Nkay9jb2VyY2lvblwiO1xyXG5pbXBvcnQgeyBEcm9wZG93blNlcnZpY2UgfSBmcm9tIFwiLi9zZXJ2aWNlcy9kcm9wZG93bi5zZXJ2aWNlXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtZHJvcGRvd25cIixcclxuICBjaGFuZ2VEZXRlY3Rpb246IENoYW5nZURldGVjdGlvblN0cmF0ZWd5Lk9uUHVzaCxcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1kcm9wZG93bi5jb21wb25lbnQuaHRtbFwiLFxyXG4gIHN0eWxlVXJsczogW1wiLi9keGMtZHJvcGRvd24uY29tcG9uZW50LnNjc3NcIl0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHMsIERyb3Bkb3duU2VydmljZV0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNEcm9wZG93bkNvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcyB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG5cclxuICBASW5wdXQoKSBwdWJsaWMgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBpY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XHJcbiAgQElucHV0KCkgcHVibGljIG9wdGlvbnNJY29uUG9zaXRpb246IHN0cmluZyA9IFwiYmVmb3JlXCI7XHJcbiAgQElucHV0KCkgcHVibGljIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHB1YmxpYyBzaXplOiBhbnk7XHJcbiAgQElucHV0KClcclxuICBnZXQgZXhwYW5kT25Ib3ZlcigpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9leHBhbmRPbkhvdmVyO1xyXG4gIH1cclxuICBzZXQgZXhwYW5kT25Ib3Zlcih2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fZXhwYW5kT25Ib3ZlciA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2V4cGFuZE9uSG92ZXI7XHJcbiAgQElucHV0KClcclxuICBnZXQgY2FyZXRIaWRkZW4oKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fY2FyZXRIaWRkZW47XHJcbiAgfVxyXG4gIHNldCBjYXJldEhpZGRlbih2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fY2FyZXRIaWRkZW4gPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9jYXJldEhpZGRlbjtcclxuICBASW5wdXQoKVxyXG4gIGdldCB0YWJJbmRleFZhbHVlKCk6IG51bWJlciB7XHJcbiAgICByZXR1cm4gdGhpcy5fdGFiSW5kZXhWYWx1ZTtcclxuICB9XHJcbiAgc2V0IHRhYkluZGV4VmFsdWUodmFsdWU6IG51bWJlcikge1xyXG4gICAgdGhpcy5fdGFiSW5kZXhWYWx1ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICB9XHJcbiAgcHJpdmF0ZSBfdGFiSW5kZXhWYWx1ZTtcclxuXHJcbiAgQElucHV0KCkgcHVibGljIGxhYmVsOiBzdHJpbmcgPSBcIlwiO1xyXG4gIEBPdXRwdXQoKSBwdWJsaWMgb25TZWxlY3RPcHRpb246IEV2ZW50RW1pdHRlcjxhbnk+ID0gbmV3IEV2ZW50RW1pdHRlcjxhbnk+KCk7XHJcblxyXG4gIEBWaWV3Q2hpbGQoXCJkcm9wZG93bkJ1dHRvblwiLCB7IHN0YXRpYzogdHJ1ZSB9KSBkcm9wZG93bkJ1dHRvbjtcclxuICBAVmlld0NoaWxkKE1hdE1lbnVUcmlnZ2VyLCB7IHN0YXRpYzogZmFsc2UgfSkgbWVudTogTWF0TWVudVRyaWdnZXI7XHJcblxyXG4gIEBIb3N0TGlzdGVuZXIoXCJkb2N1bWVudDpjbGlja1wiLCBbXCIkZXZlbnRcIl0pXHJcbiAgY2xpY2tvdXQoZXZlbnQpIHtcclxuICAgIGlmICghdGhpcy5fZWxlbWVudC5uYXRpdmVFbGVtZW50LmNvbnRhaW5zKGV2ZW50LnRhcmdldCkpIHtcclxuICAgICAgaWYgKHRoaXMubWVudU9wZW5lZCA9PT0gXCJvcGVuZWRcIikge1xyXG4gICAgICAgIHRoaXMubWVudS5jbG9zZU1lbnUoKTtcclxuICAgICAgfVxyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgbWVudU9wdGlvbnM6IHN0cmluZztcclxuICB0cmlnZ2VyU3R5bGVzOiBzdHJpbmc7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICBuYW1lOiBudWxsLFxyXG4gICAgaWNvblBvc2l0aW9uOiBcImJlZm9yZVwiLFxyXG4gICAgb3B0aW9uc0ljb25Qb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIG1vZGU6IFwiYmFzaWNcIixcclxuICAgIGNhcmV0SGlkZGVuOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgbWFyZ2luOiBudWxsLFxyXG4gICAgc2l6ZTogXCJmaXRDb250ZW50XCIsXHJcbiAgICBleHBhbmRPbkhvdmVyOiBmYWxzZSxcclxuICAgIHRhYkluZGV4VmFsdWU6IDAsXHJcbiAgfSk7XHJcblxyXG4gIHB1YmxpYyBhcnJvd0NsYXNzOiBzdHJpbmcgPSBcImRvd25cIjtcclxuICBwdWJsaWMgbWVudU9wZW5lZDogc3RyaW5nID0gXCJjbG9zZWRcIjtcclxuICBlbnRlckJ1dHRvbjogYm9vbGVhbiA9IGZhbHNlO1xyXG4gIG1lbnVPcGVuOiBib29sZWFuID0gZmFsc2U7XHJcbiAgYnRuVHJpZ2dlcjogYW55O1xyXG4gIHByaXZhdGUgd2lkdGg6IHN0cmluZyA9IFwiXCI7XHJcblxyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMsXHJcbiAgICBwcml2YXRlIHJlbjogUmVuZGVyZXIyLFxyXG4gICAgcHJpdmF0ZSBfZWxlbWVudDogRWxlbWVudFJlZixcclxuICAgIHByaXZhdGUgc2VydmljZTogRHJvcGRvd25TZXJ2aWNlXHJcbiAgKSB7fVxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiNjBweFwiLFxyXG4gICAgbWVkaXVtOiBcIjI0MHB4XCIsXHJcbiAgICBsYXJnZTogXCI0ODBweFwiLFxyXG4gICAgZmlsbFBhcmVudDogXCIxMDAlXCIsXHJcbiAgICBmaXRDb250ZW50OiBcInVuc2V0XCIsXHJcbiAgfTtcclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuICBuZ0FmdGVyVmlld0luaXQoKSB7XHJcbiAgICBpZiAoXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24gJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZiAmJlxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQgJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50Lm9mZnNldFdpZHRoXHJcbiAgICApIHtcclxuICAgICAgdGhpcy53aWR0aCA9IHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aDtcclxuXHJcbiAgICAgIHRoaXMubWVudU9wdGlvbnMgPSBgJHt0aGlzLnNldER4Y01lbnVPcHRpb25zU3R5bGUoKX1gO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuc2VydmljZS5zZWxlY3RlZC5zdWJzY3JpYmUoKHZhbHVlKSA9PiB7XHJcbiAgICAgIGlmICh2YWx1ZSkge1xyXG4gICAgICAgIHRoaXMub25TZWxlY3RPcHRpb24uZW1pdCh2YWx1ZSk7XHJcbiAgICAgIH1cclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgaWNvblBvc2l0aW9uQWZ0ZXIoaWNvblBvc2l0aW9uQWZ0ZXIpIHtcclxuICAgIGlmIChpY29uUG9zaXRpb25BZnRlcikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIGRpdiB7XHJcbiAgICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgICAgZmxleC1ncm93OiB1bnNldDtcclxuICAgICAgICAgIHdpZHRoOiBmaXQtY29udGVudDtcclxuICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3ctcmV2ZXJzZTtcclxuICAgICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAgfVxyXG4gICAgICBgO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICBkaXYge1xyXG4gICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgIGZsZXgtZ3JvdzogdW5zZXQ7XHJcbiAgICAgICAgICB3aWR0aDogZml0LWNvbnRlbnQ7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgIH1cclxuICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHNldER4Y01lbnVPcHRpb25zU3R5bGUoKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBib3JkZXItY29sb3I6IHZhcigtLWRyb3Bkb3duLWRyb3Bkb3duQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgbWFyZ2luLXRvcDogLTJweDtcclxuICAgICAgYm9yZGVyLXRvcC1sZWZ0LXJhZGl1czogMHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgIGJvcmRlci10b3AtcmlnaHQtcmFkaXVzOiAwcHggIWltcG9ydGFudDtcclxuICAgICAgYm9yZGVyLWJvdHRvbS1sZWZ0LXJhZGl1czogNHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiA0cHggIWltcG9ydGFudDtcclxuICAgICAgb3ZlcmZsb3cteDogaGlkZGVuO1xyXG4gICAgICAmOjotd2Via2l0LXNjcm9sbGJhciB7XHJcbiAgICAgICAgd2lkdGg6IDNweDtcclxuICAgICAgfVxyXG4gICAgICAmOjotd2Via2l0LXNjcm9sbGJhci10cmFjayB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tZHJvcGRvd24tc2Nyb2xsQmFyVHJhY2tDb2xvcik7XHJcbiAgICAgICAgYm9yZGVyLXJhZGl1czogM3B4O1xyXG4gICAgICB9XHJcbiAgICAgICY6Oi13ZWJraXQtc2Nyb2xsYmFyLXRodW1iIHtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1kcm9wZG93bi1zY3JvbGxCYXJUaHVtYkNvbG9yKTtcclxuICAgICAgICBib3JkZXItcmFkaXVzOiAzcHg7XHJcbiAgICAgIH1cclxuICAgICAgaW1nLFxyXG4gICAgICBzdmcge1xyXG4gICAgICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgICAgIGhlaWdodDogMjBweDtcclxuICAgICAgICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlO1xyXG4gICAgICB9XHJcbiAgICAgICR7dGhpcy5vcHRpb25zSWNvblBvc2l0aW9uID09PSBcImFmdGVyXCJcclxuICAgICAgICA/IGNzc2BcclxuICAgICAgICAgICAgZHhjLWRyb3Bkb3duLWljb24ge1xyXG4gICAgICAgICAgICAgIG1hcmdpbi1sZWZ0OiAxMHB4O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICBgXHJcbiAgICAgICAgOiBjc3NgXHJcbiAgICAgICAgICAgIGR4Yy1kcm9wZG93bi1pY29uIHtcclxuICAgICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDEwcHg7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIGB9XHJcblxyXG4gICAgICAubWF0LW1lbnUtY29udGVudCB7XHJcbiAgICAgICAgbWFyZ2luLXRvcDogXCIycHhcIjtcclxuICAgICAgICBmb250LWZhbWlseTogdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgLm1hdC1tZW51LWl0ZW0ge1xyXG4gICAgICAgICAgY29sb3I6IHZhcigtLWRyb3Bkb3duLWRyb3Bkb3duRm9udENvbG9yKTtcclxuICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWRyb3Bkb3duLWRyb3Bkb3duQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICAgIGJvcmRlci1jb2xvcjogdmFyKC0tZHJvcGRvd24tZHJvcGRvd25CYWNrZ3JvdW5kQ29sb3IpO1xyXG4gICAgICAgIH1cclxuICAgICAgICAubWF0LW1lbnUtaXRlbSB7XHJcbiAgICAgICAgICAmOmhvdmVyIHtcclxuICAgICAgICAgICAgY29sb3I6IHZhcigtLWRyb3Bkb3duLWRyb3Bkb3duRm9udENvbG9yKTtcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tZHJvcGRvd24taG92ZXJCYWNrZ3JvdW5kT3B0aW9uKTtcclxuICAgICAgICAgICAgYm9yZGVyLWNvbG9yOiB2YXIoLS1kcm9wZG93bi1ob3ZlckJhY2tncm91bmRPcHRpb24pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgICBwYWRkaW5nLXRvcDogMHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgcGFkZGluZy1ib3R0b206IDBweCAhaW1wb3J0YW50O1xyXG4gICAgICAgIHdpZHRoOiAke3RoaXMud2lkdGggKyBcInB4XCJ9O1xyXG4gICAgICB9XHJcbiAgICAgIC5tYXQtbWVudS1pdGVtIHtcclxuICAgICAgICAke3RoaXMuaWNvblBvc2l0aW9uQWZ0ZXIodGhpcy5vcHRpb25zSWNvblBvc2l0aW9uID09PSBcImFmdGVyXCIpfVxyXG4gICAgICAgIHBhZGRpbmctbGVmdDogMThweDtcclxuICAgICAgICBwYWRkaW5nLXJpZ2h0OiAxM3B4O1xyXG4gICAgICAgIHNwYW4ge1xyXG4gICAgICAgICAgdGV4dC1vdmVyZmxvdzogZWxsaXBzaXM7XHJcbiAgICAgICAgICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlO1xyXG4gICAgICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgICBtYXgtd2lkdGg6IG5vbmU7XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgaWYgKFxyXG4gICAgICB0aGlzLmRyb3Bkb3duQnV0dG9uICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYgJiZcclxuICAgICAgdGhpcy5kcm9wZG93bkJ1dHRvbi5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50ICYmXHJcbiAgICAgIHRoaXMuZHJvcGRvd25CdXR0b24uX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5vZmZzZXRXaWR0aFxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMud2lkdGggPSB0aGlzLmRyb3Bkb3duQnV0dG9uLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQub2Zmc2V0V2lkdGg7XHJcblxyXG4gICAgICB0aGlzLm1lbnVPcHRpb25zID0gYCR7dGhpcy5zZXREeGNNZW51T3B0aW9uc1N0eWxlKCl9YDtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgdGhpcy50cmlnZ2VyU3R5bGVzID0gdGhpcy50cmlnZ2VyQnV0dG9uU3R5bGVzKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKTtcclxuICB9XHJcblxyXG4gIHB1YmxpYyBpc01lbnVPcGVuZWQoKSB7XHJcbiAgICB0aGlzLmFycm93Q2xhc3MgPSB0aGlzLmFycm93Q2xhc3MgPT09IFwiZG93blwiID8gXCJ1cFwiIDogXCJkb3duXCI7XHJcbiAgICB0aGlzLm1lbnVPcGVuZWQgPSB0aGlzLm1lbnVPcGVuZWQgPT09IFwib3BlbmVkXCIgPyBcImNsb3NlZFwiIDogXCJvcGVuZWRcIjtcclxuICB9XHJcbiAgcHVibGljIHNlbGVjdGVkT3B0aW9uKG9wdGlvbjogYW55KTogdm9pZCB7XHJcbiAgICB0aGlzLm9uU2VsZWN0T3B0aW9uLmVtaXQob3B0aW9uLnZhbHVlKTtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKGlucHV0cykge1xyXG4gICAgaWYgKGlucHV0cy5zaXplID09PSB1bmRlZmluZWQgfHwgaW5wdXRzLnNpemUgPT09IG51bGwpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB3aWR0aDogdW5zZXQ7XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgICBpZiAoaW5wdXRzLnNpemUgIT09IFwiZml0Q29udGVudFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW2lucHV0cy5zaXplXX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgdHJpZ2dlckJ1dHRvblN0eWxlcyhpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChpbnB1dHMpfVxyXG4gICAgICBtaW4taGVpZ2h0OiA0NnB4O1xyXG4gICAgICBwYWRkaW5nLWxlZnQ6IDEzcHg7XHJcbiAgICAgIHBhZGRpbmctcmlnaHQ6IDEzcHg7XHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICBib3JkZXItcmFkaXVzOiAycHg7XHJcbiAgICAgICY6aG92ZXIge1xyXG4gICAgICAgIGN1cnNvcjogcG9pbnRlcjtcclxuICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1kcm9wZG93bi1ob3ZlckJhY2tncm91bmRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgfVxyXG4gICAgICAke3RoaXMubGFiZWwgPT09IFwiXCIgJiYgdGhpcy5jYXJldEhpZGRlblxyXG4gICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICBwYWRkaW5nOiAxMHB4IDE1cHg7XHJcbiAgICAgICAgICBgXHJcbiAgICAgICAgOiBcIlwifTtcclxuICAgICAgYm9yZGVyOiBub25lO1xyXG4gICAgICAubWVudS1idXR0b20tbGFiZWwge1xyXG4gICAgICAgIGNvbG9yOiB2YXIoLS1kcm9wZG93bi1mb250Q29sb3IpO1xyXG4gICAgICB9XHJcbiAgICAgIC5hcnJvdy1kb3duIHtcclxuICAgICAgICBib3JkZXItdG9wOiA1cHggc29saWQgdmFyKC0tZHJvcGRvd24tZm9udENvbG9yKTtcclxuICAgICAgfVxyXG4gICAgICAuYXJyb3ctdXAge1xyXG4gICAgICAgIGJvcmRlci1ib3R0b206IDVweCBzb2xpZCB2YXIoLS1kcm9wZG93bi1mb250Q29sb3IpO1xyXG4gICAgICB9XHJcblxyXG4gICAgICAke3RoaXMubWVudU9wZW5lZCA9PT0gXCJvcGVuZWRcIlxyXG4gICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiAwcHg7XHJcbiAgICAgICAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiAwcHg7XHJcbiAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWRyb3Bkb3duLWhvdmVyQmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICAgIGBcclxuICAgICAgICA6IGNzc2BcclxuICAgICAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tZHJvcGRvd24tYmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICAgIGB9XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgdXBkYXRlQ3NzKCkge1xyXG4gICAgdGhpcy50cmlnZ2VyU3R5bGVzID0gdGhpcy50cmlnZ2VyQnV0dG9uU3R5bGVzKFxyXG4gICAgICB0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKVxyXG4gICAgKTtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgIG9wYWNpdHk6IDE7XHJcbiAgICAgIC5jZGstZm9jdXNlZCB7XHJcbiAgICAgICAgb3V0bGluZTogLXdlYmtpdC1mb2N1cy1yaW5nLWNvbG9yIGF1dG8gMXB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgb3V0bGluZS1jb2xvcjogdmFyKC0tZHJvcGRvd24tZm9jdXNDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgfVxyXG4gICAgICAuY2RrLWtleWJvYXJkLWZvY3VzZWQge1xyXG4gICAgICAgIC5tYXQtYnV0dG9uLWZvY3VzLW92ZXJsYXkge1xyXG4gICAgICAgICAgYmFja2dyb3VuZDogdmFyKC0tZHJvcGRvd24tYmFja2dyb3VuZENvbG9yKTtcclxuICAgICAgICAgIG9wYWNpdHk6IDA7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIC5tZW51LWJ1dHRvbS1sYWJlbCB7XHJcbiAgICAgICAgZm9udC1zaXplOiAxNnB4O1xyXG4gICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgIG92ZXJmbG93OiBoaWRkZW47XHJcbiAgICAgICAgdGV4dC1hbGlnbjogbGVmdDtcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMC40OXB4O1xyXG4gICAgICAgIGZsZXgtZ3JvdzogMTtcclxuICAgICAgICBvcGFjaXR5OiAxO1xyXG4gICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XHJcbiAgICAgICAgJHt0aGlzLmNhbGN1bGF0ZVdpZHRoKGlucHV0cyl9XHJcbiAgICAgIH1cclxuICAgICAgLmR4Yy1hcnJvdyB7XHJcbiAgICAgICAgd2lkdGg6IDA7XHJcbiAgICAgICAgaGVpZ2h0OiAwO1xyXG4gICAgICAgIGJvcmRlci1sZWZ0OiA1cHggc29saWQgdHJhbnNwYXJlbnQ7XHJcbiAgICAgICAgYm9yZGVyLXJpZ2h0OiA1cHggc29saWQgdHJhbnNwYXJlbnQ7XHJcbiAgICAgICAgbWFyZ2luOiAwIDRweDtcclxuICAgICAgfVxyXG4gICAgICAubWF0LWJ1dHRvbi13cmFwcGVyIHtcclxuICAgICAgICBkaXNwbGF5OiBmbGV4O1xyXG4gICAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XHJcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgICYgPiBkaXY6Zmlyc3QtY2hpbGQge1xyXG4gICAgICAgICAgb3ZlcmZsb3c6IGhpZGRlbjtcclxuICAgICAgICAgIHRleHQtb3ZlcmZsb3c6IGVsbGlwc2lzO1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLmljb24tYWZ0ZXIgc3Bhbi5tYXQtYnV0dG9uLXdyYXBwZXIgPiBkaXY6Zmlyc3QtY2hpbGQge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgZmxleC1ncm93OiB1bnNldDtcclxuICAgICAgICBmbGV4LWRpcmVjdGlvbjogcm93LXJldmVyc2U7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgfVxyXG4gICAgICAubWF0LXNlbGVjdC1hcnJvdy13cmFwcGVyIHtcclxuICAgICAgICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlO1xyXG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgIG1hcmdpbi1sZWZ0OiAxMHB4O1xyXG4gICAgICAgIG1hcmdpbi1yaWdodDogMTBweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgLmJ1dHRvbkNvbnRlbnQge1xyXG4gICAgICAgIGRpc3BsYXk6IGZsZXg7XHJcbiAgICAgICAgZmxleC1ncm93OiB1bnNldDtcclxuICAgICAgICB3aWR0aDogZml0LWNvbnRlbnQ7XHJcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgfVxyXG4gICAgICBpbWcsXHJcbiAgICAgIHN2ZyB7XHJcbiAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgICR7dGhpcy5pY29uUG9zaXRpb24gPT09IFwiYWZ0ZXJcIlxyXG4gICAgICAgID8gY3NzYFxyXG4gICAgICAgICAgICAuYnV0dG9uQ29udGVudCB7XHJcbiAgICAgICAgICAgICAgZmxleC1kaXJlY3Rpb246IHJvdy1yZXZlcnNlO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIGR4Yy1kcm9wZG93bi1pY29uIHtcclxuICAgICAgICAgICAgICBtYXJnaW4tbGVmdDogMTBweDtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgYFxyXG4gICAgICAgIDogY3NzYFxyXG4gICAgICAgICAgICBkeGMtZHJvcGRvd24taWNvbiB7XHJcbiAgICAgICAgICAgICAgbWFyZ2luLXJpZ2h0OiAxMHB4O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICBgfVxyXG4gICAgYDtcclxuICB9XHJcbiAgYnV0dG9uRW50ZXIodHJpZ2dlcikge1xyXG4gICAgaWYgKHRoaXMuZXhwYW5kT25Ib3Zlcikge1xyXG4gICAgICBzZXRUaW1lb3V0KCgpID0+IHtcclxuICAgICAgICBpZiAodGhpcy5idG5UcmlnZ2VyICYmIHRoaXMuYnRuVHJpZ2dlciAhPSB0cmlnZ2VyKSB7XHJcbiAgICAgICAgICB0aGlzLmJ0blRyaWdnZXIuY2xvc2VNZW51KCk7XHJcbiAgICAgICAgICB0aGlzLmJ0blRyaWdnZXIgPSB0cmlnZ2VyO1xyXG4gICAgICAgICAgdGhpcy5tZW51T3BlbiA9IGZhbHNlO1xyXG4gICAgICAgICAgdHJpZ2dlci5vcGVuTWVudSgpO1xyXG4gICAgICAgIH0gZWxzZSBpZiAoIXRoaXMubWVudU9wZW4pIHtcclxuICAgICAgICAgIHRoaXMuZW50ZXJCdXR0b24gPSB0cnVlO1xyXG4gICAgICAgICAgdGhpcy5idG5UcmlnZ2VyID0gdHJpZ2dlcjtcclxuICAgICAgICAgIHRyaWdnZXIub3Blbk1lbnUoKTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5lbnRlckJ1dHRvbiA9IHRydWU7XHJcbiAgICAgICAgICB0aGlzLmJ0blRyaWdnZXIgPSB0cmlnZ2VyO1xyXG4gICAgICAgIH1cclxuICAgICAgfSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBidXR0b25MZWF2ZSh0cmlnZ2VyLCBidXR0b24pIHtcclxuICAgIGlmICh0aGlzLmV4cGFuZE9uSG92ZXIpIHtcclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgaWYgKHRoaXMuZW50ZXJCdXR0b24gJiYgIXRoaXMubWVudU9wZW4pIHtcclxuICAgICAgICAgIHRyaWdnZXIuY2xvc2VNZW51KCk7XHJcbiAgICAgICAgICB0aGlzLnJlbi5yZW1vdmVDbGFzcyhcclxuICAgICAgICAgICAgYnV0dG9uW1wiX2VsZW1lbnRSZWZcIl0ubmF0aXZlRWxlbWVudCxcclxuICAgICAgICAgICAgXCJjZGstZm9jdXNlZFwiXHJcbiAgICAgICAgICApO1xyXG4gICAgICAgICAgdGhpcy5yZW4ucmVtb3ZlQ2xhc3MoXHJcbiAgICAgICAgICAgIGJ1dHRvbltcIl9lbGVtZW50UmVmXCJdLm5hdGl2ZUVsZW1lbnQsXHJcbiAgICAgICAgICAgIFwiY2RrLXByb2dyYW0tZm9jdXNlZFwiXHJcbiAgICAgICAgICApO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAoIXRoaXMubWVudU9wZW4pIHtcclxuICAgICAgICAgIHRyaWdnZXIuY2xvc2VNZW51KCk7XHJcbiAgICAgICAgICB0aGlzLnJlbi5yZW1vdmVDbGFzcyhcclxuICAgICAgICAgICAgYnV0dG9uW1wiX2VsZW1lbnRSZWZcIl0ubmF0aXZlRWxlbWVudCxcclxuICAgICAgICAgICAgXCJjZGstZm9jdXNlZFwiXHJcbiAgICAgICAgICApO1xyXG4gICAgICAgICAgdGhpcy5yZW4ucmVtb3ZlQ2xhc3MoXHJcbiAgICAgICAgICAgIGJ1dHRvbltcIl9lbGVtZW50UmVmXCJdLm5hdGl2ZUVsZW1lbnQsXHJcbiAgICAgICAgICAgIFwiY2RrLXByb2dyYW0tZm9jdXNlZFwiXHJcbiAgICAgICAgICApO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICB0aGlzLmVudGVyQnV0dG9uID0gZmFsc2U7XHJcbiAgICAgICAgfVxyXG4gICAgICB9LCAxMDApO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgbWVudWVudGVyKCkge1xyXG4gICAgaWYgKHRoaXMuZXhwYW5kT25Ib3Zlcikge1xyXG4gICAgICB0aGlzLm1lbnVPcGVuID0gdHJ1ZTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG1lbnVMZWF2ZSh0cmlnZ2VyLCBidXR0b24pIHtcclxuICAgIGlmICh0aGlzLmV4cGFuZE9uSG92ZXIpIHtcclxuICAgICAgc2V0VGltZW91dCgoKSA9PiB7XHJcbiAgICAgICAgaWYgKCF0aGlzLmVudGVyQnV0dG9uKSB7XHJcbiAgICAgICAgICB0aGlzLm1lbnVPcGVuID0gZmFsc2U7XHJcbiAgICAgICAgICB0cmlnZ2VyLmNsb3NlTWVudSgpO1xyXG4gICAgICAgICAgdGhpcy5yZW4ucmVtb3ZlQ2xhc3MoXHJcbiAgICAgICAgICAgIGJ1dHRvbltcIl9lbGVtZW50UmVmXCJdLm5hdGl2ZUVsZW1lbnQsXHJcbiAgICAgICAgICAgIFwiY2RrLWZvY3VzZWRcIlxyXG4gICAgICAgICAgKTtcclxuICAgICAgICAgIHRoaXMucmVuLnJlbW92ZUNsYXNzKFxyXG4gICAgICAgICAgICBidXR0b25bXCJfZWxlbWVudFJlZlwiXS5uYXRpdmVFbGVtZW50LFxyXG4gICAgICAgICAgICBcImNkay1wcm9ncmFtLWZvY3VzZWRcIlxyXG4gICAgICAgICAgKTtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgdGhpcy5tZW51T3BlbiA9IGZhbHNlO1xyXG4gICAgICAgIH1cclxuICAgICAgfSwgODApO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=