/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-checkbox/dxc-checkbox.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, HostBinding } from "@angular/core";
import { EventEmitter } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export class DxcCheckboxComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            value: null,
            theme: "light",
            checked: false,
            disabled: false,
            disableRipple: false,
            required: false,
            label: null,
            name: null,
            id: null,
            labelPosition: "before",
            margin: null,
            size: "medium"
        });
        this.sizes = {
            small: "120px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
        this.checkedChange = new EventEmitter();
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        this.labelPosition === "after" ? "after" : "before";
        /** @type {?} */
        const inputs = Object.keys(changes).reduce((/**
         * @param {?} result
         * @param {?} item
         * @return {?}
         */
        (result, item) => {
            result[item] = changes[item].currentValue;
            return result;
        }), {});
        this.defaultInputs.next(Object.assign({}, this.defaultInputs.getValue(), inputs));
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.required === "") {
            this.required = true;
        }
        else if (this.required === "false") {
            this.required = false;
        }
        else if (this.required === "true") {
            this.required = true;
        }
        if (this.disabled === "" || this.disabled === true) {
            this.required = false;
        }
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onValueChange(event) {
        this.checkedChange.emit(event.checked);
    }
    /**
     * @param {?} margin
     * @param {?} size
     * @return {?}
     */
    calculateWidth(margin, size) {
        if (size === "fillParent") {
            return css `
        width: ${this.sizes[size]};
      `;
        }
        return css `
      width: ${this.sizes[size]};
    `;
    }
    /**
     * @param {?} labelPosition
     * @return {?}
     */
    setTextAlign(labelPosition) {
        if (labelPosition === "before") {
            return css `
        text-align: end;
      `;
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      ${this.calculateWidth(inputs.margin, inputs.size)}
      display: inline-flex;
      mat-checkbox {
        width: 100%;
        label.mat-checkbox-layout {
          display: inline-flex;
          align-items: center;
          width: 100%;
          white-space: normal;

          span.mat-checkbox-label {
            width: calc(100% - 50px);
            word-break: break-word;
            ${this.setTextAlign(inputs.labelPosition)}
          }

          .mat-checkbox-inner-container {
            margin: 10px 15px;
            width: 20px;
            height: 20px;

            .mat-checkbox-background,
            .mat-checkbox-frame {
              border-radius: 4px;
            }

            .mat-checkbox-background {
              svg path {
                stroke: black !important;
                stroke-width: 3px;
              }
            }
          }
        }

        &.mat-checkbox-disabled {
          cursor: not-allowed;
        }

        .mat-checkbox-ripple {
          left: calc(50% - 23.3px);
          top: calc(50% - 23.3px);
          height: 46.6px;
          width: 46.6px;
        }

        .mat-ripple-element:not(.mat-checkbox-persistent-ripple) {
          height: 46.6px !important;
          width: 46.6px !important;
          left: 0px !important;
          top: 0px !important;
          opacity: 0.25;
        }

        .mat-checkbox-inner-container:focus .mat-checkbox-persistent-ripple {
          opacity: 0.15;
        }
      }
    `;
    }
}
DxcCheckboxComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-checkbox",
                template: "<mat-checkbox\r\n  [checked]=\"checked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [value]=\"value\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onValueChange($event)\"\r\n  theme\r\n  >\r\n  <span *ngIf=\"label\" class=\"checkboxLabel\">\r\n    <span *ngIf=\"required\" class=\"mat-checkbox-required\" >*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-checkbox>\r\n",
                providers: [CssUtils],
                styles: ["", ":host.light{display:-webkit-inline-box;display:inline-flex}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--darkGrey)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--darkGrey)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:var(--black)}:host.light mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow)}:host.light mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--darkRed);margin-right:1px}:host.light mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-inner-container .mat-checkbox-background svg path.mat-checkbox-checkmark-path{stroke:var(--white)!important}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--darkGrey);opacity:.5}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{opacity:.5}", ":host.dark{display:-webkit-inline-box;display:inline-flex}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--white)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--white)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:transparent}:host.dark mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label{color:var(--white)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--lightRed);margin-right:1px}:host.dark mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{border-color:var(--darkGrey)!important}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--white);opacity:.7}:host.dark mat-checkbox.mat-checkbox-disabled.mat-checkbox-checked ::ng-deep .mat-checkbox-background{background-color:var(--darkGrey)!important}"]
            }] }
];
/** @nocollapse */
DxcCheckboxComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcCheckboxComponent.propDecorators = {
    value: [{ type: Input }],
    theme: [{ type: Input }],
    checked: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    label: [{ type: Input }],
    name: [{ type: Input }],
    id: [{ type: Input }],
    labelPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    checkedChange: [{ type: Output }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }]
};
if (false) {
    /** @type {?} */
    DxcCheckboxComponent.prototype.value;
    /** @type {?} */
    DxcCheckboxComponent.prototype.theme;
    /** @type {?} */
    DxcCheckboxComponent.prototype.checked;
    /** @type {?} */
    DxcCheckboxComponent.prototype.disableRipple;
    /** @type {?} */
    DxcCheckboxComponent.prototype.disabled;
    /** @type {?} */
    DxcCheckboxComponent.prototype.required;
    /** @type {?} */
    DxcCheckboxComponent.prototype.label;
    /** @type {?} */
    DxcCheckboxComponent.prototype.name;
    /** @type {?} */
    DxcCheckboxComponent.prototype.id;
    /** @type {?} */
    DxcCheckboxComponent.prototype.labelPosition;
    /** @type {?} */
    DxcCheckboxComponent.prototype.margin;
    /** @type {?} */
    DxcCheckboxComponent.prototype.size;
    /** @type {?} */
    DxcCheckboxComponent.prototype.checkedChange;
    /** @type {?} */
    DxcCheckboxComponent.prototype.className;
    /** @type {?} */
    DxcCheckboxComponent.prototype.isLight;
    /** @type {?} */
    DxcCheckboxComponent.prototype.isDark;
    /** @type {?} */
    DxcCheckboxComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcCheckboxComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcCheckboxComponent.prototype.utils;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNoZWNrYm94LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtY2hlY2tib3gvZHhjLWNoZWNrYm94LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixXQUFXLEVBRVosTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUM3QyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQVlwQyxNQUFNLE9BQU8sb0JBQW9COzs7O0lBMkQvQixZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQTNDUCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFFbkQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsSUFBSTtZQUNYLEtBQUssRUFBRSxPQUFPO1lBQ2QsT0FBTyxFQUFFLEtBQUs7WUFDZCxRQUFRLEVBQUUsS0FBSztZQUNmLGFBQWEsRUFBRSxLQUFLO1lBQ3BCLFFBQVEsRUFBRSxLQUFLO1lBQ2YsS0FBSyxFQUFFLElBQUk7WUFDWCxJQUFJLEVBQUUsSUFBSTtZQUNWLEVBQUUsRUFBRSxJQUFJO1lBQ1IsYUFBYSxFQUFFLFFBQVE7WUFDdkIsTUFBTSxFQUFFLElBQUk7WUFDWixJQUFJLEVBQUUsUUFBUTtTQUNmLENBQUMsQ0FBQztRQUVILFVBQUssR0FBRztZQUNOLEtBQUssRUFBRSxPQUFPO1lBQ2QsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVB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QyxJQUFJLENBQUMsY0FBYyxDQUNuQixNQUFNLENBQUMsTUFBTSxFQUNiLE1BQU0sQ0FBQyxJQUFJLENBQ1o7Ozs7Ozs7Ozs7Ozs7Y0FhTyxJQUFJLENBQUMsWUFBWSxDQUFDLE1BQU0sQ0FBQyxhQUFhLENBQUM7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7Ozs7OztLQTZDaEQsQ0FBQztJQUNKLENBQUM7OztZQWhMRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLGNBQWM7Z0JBQ3hCLGloQkFBNEM7Z0JBTTVDLFNBQVMsRUFBRSxDQUFDLFFBQVEsQ0FBQzs7YUFDdEI7Ozs7WUFYUSxRQUFROzs7b0JBYWQsS0FBSztvQkFDTCxLQUFLO3NCQUNMLEtBQUs7NEJBQ0wsS0FBSzt1QkFDTCxLQUFLO3VCQUNMLEtBQUs7b0JBQ0wsS0FBSzttQkFDTCxLQUFLO2lCQUNMLEtBQUs7NEJBQ0wsS0FBSztxQkFDTCxLQUFLO21CQUNMLEtBQUs7NEJBQ0wsTUFBTTt3QkFFTixXQUFXLFNBQUMsT0FBTztzQkFDbkIsV0FBVyxTQUFDLGFBQWE7cUJBQ3pCLFdBQVcsU0FBQyxZQUFZOzs7O0lBaEJ6QixxQ0FBdUI7O0lBQ3ZCLHFDQUF1Qjs7SUFDdkIsdUNBQTBCOztJQUMxQiw2Q0FBZ0M7O0lBQ2hDLHdDQUFvQzs7SUFDcEMsd0NBQW9DOztJQUNwQyxxQ0FBdUI7O0lBQ3ZCLG9DQUFzQjs7SUFDdEIsa0NBQW9COztJQUNwQiw2Q0FBK0I7O0lBQy9CLHNDQUFxQjs7SUFDckIsb0NBQW1COztJQUNuQiw2Q0FBMkM7O0lBRTNDLHlDQUFnQzs7SUFDaEMsdUNBQW9EOztJQUNwRCxzQ0FBbUQ7O0lBRW5ELDZDQWFHOztJQUVILHFDQU1FOzs7OztJQW1CVSxxQ0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgT3V0cHV0LFxyXG4gIEhvc3RCaW5kaW5nLFxyXG4gIFNpbXBsZUNoYW5nZXNcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBFdmVudEVtaXR0ZXIgfSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5pbXBvcnQgeyBjc3MgfSBmcm9tIFwiZW1vdGlvblwiO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tIFwicnhqc1wiO1xyXG5pbXBvcnQgeyBDc3NVdGlscyB9IGZyb20gXCIuLi91dGlsc1wiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWNoZWNrYm94XCIsXHJcbiAgdGVtcGxhdGVVcmw6IFwiLi9keGMtY2hlY2tib3guY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtY2hlY2tib3guY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtbGlnaHQtY2hlY2tib3guY29tcG9uZW50LnNjc3NcIixcclxuICAgIFwiLi9keGMtZGFyay1jaGVja2JveC5jb21wb25lbnQuc2Nzc1wiXHJcbiAgXSxcclxuICBwcm92aWRlcnM6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0NoZWNrYm94Q29tcG9uZW50IGltcGxlbWVudHMgT25Jbml0IHtcclxuICBASW5wdXQoKSB2YWx1ZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgY2hlY2tlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlUmlwcGxlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIGRpc2FibGVkOiBib29sZWFuIHwgc3RyaW5nO1xyXG4gIEBJbnB1dCgpIHJlcXVpcmVkOiBib29sZWFuIHwgc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbmFtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGlkOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgbGFiZWxQb3NpdGlvbjogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG1hcmdpbjogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IGFueTtcclxuICBAT3V0cHV0KCkgY2hlY2tlZENoYW5nZTogRXZlbnRFbWl0dGVyPGFueT47XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGNoZWNrZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBpZDogbnVsbCxcclxuICAgIGxhYmVsUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcIm1lZGl1bVwiXHJcbiAgfSk7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiMTIwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMubGFiZWxQb3NpdGlvbiA9PT0gXCJhZnRlclwiID8gXCJhZnRlclwiIDogXCJiZWZvcmVcIjtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7XHJcbiAgICB0aGlzLmNoZWNrZWRDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgICBpZiAodGhpcy5yZXF1aXJlZCA9PT0gXCJcIikge1xyXG4gICAgICB0aGlzLnJlcXVpcmVkID0gdHJ1ZTtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5yZXF1aXJlZCA9PT0gXCJmYWxzZVwiKSB7XHJcbiAgICAgIHRoaXMucmVxdWlyZWQgPSBmYWxzZTtcclxuICAgIH0gZWxzZSBpZiAodGhpcy5yZXF1aXJlZCA9PT0gXCJ0cnVlXCIpIHtcclxuICAgICAgdGhpcy5yZXF1aXJlZCA9IHRydWU7XHJcbiAgICB9XHJcblxyXG4gICAgaWYgKHRoaXMuZGlzYWJsZWQgPT09IFwiXCIgfHwgdGhpcy5kaXNhYmxlZCA9PT0gdHJ1ZSkge1xyXG4gICAgICB0aGlzLnJlcXVpcmVkID0gZmFsc2U7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBvblZhbHVlQ2hhbmdlKGV2ZW50OiBhbnkpIHtcclxuICAgIHRoaXMuY2hlY2tlZENoYW5nZS5lbWl0KGV2ZW50LmNoZWNrZWQpO1xyXG4gIH1cclxuXHJcbiAgY2FsY3VsYXRlV2lkdGgobWFyZ2luLCBzaXplKSB7XHJcbiAgICBpZiAoc2l6ZSA9PT0gXCJmaWxsUGFyZW50XCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB3aWR0aDogJHt0aGlzLnNpemVzW3NpemVdfTtcclxuICAgICAgYDtcclxuICAgIH1cclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbc2l6ZV19O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIHNldFRleHRBbGlnbihsYWJlbFBvc2l0aW9uKXtcclxuICAgIGlmKGxhYmVsUG9zaXRpb249PT1cImJlZm9yZVwiKSB7XHJcbiAgICAgIHJldHVybiBjc3MgYFxyXG4gICAgICAgIHRleHQtYWxpZ246IGVuZDtcclxuICAgICAgYDtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoXHJcbiAgICAgICAgaW5wdXRzLm1hcmdpbixcclxuICAgICAgICBpbnB1dHMuc2l6ZVxyXG4gICAgICApfVxyXG4gICAgICBkaXNwbGF5OiBpbmxpbmUtZmxleDtcclxuICAgICAgbWF0LWNoZWNrYm94IHtcclxuICAgICAgICB3aWR0aDogMTAwJTtcclxuICAgICAgICBsYWJlbC5tYXQtY2hlY2tib3gtbGF5b3V0IHtcclxuICAgICAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcclxuICAgICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgICAgd2hpdGUtc3BhY2U6IG5vcm1hbDtcclxuXHJcbiAgICAgICAgICBzcGFuLm1hdC1jaGVja2JveC1sYWJlbCB7XHJcbiAgICAgICAgICAgIHdpZHRoOiBjYWxjKDEwMCUgLSA1MHB4KTtcclxuICAgICAgICAgICAgd29yZC1icmVhazogYnJlYWstd29yZDtcclxuICAgICAgICAgICAgJHt0aGlzLnNldFRleHRBbGlnbihpbnB1dHMubGFiZWxQb3NpdGlvbil9XHJcbiAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgLm1hdC1jaGVja2JveC1pbm5lci1jb250YWluZXIge1xyXG4gICAgICAgICAgICBtYXJnaW46IDEwcHggMTVweDtcclxuICAgICAgICAgICAgd2lkdGg6IDIwcHg7XHJcbiAgICAgICAgICAgIGhlaWdodDogMjBweDtcclxuXHJcbiAgICAgICAgICAgIC5tYXQtY2hlY2tib3gtYmFja2dyb3VuZCxcclxuICAgICAgICAgICAgLm1hdC1jaGVja2JveC1mcmFtZSB7XHJcbiAgICAgICAgICAgICAgYm9yZGVyLXJhZGl1czogNHB4O1xyXG4gICAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgICAubWF0LWNoZWNrYm94LWJhY2tncm91bmQge1xyXG4gICAgICAgICAgICAgIHN2ZyBwYXRoIHtcclxuICAgICAgICAgICAgICAgIHN0cm9rZTogYmxhY2sgIWltcG9ydGFudDtcclxuICAgICAgICAgICAgICAgIHN0cm9rZS13aWR0aDogM3B4O1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgJi5tYXQtY2hlY2tib3gtZGlzYWJsZWQge1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5tYXQtY2hlY2tib3gtcmlwcGxlIHtcclxuICAgICAgICAgIGxlZnQ6IGNhbGMoNTAlIC0gMjMuM3B4KTtcclxuICAgICAgICAgIHRvcDogY2FsYyg1MCUgLSAyMy4zcHgpO1xyXG4gICAgICAgICAgaGVpZ2h0OiA0Ni42cHg7XHJcbiAgICAgICAgICB3aWR0aDogNDYuNnB4O1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1yaXBwbGUtZWxlbWVudDpub3QoLm1hdC1jaGVja2JveC1wZXJzaXN0ZW50LXJpcHBsZSkge1xyXG4gICAgICAgICAgaGVpZ2h0OiA0Ni42cHggIWltcG9ydGFudDtcclxuICAgICAgICAgIHdpZHRoOiA0Ni42cHggIWltcG9ydGFudDtcclxuICAgICAgICAgIGxlZnQ6IDBweCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgdG9wOiAwcHggIWltcG9ydGFudDtcclxuICAgICAgICAgIG9wYWNpdHk6IDAuMjU7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAubWF0LWNoZWNrYm94LWlubmVyLWNvbnRhaW5lcjpmb2N1cyAubWF0LWNoZWNrYm94LXBlcnNpc3RlbnQtcmlwcGxlIHtcclxuICAgICAgICAgIG9wYWNpdHk6IDAuMTU7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICBgO1xyXG4gIH1cclxufVxyXG4iXX0=