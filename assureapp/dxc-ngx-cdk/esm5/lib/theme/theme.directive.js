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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6Im5nOi8vQGRpYWFzL2R4Yy1uZ3gtY2RrLyIsInNvdXJjZXMiOlsibGliL3RoZW1lL3RoZW1lLmRpcmVjdGl2ZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxTQUFTLEVBQXFCLFVBQVUsRUFBRSxNQUFNLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNGLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBSS9CO0lBT0Usd0JBQ1UsV0FBdUIsRUFDYyxhQUEyQjtRQURoRSxnQkFBVyxHQUFYLFdBQVcsQ0FBWTtRQUNjLGtCQUFhLEdBQWIsYUFBYSxDQUFjO1FBSmxFLGNBQVMsR0FBRyxJQUFJLE9BQU8sRUFBRSxDQUFDO0lBSy9CLENBQUM7Ozs7SUFFSixpQ0FBUTs7O0lBQVI7UUFDRSxJQUFJLENBQUMsUUFBUSxFQUFFLENBQUM7SUFDbEIsQ0FBQzs7OztJQUVELG9DQUFXOzs7SUFBWDtRQUNFLElBQUksQ0FBQyxTQUFTLENBQUMsSUFBSSxFQUFFLENBQUM7UUFDdEIsSUFBSSxDQUFDLFNBQVMsQ0FBQyxRQUFRLEVBQUUsQ0FBQztJQUM1QixDQUFDOzs7OztJQUVELG9DQUFXOzs7O0lBQVgsVUFBWSxLQUFZO1FBQ3RCLEtBQUssSUFBTSxHQUFHLElBQUksS0FBSyxDQUFDLFVBQVUsRUFBRTtZQUNsQyxJQUFJLENBQUMsV0FBVyxDQUFDLGFBQWEsQ0FBQyxLQUFLLENBQUMsV0FBVyxDQUFDLEdBQUcsRUFBRSxLQUFLLENBQUMsVUFBVSxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7U0FDOUU7SUFDSCxDQUFDOzs7OztJQUVPLGlDQUFROzs7O0lBQWhCO1FBQUEsaUJBYUM7UUFaQyxJQUFJLElBQUksQ0FBQyxhQUFhLEtBQUssSUFBSSxJQUFJLElBQUksQ0FBQyxhQUFhLEtBQUksU0FBUyxFQUFDOztnQkFDM0QsTUFBTSxHQUFHLElBQUksQ0FBQyxhQUFhLENBQUMsUUFBUSxFQUFFO1lBQzVDLElBQUksTUFBTSxFQUFFO2dCQUNWLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7YUFDMUI7WUFFRCxJQUFJLENBQUMsYUFBYSxDQUFDLFdBQVc7aUJBQzNCLFNBQVM7Ozs7WUFBQyxVQUFDLEtBQVk7Z0JBQ3BCLEtBQUksQ0FBQyxXQUFXLENBQUMsS0FBSyxDQUFDLENBQUM7WUFDMUIsQ0FBQyxFQUNGLENBQUM7U0FDTDtJQUNILENBQUM7O2dCQXhDRixTQUFTLFNBQUM7b0JBQ1QsUUFBUSxFQUFFLFNBQVM7aUJBQ3BCOzs7O2dCQVJzQyxVQUFVO2dCQUN4QyxZQUFZLHVCQWNoQixRQUFRLFlBQUksTUFBTSxTQUFFLGNBQWM7O0lBZ0N2QyxxQkFBQztDQUFBLEFBekNELElBeUNDO1NBdENZLGNBQWM7Ozs7OztJQUV6QixtQ0FBa0M7Ozs7O0lBR2hDLHFDQUErQjs7Ozs7SUFDL0IsdUNBQXdFIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgRGlyZWN0aXZlLCBPbkluaXQsIE9uRGVzdHJveSwgRWxlbWVudFJlZiwgSW5qZWN0LCBPcHRpb25hbCB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQgeyBUaGVtZVNlcnZpY2UgfSBmcm9tICcuL3RoZW1lLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBTdWJqZWN0IH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IHRha2VVbnRpbCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgVGhlbWUgfSBmcm9tICcuL3N5bWJvbHMnO1xyXG5cclxuQERpcmVjdGl2ZSh7XHJcbiAgc2VsZWN0b3I6ICdbdGhlbWVdJ1xyXG59KVxyXG5leHBvcnQgY2xhc3MgVGhlbWVEaXJlY3RpdmUgaW1wbGVtZW50cyBPbkluaXQsIE9uRGVzdHJveSB7XHJcblxyXG4gIHByaXZhdGUgX2Rlc3Ryb3kkID0gbmV3IFN1YmplY3QoKTtcclxuXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIF9lbGVtZW50UmVmOiBFbGVtZW50UmVmLFxyXG4gICAgQE9wdGlvbmFsKCkgQEluamVjdCAoJ1RoZW1lU2VydmljZScpIHByaXZhdGUgX3RoZW1lU2VydmljZTogVGhlbWVTZXJ2aWNlXHJcbiAgKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuZ2V0VGhlbWUoKTtcclxuICB9XHJcblxyXG4gIG5nT25EZXN0cm95KCkge1xyXG4gICAgdGhpcy5fZGVzdHJveSQubmV4dCgpO1xyXG4gICAgdGhpcy5fZGVzdHJveSQuY29tcGxldGUoKTtcclxuICB9XHJcblxyXG4gIHVwZGF0ZVRoZW1lKHRoZW1lOiBUaGVtZSkge1xyXG4gICAgZm9yIChjb25zdCBrZXkgaW4gdGhlbWUucHJvcGVydGllcykge1xyXG4gICAgICB0aGlzLl9lbGVtZW50UmVmLm5hdGl2ZUVsZW1lbnQuc3R5bGUuc2V0UHJvcGVydHkoa2V5LCB0aGVtZS5wcm9wZXJ0aWVzW2tleV0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgcHJpdmF0ZSBnZXRUaGVtZSgpOnZvaWQge1xyXG4gICAgaWYgKHRoaXMuX3RoZW1lU2VydmljZSAhPT0gbnVsbCAmJiB0aGlzLl90aGVtZVNlcnZpY2UhPT0gdW5kZWZpbmVkKXtcclxuICAgICAgY29uc3QgYWN0aXZlID0gdGhpcy5fdGhlbWVTZXJ2aWNlLmdldFRoZW1lKCk7XHJcbiAgICAgIGlmIChhY3RpdmUpIHtcclxuICAgICAgICB0aGlzLnVwZGF0ZVRoZW1lKGFjdGl2ZSk7XHJcbiAgICAgIH1cclxuXHJcbiAgICAgIHRoaXMuX3RoZW1lU2VydmljZS50aGVtZUNoYW5nZVxyXG4gICAgICAgIC5zdWJzY3JpYmUoKHRoZW1lOiBUaGVtZSkgPT4ge1xyXG4gICAgICAgICAgICB0aGlzLnVwZGF0ZVRoZW1lKHRoZW1lKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICApO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=