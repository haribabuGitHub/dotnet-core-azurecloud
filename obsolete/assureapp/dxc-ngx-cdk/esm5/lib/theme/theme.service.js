/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/theme.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable, EventEmitter } from '@angular/core';
var ThemeService = /** @class */ (function () {
    function ThemeService() {
        this.themeChange = new EventEmitter();
    }
    /**
     * @return {?}
     */
    ThemeService.prototype.getTheme = /**
     * @return {?}
     */
    function () {
        return this.theme;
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
        return this.theme.properties[propName];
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
        this.theme = theme;
        this.themeChange.emit(this.theme);
    };
    ThemeService.decorators = [
        { type: Injectable }
    ];
    /** @nocollapse */
    ThemeService.ctorParameters = function () { return []; };
    return ThemeService;
}());
export { ThemeService };
if (false) {
    /** @type {?} */
    ThemeService.prototype.themeChange;
    /** @type {?} */
    ThemeService.prototype.theme;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL3RoZW1lL3RoZW1lLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFVLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUdqRTtJQU1FO1FBSEEsZ0JBQVcsR0FBRyxJQUFJLFlBQVksRUFBUyxDQUFDO0lBR3pCLENBQUM7Ozs7SUFFaEIsK0JBQVE7OztJQUFSO1FBQ0UsT0FBTyxJQUFJLENBQUMsS0FBSyxDQUFDO0lBQ3BCLENBQUM7Ozs7O0lBRUQsa0NBQVc7Ozs7SUFBWCxVQUFZLFFBQWdCO1FBQzFCLE9BQU8sSUFBSSxDQUFDLEtBQUssQ0FBQyxVQUFVLENBQUMsUUFBUSxDQUFDLENBQUM7SUFDekMsQ0FBQzs7Ozs7SUFFRCxvQ0FBYTs7OztJQUFiLFVBQWMsS0FBWTtRQUN4QixJQUFJLENBQUMsS0FBSyxHQUFHLEtBQUssQ0FBQztRQUNuQixJQUFJLENBQUMsV0FBVyxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7SUFDcEMsQ0FBQzs7Z0JBbkJGLFVBQVU7Ozs7SUFxQlgsbUJBQUM7Q0FBQSxBQXJCRCxJQXFCQztTQXBCWSxZQUFZOzs7SUFFdkIsbUNBQXdDOztJQUN4Qyw2QkFBYSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUsIEluamVjdCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFRoZW1lIH0gZnJvbSAnLi9zeW1ib2xzJztcclxuXHJcbkBJbmplY3RhYmxlKClcclxuZXhwb3J0IGNsYXNzIFRoZW1lU2VydmljZSB7XHJcblxyXG4gIHRoZW1lQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxUaGVtZT4oKTtcclxuICB0aGVtZTogVGhlbWU7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkge31cclxuXHJcbiAgZ2V0VGhlbWUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy50aGVtZTtcclxuICB9XHJcblxyXG4gIGdldFByb3BlcnR5KHByb3BOYW1lOiBzdHJpbmcpIHtcclxuICAgIHJldHVybiB0aGlzLnRoZW1lLnByb3BlcnRpZXNbcHJvcE5hbWVdO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJUaGVtZSh0aGVtZTogVGhlbWUpIHtcclxuICAgIHRoaXMudGhlbWUgPSB0aGVtZTtcclxuICAgIHRoaXMudGhlbWVDaGFuZ2UuZW1pdCh0aGlzLnRoZW1lKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==