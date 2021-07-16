/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-box/dxc-box.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostBinding } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { css } from "emotion";
import { CssUtils } from '../utils';
export class DxcBoxComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.sizes = {
            small: "60px",
            medium: "240px",
            large: "480px",
            fillParent: "100%",
            fitContent: "fit-content"
        };
        this.defaultInputs = new BehaviorSubject({
            display: 'inline-flex',
            shadowDepth: '2',
            margin: null,
            padding: null,
            size: null
        });
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    calculateWidth(inputs) {
        if (inputs.size === undefined || inputs.size === null) {
            return css `width:unset`;
        }
        if (inputs.size !== "fitContent") {
            return this.utils.calculateWidth(this.sizes, inputs);
        }
        return css `
      width: ${this.sizes[inputs.size]};
    `;
    }
    /**
     * @param {?} changes
     * @return {?}
     */
    ngOnChanges(changes) {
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
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      display: ${inputs.display};
      border-radius: 4px;
      overflow: hidden;
  
      ${this.utils.getBoxShadow(inputs.shadowDepth)}
      ${this.utils.getMargins(inputs.margin)}
      ${this.utils.getPaddings(inputs.padding)}
      ${this.calculateWidth(inputs)}
    `;
    }
}
DxcBoxComponent.decorators = [
    { type: Component, args: [{
                selector: 'dxc-box',
                template: "<ng-content></ng-content>\r\n",
                providers: [CssUtils],
                styles: [""]
            }] }
];
/** @nocollapse */
DxcBoxComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcBoxComponent.propDecorators = {
    className: [{ type: HostBinding, args: ["class",] }],
    shadowDepth: [{ type: Input }],
    display: [{ type: Input }],
    margin: [{ type: Input }],
    padding: [{ type: Input }],
    size: [{ type: Input }]
};
if (false) {
    /** @type {?} */
    DxcBoxComponent.prototype.className;
    /** @type {?} */
    DxcBoxComponent.prototype.shadowDepth;
    /** @type {?} */
    DxcBoxComponent.prototype.display;
    /** @type {?} */
    DxcBoxComponent.prototype.margin;
    /** @type {?} */
    DxcBoxComponent.prototype.padding;
    /** @type {?} */
    DxcBoxComponent.prototype.size;
    /** @type {?} */
    DxcBoxComponent.prototype.sizes;
    /** @type {?} */
    DxcBoxComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcBoxComponent.prototype.utils;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWJveC5jb21wb25lbnQuanMiLCJzb3VyY2VSb290Ijoibmc6Ly9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi9keGMtYm94L2R4Yy1ib3guY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBVSxLQUFLLEVBQWlCLFdBQVcsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNyRixPQUFPLEVBQUUsZUFBZSxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQ3ZDLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLFFBQVEsRUFBRSxNQUFNLFVBQVUsQ0FBQztBQU9wQyxNQUFNLE9BQU8sZUFBZTs7OztJQWdEMUIsWUFBb0IsS0FBZTtRQUFmLFVBQUssR0FBTCxLQUFLLENBQVU7UUF2Q2xDLFVBQUssR0FBRztZQUNQLEtBQUssRUFBRSxNQUFNO1lBQ2IsTUFBTSxFQUFFLE9BQU87WUFDZixLQUFLLEVBQUUsT0FBTztZQUNkLFVBQVUsRUFBRSxNQUFNO1lBQ2xCLFVBQVUsRUFBRSxhQUFhO1NBQzFCLENBQUM7UUFFRixrQkFBYSxHQUFHLElBQUksZUFBZSxDQUFNO1lBQ3ZDLE9BQU8sRUFBRSxhQUFhO1lBQ3RCLFdBQVcsRUFBRyxHQUFHO1lBQ2pCLE1BQU0sRUFBRSxJQUFJO1lBQ1osT0FBTyxFQUFFLElBQUk7WUFDYixJQUFJLEVBQUUsSUFBSTtTQUNYLENBQUMsQ0FBQztJQXlCb0MsQ0FBQzs7Ozs7SUF2QnhDLGNBQWMsQ0FBQyxNQUFNO1FBQ25CLElBQUksTUFBTSxDQUFDLElBQUksS0FBSyxTQUFTLElBQUksTUFBTSxDQUFDLElBQUksS0FBSyxJQUFJLEVBQUM7WUFDcEQsT0FBTyxHQUFHLENBQUEsYUFBYSxDQUFBO1NBQ3hCO1FBRUQsSUFBSSxNQUFNLENBQUMsSUFBSSxLQUFLLFlBQVksRUFBRTtZQUNoQyxPQUFPLElBQUksQ0FBQyxLQUFLLENBQUMsY0FBYyxDQUFDLElBQUksQ0FBQyxLQUFLLEVBQUUsTUFBTSxDQUFDLENBQUM7U0FDdEQ7UUFDRCxPQUFPLEdBQUcsQ0FBQTtlQUNDLElBQUksQ0FBQyxLQUFLLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQztLQUNqQyxDQUFDO0lBQ0osQ0FBQzs7Ozs7SUFFRCxXQUFXLENBQUMsT0FBc0I7O2NBQ3hCLE1BQU0sR0FBRyxNQUFNLENBQUMsSUFBSSxDQUFDLE9BQU8sQ0FBQyxDQUFDLE1BQU07Ozs7O1FBQUMsQ0FBQyxNQUFNLEVBQUUsSUFBSSxFQUFDLEVBQUU7WUFDM0QsTUFBTSxDQUFDLElBQUksQ0FBQyxHQUFHLE9BQU8sQ0FBQyxJQUFJLENBQUMsQ0FBQyxZQUFZLENBQUM7WUFDMUMsT0FBTyxNQUFNLENBQUM7UUFDaEIsQ0FBQyxHQUFFLEVBQUUsQ0FBQztRQUNOLElBQUksQ0FBQyxhQUFhLENBQUMsSUFBSSxtQkFBTyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxFQUFNLE1BQU0sRUFBRSxDQUFDO1FBQzFFLElBQUksQ0FBQyxTQUFTLEdBQUcsR0FBRyxJQUFJLENBQUMsZUFBZSxDQUFDLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFLENBQUMsRUFBRSxDQUFDO0lBQzVFLENBQUM7Ozs7SUFLRCxRQUFRO1FBQ04sSUFBSSxDQUFDLFNBQVMsR0FBRyxHQUFHLElBQUksQ0FBQyxlQUFlLENBQUMsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUUsQ0FBQyxFQUFFLENBQUM7SUFDNUUsQ0FBQzs7Ozs7SUFFRCxlQUFlLENBQUMsTUFBTTtRQUNwQixPQUFPLEdBQUcsQ0FBQTtpQkFDRyxNQUFNLENBQUMsT0FBTzs7OztRQUl2QixJQUFJLENBQUMsS0FBSyxDQUFDLFlBQVksQ0FBQyxNQUFNLENBQUMsV0FBVyxDQUFFO1FBQzVDLElBQUksQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLE1BQU0sQ0FBQyxNQUFNLENBQUU7UUFDckMsSUFBSSxDQUFDLEtBQUssQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLE9BQU8sQ0FBRTtRQUN2QyxJQUFJLENBQUMsY0FBYyxDQUFDLE1BQU0sQ0FBQztLQUM5QixDQUFDO0lBQ0osQ0FBQzs7O1lBdkVGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsU0FBUztnQkFDbkIseUNBQXVDO2dCQUV2QyxTQUFTLEVBQUcsQ0FBQyxRQUFRLENBQUM7O2FBQ3ZCOzs7O1lBTlEsUUFBUTs7O3dCQVFkLFdBQVcsU0FBQyxPQUFPOzBCQUNuQixLQUFLO3NCQUNMLEtBQUs7cUJBQ0wsS0FBSztzQkFDTCxLQUFLO21CQUNMLEtBQUs7Ozs7SUFMTixvQ0FBZ0M7O0lBQ2hDLHNDQUE2Qjs7SUFDN0Isa0NBQXdCOztJQUN4QixpQ0FBcUI7O0lBQ3JCLGtDQUFzQjs7SUFDdEIsK0JBQXNCOztJQUdyQixnQ0FNQzs7SUFFRix3Q0FNRzs7Ozs7SUF5QlMsZ0NBQXVCIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29tcG9uZW50LCBPbkluaXQsIElucHV0LCBTaW1wbGVDaGFuZ2VzLCBIb3N0QmluZGluZyB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBCZWhhdmlvclN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tICcuLi91dGlscyc7XHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiAnZHhjLWJveCcsXHJcbiAgdGVtcGxhdGVVcmw6ICcuL2R4Yy1ib3guY29tcG9uZW50Lmh0bWwnLFxyXG4gIHN0eWxlVXJsczogWycuL2R4Yy1ib3guY29tcG9uZW50LmNzcyddLFxyXG4gIHByb3ZpZGVycyA6IFtDc3NVdGlsc11cclxufSlcclxuZXhwb3J0IGNsYXNzIER4Y0JveENvbXBvbmVudCBpbXBsZW1lbnRzIE9uSW5pdCB7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBJbnB1dCgpIHNoYWRvd0RlcHRoOiBudW1iZXI7XHJcbiAgQElucHV0KCkgZGlzcGxheTpzdHJpbmc7XHJcbiAgQElucHV0KCkgbWFyZ2luOiBhbnk7XHJcbiAgQElucHV0KCkgcGFkZGluZzogYW55O1xyXG4gIEBJbnB1dCgpIHNpemU6IHN0cmluZztcclxuXHJcblxyXG4gICBzaXplcyA9IHtcclxuICAgIHNtYWxsOiBcIjYwcHhcIixcclxuICAgIG1lZGl1bTogXCIyNDBweFwiLFxyXG4gICAgbGFyZ2U6IFwiNDgwcHhcIixcclxuICAgIGZpbGxQYXJlbnQ6IFwiMTAwJVwiLFxyXG4gICAgZml0Q29udGVudDogXCJmaXQtY29udGVudFwiXHJcbiAgfTtcclxuXHJcbiAgZGVmYXVsdElucHV0cyA9IG5ldyBCZWhhdmlvclN1YmplY3Q8YW55Pih7XHJcbiAgICBkaXNwbGF5OiAnaW5saW5lLWZsZXgnLFxyXG4gICAgc2hhZG93RGVwdGggOiAnMicsXHJcbiAgICBtYXJnaW46IG51bGwsXHJcbiAgICBwYWRkaW5nOiBudWxsLFxyXG4gICAgc2l6ZTogbnVsbFxyXG4gIH0pO1xyXG5cclxuICBjYWxjdWxhdGVXaWR0aChpbnB1dHMpIHtcclxuICAgIGlmIChpbnB1dHMuc2l6ZSA9PT0gdW5kZWZpbmVkIHx8IGlucHV0cy5zaXplID09PSBudWxsKXtcclxuICAgICAgcmV0dXJuIGNzc2B3aWR0aDp1bnNldGBcclxuICAgIH1cclxuXHJcbiAgICBpZiAoaW5wdXRzLnNpemUgIT09IFwiZml0Q29udGVudFwiKSB7XHJcbiAgICAgIHJldHVybiB0aGlzLnV0aWxzLmNhbGN1bGF0ZVdpZHRoKHRoaXMuc2l6ZXMsIGlucHV0cyk7XHJcbiAgICB9XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICB3aWR0aDogJHt0aGlzLnNpemVzW2lucHV0cy5zaXplXX07XHJcbiAgICBgO1xyXG4gIH1cclxuXHJcbiAgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgICBjb25zdCBpbnB1dHMgPSBPYmplY3Qua2V5cyhjaGFuZ2VzKS5yZWR1Y2UoKHJlc3VsdCwgaXRlbSk9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG4gICAgdGhpcy5kZWZhdWx0SW5wdXRzLm5leHQoeyAuLi4gdGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLiBpbnB1dHN9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHsgfVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICBkaXNwbGF5OiAke2lucHV0cy5kaXNwbGF5fTtcclxuICAgICAgYm9yZGVyLXJhZGl1czogNHB4O1xyXG4gICAgICBvdmVyZmxvdzogaGlkZGVuO1xyXG4gIFxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0Qm94U2hhZG93KGlucHV0cy5zaGFkb3dEZXB0aCkgfVxyXG4gICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKSB9XHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRQYWRkaW5ncyhpbnB1dHMucGFkZGluZykgfVxyXG4gICAgICAke3RoaXMuY2FsY3VsYXRlV2lkdGgoaW5wdXRzKX1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==