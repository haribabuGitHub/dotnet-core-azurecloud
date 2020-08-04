/**
 * @fileoverview added by tsickle
 * Generated from: lib/dxc-progressbar/dxc-progressbar.component.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Component, Input, HostBinding } from "@angular/core";
import { css } from "emotion";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export class DxcProgressbarComponent {
    /**
     * @param {?} utils
     */
    constructor(utils) {
        this.utils = utils;
        this.mode = "indeterminate";
        this.theme = "light";
        this.overlay = false;
        this.isLight = true;
        this.isDark = false;
        this.isAbsolute = false;
        this.defaultInputs = new BehaviorSubject({
            theme: "light",
            showValue: false,
            mode: "large"
        });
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
        if (this.value || this.value === 0) {
            if (this.value <= 100 && this.value >= 0) {
                this.mode = "determinate";
            }
            else {
                if (this.value > 100) {
                    this.mode = "determinate";
                    this.value = 100;
                }
                else if (this.value < 0) {
                    this.mode = "determinate";
                    this.value = 0;
                }
                else {
                    this.value = undefined;
                    this.mode = "indeterminate";
                }
            }
        }
        else {
            this.mode = "indeterminate";
        }
        if (this.overlay === true) {
            this.isAbsolute = true;
        }
        else {
            this.isAbsolute = false;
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
     * @return {?}
     */
    ngOnInit() {
        this.className = `${this.getDynamicStyle(this.defaultInputs.getValue())}`;
        if (this.value) {
            this.mode = "determinate";
        }
    }
    /**
     * @param {?} inputs
     * @return {?}
     */
    getDynamicStyle(inputs) {
        return css `
      ${this.utils.getMargins(inputs.margin)}
      .backOverlay {
          top: 0;
          left: 0;
          right: 0;
          bottom: 0;
          position: fixed;
          opacity: 1;
          ${inputs.overlay
            ? css `
                background-color: rgba(0, 0, 0, 0.7);
              `
            : css `
                background-color: transparent;
              `}
          transition: opacity 225ms cubic-bezier(0.4, 0, 0.2, 1) 0ms;
        }
    `;
    }
}
DxcProgressbarComponent.decorators = [
    { type: Component, args: [{
                selector: "dxc-progressbar",
                template: "<div class=\"progressContainer\" [ngClass]=\"[overlay ? 'overlayed' : '']\">\r\n  <div class=\"backOverlay\" *ngIf=\"overlay\"></div>\r\n  <div class=\"labelContainer\" [ngClass]=\"[overlay ? '' : 'notOverlayed']\">\r\n    <span class=\"label\" *ngIf=\"label\">{{ label }}</span>\r\n    <span class=\"value\" *ngIf=\"(value || value === 0) && showValue\"\r\n      >{{ value }}%</span\r\n    >\r\n  </div>\r\n  <mat-progress-bar value=\"{{ value }}\" mode=\"{{ mode }}\"></mat-progress-bar>\r\n</div>\r\n",
                providers: [CssUtils],
                styles: [":host{display:block;max-width:80%;min-width:685px;margin:15px;height:auto}:host .progressContainer{width:100%}:host.absolute{position:absolute;max-width:100%;width:100%;margin:0;height:100%}:host.absolute ::ng-deep mat-progress-bar{width:80%}:host.absolute .labelContainer{width:80%}:host .backOverlay{top:0;left:0;right:0;bottom:0;position:fixed;opacity:1;transition:opacity 225ms cubic-bezier(.4,0,.2,1);background-color:#000000b3}:host .overlayed{height:100%;justify-content:center;align-items:center;top:0;left:0;flex-direction:column;position:fixed;z-index:3120;display:flex}:host ::ng-deep mat-progress-bar{border-radius:50px;height:9px;max-width:100%;min-width:685px;z-index:1;width:auto}:host ::ng-deep mat-progress-bar .mat-progress-bar-fill::after{background-color:var(--yellow,#ffed00)}:host ::ng-deep mat-progress-bar .mat-progress-bar-background{fill:transparent}:host .labelContainer{z-index:1;font-size:12px;font-family:\"Open Sans\",sans-serif;max-width:100%;min-width:685px;margin-bottom:8px;display:flex}:host .labelContainer .label{display:block;text-align:left;width:95%;text-transform:uppercase;text-overflow:ellipsis;overflow:hidden;white-space:nowrap}:host .labelContainer .value{display:inline-flex;justify-content:flex-end;width:5%}", ":host.light{color:var(--white,#fff)}:host.light .notOverlayed{color:var(--black,#000)}:host.light mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#0000004d}", ":host.dark{color:var(--white,#fff)}:host.dark .notOverlayed{color:var(--white,#fff)}:host.dark mat-progress-bar ::ng-deep .mat-progress-bar-buffer{background-color:#ffffff4d}"]
            }] }
];
/** @nocollapse */
DxcProgressbarComponent.ctorParameters = () => [
    { type: CssUtils }
];
DxcProgressbarComponent.propDecorators = {
    theme: [{ type: Input }],
    value: [{ type: Input }],
    label: [{ type: Input }],
    showValue: [{ type: Input }],
    overlay: [{ type: Input }],
    margin: [{ type: Input }],
    className: [{ type: HostBinding, args: ["class",] }],
    isLight: [{ type: HostBinding, args: ["class.light",] }],
    isDark: [{ type: HostBinding, args: ["class.dark",] }],
    isAbsolute: [{ type: HostBinding, args: ["class.absolute",] }]
};
if (false) {
    /** @type {?} */
    DxcProgressbarComponent.prototype.mode;
    /** @type {?} */
    DxcProgressbarComponent.prototype.theme;
    /** @type {?} */
    DxcProgressbarComponent.prototype.value;
    /** @type {?} */
    DxcProgressbarComponent.prototype.label;
    /** @type {?} */
    DxcProgressbarComponent.prototype.showValue;
    /** @type {?} */
    DxcProgressbarComponent.prototype.overlay;
    /** @type {?} */
    DxcProgressbarComponent.prototype.margin;
    /** @type {?} */
    DxcProgressbarComponent.prototype.className;
    /** @type {?} */
    DxcProgressbarComponent.prototype.isLight;
    /** @type {?} */
    DxcProgressbarComponent.prototype.isDark;
    /** @type {?} */
    DxcProgressbarComponent.prototype.isAbsolute;
    /** @type {?} */
    DxcProgressbarComponent.prototype.defaultInputs;
    /**
     * @type {?}
     * @private
     */
    DxcProgressbarComponent.prototype.utils;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiZHhjLXByb2dyZXNzYmFyLmNvbXBvbmVudC5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL2R4Yy1wcm9ncmVzc2Jhci9keGMtcHJvZ3Jlc3NiYXIuY29tcG9uZW50LnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUNMLFNBQVMsRUFFVCxLQUFLLEVBQ0wsV0FBVyxFQUlaLE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxHQUFHLEVBQUUsTUFBTSxTQUFTLENBQUM7QUFDOUIsT0FBTyxFQUFFLGVBQWUsRUFBRSxNQUFNLE1BQU0sQ0FBQztBQUN2QyxPQUFPLEVBQUUsUUFBUSxFQUFFLE1BQU0sVUFBVSxDQUFDO0FBWXBDLE1BQU0sT0FBTyx1QkFBdUI7Ozs7SUFvQmxDLFlBQW9CLEtBQWU7UUFBZixVQUFLLEdBQUwsS0FBSyxDQUFVO1FBbkJuQyxTQUFJLEdBQVcsZUFBZSxDQUFDO1FBQ3RCLFVBQUssR0FBVyxPQUFPLENBQUM7UUFJeEIsWUFBTyxHQUFZLEtBQUssQ0FBQztRQUlOLFlBQU8sR0FBWSxJQUFJLENBQUM7UUFDekIsV0FBTSxHQUFZLEtBQUssQ0FBQztRQUNwQixlQUFVLEdBQVksS0FBSyxDQUFDO1FBRTNELGtCQUFhLEdBQUcsSUFBSSxlQUFlLENBQU07WUFDdkMsS0FBSyxFQUFFLE9BQU87WUFDZCxTQUFTLEVBQUUsS0FBSztZQUNoQixJQUFJLEVBQUUsT0FBTztTQUNkLENBQUMsQ0FBQztJQUVtQyxDQUFDOzs7OztJQUVoQyxXQUFXLENBQUMsT0FBc0I7UUFDdkMsSUFBSSxJQUFJLENBQUMsS0FBSyxLQUFLLE1BQU0sRUFBRTtZQUN6QixJQUFJLENBQUMsT0FBTyxHQUFHLEtBQUssQ0FBQztZQUNyQixJQUFJLENBQUMsTUFBTSxHQUFHLElBQUksQ0FBQztTQUNwQjthQUFNO1lBQ0wsSUFBSSxDQUFDLE9BQU8sR0FBRyxJQUFJLENBQUM7WUFDcEIsSUFBSSxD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LHVDQUErQjs7SUFDL0Isd0NBQWlDOztJQUNqQyx3Q0FBdUI7O0lBQ3ZCLHdDQUF1Qjs7SUFDdkIsNENBQTRCOztJQUM1QiwwQ0FBa0M7O0lBQ2xDLHlDQUFxQjs7SUFFckIsNENBQWdDOztJQUNoQywwQ0FBb0Q7O0lBQ3BELHlDQUFtRDs7SUFDbkQsNkNBQTJEOztJQUUzRCxnREFJRzs7Ozs7SUFFUyx3Q0FBdUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQge1xyXG4gIENvbXBvbmVudCxcclxuICBPbkluaXQsXHJcbiAgSW5wdXQsXHJcbiAgSG9zdEJpbmRpbmcsXHJcbiAgT3V0cHV0LFxyXG4gIEV2ZW50RW1pdHRlcixcclxuICBTaW1wbGVDaGFuZ2VzXHJcbn0gZnJvbSBcIkBhbmd1bGFyL2NvcmVcIjtcclxuaW1wb3J0IHsgY3NzIH0gZnJvbSBcImVtb3Rpb25cIjtcclxuaW1wb3J0IHsgQmVoYXZpb3JTdWJqZWN0IH0gZnJvbSBcInJ4anNcIjtcclxuaW1wb3J0IHsgQ3NzVXRpbHMgfSBmcm9tIFwiLi4vdXRpbHNcIjtcclxuXHJcbkBDb21wb25lbnQoe1xyXG4gIHNlbGVjdG9yOiBcImR4Yy1wcm9ncmVzc2JhclwiLFxyXG4gIHRlbXBsYXRlVXJsOiBcIi4vZHhjLXByb2dyZXNzYmFyLmNvbXBvbmVudC5odG1sXCIsXHJcbiAgc3R5bGVVcmxzOiBbXHJcbiAgICBcIi4vZHhjLXByb2dyZXNzYmFyLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWxpZ2h0LXByb2dyZXNzYmFyLmNvbXBvbmVudC5zY3NzXCIsXHJcbiAgICBcIi4vZHhjLWRhcmstcHJvZ3Jlc3NiYXIuY29tcG9uZW50LnNjc3NcIlxyXG4gIF0sXHJcbiAgcHJvdmlkZXJzOiBbQ3NzVXRpbHNdXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBEeGNQcm9ncmVzc2JhckNvbXBvbmVudCB7XHJcbiAgbW9kZTogc3RyaW5nID0gXCJpbmRldGVybWluYXRlXCI7XHJcbiAgQElucHV0KCkgdGhlbWU6IHN0cmluZyA9IFwibGlnaHRcIjtcclxuICBASW5wdXQoKSB2YWx1ZTogbnVtYmVyO1xyXG4gIEBJbnB1dCgpIGxhYmVsOiBzdHJpbmc7XHJcbiAgQElucHV0KCkgc2hvd1ZhbHVlOiBib29sZWFuO1xyXG4gIEBJbnB1dCgpIG92ZXJsYXk6IGJvb2xlYW4gPSBmYWxzZTtcclxuICBASW5wdXQoKSBtYXJnaW46IGFueTtcclxuXHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3NcIikgY2xhc3NOYW1lO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmxpZ2h0XCIpIGlzTGlnaHQ6IGJvb2xlYW4gPSB0cnVlO1xyXG4gIEBIb3N0QmluZGluZyhcImNsYXNzLmRhcmtcIikgaXNEYXJrOiBib29sZWFuID0gZmFsc2U7XHJcbiAgQEhvc3RCaW5kaW5nKFwiY2xhc3MuYWJzb2x1dGVcIikgaXNBYnNvbHV0ZTogYm9vbGVhbiA9IGZhbHNlO1xyXG5cclxuICBkZWZhdWx0SW5wdXRzID0gbmV3IEJlaGF2aW9yU3ViamVjdDxhbnk+KHtcclxuICAgIHRoZW1lOiBcImxpZ2h0XCIsXHJcbiAgICBzaG93VmFsdWU6IGZhbHNlLFxyXG4gICAgbW9kZTogXCJsYXJnZVwiXHJcbiAgfSk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKHByaXZhdGUgdXRpbHM6IENzc1V0aWxzKSB7fVxyXG5cclxuICBwdWJsaWMgbmdPbkNoYW5nZXMoY2hhbmdlczogU2ltcGxlQ2hhbmdlcyk6IHZvaWQge1xyXG4gICAgaWYgKHRoaXMudGhlbWUgPT09IFwiZGFya1wiKSB7XHJcbiAgICAgIHRoaXMuaXNMaWdodCA9IGZhbHNlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IHRydWU7XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLmlzTGlnaHQgPSB0cnVlO1xyXG4gICAgICB0aGlzLmlzRGFyayA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgaWYgKHRoaXMudmFsdWUgfHwgdGhpcy52YWx1ZSA9PT0gMCkge1xyXG4gICAgICBpZiAodGhpcy52YWx1ZSA8PSAxMDAgJiYgdGhpcy52YWx1ZSA+PSAwKSB7XHJcbiAgICAgICAgdGhpcy5tb2RlID0gXCJkZXRlcm1pbmF0ZVwiO1xyXG4gICAgICB9IGVsc2Uge1xyXG4gICAgICAgIGlmICh0aGlzLnZhbHVlID4gMTAwKSB7XHJcbiAgICAgICAgICB0aGlzLm1vZGUgPSBcImRldGVybWluYXRlXCI7XHJcbiAgICAgICAgICB0aGlzLnZhbHVlID0gMTAwO1xyXG4gICAgICAgIH0gZWxzZSBpZiAodGhpcy52YWx1ZSA8IDApIHtcclxuICAgICAgICAgIHRoaXMubW9kZSA9IFwiZGV0ZXJtaW5hdGVcIjtcclxuICAgICAgICAgIHRoaXMudmFsdWUgPSAwO1xyXG4gICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICB0aGlzLnZhbHVlID0gdW5kZWZpbmVkO1xyXG4gICAgICAgICAgdGhpcy5tb2RlID0gXCJpbmRldGVybWluYXRlXCI7XHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9IGVsc2Uge1xyXG4gICAgICB0aGlzLm1vZGUgPSBcImluZGV0ZXJtaW5hdGVcIjtcclxuICAgIH1cclxuICAgIGlmICh0aGlzLm92ZXJsYXkgPT09IHRydWUpIHtcclxuICAgICAgdGhpcy5pc0Fic29sdXRlID0gdHJ1ZTtcclxuICAgIH0gZWxzZSB7XHJcbiAgICAgIHRoaXMuaXNBYnNvbHV0ZSA9IGZhbHNlO1xyXG4gICAgfVxyXG4gICAgY29uc3QgaW5wdXRzID0gT2JqZWN0LmtleXMoY2hhbmdlcykucmVkdWNlKChyZXN1bHQsIGl0ZW0pID0+IHtcclxuICAgICAgcmVzdWx0W2l0ZW1dID0gY2hhbmdlc1tpdGVtXS5jdXJyZW50VmFsdWU7XHJcbiAgICAgIHJldHVybiByZXN1bHQ7XHJcbiAgICB9LCB7fSk7XHJcbiAgICB0aGlzLmRlZmF1bHRJbnB1dHMubmV4dCh7IC4uLnRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpLCAuLi5pbnB1dHMgfSk7XHJcbiAgICB0aGlzLmNsYXNzTmFtZSA9IGAke3RoaXMuZ2V0RHluYW1pY1N0eWxlKHRoaXMuZGVmYXVsdElucHV0cy5nZXRWYWx1ZSgpKX1gO1xyXG4gIH1cclxuXHJcbiAgcHVibGljIG5nT25Jbml0KCk6IHZvaWQge1xyXG4gICAgdGhpcy5jbGFzc05hbWUgPSBgJHt0aGlzLmdldER5bmFtaWNTdHlsZSh0aGlzLmRlZmF1bHRJbnB1dHMuZ2V0VmFsdWUoKSl9YDtcclxuXHJcbiAgICBpZiAodGhpcy52YWx1ZSkge1xyXG4gICAgICB0aGlzLm1vZGUgPSBcImRldGVybWluYXRlXCI7XHJcbiAgICB9XHJcbiAgfVxyXG4gIGdldER5bmFtaWNTdHlsZShpbnB1dHMpIHtcclxuICAgIHJldHVybiBjc3NgXHJcbiAgICAgICR7dGhpcy51dGlscy5nZXRNYXJnaW5zKGlucHV0cy5tYXJnaW4pfVxyXG4gICAgICAuYmFja092ZXJsYXkge1xyXG4gICAgICAgICAgdG9wOiAwO1xyXG4gICAgICAgICAgbGVmdDogMDtcclxuICAgICAgICAgIHJpZ2h0OiAwO1xyXG4gICAgICAgICAgYm90dG9tOiAwO1xyXG4gICAgICAgICAgcG9zaXRpb246IGZpeGVkO1xyXG4gICAgICAgICAgb3BhY2l0eTogMTtcclxuICAgICAgICAgICR7aW5wdXRzLm92ZXJsYXlcclxuICAgICAgICAgICAgPyBjc3NgXHJcbiAgICAgICAgICAgICAgICBiYWNrZ3JvdW5kLWNvbG9yOiByZ2JhKDAsIDAsIDAsIDAuNyk7XHJcbiAgICAgICAgICAgICAgYFxyXG4gICAgICAgICAgICA6IGNzc2BcclxuICAgICAgICAgICAgICAgIGJhY2tncm91bmQtY29sb3I6IHRyYW5zcGFyZW50O1xyXG4gICAgICAgICAgICAgIGB9XHJcbiAgICAgICAgICB0cmFuc2l0aW9uOiBvcGFjaXR5IDIyNW1zIGN1YmljLWJlemllcigwLjQsIDAsIDAuMiwgMSkgMG1zO1xyXG4gICAgICAgIH1cclxuICAgIGA7XHJcbiAgfVxyXG59XHJcbiJdfQ==