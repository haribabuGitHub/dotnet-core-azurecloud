/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/theme.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import * as tslib_1 from "tslib";
import { Directive, ElementRef, Inject } from '@angular/core';
import { ThemeService } from './theme.service';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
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
        var _this = this;
        /** @type {?} */
        var active = this._themeService.getActiveTheme();
        if (active) {
            this.updateTheme(active);
        }
        this._themeService.themeChange
            .pipe(takeUntil(this._destroy$))
            .subscribe((/**
         * @param {?} theme
         * @return {?}
         */
        function (theme) {
            _this.updateTheme(theme);
        }));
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
        var e_1, _a;
        for (var key in theme.properties) {
            this._elementRef.nativeElement.style.setProperty(key, theme.properties[key]);
        }
        try {
            // remove old theme
            for (var _b = tslib_1.__values(this._themeService.theme), _c = _b.next(); !_c.done; _c = _b.next()) {
                var name_1 = _c.value;
                this._elementRef.nativeElement.classList.remove(name_1 + "-theme");
            }
        }
        catch (e_1_1) { e_1 = { error: e_1_1 }; }
        finally {
            try {
                if (_c && !_c.done && (_a = _b.return)) _a.call(_b);
            }
            finally { if (e_1) throw e_1.error; }
        }
        // alias element with theme name
        this._elementRef.nativeElement.classList.add(theme.name + "-theme");
    };
    ThemeDirective.decorators = [
        { type: Directive, args: [{
                    selector: '[theme]'
                },] }
    ];
    /** @nocollapse */
    ThemeDirective.ctorParameters = function () { return [
        { type: ElementRef },
        { type: ThemeService, decorators: [{ type: Inject, args: ['ThemeService',] }] }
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL3RoZW1lL3RoZW1lLmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7Ozs7QUFBQSxPQUFPLEVBQUUsU0FBUyxFQUFxQixVQUFVLEVBQUUsTUFBTSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ2pGLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQy9CLE9BQU8sRUFBRSxTQUFTLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUczQztJQU9FLHdCQUNVLFdBQXVCLEVBQ0UsYUFBMkI7UUFEcEQsZ0JBQVcsR0FBWCxXQUFXLENBQVk7UUFDRSxrQkFBYSxHQUFiLGFBQWEsQ0FBYztRQUp0RCxjQUFTLEdBQUcsSUFBSSxPQUFPLEVBQUUsQ0FBQztJQUsvQixDQUFDOzs7O0lBRUosaUNBQVE7OztJQUFSO1FBQUEsaUJBWUM7O1lBWE8sTUFBTSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsY0FBYyxFQUFFO1FBQ2xELElBQUksTUFBTSxFQUFFO1lBQ1YsSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQztTQUMxQjtRQUVELElBQUksQ0FBQyxhQUFhLENBQUMsV0FBVzthQUMzQixJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksQ0FBQyxTQUFTLENBQUMsQ0FBQzthQUMvQixTQUFTOzs7O1FBQUMsVUFBQyxLQUFZO1lBQ3BCLEtBQUksQ0FBQyxXQUFXLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDMUIsQ0FBQyxFQUNGLENBQUM7SUFDTixDQUFDOzs7O0lBRUQsb0NBQVc7OztJQUFYO1FBQ0UsSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLEVBQUUsQ0FBQztRQUN0QixJQUFJLENBQUMsU0FBUyxDQUFDLFFBQVEsRUFBRSxDQUFDO0lBQzVCLENBQUM7Ozs7O0lBRUQsb0NBQVc7Ozs7SUFBWCxVQUFZLEtBQVk7O1FBQ3RCLEtBQUssSUFBTSxHQUFHLElBQUksS0FBSyxDQUFDLFVBQVUsRUFBRTtZQUNsQyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDLEdBQUcsRUFBRSxLQUFLLENBQUMsVUFBVSxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7U0FDOUU7O1lBRUQsbUJBQW1CO1lBQ25CLEtBQW1CLElBQUEsS0FBQSxpQkFBQSxJQUFJLENBQUMsYUFBYSxDQUFDLEtBQUssQ0FBQSxnQkFBQSw0QkFBRTtnQkFBeEMsSUFBTSxNQUFJLFdBQUE7Z0JBQ2IsSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsU0FBUyxDQUFDLE1BQU0sQ0FBSSxNQUFJLFdBQVEsQ0FBQyxDQUFDO2FBQ2xFOzs7Ozs7Ozs7UUFFRCxnQ0FBZ0M7UUFDaEMsSUFBSSxDQUFDLFdBQVcsQ0FBQyxhQUFhLENBQUMsU0FBUyxDQUFDLEdBQUcsQ0FBSSxLQUFLLENBQUMsSUFBSSxXQUFRLENBQUMsQ0FBQztJQUN0RSxDQUFDOztnQkEzQ0YsU0FBUyxTQUFDO29CQUNULFFBQVEsRUFBRSxTQUFTO2lCQUNwQjs7OztnQkFSc0MsVUFBVTtnQkFDeEMsWUFBWSx1QkFjaEIsTUFBTSxTQUFFLGNBQWM7O0lBb0MzQixxQkFBQztDQUFBLEFBN0NELElBNkNDO1NBMUNZLGNBQWM7Ozs7OztJQUV6QixtQ0FBa0M7Ozs7O0lBR2hDLHFDQUErQjs7Ozs7SUFDL0IsdUNBQTREIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgRGlyZWN0aXZlLCBPbkluaXQsIE9uRGVzdHJveSwgRWxlbWVudFJlZiwgSW5qZWN0IH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFRoZW1lU2VydmljZSB9IGZyb20gJy4vdGhlbWUuc2VydmljZSc7XHJcbmltcG9ydCB7IFN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgdGFrZVVudGlsIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBUaGVtZSB9IGZyb20gJy4vc3ltYm9scyc7XHJcblxyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogJ1t0aGVtZV0nXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUaGVtZURpcmVjdGl2ZSBpbXBsZW1lbnRzIE9uSW5pdCwgT25EZXN0cm95IHtcclxuXHJcbiAgcHJpdmF0ZSBfZGVzdHJveSQgPSBuZXcgU3ViamVjdCgpO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgX2VsZW1lbnRSZWY6IEVsZW1lbnRSZWYsXHJcbiAgICBASW5qZWN0ICgnVGhlbWVTZXJ2aWNlJykgcHJpdmF0ZSBfdGhlbWVTZXJ2aWNlOiBUaGVtZVNlcnZpY2VcclxuICApIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgY29uc3QgYWN0aXZlID0gdGhpcy5fdGhlbWVTZXJ2aWNlLmdldEFjdGl2ZVRoZW1lKCk7XHJcbiAgICBpZiAoYWN0aXZlKSB7XHJcbiAgICAgIHRoaXMudXBkYXRlVGhlbWUoYWN0aXZlKTtcclxuICAgIH1cclxuXHJcbiAgICB0aGlzLl90aGVtZVNlcnZpY2UudGhlbWVDaGFuZ2VcclxuICAgICAgLnBpcGUodGFrZVVudGlsKHRoaXMuX2Rlc3Ryb3kkKSlcclxuICAgICAgLnN1YnNjcmliZSgodGhlbWU6IFRoZW1lKSA9PiB7XHJcbiAgICAgICAgICB0aGlzLnVwZGF0ZVRoZW1lKHRoZW1lKTtcclxuICAgICAgICB9IFxyXG4gICAgICApO1xyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLl9kZXN0cm95JC5uZXh0KCk7XHJcbiAgICB0aGlzLl9kZXN0cm95JC5jb21wbGV0ZSgpO1xyXG4gIH1cclxuXHJcbiAgdXBkYXRlVGhlbWUodGhlbWU6IFRoZW1lKSB7XHJcbiAgICBmb3IgKGNvbnN0IGtleSBpbiB0aGVtZS5wcm9wZXJ0aWVzKSB7XHJcbiAgICAgIHRoaXMuX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5zdHlsZS5zZXRQcm9wZXJ0eShrZXksIHRoZW1lLnByb3BlcnRpZXNba2V5XSk7XHJcbiAgICB9XHJcblxyXG4gICAgLy8gcmVtb3ZlIG9sZCB0aGVtZVxyXG4gICAgZm9yIChjb25zdCBuYW1lIG9mIHRoaXMuX3RoZW1lU2VydmljZS50aGVtZSkge1xyXG4gICAgICB0aGlzLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuY2xhc3NMaXN0LnJlbW92ZShgJHtuYW1lfS10aGVtZWApO1xyXG4gICAgfVxyXG5cclxuICAgIC8vIGFsaWFzIGVsZW1lbnQgd2l0aCB0aGVtZSBuYW1lXHJcbiAgICB0aGlzLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuY2xhc3NMaXN0LmFkZChgJHt0aGVtZS5uYW1lfS10aGVtZWApO1xyXG4gIH1cclxuXHJcbn1cclxuIl19