/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/theme.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable, Inject, EventEmitter } from '@angular/core';
import { THEMES, ACTIVE_THEME } from './symbols';
export class ThemeService {
    /**
     * @param {?} themes
     * @param {?} theme
     */
    constructor(themes, theme) {
        this.themes = themes;
        this.theme = theme;
        this.themeChange = new EventEmitter();
    }
    /**
     * @param {?} name
     * @return {?}
     */
    getTheme(name) {
        /** @type {?} */
        const theme = this.themes.find((/**
         * @param {?} t
         * @return {?}
         */
        t => t.name === name));
        if (!theme) {
            throw new Error(`Theme not found: '${name}'`);
        }
        return theme;
    }
    /**
     * @return {?}
     */
    getActiveTheme() {
        return this.getTheme(this.theme);
    }
    /**
     * @param {?} propName
     * @return {?}
     */
    getProperty(propName) {
        return this.getActiveTheme().properties[propName];
    }
    /**
     * @param {?} name
     * @return {?}
     */
    setTheme(name) {
        this.theme = name;
        this.themeChange.emit(this.getActiveTheme());
    }
    /**
     * @param {?} theme
     * @return {?}
     */
    registerTheme(theme) {
        this.themes.push(theme);
    }
    /**
     * @param {?} name
     * @param {?} properties
     * @return {?}
     */
    updateTheme(name, properties) {
        /** @type {?} */
        const theme = this.getTheme(name);
        theme.properties = Object.assign({}, theme.properties, properties);
        if (name === this.theme) {
            this.themeChange.emit(theme);
        }
    }
}
ThemeService.decorators = [
    { type: Injectable }
];
/** @nocollapse */
ThemeService.ctorParameters = () => [
    { type: Array, decorators: [{ type: Inject, args: [THEMES,] }] },
    { type: String, decorators: [{ type: Inject, args: [ACTIVE_THEME,] }] }
];
if (false) {
    /** @type {?} */
    ThemeService.prototype.themeChange;
    /** @type {?} */
    ThemeService.prototype.themes;
    /** @type {?} */
    ThemeService.prototype.theme;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi90aGVtZS90aGVtZS5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ2pFLE9BQU8sRUFBRSxNQUFNLEVBQUUsWUFBWSxFQUFTLE1BQU0sV0FBVyxDQUFDO0FBR3hELE1BQU0sT0FBTyxZQUFZOzs7OztJQUl2QixZQUN5QixNQUFlLEVBQ1QsS0FBYTtRQURuQixXQUFNLEdBQU4sTUFBTSxDQUFTO1FBQ1QsVUFBSyxHQUFMLEtBQUssQ0FBUTtRQUo1QyxnQkFBVyxHQUFHLElBQUksWUFBWSxFQUFTLENBQUM7SUFNeEMsQ0FBQzs7Ozs7SUFFRCxRQUFRLENBQUMsSUFBWTs7Y0FDYixLQUFLLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJOzs7O1FBQUMsQ0FBQyxDQUFDLEVBQUUsQ0FBQyxDQUFDLENBQUMsSUFBSSxLQUFLLElBQUksRUFBQztRQUNwRCxJQUFJLENBQUMsS0FBSyxFQUFFO1lBQ1YsTUFBTSxJQUFJLEtBQUssQ0FBQyxxQkFBcUIsSUFBSSxHQUFHLENBQUMsQ0FBQztTQUMvQztRQUNELE9BQU8sS0FBSyxDQUFDO0lBQ2YsQ0FBQzs7OztJQUVELGNBQWM7UUFDWixPQUFPLElBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ25DLENBQUM7Ozs7O0lBRUQsV0FBVyxDQUFDLFFBQWdCO1FBQzFCLE9BQU8sSUFBSSxDQUFDLGNBQWMsRUFBRSxDQUFDLFVBQVUsQ0FBQyxRQUFRLENBQUMsQ0FBQztJQUNwRCxDQUFDOzs7OztJQUVELFFBQVEsQ0FBQyxJQUFZO1FBQ25CLElBQUksQ0FBQyxLQUFLLEdBQUcsSUFBSSxDQUFDO1FBQ2xCLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFFLElBQUksQ0FBQyxjQUFjLEVBQUUsQ0FBQyxDQUFDO0lBQ2hELENBQUM7Ozs7O0lBRUQsYUFBYSxDQUFDLEtBQVk7UUFDeEIsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDMUIsQ0FBQzs7Ozs7O0lBRUQsV0FBVyxDQUFDLElBQVksRUFBRSxVQUFzQzs7Y0FDeEQsS0FBSyxHQUFHLElBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDO1FBQ2pDLEtBQUssQ0FBQyxVQUFVLHFCQUNYLEtBQUssQ0FBQyxVQUFVLEVBQ2hCLFVBQVUsQ0FDZCxDQUFDO1FBRUYsSUFBSSxJQUFJLEtBQUssSUFBSSxDQUFDLEtBQUssRUFBRTtZQUN2QixJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztTQUM5QjtJQUNILENBQUM7OztZQTlDRixVQUFVOzs7O3dDQU1OLE1BQU0sU0FBQyxNQUFNO3lDQUNiLE1BQU0sU0FBQyxZQUFZOzs7O0lBSnRCLG1DQUF3Qzs7SUFHdEMsOEJBQXNDOztJQUN0Qyw2QkFBMEMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlLCBJbmplY3QsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBUSEVNRVMsIEFDVElWRV9USEVNRSwgVGhlbWUgfSBmcm9tICcuL3N5bWJvbHMnO1xyXG5cclxuQEluamVjdGFibGUoKVxyXG5leHBvcnQgY2xhc3MgVGhlbWVTZXJ2aWNlIHtcclxuXHJcbiAgdGhlbWVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPFRoZW1lPigpO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIEBJbmplY3QoVEhFTUVTKSBwdWJsaWMgdGhlbWVzOiBUaGVtZVtdLFxyXG4gICAgQEluamVjdChBQ1RJVkVfVEhFTUUpIHB1YmxpYyB0aGVtZTogc3RyaW5nXHJcbiAgKSB7XHJcbiAgfVxyXG5cclxuICBnZXRUaGVtZShuYW1lOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IHRoZW1lID0gdGhpcy50aGVtZXMuZmluZCh0ID0+IHQubmFtZSA9PT0gbmFtZSk7XHJcbiAgICBpZiAoIXRoZW1lKSB7XHJcbiAgICAgIHRocm93IG5ldyBFcnJvcihgVGhlbWUgbm90IGZvdW5kOiAnJHtuYW1lfSdgKTtcclxuICAgIH1cclxuICAgIHJldHVybiB0aGVtZTtcclxuICB9XHJcblxyXG4gIGdldEFjdGl2ZVRoZW1lKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0VGhlbWUodGhpcy50aGVtZSk7XHJcbiAgfVxyXG5cclxuICBnZXRQcm9wZXJ0eShwcm9wTmFtZTogc3RyaW5nKSB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRBY3RpdmVUaGVtZSgpLnByb3BlcnRpZXNbcHJvcE5hbWVdO1xyXG4gIH1cclxuXHJcbiAgc2V0VGhlbWUobmFtZTogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRoZW1lID0gbmFtZTtcclxuICAgIHRoaXMudGhlbWVDaGFuZ2UuZW1pdCggdGhpcy5nZXRBY3RpdmVUaGVtZSgpKTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyVGhlbWUodGhlbWU6IFRoZW1lKSB7XHJcbiAgICB0aGlzLnRoZW1lcy5wdXNoKHRoZW1lKTtcclxuICB9XHJcblxyXG4gIHVwZGF0ZVRoZW1lKG5hbWU6IHN0cmluZywgcHJvcGVydGllczogeyBba2V5OiBzdHJpbmddOiBzdHJpbmc7IH0pIHtcclxuICAgIGNvbnN0IHRoZW1lID0gdGhpcy5nZXRUaGVtZShuYW1lKTtcclxuICAgIHRoZW1lLnByb3BlcnRpZXMgPSB7XHJcbiAgICAgIC4uLnRoZW1lLnByb3BlcnRpZXMsXHJcbiAgICAgIC4uLnByb3BlcnRpZXNcclxuICAgIH07XHJcblxyXG4gICAgaWYgKG5hbWUgPT09IHRoaXMudGhlbWUpIHtcclxuICAgICAgdGhpcy50aGVtZUNoYW5nZS5lbWl0KHRoZW1lKTtcclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbiJdfQ==