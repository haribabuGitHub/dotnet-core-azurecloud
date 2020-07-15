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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL0BkaWFhcy9keGMtbmd4LWNkay8iLCJzb3VyY2VzIjpbImxpYi90aGVtZS90aGVtZS5zZXJ2aWNlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFVBQVUsRUFBVSxZQUFZLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFHakU7SUFNRTtRQUhBLGdCQUFXLEdBQUcsSUFBSSxZQUFZLEVBQVMsQ0FBQztJQUd6QixDQUFDOzs7O0lBRWhCLCtCQUFROzs7SUFBUjtRQUNFLE9BQU8sSUFBSSxDQUFDLEtBQUssQ0FBQztJQUNwQixDQUFDOzs7OztJQUVELGtDQUFXOzs7O0lBQVgsVUFBWSxRQUFnQjtRQUMxQixPQUFPLElBQUksQ0FBQyxLQUFLLENBQUMsVUFBVSxDQUFDLFFBQVEsQ0FBQyxDQUFDO0lBQ3pDLENBQUM7Ozs7O0lBRUQsb0NBQWE7Ozs7SUFBYixVQUFjLEtBQVk7UUFDeEIsSUFBSSxDQUFDLEtBQUssR0FBRyxLQUFLLENBQUM7UUFDbkIsSUFBSSxDQUFDLFdBQVcsQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFDLEtBQUssQ0FBQyxDQUFDO0lBQ3BDLENBQUM7O2dCQW5CRixVQUFVOzs7O0lBcUJYLG1CQUFDO0NBQUEsQUFyQkQsSUFxQkM7U0FwQlksWUFBWTs7O0lBRXZCLG1DQUF3Qzs7SUFDeEMsNkJBQWEiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBJbmplY3RhYmxlLCBJbmplY3QsIEV2ZW50RW1pdHRlciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBUaGVtZSB9IGZyb20gJy4vc3ltYm9scyc7XHJcblxyXG5ASW5qZWN0YWJsZSgpXHJcbmV4cG9ydCBjbGFzcyBUaGVtZVNlcnZpY2Uge1xyXG5cclxuICB0aGVtZUNoYW5nZSA9IG5ldyBFdmVudEVtaXR0ZXI8VGhlbWU+KCk7XHJcbiAgdGhlbWU6IFRoZW1lO1xyXG5cclxuICBjb25zdHJ1Y3RvcigpIHt9XHJcblxyXG4gIGdldFRoZW1lKCkge1xyXG4gICAgcmV0dXJuIHRoaXMudGhlbWU7XHJcbiAgfVxyXG5cclxuICBnZXRQcm9wZXJ0eShwcm9wTmFtZTogc3RyaW5nKSB7XHJcbiAgICByZXR1cm4gdGhpcy50aGVtZS5wcm9wZXJ0aWVzW3Byb3BOYW1lXTtcclxuICB9XHJcblxyXG4gIHJlZ2lzdGVyVGhlbWUodGhlbWU6IFRoZW1lKSB7XHJcbiAgICB0aGlzLnRoZW1lID0gdGhlbWU7XHJcbiAgICB0aGlzLnRoZW1lQ2hhbmdlLmVtaXQodGhpcy50aGVtZSk7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=