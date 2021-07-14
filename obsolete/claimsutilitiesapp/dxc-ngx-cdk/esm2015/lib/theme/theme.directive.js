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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vZHhjLW5neC1jZGsvIiwic291cmNlcyI6WyJsaWIvdGhlbWUvdGhlbWUuZGlyZWN0aXZlLnRzIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiI7Ozs7O0FBQUEsT0FBTyxFQUFFLFNBQVMsRUFBcUIsVUFBVSxFQUFFLE1BQU0sRUFBRSxRQUFRLEVBQUUsTUFBTSxlQUFlLENBQUM7QUFDM0YsT0FBTyxFQUFFLFlBQVksRUFBRSxNQUFNLGlCQUFpQixDQUFDO0FBQy9DLE9BQU8sRUFBRSxPQUFPLEVBQUUsTUFBTSxNQUFNLENBQUM7QUFPL0IsTUFBTSxPQUFPLGNBQWM7Ozs7O0lBSXpCLFlBQ1UsV0FBdUIsRUFDYyxhQUEyQjtRQURoRSxnQkFBVyxHQUFYLFdBQVcsQ0FBWTtRQUNjLGtCQUFhLEdBQWIsYUFBYSxDQUFjO1FBSmxFLGNBQVMsR0FBRyxJQUFJLE9BQU8sRUFBRSxDQUFDO0lBSy9CLENBQUM7Ozs7SUFFSixRQUFRO1FBQ04sSUFBSSxDQUFDLFFBQVEsRUFBRSxDQUFDO0lBQ2xCLENBQUM7Ozs7SUFFRCxXQUFXO1FBQ1QsSUFBSSxDQUFDLFNBQVMsQ0FBQyxJQUFJLEVBQUUsQ0FBQztRQUN0QixJQUFJLENBQUMsU0FBUyxDQUFDLFFBQVEsRUFBRSxDQUFDO0lBQzVCLENBQUM7Ozs7O0lBRUQsV0FBVyxDQUFDLEtBQVk7UUFDdEIsS0FBSyxNQUFNLEdBQUcsSUFBSSxLQUFLLENBQUMsVUFBVSxFQUFFO1lBQ2xDLElBQUksQ0FBQyxXQUFXLENBQUMsYUFBYSxDQUFDLEtBQUssQ0FBQyxXQUFXLENBQUMsR0FBRyxFQUFFLEtBQUssQ0FBQyxVQUFVLENBQUMsR0FBRyxDQUFDLENBQUMsQ0FBQztTQUM5RTtJQUNILENBQUM7Ozs7O0lBRU8sUUFBUTtRQUNkLElBQUksSUFBSSxDQUFDLGFBQWEsS0FBSyxJQUFJLElBQUksSUFBSSxDQUFDLGFBQWEsS0FBSSxTQUFTLEVBQUM7O2tCQUMzRCxNQUFNLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxRQUFRLEVBQUU7WUFDNUMsSUFBSSxNQUFNLEVBQUU7Z0JBQ1YsSUFBSSxDQUFDLFdBQVcsQ0FBQyxNQUFNLENBQUMsQ0FBQzthQUMxQjtZQUVELElBQUksQ0FBQyxhQUFhLENBQUMsV0FBVztpQkFDM0IsU0FBUzs7OztZQUFDLENBQUMsS0FBWSxFQUFFLEVBQUU7Z0JBQ3hCLElBQUksQ0FBQyxXQUFXLENBQUMsS0FBSyxDQUFDLENBQUM7WUFDMUIsQ0FBQyxFQUNGLENBQUM7U0FDTDtJQUNILENBQUM7OztZQXhDRixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLFNBQVM7YUFDcEI7Ozs7WUFSc0MsVUFBVTtZQUN4QyxZQUFZLHVCQWNoQixRQUFRLFlBQUksTUFBTSxTQUFFLGNBQWM7Ozs7Ozs7SUFKckMsbUNBQWtDOzs7OztJQUdoQyxxQ0FBK0I7Ozs7O0lBQy9CLHVDQUF3RSIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IERpcmVjdGl2ZSwgT25Jbml0LCBPbkRlc3Ryb3ksIEVsZW1lbnRSZWYsIEluamVjdCwgT3B0aW9uYWwgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgVGhlbWVTZXJ2aWNlIH0gZnJvbSAnLi90aGVtZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgU3ViamVjdCB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyB0YWtlVW50aWwgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IFRoZW1lIH0gZnJvbSAnLi9zeW1ib2xzJztcclxuXHJcbkBEaXJlY3RpdmUoe1xyXG4gIHNlbGVjdG9yOiAnW3RoZW1lXSdcclxufSlcclxuZXhwb3J0IGNsYXNzIFRoZW1lRGlyZWN0aXZlIGltcGxlbWVudHMgT25Jbml0LCBPbkRlc3Ryb3kge1xyXG5cclxuICBwcml2YXRlIF9kZXN0cm95JCA9IG5ldyBTdWJqZWN0KCk7XHJcblxyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSBfZWxlbWVudFJlZjogRWxlbWVudFJlZixcclxuICAgIEBPcHRpb25hbCgpIEBJbmplY3QgKCdUaGVtZVNlcnZpY2UnKSBwcml2YXRlIF90aGVtZVNlcnZpY2U6IFRoZW1lU2VydmljZVxyXG4gICkge31cclxuXHJcbiAgbmdPbkluaXQoKSB7XHJcbiAgICB0aGlzLmdldFRoZW1lKCk7XHJcbiAgfVxyXG5cclxuICBuZ09uRGVzdHJveSgpIHtcclxuICAgIHRoaXMuX2Rlc3Ryb3kkLm5leHQoKTtcclxuICAgIHRoaXMuX2Rlc3Ryb3kkLmNvbXBsZXRlKCk7XHJcbiAgfVxyXG5cclxuICB1cGRhdGVUaGVtZSh0aGVtZTogVGhlbWUpIHtcclxuICAgIGZvciAoY29uc3Qga2V5IGluIHRoZW1lLnByb3BlcnRpZXMpIHtcclxuICAgICAgdGhpcy5fZWxlbWVudFJlZi5uYXRpdmVFbGVtZW50LnN0eWxlLnNldFByb3BlcnR5KGtleSwgdGhlbWUucHJvcGVydGllc1trZXldKTtcclxuICAgIH1cclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2V0VGhlbWUoKTp2b2lkIHtcclxuICAgIGlmICh0aGlzLl90aGVtZVNlcnZpY2UgIT09IG51bGwgJiYgdGhpcy5fdGhlbWVTZXJ2aWNlIT09IHVuZGVmaW5lZCl7XHJcbiAgICAgIGNvbnN0IGFjdGl2ZSA9IHRoaXMuX3RoZW1lU2VydmljZS5nZXRUaGVtZSgpO1xyXG4gICAgICBpZiAoYWN0aXZlKSB7XHJcbiAgICAgICAgdGhpcy51cGRhdGVUaGVtZShhY3RpdmUpO1xyXG4gICAgICB9XHJcblxyXG4gICAgICB0aGlzLl90aGVtZVNlcnZpY2UudGhlbWVDaGFuZ2VcclxuICAgICAgICAuc3Vic2NyaWJlKCh0aGVtZTogVGhlbWUpID0+IHtcclxuICAgICAgICAgICAgdGhpcy51cGRhdGVUaGVtZSh0aGVtZSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgKTtcclxuICAgIH1cclxuICB9XHJcbn1cclxuIl19