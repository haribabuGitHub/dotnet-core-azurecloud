/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-heading/dxc-heading.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { css } from "emotion";
import { CssUtils } from "../utils";
import { BehaviorSubject } from "rxjs";
import { Component, Input, HostBinding, } from "@angular/core";
export class DxcHeadingComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.isLight = true;
        this.isDark = false;
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            level: 1,
            text: null,
            weight: null,
            margin: null,
        });
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.theme === "dark") {
            this.isLight = false;
            this.isDark = true;
        }
        else {
            this.isLight = true;
            this.isDark = false;
        }
        if (this.level == null) {
            this.level = 1;
        }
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
        if (this.level == null) {
            this.level = 1;
        }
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
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      .container {
        ${this.utils.getMargins(inputs.margin)}
      }

      font-family: "Open Sans", sans-serif;
      color: ${inputs.theme === "light"
            ? "var(--lightThemeHeading, #000000DE)"
            : "var(--darkThemeHeading, #FFFFFF)"};

      h1 {
        font-size: 60px;
        line-height: 82px;
        font-weight: ${inputs.weight === "light" || inputs.weight == null
            ? 200
            : inputs.weight === "normal"
                ? 400
                : 600};
        letter-spacing: -0.53px;
      }

      h2,
      h3,
      h4,
      h5 {
        font-weight: ${inputs.weight === "normal" || inputs.weight == null
            ? 400
            : inputs.weight === "light"
                ? 200
                : 600};
      }

      h2 {
        font-size: 48px;
        line-height: 65px;
        letter-spacing: 0px;
      }

      h3 {
        font-size: 34px;
        line-height: 46px;
        letter-spacing: 0.24px;
      }

      h4 {
        font-size: 24px;
        line-height: 33px;
        letter-spacing: 0px;
      }

      h5 {
        font-size: 20px;
        line-height: 27px;
        letter-spacing: 0.26px;
      }
    `;
    }
}
DxcHeadingComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-heading",
                template: "<div class=\"container\">\r\n  <h1 *ngIf=\"level === 1\">{{ text }}</h1>\r\n  <h2 *ngIf=\"level === 2\">{{ text }}</h2>\r\n  <h3 *ngIf=\"level === 3\">{{ text }}</h3>\r\n  <h4 *ngIf=\"level === 4\">{{ text }}</h4>\r\n  <h5 *ngIf=\"level === 5\">{{ text }}</h5>\r\n</div>\r\n",
                providers: [CssUtils]
            }] }
];
/** @nocollapse */
DxcHeadingComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcHeadingComponent.propDecorators = {
    theme: [{ type: Input }],
    level: [{ type: Input }],
    text: [{ type: Input }],
    weight: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }]
};
if (false) {
    /** @type {?} */
    DxcHeadingComponent.prototype.theme;
    /** @type {?} */
    DxcHeadingComponent.prototype.level;
    /** @type {?} */
    DxcHeadingComponent.prototype.text;
    /** @type {?} */
    DxcHeadingComponent.prototype.weight;
    /** @type {?} */
    DxcHeadingComponent.prototype.margin;
    /** @type {?} */
    DxcHeadingComponent.prototype.className;
    /** @type {?} */
    DxcHeadingComponent.prototype.isLight;
    /** @type {?} */
    DxcHeadingComponent.prototype.isDark;
    /** @type {?} */
    DxcHeadingComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcHeadingComponent.prototype.utils;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLWhlYWRpbmcuY29tcG9uZW50LmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvZHhjLWhlYWRpbmcvZHhjLWhlYWRpbmcuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLEdBQUcsRUFBRSxNQUFNLFNBQVMsQ0FBQztBQUM5QixPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBQ3BDLE9BQU8sRUFBRSxlQUFlLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDdkMsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBRUwsV0FBVyxHQUVaLE1BQU0sZUFBZSxDQUFDO0FBT3ZCLE1BQU0sT0FBTyxtQkFBbUI7Ozs7SUFtQjlCLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBWFAsWUFBTyxHQUFZLElBQUksQ0FBQztRQUN6QixXQUFNLEdBQVksS0FBSyxDQUFDO1FBRW5ELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLE9BQU87WUFDZCxLQUFLLEVBQUUsQ0FBQztZQUNSLElBQUksRUFBRSxJQUFJO1lBQ1YsTUFBTSxFQUFFLElBQUk7WUFDWixNQUFNLEVBQUUsSUFBSTtTQUNiLENBQUMsQ0FBQztJQUVtQyxDQUFDOzs7O0lBRXZDLFFBQVE7UUFDTixJQUFJLENBQUMsU0FBUyxHQUFHLEdBQUcsSUFBSSxDQUFDLGVBQWUsQ0FBQyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDLEVBQUUsQ0FBQztRQUMxRSxJQUFJLElBQUksQ0FBQyxLQUFLLEtBQUssTUFBTSxFQUFFO1lBQ3pCLElBQUksQ0FBQyxPQUFPLEdBQUcsS0FBSyxDQUFDO1lBQ3JCLElBQUksQ0FBQyxNQUFNLEdBQUcsSUFBSSxDQUFDO1NBQ3BCO2FBQU07WUFDTCxJQUFJLENBQUMsT0FBTyxHQUFHLElBQUksQ0FBQztZQUNwQixJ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dCB7IGNzcyB9IGZyb20gXCJlbW90aW9uXCI7XHJcbmltcG9ydCB7IENzc1V0aWxzIH0gZnJvbSBcIi4uL3V0aWxzXCI7XHJcbmltcG9ydCB7IEJlaGF2aW9yU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7XHJcbiAgQ29tcG9uZW50LFxyXG4gIE9uSW5pdCxcclxuICBJbnB1dCxcclxuICBPdXRwdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgU2ltcGxlQ2hhbmdlcyxcclxufSBmcm9tIFwiQGFuZ3VsYXIvY29yZVwiO1xyXG5cclxuQENvbXBvbmVudCh7XHJcbiAgc2VsZWN0b3I6IFwiZHhjLWhlYWRpbmdcIixcclxuICB0ZW1wbGF0ZVVybDogXCIuL2R4Yy1oZWFkaW5nLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdLFxyXG59KVxyXG5leHBvcnQgY2xhc3MgRHhjSGVhZGluZ0NvbXBvbmVudCB7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZztcclxuICBASW5wdXQoKSBsZXZlbDogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIHRleHQ6IHN0cmluZztcclxuICBASW5wdXQoKSB3ZWlnaHQ6IHN0cmluZztcclxuICBASW5wdXQoKSBtYXJnaW46IHN0cmluZztcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcblxyXG4gIGRlZmF1bHRJbnB1dHMgPSBuZXcgQmVoYXZpb3JTdWJqZWN0PGFueT4oe1xyXG4gICAgdGhlbWU6IFwibGlnaHRcIixcclxuICAgIGxldmVsOiAxLFxyXG4gICAgdGV4dDogbnVsbCxcclxuICAgIHdlaWdodDogbnVsbCxcclxuICAgIG1hcmdpbjogbnVsbCxcclxuICB9KTtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSB1dGlsczogQ3NzVXRpbHMpIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuICAgIGlmICh0aGlzLnRoZW1lID09PSBcImRhcmtcIikge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSBmYWxzZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSB0cnVlO1xyXG4gICAgfSBlbHNlIHtcclxuICAgICAgdGhpcy5pc0xpZ2h0ID0gdHJ1ZTtcclxuICAgICAgdGhpcy5pc0RhcmsgPSBmYWxzZTtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLmxldmVsID09IG51bGwpIHtcclxuICAgICAgdGhpcy5sZXZlbCA9IDE7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMubGV2ZWwgPT0gbnVsbCkge1xyXG4gICAgICB0aGlzLmxldmVsID0gMTtcclxuICAgIH1cclxuICAgIGNvbnN0IGlucHV0cyA9IE9iamVjdC5rZXlzKGNoYW5nZXMpLnJlZHVjZSgocmVzdWx0LCBpdGVtKSA9PiB7XHJcbiAgICAgIHJlc3VsdFtpdGVtXSA9IGNoYW5nZXNbaXRlbV0uY3VycmVudFZhbHVlO1xyXG4gICAgICByZXR1cm4gcmVzdWx0O1xyXG4gICAgfSwge30pO1xyXG5cclxuICAgIHRoaXMuZGVmYXVsdElucHV0cy5uZXh0KHsgLi4udGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCksIC4uLmlucHV0cyB9KTtcclxuICAgIHRoaXMuY2xhc3NOYW1lID0gYCR7dGhpcy5nZXREeW5hbWljU3R5bGUodGhpcy5kZWZhdWx0SW5wdXRzLmdldFZhbHVlKCkpfWA7XHJcbiAgfVxyXG5cclxuICBnZXREeW5hbWljU3R5bGUoaW5wdXRzKSB7XHJcbiAgICByZXR1cm4gY3NzYFxyXG4gICAgICAuY29udGFpbmVyIHtcclxuICAgICAgICAke3RoaXMudXRpbHMuZ2V0TWFyZ2lucyhpbnB1dHMubWFyZ2luKX1cclxuICAgICAgfVxyXG5cclxuICAgICAgZm9udC1mYW1pbHk6IFwiT3BlbiBTYW5zXCIsIHNhbnMtc2VyaWY7XHJcbiAgICAgIGNvbG9yOiAke2lucHV0cy50aGVtZSA9PT0gXCJsaWdodFwiXHJcbiAgICAgICAgPyBcInZhcigtLWxpZ2h0VGhlbWVIZWFkaW5nLCAjMDAwMDAwREUpXCJcclxuICAgICAgICA6IFwidmFyKC0tZGFya1RoZW1lSGVhZGluZywgI0ZGRkZGRilcIn07XHJcblxyXG4gICAgICBoMSB7XHJcbiAgICAgICAgZm9udC1zaXplOiA2MHB4O1xyXG4gICAgICAgIGxpbmUtaGVpZ2h0OiA4MnB4O1xyXG4gICAgICAgIGZvbnQtd2VpZ2h0OiAke2lucHV0cy53ZWlnaHQgPT09IFwibGlnaHRcIiB8fCBpbnB1dHMud2VpZ2h0ID09IG51bGxcclxuICAgICAgICAgID8gMjAwXHJcbiAgICAgICAgICA6IGlucHV0cy53ZWlnaHQgPT09IFwibm9ybWFsXCJcclxuICAgICAgICAgID8gNDAwXHJcbiAgICAgICAgICA6IDYwMH07XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IC0wLjUzcHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGgyLFxyXG4gICAgICBoMyxcclxuICAgICAgaDQsXHJcbiAgICAgIGg1IHtcclxuICAgICAgICBmb250LXdlaWdodDogJHtpbnB1dHMud2VpZ2h0ID09PSBcIm5vcm1hbFwiIHx8IGlucHV0cy53ZWlnaHQgPT0gbnVsbFxyXG4gICAgICAgICAgPyA0MDBcclxuICAgICAgICAgIDogaW5wdXRzLndlaWdodCA9PT0gXCJsaWdodFwiXHJcbiAgICAgICAgICA/IDIwMFxyXG4gICAgICAgICAgOiA2MDB9O1xyXG4gICAgICB9XHJcblxyXG4gICAgICBoMiB7XHJcbiAgICAgICAgZm9udC1zaXplOiA0OHB4O1xyXG4gICAgICAgIGxpbmUtaGVpZ2h0OiA2NXB4O1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwcHg7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIGgzIHtcclxuICAgICAgICBmb250LXNpemU6IDM0cHg7XHJcbiAgICAgICAgbGluZS1oZWlnaHQ6IDQ2cHg7XHJcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDAuMjRweDtcclxuICAgICAgfVxyXG5cclxuICAgICAgaDQge1xyXG4gICAgICAgIGZvbnQtc2l6ZTogMjRweDtcclxuICAgICAgICBsaW5lLWhlaWdodDogMzNweDtcclxuICAgICAgICBsZXR0ZXItc3BhY2luZzogMHB4O1xyXG4gICAgICB9XHJcblxyXG4gICAgICBoNSB7XHJcbiAgICAgICAgZm9udC1zaXplOiAyMHB4O1xyXG4gICAgICAgIGxpbmUtaGVpZ2h0OiAyN3B4O1xyXG4gICAgICAgIGxldHRlci1zcGFjaW5nOiAwLjI2cHg7XHJcbiAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==