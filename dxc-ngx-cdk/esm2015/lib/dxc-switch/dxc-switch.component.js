/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-switch/dxc-switch.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, Output, HostBinding } from "@angular/core";
import { EventEmitter, Inject } from '@angular/core';
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { ThemeService } from "../theme/theme.service";
export class DxcSwitchComponent {
    /**
     * @param {?} utils
     * @param {?} themeService
     */
    constructor(utils, themeService) {
        this.utils = utils;
        this.themeService = themeService;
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
            small: "60px",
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
    }
    /**
     * @param {?} event
     * @return {?}
     */
    onChange(event) {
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
     * @return {?}
     */
    setBarColor() {
        /** @type {?} */
        const color = this.themeService.getActiveTheme().properties["--darkGrey"] + "66";
        return css `
      background-color: ${color};
    `;
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      ${this.utils.calculateWidth(this.sizes, inputs)}
      display: inline-flex;
      mat-slide-toggle {
        margin-top: 5px;
        margin-bottom: 5px;
        display: inline-flex;
        height: auto;

        div.mat-slide-toggle-thumb {
          height: 24px;
          width: 24px;
          position: absolute;
          top: -3px;
          right: -2px;
        }
        div.mat-slide-toggle-bar {
          height: 12px;
          margin: 15px;
          ${this.setBarColor()}
        }
        span.mat-slide-toggle-content {
          white-space: normal;
          ${this.setTextAlign(inputs.labelPosition)}
        }
      }

      .mat-slide-toggle.mat-disabled {
        .mat-slide-toggle-label {
          cursor: not-allowed;
        }
        .mat-slide-toggle-thumb {
          cursor: not-allowed;
        }
      }
    `;
    }
}
DxcSwitchComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-switch",
                template: "<mat-slide-toggle\r\n  theme\r\n  [checked]=\"checked\"\r\n  [labelPosition]=\"labelPosition ? labelPosition : 'before'\"\r\n  [disableRipple]=\"disableRipple\"\r\n  [disabled]=\"disabled\"\r\n  [required]=\"required\"\r\n  [name]=\"name\"\r\n  [id]=\"id\"\r\n  (change)=\"onChange($event)\"\r\n>\r\n  <span\r\n    *ngIf=\"label\"\r\n    [ngClass]=\"labelPosition === 'after' ? 'label-after' : 'label-before'\"\r\n  >\r\n    <span *ngIf=\"required\" class=\"mat-slide-toggle-required\">*</span>\r\n    <span>{{ label }}</span>\r\n  </span>\r\n</mat-slide-toggle>\r\n",
                providers: [CssUtils],
                styles: [":host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white)}:host.light mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--darkRed)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--darkGrey)}:host.light mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--darkGrey);opacity:.25}:host.light mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-thumb{background-color:var(--black)}:host.light mat-slide-toggle.mat-checked ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey)}:host.light mat-slide-toggle.mat-checked.mat-disabled ::ng-deep .mat-slide-toggle-thumb{background-color:var(--darkGrey)}:host.light mat-slide-toggle.mat-disabled ::ng-deep .mat-slide-toggle-bar{background-color:var(--lightGrey)}", ":host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-thumb{background-color:var(--white);opacity:1}:host.dark mat-slide-toggle ::ng-deep span.mat-slide-toggle-required{color:var(--lightRed)}:host.dark mat-slide-toggle ::ng-deep span:not(.mat-slide-toggle-content):not(.mat-slide-toggle-required){color:var(--white);opacity:1}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--yellow)}:host.dark mat-slide-toggle ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--yellow);opacity:.25}:host.dark mat-slide-toggle ::ng-deep .mat-slide-toggle-ripple{top:calc(50% - 21px)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-thumb{background-color:var(--yellow)}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey);opacity:1}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element:not(.mat-slide-toggle-persistent-ripple){background-color:var(--white);opacity:.25}:host.dark mat-slide-toggle.mat-checked:not(.mat-disabled) ::ng-deep .mat-ripple-element.mat-slide-toggle-persistent-ripple{background-color:var(--white)}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep{opacity:.7}:host.dark .mat-slide-toggle.mat-disabled:not(.mat-slide-toggle-content) ::ng-deep .mat-slide-toggle-bar{background-color:var(--darkGrey);opacity:1}"]
            }] }
];
/** @nocollapse */
DxcSwitchComponent.ctorParameters = () => [
    { type: CssUtils },
    { type: ThemeService, decorators: [{ type: Inject, args: ['ThemeService',] }] }
];
DxcSwitchComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }],
    checked: [{ type: Input }],
    value: [{ type: Input }],
    theme: [{ type: Input }],
    disableRipple: [{ type: Input }],
    disabled: [{ type: Input }],
    required: [{ type: Input }],
    label: [{ type: Input }],
    name: [{ type: Input }],
    id: [{ type: Input }],
    labelPosition: [{ type: Input }],
    margin: [{ type: Input }],
    size: [{ type: Input }],
    checkedChange: [{ type: Output }]
};
if (false) {
    /** @type {?} */
    DxcSwitchComponent.prototype.className;
    /** @type {?} */
    DxcSwitchComponent.prototype.isLight;
    /** @type {?} */
    DxcSwitchComponent.prototype.isDark;
    /** @type {?} */
    DxcSwitchComponent.prototype.checked;
    /** @type {?} */
    DxcSwitchComponent.prototype.value;
    /** @type {?} */
    DxcSwitchComponent.prototype.theme;
    /** @type {?} */
    DxcSwitchComponent.prototype.disableRipple;
    /** @type {?} */
    DxcSwitchComponent.prototype.disabled;
    /** @type {?} */
    DxcSwitchComponent.prototype.required;
    /** @type {?} */
    DxcSwitchComponent.prototype.label;
    /** @type {?} */
    DxcSwitchComponent.prototype.name;
    /** @type {?} */
    DxcSwitchComponent.prototype.id;
    /** @type {?} */
    DxcSwitchComponent.prototype.labelPosition;
    /** @type {?} */
    DxcSwitchComponent.prototype.margin;
    /** @type {?} */
    DxcSwitchComponent.prototype.size;
    /** @type {?} */
    DxcSwitchComponent.prototype.checkedChange;
    /** @type {?} */
    DxcSwitchComponent.prototype.defaultInputs;
    /** @type {?} */
    DxcSwitchComponent.prototype.sizes;
    /**
     * @type {?}
     * @private
     */
    DxcSwitchComponent.prototype.utils;
    /**
     * @type {?}
     * @private
     */
    DxcSwitchComponent.prototype.themeService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXN3aXRjaC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9AZGlhYXMvZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLXN3aXRjaC9keGMtc3dpdGNoLmNvbXBvbmVudC50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFDTCxTQUFTLEVBRVQsS0FBSyxFQUNMLE1BQU0sRUFDTixXQUFXLEVBRVosTUFBTSxlQUFlLENBQUM7QUFDdkIsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDckQsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxRQUFRLEVBQUUsTUFBTSxVQUFVLENBQUM7QUFDcEMsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLHdCQUF3QixDQUFDO0FBV3RELE1BQU0sT0FBTyxrQkFBa0I7Ozs7O0lBK0Q3QixZQUFvQixLQUFlLEVBQWtDLFlBQTBCO1FBQTNFLFVBQUssR0FBTCxLQUFLLENBQVU7UUFBa0MsaUJBQVksR0FBWixZQUFZLENBQWM7UUE3RG5FLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQWdCbkQsa0JBQWEsR0FBRyxJQUFJLGVBQWUsQ0FBTTtZQUN2QyxLQUFLLEVBQUUsSUFBSTtZQUNYLEtBQUssRUFBRSxPQUFPO1lBQ2QsT0FBTyxFQUFFLEtBQUs7WUFDZCxRQUFRLEVBQUUsS0FBSztZQUNmLGFBQWEsRUFBRSxLQUFLO1lBQ3BCLFFBQVEsRUFBRSxLQUFLO1lBQ2YsS0FBSyxFQUFFLElBQUk7WUFDWCxJQUFJLEVBQUUsSUFBSTtZQUNWLEVBQUUsRUFBRSxJQUFJO1lBQ1IsYUFBYSxFQUFFLFFBQVE7WUFDdkIsTUFBTSxFQUFFLElBQUk7WUFDWixJQUFJLEVBQUUsWUFBWTtTQUNuQixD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Q0FBQyxZQUFZLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQzs7Ozs7Ozs7Ozs7O0tBWTlDLENBQUM7SUFDSixDQUFDOzs7WUFoSkYsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxZQUFZO2dCQUN0Qixra0JBQTBDO2dCQUsxQyxTQUFTLEVBQUUsQ0FBQyxRQUFRLENBQUM7O2FBQ3RCOzs7O1lBWFEsUUFBUTtZQUNSLFlBQVksdUJBMEVtQixNQUFNLFNBQUMsY0FBYzs7O3dCQTlEMUQsV0FBVyxTQUFDLE9BQU87c0JBQ25CLFdBQVcsU0FBQyxhQUFhO3FCQUN6QixXQUFXLFNBQUMsWUFBWTtzQkFFeEIsS0FBSztvQkFDTCxLQUFLO29CQUNMLEtBQUs7NEJBQ0wsS0FBSzt1QkFDTCxLQUFLO3VCQUNMLEtBQUs7b0JBQ0wsS0FBSzttQkFDTCxLQUFLO2lCQUNMLEtBQUs7NEJBQ0wsS0FBSztxQkFDTCxLQUFLO21CQUNMLEtBQUs7NEJBQ0wsTUFBTTs7OztJQWhCUCx1Q0FBZ0M7O0lBQ2hDLHFDQUFvRDs7SUFDcEQsb0NBQW1EOztJQUVuRCxxQ0FBMEI7O0lBQzFCLG1DQUFvQjs7SUFDcEIsbUNBQXVCOztJQUN2QiwyQ0FBZ0M7O0lBQ2hDLHNDQUFvQzs7SUFDcEMsc0NBQW9DOztJQUNwQyxtQ0FBdUI7O0lBQ3ZCLGtDQUFzQjs7SUFDdEIsZ0NBQW9COztJQUNwQiwyQ0FBK0I7O0lBQy9CLG9DQUFxQjs7SUFDckIsa0NBQW1COztJQUNuQiwyQ0FBMkM7O0lBRTNDLDJDQWFHOztJQUVILG1DQU1FOzs7OztJQXVCVSxtQ0FBdUI7Ozs7O0lBQUUsMENBQTBEIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHtcclxuICBDb21wb25lbnQsXHJcbiAgT25DaGFuZ2VzLFxyXG4gIElucHV0LFxyXG4gIE91dHB1dCxcclxuICBIb3N0QmluZGluZyxcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgRXZlbnRFbWl0dGVyLCBJbmplY3QgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuaW1wb3J0IHsgVGhlbWVTZXJ2aWNlIH0gZnJvbSBcIi4uL3RoZW1lL3RoZW1lLnNlcnZpY2VcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1zd2l0Y2hcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1zd2l0Y2guY29tcG9uZW50Lmh0bWxcIixcclxuICBzdHlsZVVybHM6IFtcclxuICAgIFwiLi9keGMtbGlnaHQtc3dpdGNoLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstc3dpdGNoLmNvbXBvbmVudC5zY3NzXCJcclxuICBdLFxyXG4gIHByb3ZpZGVyczogW0Nzc1V0aWxzXVxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjU3dpdGNoQ29tcG9uZW50IGltcGxlbWVudHMgT25DaGFuZ2VzIHtcclxuICBASG9zdEJpbmRpbmcoXCJjbGFzc1wiKSBjbGFzc05hbWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MubGlnaHRcIikgaXNMaWdodDogYm9vbGVhbiA9IHRydWU7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuZGFya1wiKSBpc0Rhcms6IGJvb2xlYW4gPSBmYWxzZTtcclxuXHJcbiAgQElucHV0KCkgY2hlY2tlZDogYm9vbGVhbjtcclxuICBASW5wdXQoKSB2YWx1ZTogYW55O1xyXG4gIEBJbnB1dCgpIHRoZW1lOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgZGlzYWJsZVJpcHBsZTogYm9vbGVhbjtcclxuICBASW5wdXQoKSBkaXNhYmxlZDogYm9vbGVhbiB8IHN0cmluZztcclxuICBASW5wdXQoKSByZXF1aXJlZDogYm9vbGVhbiB8IHN0cmluZztcclxuICBASW5wdXQoKSBsYWJlbDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIG5hbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBpZDogc3RyaW5nO1xyXG4gIEBJbnB1dCgpIGxhYmVsUG9zaXRpb246IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuICBASW5wdXQoKSBzaXplOiBhbnk7XHJcbiAgQE91dHB1dCgpIGNoZWNrZWRDaGFuZ2U6IEV2ZW50RW1pdHRlcjxhbnk+O1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHZhbHVlOiBudWxsLFxyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGNoZWNrZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZWQ6IGZhbHNlLFxyXG4gICAgZGlzYWJsZVJpcHBsZTogZmFsc2UsXHJcbiAgICByZXF1aXJlZDogZmFsc2UsXHJcbiAgICBsYWJlbDogbnVsbCxcclxuICAgIG5hbWU6IG51bGwsXHJcbiAgICBpZDogbnVsbCxcclxuICAgIGxhYmVsUG9zaXRpb246IFwiYmVmb3JlXCIsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBzaXplOiBcImZpdENvbnRlbnRcIlxyXG4gIH0pO1xyXG5cclxuICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjYwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJ1bnNldFwiXHJcbiAgfTtcclxuXHJcbiAgcHVibGljIG5nT25DaGFuZ2VzKGNoYW5nZXM6IFNpbXBsZUNoYW5nZXMpOiB2b2lkIHtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIHRoaXMubGFiZWxQb3NpdGlvbiA9PT0gXCJhZnRlclwiID8gXCJhZnRlclwiIDogXCJiZWZvcmVcIjtcclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi50aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSwgLi4uaW5wdXRzIH0pO1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICB9XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzLCBASW5qZWN0KCdUaGVtZVNlcnZpY2UnKSBwcml2YXRlIHRoZW1lU2VydmljZTogVGhlbWVTZXJ2aWNlKSB7XHJcbiAgICB0aGlzLmNoZWNrZWRDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyKCk7XHJcbiAgfVxyXG5cclxuICBvbkNoYW5nZShldmVudDogYW55KSB7XHJcbiAgICB0aGlzLmNoZWNrZWRDaGFuZ2UuZW1pdChldmVudC5jaGVja2VkKTtcclxuICB9XHJcblxyXG4gIGNhbGN1bGF0ZVdpZHRoKG1hcmdpbiwgc2l6ZSkge1xyXG4gICAgaWYgKHNpemUgPT09IFwiZmlsbFBhcmVudFwiKSB7XHJcbiAgICAgIHJldHVybiBjc3NgXHJcbiAgICAgICAgd2lkdGg6ICR7dGhpcy5zaXplc1tzaXplXX07XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW3NpemVdfTtcclxuICAgIGA7XHJcbiAgfVxyXG5cclxuICBzZXRUZXh0QWxpZ24obGFiZWxQb3NpdGlvbikge1xyXG4gICAgaWYgKGxhYmVsUG9zaXRpb24gPT09IFwiYmVmb3JlXCIpIHtcclxuICAgICAgcmV0dXJuIGNzc2BcclxuICAgICAgICB0ZXh0LWFsaWduOiBlbmQ7XHJcbiAgICAgIGA7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBzZXRCYXJDb2xvcigpIHtcclxuICAgIGNvbnN0IGNvbG9yID0gdGhpcy50aGVtZVNlcnZpY2UuZ2V0QWN0aXZlVGhlbWUoKS5wcm9wZXJ0aWVzW1wiLS1kYXJrR3JleVwiXSArIFwiNjZcIjtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICR7Y29sb3J9O1xyXG4gICAgYDtcclxuICB9XHJcblxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAke3RoaXMudXRpbHMuY2FsY3VsYXRlV2lkdGgodGhpcy5zaXplcywgaW5wdXRzKX1cclxuICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgIG1hdC1zbGlkZS10b2dnbGUge1xyXG4gICAgICAgIG1hcmdpbi10b3A6IDVweDtcclxuICAgICAgICBtYXJnaW4tYm90dG9tOiA1cHg7XHJcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWZsZXg7XHJcbiAgICAgICAgaGVpZ2h0OiBhdXRvO1xyXG5cclxuICAgICAgICBkaXYubWF0LXNsaWRlLXRvZ2dsZS10aHVtYiB7XHJcbiAgICAgICAgICBoZWlnaHQ6IDI0cHg7XHJcbiAgICAgICAgICB3aWR0aDogMjRweDtcclxuICAgICAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcclxuICAgICAgICAgIHRvcDogLTNweDtcclxuICAgICAgICAgIHJpZ2h0OiAtMnB4O1xyXG4gICAgICAgIH1cclxuICAgICAgICBkaXYubWF0LXNsaWRlLXRvZ2dsZS1iYXIge1xyXG4gICAgICAgICAgaGVpZ2h0OiAxMnB4O1xyXG4gICAgICAgICAgbWFyZ2luOiAxNXB4O1xyXG4gICAgICAgICAgJHt0aGlzLnNldEJhckNvbG9yKCl9XHJcbiAgICAgICAgfVxyXG4gICAgICAgIHNwYW4ubWF0LXNsaWRlLXRvZ2dsZS1jb250ZW50IHtcclxuICAgICAgICAgIHdoaXRlLXNwYWNlOiBub3JtYWw7XHJcbiAgICAgICAgICAke3RoaXMuc2V0VGV4dEFsaWduKGlucHV0cy5sYWJlbFBvc2l0aW9uKX1cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIC5tYXQtc2xpZGUtdG9nZ2xlLm1hdC1kaXNhYmxlZCB7XHJcbiAgICAgICAgLm1hdC1zbGlkZS10b2dnbGUtbGFiZWwge1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcbiAgICAgICAgLm1hdC1zbGlkZS10b2dnbGUtdGh1bWIge1xyXG4gICAgICAgICAgY3Vyc29yOiBub3QtYWxsb3dlZDtcclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==