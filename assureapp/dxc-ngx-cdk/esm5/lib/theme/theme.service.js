/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/theme.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Injectable, Inject, EventEmitter } from '@angular/core';
import { THEMES, ACTIVE_THEME } from './symbols';
var ThemeService = /** @class */ (function () {
    function ThemeService(themes, theme) {
        this.themes = themes;
        this.theme = theme;
        this.themeChange = new EventEmitter();
    }
    /**
     * @param {?} name
     * @return {?}
     */
    ThemeService.prototype.getTheme = /**
     * @param {?} name
     * @return {?}
     */
    function (name) {
        /** @type {?} */
        var theme = this.themes.find((/**
         * @param {?} t
         * @return {?}
         */
        function (t) { return t.name === name; }));
        if (!theme) {
            throw new Error("Theme not found: '" + name + "'");
        }
        return theme;
    };
    /**
     * @return {?}
     */
    ThemeService.prototype.getActiveTheme = /**
     * @return {?}
     */
    function () {
        return this.getTheme(this.theme);
    };
    /**
     * @param {?} propName
     * @return {?}
     */
    ThemeService.prototype.getProperty = /**
     * @param {?} propName
     * @return {?}
     */
    function (propName) {
        return this.getActiveTheme().properties[propName];
    };
    /**
     * @param {?} name
     * @return {?}
     */
    ThemeService.prototype.setTheme = /**
     * @param {?} name
     * @return {?}
     */
    function (name) {
        this.theme = name;
        this.themeChange.emit(this.getActiveTheme());
    };
    /**
     * @param {?} theme
     * @return {?}
     */
    ThemeService.prototype.registerTheme = /**
     * @param {?} theme
     * @return {?}
     */
    function (theme) {
        this.themes.push(theme);
    };
    /**
     * @param {?} name
     * @param {?} properties
     * @return {?}
     */
    ThemeService.prototype.updateTheme = /**
     * @param {?} name
     * @param {?} properties
     * @return {?}
     */
    function (name, properties) {
        /** @type {?} */
        var theme = this.getTheme(name);
        theme.properties = tslib_1.__assign({}, theme.properties, properties);
        if (name === this.theme) {
            this.themeChange.emit(theme);
        }
    };
    ThemeService.decorators = [
        { type: Injectable }
    ];
    /** @nocollapse */
    ThemeService.ctorParameters = function () { return [
        { type: Array, decorators: [{ type: Inject, args: [THEMES,] }] },
        { type: String, decorators: [{ type: Inject, args: [ACTIVE_THEME,] }] }
    ]; };
    return ThemeService;
}());
export { ThemeService };
if (false) {
    /** @type {?} */
    ThemeService.prototype.themeChange;
    /** @type {?} */
    ThemeService.prototype.themes;
    /** @type {?} */
    ThemeService.prototype.theme;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi90aGVtZS90aGVtZS5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNqRSxPQUFPLEVBQUUsTUFBTSxFQUFFLFlBQVksRUFBUyxNQUFNLFdBQVcsQ0FBQztBQUV4RDtJQUtFLHNCQUN5QixNQUFlLEVBQ1QsS0FBYTtRQURuQixXQUFNLEdBQU4sTUFBTSxDQUFTO1FBQ1QsVUFBSyxHQUFMLEtBQUssQ0FBUTtRQUo1QyxnQkFBVyxHQUFHLElBQUksWUFBWSxFQUFTLENBQUM7SUFNeEMsQ0FBQzs7Ozs7SUFFRCwrQkFBUTs7OztJQUFSLFVBQVMsSUFBWTs7WUFDYixLQUFLLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJOzs7O1FBQUMsVUFBQSxDQUFDLElBQUksT0FBQSxDQUFDLENBQUMsSUFBSSxLQUFLLElBQUksRUFBZixDQUFlLEVBQUM7UUFDcEQsSUFBSSxDQUFDLEtBQUssRUFBRTtZQUNWLE1BQU0sSUFBSSxLQUFLLENBQUMsdUJBQXFCLElBQUksTUFBRyxDQUFDLENBQUM7U0FDL0M7UUFDRCxPQUFPLEtBQUssQ0FBQztJQUNmLENBQUM7Ozs7SUFFRCxxQ0FBYzs7O0lBQWQ7UUFDRSxPQUFPLElBQUksQ0FBQyxRQUFRLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ25DLENBQUM7Ozs7O0lBRUQsa0NBQVc7Ozs7SUFBWCxVQUFZLFFBQWdCO1FBQzFCLE9BQU8sSUFBSSxDQUFDLGNBQWMsRUFBRSxDQUFDLFVBQVUsQ0FBQyxRQUFRLENBQUMsQ0FBQztJQUNwRCxDQUFDOzs7OztJQUVELCtCQUFROzs7O0lBQVIsVUFBUyxJQUFZO1FBQ25CLElBQUksQ0FBQyxLQUFLLEdBQUcsSUFBSSxDQUFDO1FBQ2xCLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFFLElBQUksQ0FBQyxjQUFjLEVBQUUsQ0FBQyxDQUFDO0lBQ2hELENBQUM7Ozs7O0lBRUQsb0NBQWE7Ozs7SUFBYixVQUFjLEtBQVk7UUFDeEIsSUFBSSxDQUFDLE1BQU0sQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDMUIsQ0FBQzs7Ozs7O0lBRUQsa0NBQVc7Ozs7O0lBQVgsVUFBWSxJQUFZLEVBQUUsVUFBc0M7O1lBQ3hELEtBQUssR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDLElBQUksQ0FBQztRQUNqQyxLQUFLLENBQUMsVUFBVSx3QkFDWCxLQUFLLENBQUMsVUFBVSxFQUNoQixVQUFVLENBQ2QsQ0FBQztRQUVGLElBQUksSUFBSSxLQUFLLElBQUksQ0FBQyxLQUFLLEVBQUU7WUFDdkIsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7U0FDOUI7SUFDSCxDQUFDOztnQkE5Q0YsVUFBVTs7Ozs0Q0FNTixNQUFNLFNBQUMsTUFBTTs2Q0FDYixNQUFNLFNBQUMsWUFBWTs7SUF5Q3hCLG1CQUFDO0NBQUEsQUFoREQsSUFnREM7U0EvQ1ksWUFBWTs7O0lBRXZCLG1DQUF3Qzs7SUFHdEMsOEJBQXNDOztJQUN0Qyw2QkFBMEMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlLCBJbmplY3QsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBUSEVNRVMsIEFDVElWRV9USEVNRSwgVGhlbWUgfSBmcm9tICcuL3N5bWJvbHMnO1xyXG5cclxuQEluamVjdGFibGUoKVxyXG5leHBvcnQgY2xhc3MgVGhlbWVTZXJ2aWNlIHtcclxuXHJcbiAgdGhlbWVDaGFuZ2UgPSBuZXcgRXZlbnRFbWl0dGVyPFRoZW1lPigpO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIEBJbmplY3QoVEhFTUVTKSBwdWJsaWMgdGhlbWVzOiBUaGVtZVtdLFxyXG4gICAgQEluamVjdChBQ1RJVkVfVEhFTUUpIHB1YmxpYyB0aGVtZTogc3RyaW5nXHJcbiAgKSB7XHJcbiAgfVxyXG5cclxuICBnZXRUaGVtZShuYW1lOiBzdHJpbmcpIHtcclxuICAgIGNvbnN0IHRoZW1lID0gdGhpcy50aGVtZXMuZmluZCh0ID0+IHQubmFtZSA9PT0gbmFtZSk7XHJcbiAgICBpZiAoIXRoZW1lKSB7XHJcbiAgICAgIHRocm93IG5ldyBFcnJvcihgVGhlbWUgbm90IGZvdW5kOiAnJHtuYW1lfSdgKTtcclxuICAgIH1cclxuICAgIHJldHVybiB0aGVtZTtcclxuICB9XHJcblxyXG4gIGdldEFjdGl2ZVRoZW1lKCkge1xyXG4gICAgcmV0dXJuIHRoaXMuZ2V0VGhlbWUodGhpcy50aGVtZSk7XHJcbiAgfVxyXG5cclxuICBnZXRQcm9wZXJ0eShwcm9wTmFtZTogc3RyaW5nKSB7XHJcbiAgICByZXR1cm4gdGhpcy5nZXRBY3RpdmVUaGVtZSgpLnByb3BlcnRpZXNbcHJvcE5hbWVdO1xyXG4gIH1cclxuXHJcbiAgc2V0VGhlbWUobmFtZTogc3RyaW5nKSB7XHJcbiAgICB0aGlzLnRoZW1lID0gbmFtZTtcclxuICAgIHRoaXMudGhlbWVDaGFuZ2UuZW1pdCggdGhpcy5nZXRBY3RpdmVUaGVtZSgpKTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyVGhlbWUodGhlbWU6IFRoZW1lKSB7XHJcbiAgICB0aGlzLnRoZW1lcy5wdXNoKHRoZW1lKTtcclxuICB9XHJcblxyXG4gIHVwZGF0ZVRoZW1lKG5hbWU6IHN0cmluZywgcHJvcGVydGllczogeyBba2V5OiBzdHJpbmddOiBzdHJpbmc7IH0pIHtcclxuICAgIGNvbnN0IHRoZW1lID0gdGhpcy5nZXRUaGVtZShuYW1lKTtcclxuICAgIHRoZW1lLnByb3BlcnRpZXMgPSB7XHJcbiAgICAgIC4uLnRoZW1lLnByb3BlcnRpZXMsXHJcbiAgICAgIC4uLnByb3BlcnRpZXNcclxuICAgIH07XHJcblxyXG4gICAgaWYgKG5hbWUgPT09IHRoaXMudGhlbWUpIHtcclxuICAgICAgdGhpcy50aGVtZUNoYW5nZS5lbWl0KHRoZW1lKTtcclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbiJdfQ==