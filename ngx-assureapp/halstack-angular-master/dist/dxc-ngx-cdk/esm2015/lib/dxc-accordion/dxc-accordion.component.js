import { Component, Input, HostBinding, Output, EventEmitter, ViewChild, ContentChildren, } from "@angular/core";
import { CssUtils } from "../utils";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { coerceBooleanProperty, coerceNumberProperty } from '@angular/cdk/coercion';
import { DxcAccordionIconComponent } from "./dxc-accordion-icon/dxc-accordion-icon.component";
import { QueryList, ChangeDetectorRef, ElementRef } from "@angular/core";
export class DxcAccordionComponent {
    constructor(cssUtils, cdRef, elementRef) {
        this.cssUtils = cssUtils;
        this.cdRef = cdRef;
        this.elementRef = elementRef;
        this._disabled = false;
        this.onClick = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            margin: null,
            padding: null,
            disabled: false,
            tabIndexValue: 0
        });
    }
    get disabled() {
        return this._disabled;
    }
    set disabled(value) {
        this._disabled = coerceBooleanProperty(value);
    }
    get isExpanded() {
        return this._isExpanded;
    }
    set isExpanded(value) {
        this._isExpanded = coerceBooleanProperty(value);
    }
    get tabIndexValue() {
        return this._tabIndexValue;
    }
    set tabIndexValue(value) {
        this._tabIndexValue = coerceNumberProperty(value);
    }
    getElement() {
        return this.elementRef;
    }
    ngAfterViewInit() {
        if (this.dxcAccordionIcon.length !== 0) {
            this.iconSrc = "";
        }
        this.cdRef.detectChanges();
    }
    ngOnInit() {
        this.renderedIsExpanded = this.isExpanded || false;
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngOnChanges(changes) {
        this.renderedIsExpanded = this.isExpanded;
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    onClickHandler($event) {
        if (!this.disabled) {
            this.onClick.emit(!this.renderedIsExpanded);
            if (this.isExpanded === undefined || this.isExpanded === null) {
                this.renderedIsExpanded = !this.renderedIsExpanded;
            }
        }
        this.renderedIsExpanded === true
            ? this._matExpansionPanel.open()
            : this._matExpansionPanel.close();
    }
    getDynamicStyle(inputs) {
        return css `
      cursor: ${inputs.disabled ? "not-allowed" : "pointer"};
      ${this.cssUtils.getMargins(inputs.margin)}
      min-width: 280px;
      display: block;
      div.mat-expansion-panel-content {
        div.mat-expansion-panel-body {
          font: normal normal normal 16px/22px var(--fontFamily);
          cursor: default;
          ${inputs.padding
            ? this.cssUtils.getPaddings(inputs.padding)
            : `padding:0px;`}
          margin: 16px 16px 16px 16px;
          dxc-accordion {
            width: 100%;
          }
        }
      }
      .mat-expansion-panel:not(.mat-expanded)
        .mat-expansion-panel-header:not([aria-disabled="true"]).cdk-keyboard-focused{
        background: transparent !important;
      }
      mat-expansion-panel {
        background-color: var(--accordion-backgroundColor) !important;
        box-shadow: 0px 6px 10px #00000024 !important;
        border-bottom: 1px solid rgba(0, 0, 0, 0.1607843137254902);
        mat-expansion-panel-header {
          height: 48px;
          font-size: 16px;
          span.mat-expansion-indicator {
            display: none;
          }
          span.mat-content {
            align-items: center;
          }
          mat-panel-title {
            display: flex;
            align-items: center;
            .imageIcon {
              width: 20px;
              height: 20px;
            }
            &.after {
              flex-direction: row;
              .imageIcon,
              dxc-accordion-icon {
                margin-left: 16px;
              }
            }
            &.before {
              flex-direction: row-reverse;
              justify-content: flex-end;
              .imageIcon,
              dxc-accordion-icon {
                margin-right: 16px;
              }
            }
            dxc-accordion-icon {
              display: flex;
              svg,
              img {
                width: 20px;
                height: 20px;
              }
            }
          }
          mat-panel-description {
            font: italic normal 300 16px/22px var(--fontFamily);
            justify-content: flex-end;
            margin-right: 24px;
          }
        }
      }
      mat-expansion-panel:not(.disabled) {
        background-color: var(--accordion-backgroundColor) !important;
        mat-expansion-panel-header {
          max-height: 64px;
          background: transparent;
          padding: 0px 16px 0px 16px;
          &:focus {
            outline: -webkit-focus-ring-color auto 1px;
            outline-color: var(--accordion-focusOutline);
          }
          &:hover {
            background-color: var(--accordion-hoverBackgroundColor) !important;
          }
          .caret-indicator {
            transform: rotate(-180deg);
            transition: transform 150ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
          }
          svg {
            fill: var(--accordion-arrowColor);
          }
          .mat-expansion-panel-header-title,
          .mat-expansion-panel-header-description {
            color: var(--accordion-fontColor);
          }
          &.mat-expanded {
            .caret-indicator {
              transform: rotate(0deg);
              transition: transform 150ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
            }
            svg {
              display: block;
              fill: var(--accordion-arrowColor);
            }
            border-bottom: 1px solid #00000029;
            border-bottom-left-radius: 0px;
            border-bottom-right-radius: 0px;
          }
        }
      }
      mat-expansion-panel.disabled {
        cursor: not-allowed;
        mat-expansion-panel-header {
          .mat-expansion-panel-header-title,
          .mat-expansion-panel-header-description {
            color: var(--accordion-disabledFontColor);
          }
          padding: 0px 16px 0px 16px;
          svg {
            fill: var(--accordion-disabledFontColor);
          }
        }
      }
    `;
    }
}
DxcAccordionComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-accordion",
                template: "<mat-accordion>\r\n  <mat-expansion-panel\r\n    #matExpansionPanel\r\n    [ngClass]=\"[disabled ? 'disabled' : '']\"\r\n    [disabled]=\"disabled\"\r\n    [expanded]=\"renderedIsExpanded\"\r\n    [tabindex]=\"disabled ? -1 : tabIndexValue\"\r\n  >\r\n    <mat-expansion-panel-header\r\n      (click)=\"onClickHandler($event)\"\r\n      [expandedHeight]=\"'48px'\"\r\n    >\r\n      <mat-panel-title\r\n        [ngClass]=\"'before'\"\r\n      >\r\n        <span *ngIf=\"label\">{{ label }}</span>\r\n        <img [src]=\"iconSrc\" *ngIf=\"iconSrc\" class=\"imageIcon\" />\r\n        <ng-content select=\"dxc-accordion-icon\"></ng-content>\r\n      </mat-panel-title>\r\n      <mat-panel-description>\r\n        <span *ngIf=\"assistiveText\">{{ assistiveText }}</span>\r\n      </mat-panel-description>\r\n      <span class=\"caret-indicator\">\r\n        <svg\r\n          class=\"up\"\r\n          xmlns=\"http://www.w3.org/2000/svg\"\r\n          width=\"24\"\r\n          height=\"24\"\r\n          viewBox=\"0 0 24 24\"\r\n        >\r\n          <path d=\"M7.41 15.41L12 10.83l4.59 4.58L18 14l-6-6-6 6z\" />\r\n          <path d=\"M0 0h24v24H0z\" fill=\"none\" />\r\n        </svg>\r\n      </span>\r\n    </mat-expansion-panel-header>\r\n\r\n    <ng-content></ng-content>\r\n  </mat-expansion-panel>\r\n</mat-accordion>\r\n",
                providers: [CssUtils]
            },] }
];
DxcAccordionComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ChangeDetectorRef },
    { type: ElementRef }
];
DxcAccordionComponent.propDecorators = {
    mode: [{ type: Input }],
    label: [{ type: Input }],
    iconSrc: [{ type: Input }],
    assistiveText: [{ type: Input }],
    disabled: [{ type: Input }],
    onClick: [{ type: Output }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    isExpanded: [{ type: Input }],
    tabIndexValue: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    _matExpansionPanel: [{ type: ViewChild, args: ["matExpansionPanel", { static: true },] }],
    dxcAccordionIcon: [{ type: ContentChildren, args: [DxcAccordionIconComponent,] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFjY29yZGlvbi5jb21wb25lbnQuanMiLCJzb3VyY2VSb290IjoiQzovUHJvamVjdC9Bc3N1cmVDbGFpbXNEZXYvQXNzdXJlQ2xhaW1zRGV2L25neC1hc3N1cmVhcHAvaGFsc3RhY2stYW5ndWxhci1tYXN0ZXIvcHJvamVjdHMvZHhjLW5neC1jZGsvc3JjLyIsInNvdXJjZXMiOlsibGliL2R4Yy1hY2NvcmRpb24vZHhjLWFjY29yZGlvbi5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsV0FBVyxFQUNYLE1BQU0sRUFDTixZQUFZLEVBRVosU0FBUyxFQUVULGVBQWUsR0FFaEIsTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQUNwQyxPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLHFCQUFxQixFQUFFLG9CQUFvQixFQUFFLE1BQU0sdUJBQXVCLENBQUM7QUFDcEYsT0FBTyxFQUFFLHlCQUF5QixFQUFFLE1BQU0sbURBQW1ELENBQUM7QUFDOUYsT0FBTyxFQUFFLFNBQVMsRUFBRSxpQkFBaUIsRUFBRSxVQUFVLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFPekUsTUFBTSxPQUFPLHFCQUFxQjtJQWdEaEMsWUFDVSxRQUFrQixFQUNsQixLQUF3QixFQUN4QixVQUFzQjtRQUZ0QixhQUFRLEdBQVIsUUFBUSxDQUFVO1FBQ2xCLFVBQUssR0FBTCxLQUFLLENBQW1CO1FBQ3hCLGVBQVUsR0FBVixVQUFVLENBQVk7UUF2Q3hCLGNBQVMsR0FBRyxLQUFLLENBQUM7UUFDaEIsWUFBTyxHQUFHLElBQUksWUFBWSxFQUFPLENBQUM7UUE0QjVDLGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsTUFBTSxFQUFFLElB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QUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTtnQkFDRSxNQUFNLENBQUMsUUFBUSxDQUFDLENBQUMsQ0FBQyxhQUFhLENBQUMsQ0FBQyxDQUFDLFNBQVM7UUFDbkQsSUFBSSxDQUFDLFFBQVEsQ0FBQyxVQUFVLENBQUMsTUFBTSxDQUFDLE1BQU0sQ0FBQzs7Ozs7OztZQU9uQyxNQUFNLENBQUMsT0FBTztZQUNkLENBQUMsQ0FBQyxJQUFJLENBQUMsUUFBUSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsT0FBTyxDQUFDO1lBQzNDLENBQUMsQ0FBQyxjQUFjOzs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7S0FrSHZCLENBQUM7SUFDSixDQUFDOzs7WUFoT0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxlQUFlO2dCQUN6Qiw0ekNBQTZDO2dCQUM3QyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7YUFDdEI7OztZQVhRLFFBQVE7WUFLRyxpQkFBaUI7WUFBRSxVQUFVOzs7bUJBUTlDLEtBQUs7b0JBQ0wsS0FBSztzQkFDTCxLQUFLOzRCQUNMLEtBQUs7dUJBQ0wsS0FBSztzQkFRTCxNQUFNO3FCQUNOLEtBQUs7c0JBQ0wsS0FBSzt5QkFDTCxLQUFLOzRCQVFMLEtBQUs7d0JBU0wsV0FBVyxTQUFDLE9BQU87aUNBRW5CLFNBQVMsU0FBQyxtQkFBbUIsRUFBRSxFQUFFLE1BQU0sRUFBRSxJQUFJLEVBQUU7K0JBRy9DLGVBQWUsU0FBQyx5QkFBeUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG4gIFZpZXdDaGlsZCxcclxuICBPbkNoYW5nZXMsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG4gIEFmdGVyVmlld0luaXQsXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgY29lcmNlQm9vbGVhblByb3BlcnR5LCBjb2VyY2VOdW1iZXJQcm9wZXJ0eSB9IGZyb20gJ0Bhbmd1bGFyL2Nkay9jb2VyY2lvbic7XHJcbmltcG9ydCB7IER4Y0FjY29yZGlvbkljb25Db21wb25lbnQgfSBmcm9tIFwiLi9keGMtYWNjb3JkaW9uLWljb24vZHhjLWFjY29yZGlvbi1pY29uLmNvbXBvbmVudFwiO1xyXG5pbXBvcnQgeyBRdWVyeUxpc3QsIENoYW5nZURldGVjdG9yUmVmLCBFbGVtZW50UmVmIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1hY2NvcmRpb25cIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1hY2NvcmRpb24uY29tcG9uZW50Lmh0bWxcIixcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc10sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNBY2NvcmRpb25Db21wb25lbnQgaW1wbGVtZW50cyBPbkluaXQsIE9uQ2hhbmdlcywgQWZ0ZXJWaWV3SW5pdCB7XHJcbiAgQElucHV0KCkgbW9kZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgaWNvblNyYzogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGFzc2lzdGl2ZVRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKVxyXG4gIGdldCBkaXNhYmxlZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9kaXNhYmxlZDtcclxuICB9XHJcbiAgc2V0IGRpc2FibGVkKHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICB0aGlzLl9kaXNhYmxlZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2Rpc2FibGVkID0gZmFsc2U7XHJcbiAgQE91dHB1dCgpIG9uQ2xpY2sgPSBuZXcgRXZlbnRFbWl0dGVyPGFueT4oKTtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBwYWRkaW5nOiBhbnk7XHJcbiAgQElucHV0KClcclxuICBnZXQgaXNFeHBhbmRlZCgpOiBib29sZWFuIHtcclxuICAgIHJldHVybiB0aGlzLl9pc0V4cGFuZGVkO1xyXG4gIH1cclxuICBzZXQgaXNFeHBhbmRlZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5faXNFeHBhbmRlZCA9IGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX2lzRXhwYW5kZWQ7XHJcbiAgQElucHV0KClcclxuICBnZXQgdGFiSW5kZXhWYWx1ZSgpOiBudW1iZXIge1xyXG4gICAgcmV0dXJuIHRoaXMuX3RhYkluZGV4VmFsdWU7XHJcbiAgfVxyXG4gIHNldCB0YWJJbmRleFZhbHVlKHZhbHVlOiBudW1iZXIpIHtcclxuICAgIHRoaXMuX3RhYkluZGV4VmFsdWUgPSBjb2VyY2VOdW1iZXJQcm9wZXJ0eSh2YWx1ZSk7XHJcbiAgfVxyXG4gIHByaXZhdGUgX3RhYkluZGV4VmFsdWU7XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuXHJcbiAgQFZpZXdDaGlsZChcIm1hdEV4cGFuc2lvblBhbmVsXCIsIHsgc3RhdGljOiB0cnVlIH0pIF9tYXRFeHBhbnNpb25QYW5lbDogYW55O1xyXG4gIHJlbmRlcmVkSXNFeHBhbmRlZDogYm9vbGVhbjtcclxuXHJcbiAgQENvbnRlbnRDaGlsZHJlbihEeGNBY2NvcmRpb25JY29uQ29tcG9uZW50KVxyXG4gIGR4Y0FjY29yZGlvbkljb246IFF1ZXJ5TGlzdDxEeGNBY2NvcmRpb25JY29uQ29tcG9uZW50PjtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBwYWRkaW5nOiBudWxsLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgdGFiSW5kZXhWYWx1ZTogMFxyXG4gIH0pO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgY3NzVXRpbHM6IENzc1V0aWxzLFxyXG4gICAgcHJpdmF0ZSBjZFJlZjogQ2hhbmdlRGV0ZWN0b3JSZWYsXHJcbiAgICBwcml2YXRlIGVsZW1lbnRSZWY6IEVsZW1lbnRSZWZcclxuICApIHt9XHJcblxyXG4gIGdldEVsZW1lbnQoKSB7XHJcbiAgICByZXR1cm4gdGhpcy5lbGVtZW50UmVmO1xyXG4gIH1cclxuXHJcbiAgbmdBZnRlclZpZXdJbml0KCk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMuZHhjQWNjb3JkaW9uSWNvbi5sZW5ndGggIT09IDApIHtcclxuICAgICAgdGhpcy5pY29uU3JjID0gXCJcIjtcclxuICAgIH1cclxuICAgIHRoaXMuY2RSZWYuZGV0ZWN0Q2hhbmdlcygpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkSXNFeHBhbmRlZCA9IHRoaXMuaXNFeHBhbmRlZCB8fCBmYWxzZTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgdGhpcy5yZW5kZXJlZElzRXhwYW5kZWQgPSB0aGlzLmlzRXhwYW5kZWQ7XHJcbiAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSkgPT4ge1xyXG4gICAgICByZXN1bHRbaXRlbV0gPSBjaGFuZ2VzW2l0ZW1dLmN1cnJlbnRWYWx1ZTtcclxuICAgICAgcmV0dXJuIHJlc3VsdDtcclxuICAgIH0sIHt9KTtcclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgb25DbGlja0hhbmRsZXIoJGV2ZW50OiBhbnkpOiB2b2lkIHtcclxuICAgIGlmICghdGhpcy5kaXNhYmxlZCkge1xyXG4gICAgICB0aGlzLm9uQ2xpY2suZW1pdCghdGhpcy5yZW5kZXJlZElzRXhwYW5kZWQpO1xyXG4gICAgICBpZiAodGhpcy5pc0V4cGFuZGVkID09PSB1bmRlZmluZWQgfHwgdGhpcy5pc0V4cGFuZGVkID09PSBudWxsKSB7XHJcbiAgICAgICAgdGhpcy5yZW5kZXJlZElzRXhwYW5kZWQgPSAhdGhpcy5yZW5kZXJlZElzRXhwYW5kZWQ7XHJcbiAgICAgIH1cclxuICAgIH1cclxuICAgIHRoaXMucmVuZGVyZWRJc0V4cGFuZGVkID09PSB0cnVlXHJcbiAgICAgID8gdGhpcy5fbWF0RXhwYW5zaW9uUGFuZWwub3BlbigpXHJcbiAgICAgIDogdGhpcy5fbWF0RXhwYW5zaW9uUGFuZWwuY2xvc2UoKTtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGN1cnNvcjogJHtpbnB1dHMuZGlzYWJsZWQgPyBcIm5vdC1hbGxvd2VkXCIgOiBcInBvaW50ZXJcIn07XHJcbiAgICAgICR7dGhpcy5jc3NVdGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICBtaW4td2lkdGg6IDI4MHB4O1xyXG4gICAgICBkaXNwbGF5OiBibG9jaztcclxuICAgICAgZGl2Lm1hdC1leHBhbnNpb24tcGFuZWwtY29udGVudCB7XHJcbiAgICAgICAgZGl2Lm1hdC1leHBhbnNpb24tcGFuZWwtYm9keSB7XHJcbiAgICAgICAgICBmb250OiBub3JtYWwgbm9ybWFsIG5vcm1hbCAxNnB4LzIycHggdmFyKC0tZm9udEZhbWlseSk7XHJcbiAgICAgICAgICBjdXJzb3I6IGRlZmF1bHQ7XHJcbiAgICAgICAgICAke2lucHV0cy5wYWRkaW5nXHJcbiAgICAgICAgICAgID8gdGhpcy5jc3NVdGlscy5nZXRQYWRkaW5ncyhpbnB1dHMucGFkZGluZylcclxuICAgICAgICAgICAgOiBgcGFkZGluZzowcHg7YH1cclxuICAgICAgICAgIG1hcmdpbjogMTZweCAxNnB4IDE2cHggMTZweDtcclxuICAgICAgICAgIGR4Yy1hY2NvcmRpb24ge1xyXG4gICAgICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgLm1hdC1leHBhbnNpb24tcGFuZWw6bm90KC5tYXQtZXhwYW5kZWQpXHJcbiAgICAgICAgLm1hdC1leHBhbnNpb24tcGFuZWwtaGVhZGVyOm5vdChbYXJpYS1kaXNhYmxlZD1cInRydWVcIl0pLmNkay1rZXlib2FyZC1mb2N1c2Vke1xyXG4gICAgICAgIGJhY2tncm91bmQ6IHRyYW5zcGFyZW50ICFpbXBvcnRhbnQ7XHJcbiAgICAgIH1cclxuICAgICAgbWF0LWV4cGFuc2lvbi1wYW5lbCB7XHJcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogdmFyKC0tYWNjb3JkaW9uLWJhY2tncm91bmRDb2xvcikgIWltcG9ydGFudDtcclxuICAgICAgICBib3gtc2hhZG93OiAwcHggNnB4IDEwcHggIzAwMDAwMDI0ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgYm9yZGVyLWJvdHRvbTogMXB4IHNvbGlkIHJnYmEoMCwgMCwgMCwgMC4xNjA3ODQzMTM3MjU0OTAyKTtcclxuICAgICAgICBtYXQtZXhwYW5zaW9uLXBhbmVsLWhlYWRlciB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDQ4cHg7XHJcbiAgICAgICAgICBmb250LXNpemU6IDE2cHg7XHJcbiAgICAgICAgICBzcGFuLm1hdC1leHBhbnNpb24taW5kaWNhdG9yIHtcclxuICAgICAgICAgICAgZGlzcGxheTogbm9uZTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHNwYW4ubWF0LWNvbnRlbnQge1xyXG4gICAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgbWF0LXBhbmVsLXRpdGxlIHtcclxuICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgICAgLmltYWdlSWNvbiB7XHJcbiAgICAgICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICYuYWZ0ZXIge1xyXG4gICAgICAgICAgICAgIGZsZXgtZGlyZWN0aW9uOiByb3c7XHJcbiAgICAgICAgICAgICAgLmltYWdlSWNvbixcclxuICAgICAgICAgICAgICBkeGMtYWNjb3JkaW9uLWljb24ge1xyXG4gICAgICAgICAgICAgICAgbWFyZ2luLWxlZnQ6IDE2cHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICYuYmVmb3JlIHtcclxuICAgICAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogcm93LXJldmVyc2U7XHJcbiAgICAgICAgICAgICAganVzdGlmeS1jb250ZW50OiBmbGV4LWVuZDtcclxuICAgICAgICAgICAgICAuaW1hZ2VJY29uLFxyXG4gICAgICAgICAgICAgIGR4Yy1hY2NvcmRpb24taWNvbiB7XHJcbiAgICAgICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDE2cHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIGR4Yy1hY2NvcmRpb24taWNvbiB7XHJcbiAgICAgICAgICAgICAgZGlzcGxheTogZmxleDtcclxuICAgICAgICAgICAgICBzdmcsXHJcbiAgICAgICAgICAgICAgaW1nIHtcclxuICAgICAgICAgICAgICAgIHdpZHRoOiAyMHB4O1xyXG4gICAgICAgICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgbWF0LXBhbmVsLWRlc2NyaXB0aW9uIHtcclxuICAgICAgICAgICAgZm9udDogaXRhbGljIG5vcm1hbCAzMDAgMTZweC8yMnB4IHZhcigtLWZvbnRGYW1pbHkpO1xyXG4gICAgICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGZsZXgtZW5kO1xyXG4gICAgICAgICAgICBtYXJnaW4tcmlnaHQ6IDI0cHg7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIG1hdC1leHBhbnNpb24tcGFuZWw6bm90KC5kaXNhYmxlZCkge1xyXG4gICAgICAgIGJhY2tncm91bmQtY29sb3I6IHZhcigtLWFjY29yZGlvbi1iYWNrZ3JvdW5kQ29sb3IpICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgbWF0LWV4cGFuc2lvbi1wYW5lbC1oZWFkZXIge1xyXG4gICAgICAgICAgbWF4LWhlaWdodDogNjRweDtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHRyYW5zcGFyZW50O1xyXG4gICAgICAgICAgcGFkZGluZzogMHB4IDE2cHggMHB4IDE2cHg7XHJcbiAgICAgICAgICAmOmZvY3VzIHtcclxuICAgICAgICAgICAgb3V0bGluZTogLXdlYmtpdC1mb2N1cy1yaW5nLWNvbG9yIGF1dG8gMXB4O1xyXG4gICAgICAgICAgICBvdXRsaW5lLWNvbG9yOiB2YXIoLS1hY2NvcmRpb24tZm9jdXNPdXRsaW5lKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgICY6aG92ZXIge1xyXG4gICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiB2YXIoLS1hY2NvcmRpb24taG92ZXJCYWNrZ3JvdW5kQ29sb3IpICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICAuY2FyZXQtaW5kaWNhdG9yIHtcclxuICAgICAgICAgICAgdHJhbnNmb3JtOiByb3RhdGUoLTE4MGRlZyk7XHJcbiAgICAgICAgICAgIHRyYW5zaXRpb246IHRyYW5zZm9ybSAxNTBtcyBjdWJpYy1iZXppZXIoMC40LCAwLCAwLjIsIDEpIDBtcztcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHN2ZyB7XHJcbiAgICAgICAgICAgIGZpbGw6IHZhcigtLWFjY29yZGlvbi1hcnJvd0NvbG9yKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIC5tYXQtZXhwYW5zaW9uLXBhbmVsLWhlYWRlci10aXRsZSxcclxuICAgICAgICAgIC5tYXQtZXhwYW5zaW9uLXBhbmVsLWhlYWRlci1kZXNjcmlwdGlvbiB7XHJcbiAgICAgICAgICAgIGNvbG9yOiB2YXIoLS1hY2NvcmRpb24tZm9udENvbG9yKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgICYubWF0LWV4cGFuZGVkIHtcclxuICAgICAgICAgICAgLmNhcmV0LWluZGljYXRvciB7XHJcbiAgICAgICAgICAgICAgdHJhbnNmb3JtOiByb3RhdGUoMGRlZyk7XHJcbiAgICAgICAgICAgICAgdHJhbnNpdGlvbjogdHJhbnNmb3JtIDE1MG1zIGN1YmljLWJlemllcigwLjQsIDAsIDAuMiwgMSkgMG1zO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIHN2ZyB7XHJcbiAgICAgICAgICAgICAgZGlzcGxheTogYmxvY2s7XHJcbiAgICAgICAgICAgICAgZmlsbDogdmFyKC0tYWNjb3JkaW9uLWFycm93Q29sb3IpO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIGJvcmRlci1ib3R0b206IDFweCBzb2xpZCAjMDAwMDAwMjk7XHJcbiAgICAgICAgICAgIGJvcmRlci1ib3R0b20tbGVmdC1yYWRpdXM6IDBweDtcclxuICAgICAgICAgICAgYm9yZGVyLWJvdHRvbS1yaWdodC1yYWRpdXM6IDBweDtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgbWF0LWV4cGFuc2lvbi1wYW5lbC5kaXNhYmxlZCB7XHJcbiAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICBtYXQtZXhwYW5zaW9uLXBhbmVsLWhlYWRlciB7XHJcbiAgICAgICAgICAubWF0LWV4cGFuc2lvbi1wYW5lbC1oZWFkZXItdGl0bGUsXHJcbiAgICAgICAgICAubWF0LWV4cGFuc2lvbi1wYW5lbC1oZWFkZXItZGVzY3JpcHRpb24ge1xyXG4gICAgICAgICAgICBjb2xvcjogdmFyKC0tYWNjb3JkaW9uLWRpc2FibGVkRm9udENvbG9yKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIHBhZGRpbmc6IDBweCAxNnB4IDBweCAxNnB4O1xyXG4gICAgICAgICAgc3ZnIHtcclxuICAgICAgICAgICAgZmlsbDogdmFyKC0tYWNjb3JkaW9uLWRpc2FibGVkRm9udENvbG9yKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==