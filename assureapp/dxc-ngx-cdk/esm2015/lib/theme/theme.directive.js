/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/theme.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Directive, ElementRef, Inject } from '@angular/core';
import { ThemeService } from './theme.service';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
export class ThemeDirective {
    /**
     * @param {?} _elementRef
     * @param {?} _themeService
     */
    constructor(_elementRef, _themeService) {
        this._elementRef = _elementRef;
        this._themeService = _themeService;
        this._destroy$ = new Subject();
    }
    /**
     * @return {?}
     */
    ngOnInit() {
        /** @type {?} */
        const active = this._themeService.getActiveTheme();
        if (active) {
            this.updateTheme(active);
        }
        this._themeService.themeChange
            .pipe(takeUntil(this._destroy$))
            .subscribe((/**
         * @param {?} theme
         * @return {?}
         */
        (theme) => {
            this.updateTheme(theme);
        }));
    }
    /**
     * @return {?}
     */
    ngOnDestroy() {
        this._destroy$.next();
        this._destroy$.complete();
    }
    /**
     * @param {?} theme
     * @return {?}
     */
    updateTheme(theme) {
        for (const key in theme.properties) {
            this._elementRef.nativeElement.style.setProperty(key, theme.properties[key]);
        }
        // remove old theme
        for (const name of this._themeService.theme) {
            this._elementRef.nativeElement.classList.remove(`${name}-theme`);
        }
        // alias element with theme name
        this._elementRef.nativeElement.classList.add(`${theme.name}-theme`);
    }
}
ThemeDirective.decorators = [
    { type: Directive, args: [{
                selector: '[theme]'
            },] }
];
/** @nocollapse */
ThemeDirective.ctorParameters = () => [
    { type: ElementRef },
    { type: ThemeService, decorators: [{ type: Inject, args: ['ThemeService',] }] }
];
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL3RoZW1lL3RoZW1lLmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQXFCLFVBQVUsRUFBRSxNQUFNLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDakYsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFDL0IsT0FBTyxFQUFFLFNBQVMsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBTTNDLE1BQU0sT0FBTyxjQUFjOzs7OztJQUl6QixZQUNVLFdBQXVCLEVBQ0UsYUFBMkI7UUFEcEQsZ0JBQVcsR0FBWCxXQUFXLENBQVk7UUFDRSxrQkFBYSxHQUFiLGFBQWEsQ0FBYztRQUp0RCxjQUFTLEdBQUcsSUFBSSxPQUFPLEVBQUUsQ0FBQztJQUsvQixDQUFDOzs7O0lBRUosUUFBUTs7Y0FDQSxNQUFNLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxjQUFjLEVBQUU7UUFDbEQsSUFBSSxNQUFNLEVBQUU7WUFDVixJQUFJLENBQUMsV0FBVyxDQUFDLE1BQU0sQ0FBQyxDQUFDO1NBQzFCO1FBRUQsSUFBSSxDQUFDLGFBQWEsQ0FBQyxXQUFXO2FBQzNCLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxDQUFDLFNBQVMsQ0FBQyxDQUFDO2FBQy9CLFNBQVM7Ozs7UUFBQyxDQUFDLEtBQVksRUFBRSxFQUFFO1lBQ3hCLElBQUksQ0FBQyxXQUFXLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDMUIsQ0FBQyxFQUNGLENBQUM7SUFDTixDQUFDOzs7O0lBRUQsV0FBVztRQUNULElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxFQUFFLENBQUM7UUFDdEIsSUFBSSxDQUFDLFNBQVMsQ0FBQyxRQUFRLEVBQUUsQ0FBQztJQUM1QixDQUFDOzs7OztJQUVELFdBQVcsQ0FBQyxLQUFZO1FBQ3RCLEtBQUssTUFBTSxHQUFHLElBQUksS0FBSyxDQUFDLFVBQVUsRUFBRTtZQUNsQyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDLEdBQUcsRUFBRSxLQUFLLENBQUMsVUFBVSxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7U0FDOUU7UUFFRCxtQkFBbUI7UUFDbkIsS0FBSyxNQUFNLElBQUksSUFBSSxJQUFJLENBQUMsYUFBYSxDQUFDLEtBQUssRUFBRTtZQUMzQyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxTQUFTLENBQUMsTUFBTSxDQUFDLEdBQUcsSUFBSSxRQUFRLENBQUMsQ0FBQztTQUNsRTtRQUVELGdDQUFnQztRQUNoQyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxTQUFTLENBQUMsR0FBRyxDQUFDLEdBQUcsS0FBSyxDQUFDLElBQUksUUFBUSxDQUFDLENBQUM7SUFDdEUsQ0FBQzs7O1lBM0NGLFNBQVMsU0FBQztnQkFDVCxRQUFRLEVBQUUsU0FBUzthQUNwQjs7OztZQVJzQyxVQUFVO1lBQ3hDLFlBQVksdUJBY2hCLE1BQU0sU0FBRSxjQUFjOzs7Ozs7O0lBSnpCLG1DQUFrQzs7Ozs7SUFHaEMscUNBQStCOzs7OztJQUMvQix1Q0FBNEQiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEaXJlY3RpdmUsIE9uSW5pdCwgT25EZXN0cm95LCBFbGVtZW50UmVmLCBJbmplY3QgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgVGhlbWVTZXJ2aWNlIH0gZnJvbSAnLi90aGVtZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyB0YWtlVW50aWwgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IFRoZW1lIH0gZnJvbSAnLi9zeW1ib2xzJztcclxuXHJcbkBEaXJlY3RpdmUoe1xyXG4gIHNlbGVjdG9yOiAnW3RoZW1lXSdcclxufSlcclxuZXhwb3J0IGNsYXNzIFRoZW1lRGlyZWN0aXZlIGltcGxlbWVudHMgT25Jbml0LCBPbkRlc3Ryb3kge1xyXG5cclxuICBwcml2YXRlIF9kZXN0cm95JCA9IG5ldyBTdWJqZWN0KCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSBfZWxlbWVudFJlZjogRWxlbWVudFJlZixcclxuICAgIEBJbmplY3QgKCdUaGVtZVNlcnZpY2UnKSBwcml2YXRlIF90aGVtZVNlcnZpY2U6IFRoZW1lU2VydmljZVxyXG4gICkge31cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICBjb25zdCBhY3RpdmUgPSB0aGlzLl90aGVtZVNlcnZpY2UuZ2V0QWN0aXZlVGhlbWUoKTtcclxuICAgIGlmIChhY3RpdmUpIHtcclxuICAgICAgdGhpcy51cGRhdGVUaGVtZShhY3RpdmUpO1xyXG4gICAgfVxyXG5cclxuICAgIHRoaXMuX3RoZW1lU2VydmljZS50aGVtZUNoYW5nZVxyXG4gICAgICAucGlwZSh0YWtlVW50aWwodGhpcy5fZGVzdHJveSQpKVxyXG4gICAgICAuc3Vic2NyaWJlKCh0aGVtZTogVGhlbWUpID0+IHtcclxuICAgICAgICAgIHRoaXMudXBkYXRlVGhlbWUodGhlbWUpO1xyXG4gICAgICAgIH0gXHJcbiAgICAgICk7XHJcbiAgfVxyXG5cclxuICBuZ09uRGVzdHJveSgpIHtcclxuICAgIHRoaXMuX2Rlc3Ryb3kkLm5leHQoKTtcclxuICAgIHRoaXMuX2Rlc3Ryb3kkLmNvbXBsZXRlKCk7XHJcbiAgfVxyXG5cclxuICB1cGRhdGVUaGVtZSh0aGVtZTogVGhlbWUpIHtcclxuICAgIGZvciAoY29uc3Qga2V5IGluIHRoZW1lLnByb3BlcnRpZXMpIHtcclxuICAgICAgdGhpcy5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LnN0eWxlLnNldFByb3BlcnR5KGtleSwgdGhlbWUucHJvcGVydGllc1trZXldKTtcclxuICAgIH1cclxuXHJcbiAgICAvLyByZW1vdmUgb2xkIHRoZW1lXHJcbiAgICBmb3IgKGNvbnN0IG5hbWUgb2YgdGhpcy5fdGhlbWVTZXJ2aWNlLnRoZW1lKSB7XHJcbiAgICAgIHRoaXMuX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5jbGFzc0xpc3QucmVtb3ZlKGAke25hbWV9LXRoZW1lYCk7XHJcbiAgICB9XHJcblxyXG4gICAgLy8gYWxpYXMgZWxlbWVudCB3aXRoIHRoZW1lIG5hbWVcclxuICAgIHRoaXMuX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5jbGFzc0xpc3QuYWRkKGAke3RoZW1lLm5hbWV9LXRoZW1lYCk7XHJcbiAgfVxyXG5cclxufVxyXG4iXX0=