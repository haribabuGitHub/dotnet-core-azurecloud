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
            size: "fitContent"
        });
        this.sizes = {
            small: "120px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "unset"
        };
        this.onChange = new EventEmitter();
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
        this.renderedChecked = this.checked;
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
        this.renderedChecked = this.checked;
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
     * @param {?} $event
     * @return {?}
     */
    onValueChange($event) {
        this.onChange.emit($event.checked);
        if (this.checked === undefined || this.checked === null) {
            this.renderedChecked = $event.checked;
        }
        else {
            this.renderedChecked = $event.checked;
            $event.source.checked = this.renderedChecked;
            $event.source._checked = this.renderedChecked;
            $event.source._inputElement.nativeElement.checked = this.renderedChecked;
        }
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
      .mat-checkbox-indeterminate.mat-accent .mat-checkbox-background,
      .mat-checkbox-checked.mat-accent .mat-checkbox-background{
          background: var(--yellow) !important;
      }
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
                template: "<mat-checkbox\r\n  theme\r\n  [checked]=\"renderedChecked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition :  'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [value]=\"value\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onValueChange($event)\"\r\n  data-testid=\"dxcCheckbox\"\r\n  >\r\n  <span *ngIf=\"label\" class=\"checkboxLabel\">\r\n    <span *ngIf=\"required\" class=\"mat-checkbox-required\" >*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-checkbox>\r\n",
                providers: [CssUtils],
                styles: ["", ":host.light{display:inline-flex}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--darkGrey,#666)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--darkGrey,#666)}:host.light mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:var(--black,#000)}:host.light mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow,#ffed00)}:host.light mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--darkRed,#d0011b);margin-right:1px}:host.light mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-inner-container .mat-checkbox-background svg path.mat-checkbox-checkmark-path{stroke:var(--white,#fff)!important}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--darkGrey,#666);opacity:.5}:host.light mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{opacity:.5}", ":host.dark{display:inline-flex}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-ripple-element{background-color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-frame{border-color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep label.mat-checkbox-layout .mat-checkbox-inner-container .mat-checkbox-background .mat-checkbox-mixedmark{background-color:transparent}:host.dark mat-checkbox ::ng-deep.mat-checkbox-checked .mat-checkbox-frame{border-color:var(--yellow,#ffed00)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label{color:var(--white,#fff)}:host.dark mat-checkbox ::ng-deep .mat-checkbox-label .mat-checkbox-required{color:var(--lightRed,#ff6161);margin-right:1px}:host.dark mat-checkbox.mat-checkbox-disabled{cursor:not-allowed}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-frame{border-color:var(--darkGrey,#666)!important}:host.dark mat-checkbox.mat-checkbox-disabled ::ng-deep .mat-checkbox-label{color:var(--white,#fff);opacity:.7}:host.dark mat-checkbox.mat-checkbox-disabled.mat-checkbox-checked ::ng-deep .mat-checkbox-background{background-color:var(--darkGrey,#666)!important}"]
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
    onChange: [{ type: Output }],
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
    DxcCheckboxComponent.prototype.onChange;
    /** @type {?} */
    DxcCheckboxComponent.prototype.className;
    /** @type {?} */
    DxcCheckboxComponent.prototype.isLight;
    /** @type {?} */
    DxcCheckboxComponent.prototype.isDark;
    /** @type {?} */
    DxcCheckboxComponent.prototype.renderedChecked;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWNoZWNrYm94LmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtY2hlY2tib3gvZHhjLWNoZWNrYm94LmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixXQUFXLEVBRVosTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUM3QyxPQUFPLEVBQUUsR0FBRyxFQUFFLE1BQU0sU0FBUyxDQUFDO0FBQzlCLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQVlwQyxNQUFNLE9BQU8sb0JBQW9COzs7O0lBZ0UvQixZQUFvQixLQUFlO1FBQWYsVUFBSyxHQUFMLEtBQUssQ0FBVTtRQS9DUCxZQUFPLEdBQVksSUFBSSxDQUFDO1FBQ3pCLFdBQU0sR0FBWSxLQUFLLENBQUM7UUFJbkQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsSUFBSTtZQUNYLEtBQUssRUFBRSxPQUFPO1lBQ2QsT0FBTyxFQUFFLEtBQUs7WUFDZCxRQUFRLEVBQUUsS0FBSztZQUNmLGFBQWEsRUFBRSxLQUFLO1lBQ3BCLFFBQVEsRUFBRSxLQUFLO1lBQ2YsS0FBSyxFQUFFLElBQUk7WUFDWCxJQUFJLEVBQUUsSUFBSTtZQUNWLEVBQUUsRUFBRSxJQUFJO1lBQ1IsYUFBYSxFQUFFLFFBQVE7WUFDdkIsTUFBTSxFQUFFLElBQUk7WUFDWixJQUFJLEVBQUUsWUFBWTtTQUNuQixDQUFDLENBQUM7UUFFSCxVQUFLLEdBQUc7WUFDTixLQUFLLEVBQUUsT0FBTztZQUNkLE1BQU0sRUFBRSxPQUFPO1lBQ2YsS0FBSyxFQUFFLE9BQU87WUFDZCxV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O3dCQUVOLFdBQVcsU0FBQyxPQUFPO3NCQUNuQixXQUFXLFNBQUMsYUFBYTtxQkFDekIsV0FBVyxTQUFDLFlBQVk7Ozs7SUFqQnpCLHFDQUF1Qjs7SUFDdkIscUNBQXVCOztJQUN2Qix1Q0FBMEI7O0lBQzFCLDZDQUFnQzs7SUFDaEMsd0NBQW9DOztJQUNwQyx3Q0FBb0M7O0lBQ3BDLHFDQUF1Qjs7SUFDdkIsb0NBQXNCOztJQUN0QixrQ0FBb0I7O0lBQ3BCLDZDQUErQjs7SUFDL0Isc0NBQXFCOztJQUNyQixvQ0FBbUI7O0lBRW5CLHdDQUFzQzs7SUFFdEMseUNBQWdDOztJQUNoQyx1Q0FBb0Q7O0lBQ3BELHNDQUFtRDs7SUFFbkQsK0NBQXlCOztJQUV6Qiw2Q0FhRzs7SUFFSCxxQ0FNRTs7Ozs7SUFxQlUscUNBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25Jbml0LFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRXZlbnRFbWl0dGVyIH0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1jaGVja2JveFwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLWNoZWNrYm94LmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLWNoZWNrYm94LmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWxpZ2h0LWNoZWNrYm94LmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstY2hlY2tib3guY29tcG9uZW50LnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNDaGVja2JveENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQElucHV0KCkgdmFsdWU6IHN0cmluZztcclxuICBASW5wdXQoKSB0aGVtZTogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGNoZWNrZWQ6IGJvb2xlYW47XHJcbiAgQElucHV0KCkgZGlzYWJsZVJpcHBsZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbiB8IHN0cmluZztcclxuICBASW5wdXQoKSByZXF1aXJlZDogYm9vbGVhbiB8IHN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBhbnk7XHJcblxyXG4gIEBPdXRwdXQoKSBvbkNoYW5nZTogRXZlbnRFbWl0dGVyPGFueT47XHJcblxyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzXCIpIGNsYXNzTmFtZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5saWdodFwiKSBpc0xpZ2h0OiBib29sZWFuID0gdHJ1ZTtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzcy5kYXJrXCIpIGlzRGFyazogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICByZW5kZXJlZENoZWNrZWQ6IGJvb2xlYW47XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdmFsdWU6IG51bGwsXHJcbiAgICB0aGVtZTogXCJsaWdodFwiLFxyXG4gICAgY2hlY2tlZDogZmFsc2UsXHJcbiAgICBkaXNhYmxlZDogZmFsc2UsXHJcbiAgICBkaXNhYmxlUmlwcGxlOiBmYWxzZSxcclxuICAgIHJlcXVpcmVkOiBmYWxzZSxcclxuICAgIGxhYmVsOiBudWxsLFxyXG4gICAgbmFtZTogbnVsbCxcclxuICAgIGlkOiBudWxsLFxyXG4gICAgbGFiZWxQb3NpdGlvbjogXCJiZWZvcmVcIixcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICAgIHNpemU6IFwiZml0Q29udGVudFwiXHJcbiAgfSk7XHJcblxyXG4gIHNpemVzID0ge1xyXG4gICAgc21hbGw6IFwiMTIwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMucmVuZGVyZWRDaGVja2VkID0gdGhpcy5jaGVja2VkO1xyXG5cclxuICAgIHRoaXMubGFiZWxQb3NpdGlvbiA9PT0gXCJhZnRlclwiID8gXCJhZnRlclwiIDogXCJiZWZvcmVcIjtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7XHJcbiAgICB0aGlzLm9uQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcigpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLnJlbmRlcmVkQ2hlY2tlZCA9IHRoaXMuY2hlY2tlZDtcclxuXHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gICAgaWYgKHRoaXMucmVxdWlyZWQgPT09IFwiXCIpIHtcclxuICAgICAgdGhpcy5yZXF1aXJlZCA9IHRydWU7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMucmVxdWlyZWQgPT09IFwiZmFsc2VcIikge1xyXG4gICAgICB0aGlzLnJlcXVpcmVkID0gZmFsc2U7XHJcbiAgICB9IGVsc2UgaWYgKHRoaXMucmVxdWlyZWQgPT09IFwidHJ1ZVwiKSB7XHJcbiAgICAgIHRoaXMucmVxdWlyZWQgPSB0cnVlO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLmRpc2FibGVkID09PSBcIlwiIHx8IHRoaXMuZGlzYWJsZWQgPT09IHRydWUpIHtcclxuICAgICAgdGhpcy5yZXF1aXJlZCA9IGZhbHNlO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgb25WYWx1ZUNoYW5nZSgkZXZlbnQ6IGFueSkge1xyXG4gICAgdGhpcy5vbkNoYW5nZS5lbWl0KCRldmVudC5jaGVja2VkKTtcclxuXHJcbiAgICBpZiAodGhpcy5jaGVja2VkID09PSB1bmRlZmluZWQgfHwgdGhpcy5jaGVja2VkID09PSBudWxsKSB7XHJcbiAgICAgIHRoaXMucmVuZGVyZWRDaGVja2VkID0gJGV2ZW50LmNoZWNrZWQ7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLnJlbmRlcmVkQ2hlY2tlZCA9ICRldmVudC5jaGVja2VkO1xyXG4gICAgICAkZXZlbnQuc291cmNlLmNoZWNrZWQgPSB0aGlzLnJlbmRlcmVkQ2hlY2tlZDtcclxuICAgICAgJGV2ZW50LnNvdXJjZS5fY2hlY2tlZCA9IHRoaXMucmVuZGVyZWRDaGVja2VkO1xyXG4gICAgICAkZXZlbnQuc291cmNlLl9pbnB1dEVsZW1lbnQubmF0aXZlRWxlbWVudC5jaGVja2VkID0gdGhpcy5yZW5kZXJlZENoZWNrZWQ7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBjYWxjdWxhdGVXaWR0aChtYXJnaW4sIHNpemUpIHtcclxuICAgIGlmIChzaXplID09PSBcImZpbGxQYXJlbnRcIikge1xyXG4gICAgICByZXR1cm4gY3NzYFxyXG4gICAgICAgIHdpZHRoOiAke3RoaXMuc2l6ZXNbc2l6ZV19O1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tzaXplXX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgc2V0VGV4dEFsaWduKGxhYmVsUG9zaXRpb24pIHtcclxuICAgIGlmIChsYWJlbFBvc2l0aW9uID09PSBcImJlZm9yZVwiKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgdGV4dC1hbGlnbjogZW5kO1xyXG4gICAgICBgO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgZ2V0RHluYW1pY1N0eWxlKGlucHV0cykge1xyXG4gICAgcmV0dXJuIGNzc2BcclxuICAgICAgJHt0aGlzLnV0aWxzLmdldE1hcmdpbnMoaW5wdXRzLm1hcmdpbil9XHJcbiAgICAgICR7dGhpcy5jYWxjdWxhdGVXaWR0aChcclxuICAgICAgaW5wdXRzLm1hcmdpbixcclxuICAgICAgaW5wdXRzLnNpemVcclxuICAgICl9XHJcbiAgICAgIGRpc3BsYXk6IGlubGluZS1mbGV4O1xyXG4gICAgICAubWF0LWNoZWNrYm94LWluZGV0ZXJtaW5hdGUubWF0LWFjY2VudCAubWF0LWNoZWNrYm94LWJhY2tncm91bmQsXHJcbiAgICAgIC5tYXQtY2hlY2tib3gtY2hlY2tlZC5tYXQtYWNjZW50IC5tYXQtY2hlY2tib3gtYmFja2dyb3VuZHtcclxuICAgICAgICAgIGJhY2tncm91bmQ6IHZhcigtLXllbGxvdykgIWltcG9ydGFudDtcclxuICAgICAgfVxyXG4gICAgICBtYXQtY2hlY2tib3gge1xyXG4gICAgICAgIHdpZHRoOiAxMDAlO1xyXG4gICAgICAgIGxhYmVsLm1hdC1jaGVja2JveC1sYXlvdXQge1xyXG4gICAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyO1xyXG4gICAgICAgICAgd2lkdGg6IDEwMCU7XHJcbiAgICAgICAgICB3aGl0ZS1zcGFjZTogbm9ybWFsO1xyXG5cclxuICAgICAgICAgIHNwYW4ubWF0LWNoZWNrYm94LWxhYmVsIHtcclxuICAgICAgICAgICAgd2lkdGg6IGNhbGMoMTAwJSAtIDUwcHgpO1xyXG4gICAgICAgICAgICB3b3JkLWJyZWFrOiBicmVhay13b3JkO1xyXG4gICAgICAgICAgICAke3RoaXMuc2V0VGV4dEFsaWduKGlucHV0cy5sYWJlbFBvc2l0aW9uKX1cclxuICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAubWF0LWNoZWNrYm94LWlubmVyLWNvbnRhaW5lciB7XHJcbiAgICAgICAgICAgIG1hcmdpbjogMTBweCAxNXB4O1xyXG4gICAgICAgICAgICB3aWR0aDogMjBweDtcclxuICAgICAgICAgICAgaGVpZ2h0OiAyMHB4O1xyXG5cclxuICAgICAgICAgICAgLm1hdC1jaGVja2JveC1iYWNrZ3JvdW5kLFxyXG4gICAgICAgICAgICAubWF0LWNoZWNrYm94LWZyYW1lIHtcclxuICAgICAgICAgICAgICBib3JkZXItcmFkaXVzOiA0cHg7XHJcbiAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIC5tYXQtY2hlY2tib3gtYmFja2dyb3VuZCB7XHJcbiAgICAgICAgICAgICAgc3ZnIHBhdGgge1xyXG4gICAgICAgICAgICAgICAgc3Ryb2tlOiBibGFjayAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgICAgICAgc3Ryb2tlLXdpZHRoOiAzcHg7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAmLm1hdC1jaGVja2JveC1kaXNhYmxlZCB7XHJcbiAgICAgICAgICBjdXJzb3I6IG5vdC1hbGxvd2VkO1xyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgLm1hdC1jaGVja2JveC1yaXBwbGUge1xyXG4gICAgICAgICAgbGVmdDogY2FsYyg1MCUgLSAyMy4zcHgpO1xyXG4gICAgICAgICAgdG9wOiBjYWxjKDUwJSAtIDIzLjNweCk7XHJcbiAgICAgICAgICBoZWlnaHQ6IDQ2LjZweDtcclxuICAgICAgICAgIHdpZHRoOiA0Ni42cHg7XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICAubWF0LXJpcHBsZS1lbGVtZW50Om5vdCgubWF0LWNoZWNrYm94LXBlcnNpc3RlbnQtcmlwcGxlKSB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDQ2LjZweCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgd2lkdGg6IDQ2LjZweCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgbGVmdDogMHB4ICFpbXBvcnRhbnQ7XHJcbiAgICAgICAgICB0b3A6IDBweCAhaW1wb3J0YW50O1xyXG4gICAgICAgICAgb3BhY2l0eTogMC4yNTtcclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIC5tYXQtY2hlY2tib3gtaW5uZXItY29udGFpbmVyOmZvY3VzIC5tYXQtY2hlY2tib3gtcGVyc2lzdGVudC1yaXBwbGUge1xyXG4gICAgICAgICAgb3BhY2l0eTogMC4xNTtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==