/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/theme.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Directive, ElementRef, Inject, Optional } from '@angular/core';
import { ThemeService } from './theme.service';
import { Subject } from 'rxjs';
var ThemeDirective = /** @class */ (function () {
    function ThemeDirective(_elementRef, _themeService) {
        this._elementRef = _elementRef;
        this._themeService = _themeService;
        this._destroy$ = new Subject();
    }
    /**
     * @return {?}
     */
    ThemeDirective.prototype.ngOnInit = /**
     * @return {?}
     */
    function () {
        this.getTheme();
    };
    /**
     * @return {?}
     */
    ThemeDirective.prototype.ngOnDestroy = /**
     * @return {?}
     */
    function () {
        this._destroy$.next();
        this._destroy$.complete();
    };
    /**
     * @param {?} theme
     * @return {?}
     */
    ThemeDirective.prototype.updateTheme = /**
     * @param {?} theme
     * @return {?}
     */
    function (theme) {
        for (var key in theme.properties) {
            this._elementRef.nativeElement.style.setProperty(key, theme.properties[key]);
        }
    };
    /**
     * @private
     * @return {?}
     */
    ThemeDirective.prototype.getTheme = /**
     * @private
     * @return {?}
     */
    function () {
        var _this = this;
        if (this._themeService !== null && this._themeService !== undefined) {
            /** @type {?} */
            var active = this._themeService.getTheme();
            if (active) {
                this.updateTheme(active);
            }
            this._themeService.themeChange
                .subscribe((/**
             * @param {?} theme
             * @return {?}
             */
            function (theme) {
                _this.updateTheme(theme);
            }));
        }
    };
    ThemeDirective.decorators = [
        { type: Directive, args: [{
                    selector: '[theme]'
                },] }
    ];
    /** @nocollapse */
    ThemeDirective.ctorParameters = function () { return [
        { type: ElementRef },
        { type: ThemeService, decorators: [{ type: Optional }, { type: Inject, args: ['ThemeService',] }] }
    ]; };
    return ThemeDirective;
}());
export { ThemeDirective };
if (false) {
    /**
     * @type {?}
     * @private
     */
    ThemeDirective.prototype._destroy$;
    /**
     * @type {?}
     * @private
     */
    ThemeDirective.prototype._elementRef;
    /**
     * @type {?}
     * @private
     */
    ThemeDirective.prototype._themeService;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvdGhlbWUvdGhlbWUuZGlyZWN0aXZlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBcUIsVUFBVSxFQUFFLE1BQU0sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0YsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFJL0I7SUFPRSx3QkFDVSxXQUF1QixFQUNjLGFBQTJCO1FBRGhFLGdCQUFXLEdBQVgsV0FBVyxDQUFZO1FBQ2Msa0JBQWEsR0FBYixhQUFhLENBQWM7UUFKbEUsY0FBUyxHQUFHLElBQUksT0FBTyxFQUFFLENBQUM7SUFLL0IsQ0FBQzs7OztJQUVKLGlDQUFROzs7SUFBUjtRQUNFLElBQUksQ0FBQyxRQUFRLEVBQUUsQ0FBQztJQUNsQixDQUFDOzs7O0lBRUQsb0NBQVc7OztJQUFYO1FBQ0UsSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLEVBQUUsQ0FBQztRQUN0QixJQUFJLENBQUMsU0FBUyxDQUFDLFFBQVEsRUFBRSxDQUFDO0lBQzVCLENBQUM7Ozs7O0lBRUQsb0NBQVc7Ozs7SUFBWCxVQUFZLEtBQVk7UUFDdEIsS0FBSyxJQUFNLEdBQUcsSUFBSSxLQUFLLENBQUMsVUFBVSxFQUFFO1lBQ2xDLElBQUksQ0FBQyxXQUFXLENBQUMsYUFBYSxDQUFDLEtBQUssQ0FBQyxXQUFXLENBQUMsR0FBRyxFQUFFLEtBQUssQ0FBQyxVQUFVLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQztTQUM5RTtJQUNILENBQUM7Ozs7O0lBRU8saUNBQVE7Ozs7SUFBaEI7UUFBQSxpQkFhQztRQVpDLElBQUksSUFBSSxDQUFDLGFBQWEsS0FBSyxJQUFJLElBQUksSUFBSSxDQUFDLGFBQWEsS0FBSSxTQUFTLEVBQUM7O2dCQUMzRCxNQUFNLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUU7WUFDNUMsSUFBSSxNQUFNLEVBQUU7Z0JBQ1YsSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQzthQUMxQjtZQUVELElBQUksQ0FBQyxhQUFhLENBQUMsV0FBVztpQkFDM0IsU0FBUzs7OztZQUFDLFVBQUMsS0FBWTtnQkFDcEIsS0FBSSxDQUFDLFdBQVcsQ0FBQyxLQUFLLENBQUMsQ0FBQztZQUMxQixDQUFDLEVBQ0YsQ0FBQztTQUNMO0lBQ0gsQ0FBQzs7Z0JBeENGLFNBQVMsU0FBQztvQkFDVCxRQUFRLEVBQUUsU0FBUztpQkFDcEI7Ozs7Z0JBUnNDLFVBQVU7Z0JBQ3hDLFlBQVksdUJBY2hCLFFBQVEsWUFBSSxNQUFNLFNBQUUsY0FBYzs7SUFnQ3ZDLHFCQUFDO0NBQUEsQUF6Q0QsSUF5Q0M7U0F0Q1ksY0FBYzs7Ozs7O0lBRXpCLG1DQUFrQzs7Ozs7SUFHaEMscUNBQStCOzs7OztJQUMvQix1Q0FBd0UiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEaXJlY3RpdmUsIE9uSW5pdCwgT25EZXN0cm95LCBFbGVtZW50UmVmLCBJbmplY3QsIE9wdGlvbmFsIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFRoZW1lU2VydmljZSB9IGZyb20gJy4vdGhlbWUuc2VydmljZSc7XHJcbmltcG9ydCB7IFN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgdGFrZVVudGlsIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBUaGVtZSB9IGZyb20gJy4vc3ltYm9scyc7XHJcblxyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogJ1t0aGVtZV0nXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUaGVtZURpcmVjdGl2ZSBpbXBsZW1lbnRzIE9uSW5pdCwgT25EZXN0cm95IHtcclxuXHJcbiAgcHJpdmF0ZSBfZGVzdHJveSQgPSBuZXcgU3ViamVjdCgpO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgX2VsZW1lbnRSZWY6IEVsZW1lbnRSZWYsXHJcbiAgICBAT3B0aW9uYWwoKSBASW5qZWN0ICgnVGhlbWVTZXJ2aWNlJykgcHJpdmF0ZSBfdGhlbWVTZXJ2aWNlOiBUaGVtZVNlcnZpY2VcclxuICApIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5nZXRUaGVtZSgpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLl9kZXN0cm95JC5uZXh0KCk7XHJcbiAgICB0aGlzLl9kZXN0cm95JC5jb21wbGV0ZSgpO1xyXG4gIH1cclxuXHJcbiAgdXBkYXRlVGhlbWUodGhlbWU6IFRoZW1lKSB7XHJcbiAgICBmb3IgKGNvbnN0IGtleSBpbiB0aGVtZS5wcm9wZXJ0aWVzKSB7XHJcbiAgICAgIHRoaXMuX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5zdHlsZS5zZXRQcm9wZXJ0eShrZXksIHRoZW1lLnByb3BlcnRpZXNba2V5XSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldFRoZW1lKCk6dm9pZCB7XHJcbiAgICBpZiAodGhpcy5fdGhlbWVTZXJ2aWNlICE9PSBudWxsICYmIHRoaXMuX3RoZW1lU2VydmljZSE9PSB1bmRlZmluZWQpe1xyXG4gICAgICBjb25zdCBhY3RpdmUgPSB0aGlzLl90aGVtZVNlcnZpY2UuZ2V0VGhlbWUoKTtcclxuICAgICAgaWYgKGFjdGl2ZSkge1xyXG4gICAgICAgIHRoaXMudXBkYXRlVGhlbWUoYWN0aXZlKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgdGhpcy5fdGhlbWVTZXJ2aWNlLnRoZW1lQ2hhbmdlXHJcbiAgICAgICAgLnN1YnNjcmliZSgodGhlbWU6IFRoZW1lKSA9PiB7XHJcbiAgICAgICAgICAgIHRoaXMudXBkYXRlVGhlbWUodGhlbWUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==