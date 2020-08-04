/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/theme.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable, EventEmitter } from '@angular/core';
export class ThemeService {
    constructor() {
        this.themeChange = new EventEmitter();
    }
    /**
     * @return {?}
     */
    getTheme() {
        return this.theme;
    }
    /**
     * @param {?} propName
     * @return {?}
     */
    getProperty(propName) {
        return this.theme.properties[propName];
    }
    /**
     * @param {?} theme
     * @return {?}
     */
    registerTheme(theme) {
        this.theme = theme;
        this.themeChange.emit(this.theme);
    }
}
ThemeService.decorators = [
    { type: Injectable }
];
/** @nocollapse */
ThemeService.ctorParameters = () => [];
if (false) {
    /** @type {?} */
    ThemeService.prototype.themeChange;
    /** @type {?} */
    ThemeService.prototype.theme;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL3RoZW1lL3RoZW1lLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUsVUFBVSxFQUFVLFlBQVksRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUlqRSxNQUFNLE9BQU8sWUFBWTtJQUt2QjtRQUhBLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQVMsQ0FBQztJQUd6QixDQUFDOzs7O0lBRWhCLFFBQVE7UUFDTixPQUFPLElBQUksQ0FBQyxLQUFLLENBQUM7SUFDcEIsQ0FBQzs7Ozs7SUFFRCxXQUFXLENBQUMsUUFBZ0I7UUFDMUIsT0FBTyxJQUFJLENBQUMsS0FBSyxDQUFDLFVBQVUsQ0FBQyxRQUFRLENBQUMsQ0FBQztJQUN6QyxDQUFDOzs7OztJQUVELGFBQWEsQ0FBQyxLQUFZO1FBQ3hCLElBQUksQ0FBQyxLQUFLLEdBQUcsS0FBSyxDQUFDO1FBQ25CLElBQUksQ0FBQyxXQUFXLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNwQyxDQUFDOzs7WUFuQkYsVUFBVTs7Ozs7O0lBR1QsbUNBQXdDOztJQUN4Qyw2QkFBYSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IEluamVjdGFibGUsIEluamVjdCwgRXZlbnRFbWl0dGVyIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFRoZW1lIH0gZnJvbSAnLi9zeW1ib2xzJztcclxuXHJcbkBJbmplY3RhYmxlKClcclxuZXhwb3J0IGNsYXNzIFRoZW1lU2VydmljZSB7XHJcblxyXG4gIHRoZW1lQ2hhbmdlID0gbmV3IEV2ZW50RW1pdHRlcjxUaGVtZT4oKTtcclxuICB0aGVtZTogVGhlbWU7XHJcblxyXG4gIGNvbnN0cnVjdG9yKCkge31cclxuXHJcbiAgZ2V0VGhlbWUoKSB7XHJcbiAgICByZXR1cm4gdGhpcy50aGVtZTtcclxuICB9XHJcblxyXG4gIGdldFByb3BlcnR5KHByb3BOYW1lOiBzdHJpbmcpIHtcclxuICAgIHJldHVybiB0aGlzLnRoZW1lLnByb3BlcnRpZXNbcHJvcE5hbWVdO1xyXG4gIH1cclxuXHJcbiAgcmVnaXN0ZXJUaGVtZSh0aGVtZTogVGhlbWUpIHtcclxuICAgIHRoaXMudGhlbWUgPSB0aGVtZTtcclxuICAgIHRoaXMudGhlbWVDaGFuZ2UuZW1pdCh0aGlzLnRoZW1lKTtcclxuICB9XHJcblxyXG59XHJcbiJdfQ==