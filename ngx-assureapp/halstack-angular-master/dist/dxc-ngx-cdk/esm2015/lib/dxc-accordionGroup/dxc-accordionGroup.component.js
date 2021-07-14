import { Component, Output, EventEmitter, } from "@angular/core";
import { CssUtils } from "../utils";
import { Input, HostBinding, ContentChildren, QueryList, } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { css } from "emotion";
import { DxcAccordionComponent } from "../dxc-accordion/dxc-accordion.component";
import { AccordionService } from "./services/accordionService.service";
import { ChangeDetectorRef } from "@angular/core";
import { coerceNumberProperty, coerceBooleanProperty, } from "@angular/cdk/coercion";
export class DxcAccordionGroupComponent {
    constructor(cssUtils, accordionService, cdRef) {
        this.cssUtils = cssUtils;
        this.accordionService = accordionService;
        this.cdRef = cdRef;
        this._disabled = false;
        this.onActiveChange = new EventEmitter();
        this.defaultInputs = new BehaviorSubject({
            margin: null,
            indexActive: null,
            disabled: false,
        });
    }
    get indexActive() {
        return this._indexActive;
    }
    set indexActive(value) {
        if (value === undefined || value === "undefined") {
            this._indexActive = undefined;
        }
        else if (value === null || value === "null") {
            this._indexActive = null;
        }
        else {
            this._indexActive = coerceNumberProperty(value);
        }
    }
    get disabled() {
        return this._disabled;
    }
    set disabled(value) {
        this._disabled = coerceBooleanProperty(value);
    }
    ngOnChanges(changes) {
        const inputs = Object.keys(changes).reduce((result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }, {});
        this.defaultInputs.next(Object.assign(Object.assign({}, this.defaultInputs.getValue()), inputs));
        this.accordionContent = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.indexActive !== undefined &&
            this.accordionService.accordionActive.getValue() !== this.indexActive) {
            this.accordionService.accordionActive.next(this.indexActive);
        }
    }
    ngOnInit() {
        this.accordionContent = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    ngAfterContentInit() {
        if (this.indexActive === undefined) {
            this.uncontrolledAccordionGroup();
        }
        else {
            this.controlledAccordionGroup();
        }
        this.setClassNamesAccordions();
        this.cdRef.detectChanges();
    }
    setClassNamesAccordions() {
        this.dxcAccordion.forEach((instance, index) => {
            if (this.dxcAccordion.length === 1 && index === 0) {
                instance.className += " one";
            }
            else if (this.dxcAccordion.length > 1) {
                if (index === 0) {
                    instance.className += " first";
                }
                else if (index === this.dxcAccordion.length - 1) {
                    instance.className += " last";
                }
                else {
                    instance.className += " middle";
                }
            }
        });
    }
    uncontrolledAccordionGroup() {
        this.dxcAccordion.forEach((instance, index) => {
            this.setDisabledAccordion(instance);
            instance.onClickHandler = (event) => {
                if (!instance.disabled) {
                    instance.renderedIsExpanded = !instance.renderedIsExpanded;
                }
                this.accordionService.accordionActive.next(instance.renderedIsExpanded
                    ? index
                    : this.accordionService.accordionActive.getValue() === index &&
                        !instance.renderedIsExpanded &&
                        undefined);
            };
        });
        this.accordionService.accordionActive.subscribe((value) => {
            this.dxcAccordion.forEach((instance, index) => {
                if (value === index) {
                    this.onActiveChange.emit(index);
                }
                this.setIsExpanded(instance, value === index);
            });
        });
    }
    controlledAccordionGroup() {
        this.accordionService.accordionActive.next(this.indexActive);
        this.dxcAccordion.forEach((instance, index) => {
            this.setDisabledAccordion(instance);
            if (index === this.accordionService.accordionActive.getValue()) {
                this.setIsExpanded(instance, true);
            }
            instance.onClickHandler = ($event) => {
                this.onActiveChange.emit(index);
                this.setIsExpanded(instance, this.accordionService.accordionActive.getValue() === index);
            };
        });
        this.accordionService.accordionActive.subscribe((value) => {
            this.dxcAccordion.forEach((instance, index) => {
                this.setIsExpanded(instance, value === index);
            });
        });
    }
    setIsExpanded(instance, value) {
        instance.isExpanded = value;
        instance.renderedIsExpanded = value;
        instance.renderedIsExpanded === true
            ? instance._matExpansionPanel.open()
            : instance._matExpansionPanel.close();
    }
    setDisabledAccordion(instance) {
        if (this.disabled) {
            instance.disabled = true;
        }
    }
    getDynamicStyle(inputs) {
        return css `
      ${this.cssUtils.getMargins(inputs.margin)}
      dxc-accordion {
        margin: 0px;
        width: 100%;
        dxc-accordion-group {
          width: 100%;
        }
      }
      dxc-accordion.one,
      dxc-accordion:not(.first):not(.middle):not(.last) {
        .mat-accordion .mat-expansion-panel {
          border-radius: 4px !important;
        }
      }
      dxc-accordion.first {
        .mat-accordion .mat-expansion-panel {
          border-top-right-radius: 4px;
          border-top-left-radius: 4px;
          border-bottom-right-radius: 0px;
          border-bottom-left-radius: 0px;
        }
      }
      dxc-accordion.middle {
        .mat-accordion .mat-expansion-panel {
          border-bottom-right-radius: 0px;
          border-bottom-left-radius: 0px;
          border-top-right-radius: 0px;
          border-top-left-radius: 0px;
        }
      }
      dxc-accordion.last {
        .mat-accordion .mat-expansion-panel {
          border-bottom-right-radius: 4px;
          border-bottom-left-radius: 4px;
          border-top-right-radius: 0px;
          border-top-left-radius: 0px;
        }
      }
    `;
    }
}
DxcAccordionGroupComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-accordion-group",
                template: "<div [class]=\"accordionContent\">\r\n  <ng-content select=\"dxc-accordion\"></ng-content>\r\n</div>\r\n",
                providers: [CssUtils, AccordionService]
            },] }
];
DxcAccordionGroupComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: AccordionService },
    { type: ChangeDetectorRef }
];
DxcAccordionGroupComponent.propDecorators = {
    margin: [{ type: Input }],
    indexActive: [{ type: Input }],
    disabled: [{ type: Input }],
    onActiveChange: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    dxcAccordion: [{ type: ContentChildren, args: [DxcAccordionComponent,] }]
};
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWFjY29yZGlvbkdyb3VwLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvZHhjLWFjY29yZGlvbkdyb3VwL2R4Yy1hY2NvcmRpb25Hcm91cC5jb21wb25lbnQudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFHVCxNQUFNLEVBQ04sWUFBWSxHQUNiLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUNMLEtBQUssRUFDTCxXQUFXLEVBQ1gsZUFBZSxFQUNmLFNBQVMsR0FFVixNQUFNLGVBQWUsQ0FBQztBQUN2QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLHFCQUFxQixFQUFFLE1BQU0sMENBQTBDLENBQUM7QUFDakYsT0FBTyxFQUFFLGdCQUFnQixFQUFFLE1BQU0scUNBQXFDLENBQUM7QUFDdkUsT0FBTyxFQUFFLGlCQUFpQixFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ2xELE9BQU8sRUFDTCxvQkFBb0IsRUFDcEIscUJBQXFCLEdBQ3RCLE1BQU0sdUJBQXVCLENBQUM7QUFPL0IsTUFBTSxPQUFPLDBCQUEwQjtJQXVDckMsWUFDVSxRQUFrQixFQUNsQixnQkFBa0MsRUFDbEMsS0FBd0I7UUFGeEIsYUFBUSxHQUFSLFFBQVEsQ0FBVTtRQUNsQixxQkFBZ0IsR0FBaEIsZ0JBQWdCLENBQWtCO1FBQ2xDLFVBQUssR0FBTCxLQUFLLENBQW1CO1FBbkIxQixjQUFTLEdBQUcsS0FBSyxDQUFDO1FBQ2hCLG1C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bnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIE9uQ2hhbmdlcyxcclxuICBPdXRwdXQsXHJcbiAgRXZlbnRFbWl0dGVyLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7XHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgQ29udGVudENoaWxkcmVuLFxyXG4gIFF1ZXJ5TGlzdCxcclxuICBTaW1wbGVDaGFuZ2VzLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IER4Y0FjY29yZGlvbkNvbXBvbmVudCB9IGZyb20gXCIuLi9keGMtYWNjb3JkaW9uL2R4Yy1hY2NvcmRpb24uY29tcG9uZW50XCI7XHJcbmltcG9ydCB7IEFjY29yZGlvblNlcnZpY2UgfSBmcm9tIFwiLi9zZXJ2aWNlcy9hY2NvcmRpb25TZXJ2aWNlLnNlcnZpY2VcIjtcclxuaW1wb3J0IHsgQ2hhbmdlRGV0ZWN0b3JSZWYgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQge1xyXG4gIGNvZXJjZU51bWJlclByb3BlcnR5LFxyXG4gIGNvZXJjZUJvb2xlYW5Qcm9wZXJ0eSxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY2RrL2NvZXJjaW9uXCI7XHJcblxyXG5AQ29tcG9uZW50KHtcclxuICBzZWxlY3RvcjogXCJkeGMtYWNjb3JkaW9uLWdyb3VwXCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtYWNjb3JkaW9uR3JvdXAuY29tcG9uZW50Lmh0bWxcIixcclxuICBwcm92aWRlcnM6IFtDc3NVdGlscywgQWNjb3JkaW9uU2VydmljZV0sXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNBY2NvcmRpb25Hcm91cENvbXBvbmVudCBpbXBsZW1lbnRzIE9uQ2hhbmdlcywgT25Jbml0IHtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKVxyXG4gIGdldCBpbmRleEFjdGl2ZSgpOiBhbnkge1xyXG4gICAgcmV0dXJuIHRoaXMuX2luZGV4QWN0aXZlO1xyXG4gIH1cclxuICBzZXQgaW5kZXhBY3RpdmUodmFsdWU6IGFueSkge1xyXG4gICAgaWYgKHZhbHVlID09PSB1bmRlZmluZWQgfHwgdmFsdWUgPT09IFwidW5kZWZpbmVkXCIpIHtcclxuICAgICAgdGhpcy5faW5kZXhBY3RpdmUgPSB1bmRlZmluZWQ7XHJcbiAgICB9IGVsc2UgaWYgKHZhbHVlID09PSBudWxsIHx8IHZhbHVlID09PSBcIm51bGxcIikge1xyXG4gICAgICB0aGlzLl9pbmRleEFjdGl2ZSA9IG51bGw7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLl9pbmRleEFjdGl2ZSA9IGNvZXJjZU51bWJlclByb3BlcnR5KHZhbHVlKTtcclxuICAgIH1cclxuICB9XHJcbiAgcHJpdmF0ZSBfaW5kZXhBY3RpdmU7XHJcbiAgQElucHV0KClcclxuICBnZXQgZGlzYWJsZWQoKTogYm9vbGVhbiB7XHJcbiAgICByZXR1cm4gdGhpcy5fZGlzYWJsZWQ7XHJcbiAgfVxyXG4gIHNldCBkaXNhYmxlZCh2YWx1ZTogYm9vbGVhbikge1xyXG4gICAgdGhpcy5fZGlzYWJsZWQgPSBjb2VyY2VCb29sZWFuUHJvcGVydHkodmFsdWUpO1xyXG4gIH1cclxuICBwcml2YXRlIF9kaXNhYmxlZCA9IGZhbHNlO1xyXG4gIEBPdXRwdXQoKSBvbkFjdGl2ZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8YW55PigpO1xyXG5cclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcblxyXG4gIEBDb250ZW50Q2hpbGRyZW4oRHhjQWNjb3JkaW9uQ29tcG9uZW50KVxyXG4gIGR4Y0FjY29yZGlvbjogUXVlcnlMaXN0PER4Y0FjY29yZGlvbkNvbXBvbmVudD47XHJcblxyXG4gIGFjY29yZGlvbkNvbnRlbnQ6IHN0cmluZztcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBpbmRleEFjdGl2ZTogbnVsbCxcclxuICAgIGRpc2FibGVkOiBmYWxzZSxcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGNzc1V0aWxzOiBDc3NVdGlscyxcclxuICAgIHByaXZhdGUgYWNjb3JkaW9uU2VydmljZTogQWNjb3JkaW9uU2VydmljZSxcclxuICAgIHByaXZhdGUgY2RSZWY6IENoYW5nZURldGVjdG9yUmVmXHJcbiAgKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmFjY29yZGlvbkNvbnRlbnQgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZShcclxuICAgICAgdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKClcclxuICAgICl9YDtcclxuICAgIGlmIChcclxuICAgICAgdGhpcy5pbmRleEFjdGl2ZSAhPT0gdW5kZWZpbmVkICYmXHJcbiAgICAgIHRoaXMuYWNjb3JkaW9uU2VydmljZS5hY2NvcmRpb25BY3RpdmUuZ2V0VmFsdWUoKSAhPT0gdGhpcy5pbmRleEFjdGl2ZVxyXG4gICAgKSB7XHJcbiAgICAgIHRoaXMuYWNjb3JkaW9uU2VydmljZS5hY2NvcmRpb25BY3RpdmUubmV4dCh0aGlzLmluZGV4QWN0aXZlKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5hY2NvcmRpb25Db250ZW50ID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUoXHJcbiAgICAgIHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpXHJcbiAgICApfWA7XHJcbiAgfVxyXG5cclxuICBuZ0FmdGVyQ29udGVudEluaXQoKSB7XHJcbiAgICBpZiAodGhpcy5pbmRleEFjdGl2ZSA9PT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgIHRoaXMudW5jb250cm9sbGVkQWNjb3JkaW9uR3JvdXAoKTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuY29udHJvbGxlZEFjY29yZGlvbkdyb3VwKCk7XHJcbiAgICB9XHJcbiAgICB0aGlzLnNldENsYXNzTmFtZXNBY2NvcmRpb25zKCk7XHJcbiAgICB0aGlzLmNkUmVmLmRldGVjdENoYW5nZXMoKTtcclxuICB9XHJcblxyXG4gIHNldENsYXNzTmFtZXNBY2NvcmRpb25zKCkge1xyXG4gICAgdGhpcy5keGNBY2NvcmRpb24uZm9yRWFjaCgoaW5zdGFuY2UsIGluZGV4KSA9PiB7XHJcbiAgICAgIGlmICh0aGlzLmR4Y0FjY29yZGlvbi5sZW5ndGggPT09IDEgJiYgaW5kZXggPT09IDApIHtcclxuICAgICAgICBpbnN0YW5jZS5jbGFzc05hbWUgKz0gXCIgb25lXCI7XHJcbiAgICAgIH0gZWxzZSBpZiAodGhpcy5keGNBY2NvcmRpb24ubGVuZ3RoID4gMSkge1xyXG4gICAgICAgIGlmIChpbmRleCA9PT0gMCkge1xyXG4gICAgICAgICAgaW5zdGFuY2UuY2xhc3NOYW1lICs9IFwiIGZpcnN0XCI7XHJcbiAgICAgICAgfSBlbHNlIGlmIChpbmRleCA9PT0gdGhpcy5keGNBY2NvcmRpb24ubGVuZ3RoIC0gMSkge1xyXG4gICAgICAgICAgaW5zdGFuY2UuY2xhc3NOYW1lICs9IFwiIGxhc3RcIjtcclxuICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgaW5zdGFuY2UuY2xhc3NOYW1lICs9IFwiIG1pZGRsZVwiO1xyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSk7XHJcbiAgfVxyXG5cclxuICB1bmNvbnRyb2xsZWRBY2NvcmRpb25Hcm91cCgpIHtcclxuICAgIHRoaXMuZHhjQWNjb3JkaW9uLmZvckVhY2goKGluc3RhbmNlLCBpbmRleCkgPT4ge1xyXG4gICAgICB0aGlzLnNldERpc2FibGVkQWNjb3JkaW9uKGluc3RhbmNlKTtcclxuICAgICAgaW5zdGFuY2Uub25DbGlja0hhbmRsZXIgPSAoZXZlbnQ6IGFueSkgPT4ge1xyXG4gICAgICAgIGlmICghaW5zdGFuY2UuZGlzYWJsZWQpIHtcclxuICAgICAgICAgIGluc3RhbmNlLnJlbmRlcmVkSXNFeHBhbmRlZCA9ICFpbnN0YW5jZS5yZW5kZXJlZElzRXhwYW5kZWQ7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHRoaXMuYWNjb3JkaW9uU2VydmljZS5hY2NvcmRpb25BY3RpdmUubmV4dChcclxuICAgICAgICAgIGluc3RhbmNlLnJlbmRlcmVkSXNFeHBhbmRlZFxyXG4gICAgICAgICAgICA/IGluZGV4XHJcbiAgICAgICAgICAgIDogdGhpcy5hY2NvcmRpb25TZXJ2aWNlLmFjY29yZGlvbkFjdGl2ZS5nZXRWYWx1ZSgpID09PSBpbmRleCAmJlxyXG4gICAgICAgICAgICAgICAgIWluc3RhbmNlLnJlbmRlcmVkSXNFeHBhbmRlZCAmJlxyXG4gICAgICAgICAgICAgICAgdW5kZWZpbmVkXHJcbiAgICAgICAgKTtcclxuICAgICAgfTtcclxuICAgIH0pO1xyXG4gICAgdGhpcy5hY2NvcmRpb25TZXJ2aWNlLmFjY29yZGlvbkFjdGl2ZS5zdWJzY3JpYmUoKHZhbHVlKSA9PiB7XHJcbiAgICAgIHRoaXMuZHhjQWNjb3JkaW9uLmZvckVhY2goKGluc3RhbmNlLCBpbmRleCkgPT4ge1xyXG4gICAgICAgIGlmICh2YWx1ZSA9PT0gaW5kZXgpIHtcclxuICAgICAgICAgIHRoaXMub25BY3RpdmVDaGFuZ2UuZW1pdChpbmRleCk7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHRoaXMuc2V0SXNFeHBhbmRlZChpbnN0YW5jZSwgdmFsdWUgPT09IGluZGV4KTtcclxuICAgICAgfSk7XHJcbiAgICB9KTtcclxuICB9XHJcblxyXG4gIGNvbnRyb2xsZWRBY2NvcmRpb25Hcm91cCgpIHtcclxuICAgIHRoaXMuYWNjb3JkaW9uU2VydmljZS5hY2NvcmRpb25BY3RpdmUubmV4dCh0aGlzLmluZGV4QWN0aXZlKTtcclxuICAgIHRoaXMuZHhjQWNjb3JkaW9uLmZvckVhY2goKGluc3RhbmNlLCBpbmRleCkgPT4ge1xyXG4gICAgICB0aGlzLnNldERpc2FibGVkQWNjb3JkaW9uKGluc3RhbmNlKTtcclxuICAgICAgaWYgKGluZGV4ID09PSB0aGlzLmFjY29yZGlvblNlcnZpY2UuYWNjb3JkaW9uQWN0aXZlLmdldFZhbHVlKCkpIHtcclxuICAgICAgICB0aGlzLnNldElzRXhwYW5kZWQoaW5zdGFuY2UsIHRydWUpO1xyXG4gICAgICB9XHJcbiAgICAgIGluc3RhbmNlLm9uQ2xpY2tIYW5kbGVyID0gKCRldmVudDogYW55KSA9PiB7XHJcbiAgICAgICAgdGhpcy5vbkFjdGl2ZUNoYW5nZS5lbWl0KGluZGV4KTtcclxuICAgICAgICB0aGlzLnNldElzRXhwYW5kZWQoXHJcbiAgICAgICAgICBpbnN0YW5jZSxcclxuICAgICAgICAgIHRoaXMuYWNjb3JkaW9uU2VydmljZS5hY2NvcmRpb25BY3RpdmUuZ2V0VmFsdWUoKSA9PT0gaW5kZXhcclxuICAgICAgICApO1xyXG4gICAgICB9O1xyXG4gICAgfSk7XHJcbiAgICB0aGlzLmFjY29yZGlvblNlcnZpY2UuYWNjb3JkaW9uQWN0aXZlLnN1YnNjcmliZSgodmFsdWUpID0+IHtcclxuICAgICAgdGhpcy5keGNBY2NvcmRpb24uZm9yRWFjaCgoaW5zdGFuY2UsIGluZGV4KSA9PiB7XHJcbiAgICAgICAgdGhpcy5zZXRJc0V4cGFuZGVkKGluc3RhbmNlLCB2YWx1ZSA9PT0gaW5kZXgpO1xyXG4gICAgICB9KTtcclxuICAgIH0pO1xyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBzZXRJc0V4cGFuZGVkKGluc3RhbmNlOiBEeGNBY2NvcmRpb25Db21wb25lbnQsIHZhbHVlOiBib29sZWFuKSB7XHJcbiAgICBpbnN0YW5jZS5pc0V4cGFuZGVkID0gdmFsdWU7XHJcbiAgICBpbnN0YW5jZS5yZW5kZXJlZElzRXhwYW5kZWQgPSB2YWx1ZTtcclxuICAgIGluc3RhbmNlLnJlbmRlcmVkSXNFeHBhbmRlZCA9PT0gdHJ1ZVxyXG4gICAgICA/IGluc3RhbmNlLl9tYXRFeHBhbnNpb25QYW5lbC5vcGVuKClcclxuICAgICAgOiBpbnN0YW5jZS5fbWF0RXhwYW5zaW9uUGFuZWwuY2xvc2UoKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgc2V0RGlzYWJsZWRBY2NvcmRpb24oaW5zdGFuY2U6IER4Y0FjY29yZGlvbkNvbXBvbmVudCkge1xyXG4gICAgaWYgKHRoaXMuZGlzYWJsZWQpIHtcclxuICAgICAgaW5zdGFuY2UuZGlzYWJsZWQgPSB0cnVlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLmNzc1V0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgIGR4Yy1hY2NvcmRpb24ge1xyXG4gICAgICAgIG1hcmdpbjogMHB4O1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIGR4Yy1hY2NvcmRpb24tZ3JvdXAge1xyXG4gICAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGR4Yy1hY2NvcmRpb24ub25lLFxyXG4gICAgICBkeGMtYWNjb3JkaW9uOm5vdCguZmlyc3QpOm5vdCgubWlkZGxlKTpub3QoLmxhc3QpIHtcclxuICAgICAgICAubWF0LWFjY29yZGlvbiAubWF0LWV4cGFuc2lvbi1wYW5lbCB7XHJcbiAgICAgICAgICBib3JkZXItcmFkaXVzOiA0cHggIWltcG9ydGFudDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgZHhjLWFjY29yZGlvbi5maXJzdCB7XHJcbiAgICAgICAgLm1hdC1hY2NvcmRpb24gLm1hdC1leHBhbnNpb24tcGFuZWwge1xyXG4gICAgICAgICAgYm9yZGVyLXRvcC1yaWdodC1yYWRpdXM6IDRweDtcclxuICAgICAgICAgIGJvcmRlci10b3AtbGVmdC1yYWRpdXM6IDRweDtcclxuICAgICAgICAgIGJvcmRlci1ib3R0b20tcmlnaHQtcmFkaXVzOiAwcHg7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tLWxlZnQtcmFkaXVzOiAwcHg7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICAgIGR4Yy1hY2NvcmRpb24ubWlkZGxlIHtcclxuICAgICAgICAubWF0LWFjY29yZGlvbiAubWF0LWV4cGFuc2lvbi1wYW5lbCB7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tLXJpZ2h0LXJhZGl1czogMHB4O1xyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbS1sZWZ0LXJhZGl1czogMHB4O1xyXG4gICAgICAgICAgYm9yZGVyLXRvcC1yaWdodC1yYWRpdXM6IDBweDtcclxuICAgICAgICAgIGJvcmRlci10b3AtbGVmdC1yYWRpdXM6IDBweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgICAgZHhjLWFjY29yZGlvbi5sYXN0IHtcclxuICAgICAgICAubWF0LWFjY29yZGlvbiAubWF0LWV4cGFuc2lvbi1wYW5lbCB7XHJcbiAgICAgICAgICBib3JkZXItYm90dG9tLXJpZ2h0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgYm9yZGVyLWJvdHRvbS1sZWZ0LXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgYm9yZGVyLXRvcC1yaWdodC1yYWRpdXM6IDBweDtcclxuICAgICAgICAgIGJvcmRlci10b3AtbGVmdC1yYWRpdXM6IDBweDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==