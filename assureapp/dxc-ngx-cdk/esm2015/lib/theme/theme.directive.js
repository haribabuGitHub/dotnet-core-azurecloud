/**
 * @fileoverview added by tsickle
 * Generated from: lib/theme/theme.directive.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Directive, ElementRef, Inject, Optional } from '@angular/core';
import { ThemeService } from './theme.service';
import { Subject } from 'rxjs';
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
        this.getTheme();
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
    }
    /**
     * @private
     * @return {?}
     */
    getTheme() {
        if (this._themeService !== null && this._themeService !== undefined) {
            /** @type {?} */
            const active = this._themeService.getTheme();
            if (active) {
                this.updateTheme(active);
            }
            this._themeService.themeChange
                .subscribe((/**
             * @param {?} theme
             * @return {?}
             */
            (theme) => {
                this.updateTheme(theme);
            }));
        }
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
    { type: ThemeService, decorators: [{ type: Optional }, { type: Inject, args: ['ThemeService',] }] }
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL3RoZW1lL3RoZW1lLmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQXFCLFVBQVUsRUFBRSxNQUFNLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNGLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBTy9CLE1BQU0sT0FBTyxjQUFjOzs7OztJQUl6QixZQUNVLFdBQXVCLEVBQ2MsYUFBMkI7UUFEaEUsZ0JBQVcsR0FBWCxXQUFXLENBQVk7UUFDYyxrQkFBYSxHQUFiLGFBQWEsQ0FBYztRQUpsRSxjQUFTLEdBQUcsSUFBSSxPQUFPLEVBQUUsQ0FBQztJQUsvQixDQUFDOzs7O0lBRUosUUFBUTtRQUNOLElBQUksQ0FBQyxRQUFRLEVBQUUsQ0FBQztJQUNsQixDQUFDOzs7O0lBRUQsV0FBVztRQUNULElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxFQUFFLENBQUM7UUFDdEIsSUFBSSxDQUFDLFNBQVMsQ0FBQyxRQUFRLEVBQUUsQ0FBQztJQUM1QixDQUFDOzs7OztJQUVELFdBQVcsQ0FBQyxLQUFZO1FBQ3RCLEtBQUssTUFBTSxHQUFHLElBQUksS0FBSyxDQUFDLFVBQVUsRUFBRTtZQUNsQyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDLEdBQUcsRUFBRSxLQUFLLENBQUMsVUFBVSxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7U0FDOUU7SUFDSCxDQUFDOzs7OztJQUVPLFFBQVE7UUFDZCxJQUFJLElBQUksQ0FBQyxhQUFhLEtBQUssSUFBSSxJQUFJLElBQUksQ0FBQyxhQUFhLEtBQUksU0FBUyxFQUFDOztrQkFDM0QsTUFBTSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFO1lBQzVDLElBQUksTUFBTSxFQUFFO2dCQUNWLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7YUFDMUI7WUFFRCxJQUFJLENBQUMsYUFBYSxDQUFDLFdBQVc7aUJBQzNCLFNBQVM7Ozs7WUFBQyxDQUFDLEtBQVksRUFBRSxFQUFFO2dCQUN4QixJQUFJLENBQUMsV0FBVyxDQUFDLEtBQUssQ0FBQyxDQUFDO1lBQzFCLENBQUMsRUFDRixDQUFDO1NBQ0w7SUFDSCxDQUFDOzs7WUF4Q0YsU0FBUyxTQUFDO2dCQUNULFFBQVEsRUFBRSxTQUFTO2FBQ3BCOzs7O1lBUnNDLFVBQVU7WUFDeEMsWUFBWSx1QkFjaEIsUUFBUSxZQUFJLE1BQU0sU0FBRSxjQUFjOzs7Ozs7O0lBSnJDLG1DQUFrQzs7Ozs7SUFHaEMscUNBQStCOzs7OztJQUMvQix1Q0FBd0UiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBEaXJlY3RpdmUsIE9uSW5pdCwgT25EZXN0cm95LCBFbGVtZW50UmVmLCBJbmplY3QsIE9wdGlvbmFsIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IFRoZW1lU2VydmljZSB9IGZyb20gJy4vdGhlbWUuc2VydmljZSc7XHJcbmltcG9ydCB7IFN1YmplY3QgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgdGFrZVVudGlsIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBUaGVtZSB9IGZyb20gJy4vc3ltYm9scyc7XHJcblxyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogJ1t0aGVtZV0nXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUaGVtZURpcmVjdGl2ZSBpbXBsZW1lbnRzIE9uSW5pdCwgT25EZXN0cm95IHtcclxuXHJcbiAgcHJpdmF0ZSBfZGVzdHJveSQgPSBuZXcgU3ViamVjdCgpO1xyXG5cclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgX2VsZW1lbnRSZWY6IEVsZW1lbnRSZWYsXHJcbiAgICBAT3B0aW9uYWwoKSBASW5qZWN0ICgnVGhlbWVTZXJ2aWNlJykgcHJpdmF0ZSBfdGhlbWVTZXJ2aWNlOiBUaGVtZVNlcnZpY2VcclxuICApIHt9XHJcblxyXG4gIG5nT25Jbml0KCkge1xyXG4gICAgdGhpcy5nZXRUaGVtZSgpO1xyXG4gIH1cclxuXHJcbiAgbmdPbkRlc3Ryb3koKSB7XHJcbiAgICB0aGlzLl9kZXN0cm95JC5uZXh0KCk7XHJcbiAgICB0aGlzLl9kZXN0cm95JC5jb21wbGV0ZSgpO1xyXG4gIH1cclxuXHJcbiAgdXBkYXRlVGhlbWUodGhlbWU6IFRoZW1lKSB7XHJcbiAgICBmb3IgKGNvbnN0IGtleSBpbiB0aGVtZS5wcm9wZXJ0aWVzKSB7XHJcbiAgICAgIHRoaXMuX2VsZW1lbnRSZWYubmF0aXZlRWxlbWVudC5zdHlsZS5zZXRQcm9wZXJ0eShrZXksIHRoZW1lLnByb3BlcnRpZXNba2V5XSk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxuICBwcml2YXRlIGdldFRoZW1lKCk6dm9pZCB7XHJcbiAgICBpZiAodGhpcy5fdGhlbWVTZXJ2aWNlICE9PSBudWxsICYmIHRoaXMuX3RoZW1lU2VydmljZSE9PSB1bmRlZmluZWQpe1xyXG4gICAgICBjb25zdCBhY3RpdmUgPSB0aGlzLl90aGVtZVNlcnZpY2UuZ2V0VGhlbWUoKTtcclxuICAgICAgaWYgKGFjdGl2ZSkge1xyXG4gICAgICAgIHRoaXMudXBkYXRlVGhlbWUoYWN0aXZlKTtcclxuICAgICAgfVxyXG5cclxuICAgICAgdGhpcy5fdGhlbWVTZXJ2aWNlLnRoZW1lQ2hhbmdlXHJcbiAgICAgICAgLnN1YnNjcmliZSgodGhlbWU6IFRoZW1lKSA9PiB7XHJcbiAgICAgICAgICAgIHRoaXMudXBkYXRlVGhlbWUodGhlbWUpO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgICk7XHJcbiAgICB9XHJcbiAgfVxyXG59XHJcbiJdfQ==