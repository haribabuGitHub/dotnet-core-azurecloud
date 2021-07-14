import { Directive, Inject, Optional, } from "@angular/core";
import { ThemeService } from "./theme.service";
import { Subject } from "rxjs";
import { BindingContext } from "./bindingContext";
import { ComplexThemeBindingStrategy } from "./complexThemeBindingStrategy";
import { componentIcons } from "./componentTokens";
export class ThemeDirective {
    constructor(_themeService) {
        this._themeService = _themeService;
        this._destroy$ = new Subject();
    }
    ngOnInit() {
        this.getTheme();
    }
    ngOnDestroy() {
        this._destroy$.next();
        this._destroy$.complete();
    }
    updateTheme(theme) {
        this.theme = theme;
        this.setPropertiesCss(this.theme);
        this.setVariableLinks(this.theme);
    }
    setPropertiesCss(theme) {
        const ctx = new BindingContext(new ComplexThemeBindingStrategy());
        let processedTokens = ctx.bindProperties(theme);
        for (const key in processedTokens) {
            document.body.style.setProperty(key, processedTokens[key]);
        }
    }
    setVariableLinks(theme) {
        var _a, _b, _c, _d, _e, _f;
        const footerLogo = (_b = (_a = theme === null || theme === void 0 ? void 0 : theme.footer) === null || _a === void 0 ? void 0 : _a.logo) !== null && _b !== void 0 ? _b : componentIcons.footer.logo;
        const headerLogo = (_d = (_c = theme === null || theme === void 0 ? void 0 : theme.header) === null || _c === void 0 ? void 0 : _c.logo) !== null && _d !== void 0 ? _d : componentIcons.header.logo;
        const headerLogoResponsive = (_f = (_e = theme === null || theme === void 0 ? void 0 : theme.header) === null || _e === void 0 ? void 0 : _e.logoResponsive) !== null && _f !== void 0 ? _f : componentIcons.header.logoResponsive;
        document.body.setAttribute("footer-logo", footerLogo);
        document.body.setAttribute("header-logo", headerLogo);
        document.body.setAttribute("header-logoResponsive", headerLogoResponsive);
    }
    getTheme() {
        if (this._themeService !== null && this._themeService !== undefined) {
            const active = this._themeService.getTheme();
            this.updateTheme(active);
            this._themeService.themeChange.subscribe((theme) => {
                this.updateTheme(theme);
            });
        }
    }
}
ThemeDirective.decorators = [
    { type: Directive, args: [{
                selector: "[theme]",
            },] }
];
ThemeDirective.ctorParameters = () => [
    { type: ThemeService, decorators: [{ type: Optional }, { type: Inject, args: ["ThemeService",] }] }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoidGhlbWUuZGlyZWN0aXZlLmpzIiwic291cmNlUm9vdCI6IkM6L1Byb2plY3QvQXNzdXJlQ2xhaW1zRGV2L0Fzc3VyZUNsYWltc0Rldi9uZ3gtYXNzdXJlYXBwL2hhbHN0YWNrLWFuZ3VsYXItbWFzdGVyL3Byb2plY3RzL2R4Yy1uZ3gtY2RrL3NyYy8iLCJzb3VyY2VzIjpbImxpYi90aGVtZS90aGVtZS5kaXJlY3RpdmUudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6IkFBQUEsT0FBTyxFQUNMLFNBQVMsRUFHVCxNQUFNLEVBQ04sUUFBUSxHQUNULE1BQU0sZUFBZSxDQUFDO0FBQ3ZCLE9BQU8sRUFBRSxZQUFZLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUMvQyxPQUFPLEVBQUUsT0FBTyxFQUFFLE1BQU0sTUFBTSxDQUFDO0FBQy9CLE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSxrQkFBa0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsMkJBQTJCLEVBQUUsTUFBTSwrQkFBK0IsQ0FBQztBQUM1RSxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sbUJBQW1CLENBQUM7QUFLbkQsTUFBTSxPQUFPLGNBQWM7SUFJekIsWUFDOEMsYUFBMkI7UUFBM0Isa0JBQWEsR0FBYixhQUFhLENBQWM7UUFKakUsY0FBUyxHQUFHLElBQUksT0FBTyxFQUFFLENBQUM7SUFLL0IsQ0FBQztJQUVKLFFBQVE7UUFDTixJQUFJLENBQUMsUUFBUSxFQUFFLENBQUM7SUFDbEIsQ0FBQztJQUVELFdBQVc7UUFDVCxJQUFJLENBQUMsU0FBUyxDQUFDLElBQUksRUFBRSxDQUFDO1FBQ3RCLElBQUksQ0FBQyxTQUFTLENBQUMsUUFBUSxFQUFFLENBQUM7SUFDNUIsQ0FBQztJQUVELFdBQVcsQ0FBQyxLQUFVO1FBQ3BCLElBQUksQ0FBQyxLQUFLLEdBQUcsS0FBSyxDQUFDO1FBQ25CLElBQUksQ0FBQyxnQkFBZ0IsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLENBQUM7UUFDbEMsSUFBSSxDQUFDLGdCQUFnQixDQUFDLElBQUksQ0FBQyxLQUFLLENBQUMsQ0FBQztJQUNwQyxDQUFDO0lBRUQsZ0JBQWdCLENBQUMsS0FBVTtRQUN6QixNQUFNLEdBQUcsR0FBRyxJQUFJLGNBQWMsQ0FBQyxJQUFJLDJCQUEyQixFQUFFLENBQUMsQ0FBQztRQUNsRSxJQUFJLGVBQWUsR0FBRyxHQUFHLENBQUMsY0FBYyxDQUFDLEtBQUssQ0FBQyxDQUFDO1FBQ2hELEtBQUssTUFBTSxHQUFHLElBQUksZUFBZSxFQUFFO1lBQ2pDLFFBQVEsQ0FBQyxJQUFJLENBQUMsS0FBSyxDQUFDLFdBQVcsQ0FBQyxHQUFHLEVBQUUsZUFBZSxDQUFDLEdBQUcsQ0FBQyxDQUFDLENBQUM7U0FDNUQ7SUFDSCxDQUFDO0lBRUQsZ0JBQWdCLENBQUMsS0FBVTs7UUFDekIsTUFBTSxVQUFVLGVBQUcsS0FBSyxhQUFMLEtBQUssdUJBQUwsS0FBSyxDQUFFLE1BQU0sMENBQUUsSUFBSSxtQ0FBSSxjQUFjLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQztRQUNyRSxNQUFNLFVBQVUsZUFBRyxLQUFLLGFBQUwsS0FBSyx1QkFBTCxLQUFLLENBQUUsTUFBTSwwQ0FBRSxJQUFJLG1DQUFJLGNBQWMsQ0FBQyxNQUFNLENBQUMsSUFBSSxDQUFDO1FBQ3JFLE1BQU0sb0JBQW9CLGVBQ3hCLEtBQUssYUFBTCxLQUFLLHVCQUFMLEtBQUssQ0FBRSxNQUFNLDBDQUFFLGNBQWMsbUNBQUksY0FBYyxDQUFDLE1BQU0sQ0FBQyxjQUFjLENBQUM7UUFDeEUsUUFBUSxDQUFDLElBQUksQ0FBQyxZQUFZLENBQUMsYUFBYSxFQUFFLFVBQVUsQ0FBQyxDQUFDO1FBQ3RELFFBQVEsQ0FBQyxJQUFJLENBQUMsWUFBWSxDQUFDLGFBQWEsRUFBRSxVQUFVLENBQUMsQ0FBQztRQUN0RCxRQUFRLENBQUMsSUFBSSxDQUFDLFlBQVksQ0FBQyx1QkFBdUIsRUFBRSxvQkFBb0IsQ0FBQyxDQUFDO0lBQzVFLENBQUM7SUFFTyxRQUFRO1FBQ2QsSUFBSSxJQUFJLENBQUMsYUFBYSxLQUFLLElBQUksSUFBSSxJQUFJLENBQUMsYUFBYSxLQUFLLFNBQVMsRUFBRTtZQUNuRSxNQUFNLE1BQU0sR0FBRyxJQUFJLENBQUMsYUFBYSxDQUFDLFFBQVEsRUFBRSxDQUFDO1lBQzdDLElBQUksQ0FBQyxXQUFXLENBQUMsTUFBTSxDQUFDLENBQUM7WUFFekIsSUFBSSxDQUFDLGFBQWEsQ0FBQyxXQUFXLENBQUMsU0FBUyxDQUFDLENBQUMsS0FBVSxFQUFFLEVBQUU7Z0JBQ3RELElBQUksQ0FBQyxXQUFXLENBQUMsS0FBSyxDQUFDLENBQUM7WUFDMUIsQ0FBQyxDQUFDLENBQUM7U0FDSjtJQUNILENBQUM7OztZQXJERixTQUFTLFNBQUM7Z0JBQ1QsUUFBUSxFQUFFLFNBQVM7YUFDcEI7OztZQVJRLFlBQVksdUJBY2hCLFFBQVEsWUFBSSxNQUFNLFNBQUMsY0FBYyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7XHJcbiAgRGlyZWN0aXZlLFxyXG4gIE9uSW5pdCxcclxuICBPbkRlc3Ryb3ksXHJcbiAgSW5qZWN0LFxyXG4gIE9wdGlvbmFsLFxyXG59IGZyb20gXCJAYW5ndWxhci9jb3JlXCI7XHJcbmltcG9ydCB7IFRoZW1lU2VydmljZSB9IGZyb20gXCIuL3RoZW1lLnNlcnZpY2VcIjtcclxuaW1wb3J0IHsgU3ViamVjdCB9IGZyb20gXCJyeGpzXCI7XHJcbmltcG9ydCB7IEJpbmRpbmdDb250ZXh0IH0gZnJvbSBcIi4vYmluZGluZ0NvbnRleHRcIjtcclxuaW1wb3J0IHsgQ29tcGxleFRoZW1lQmluZGluZ1N0cmF0ZWd5IH0gZnJvbSBcIi4vY29tcGxleFRoZW1lQmluZGluZ1N0cmF0ZWd5XCI7XHJcbmltcG9ydCB7IGNvbXBvbmVudEljb25zIH0gZnJvbSBcIi4vY29tcG9uZW50VG9rZW5zXCI7XHJcblxyXG5ARGlyZWN0aXZlKHtcclxuICBzZWxlY3RvcjogXCJbdGhlbWVdXCIsXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBUaGVtZURpcmVjdGl2ZSBpbXBsZW1lbnRzIE9uSW5pdCwgT25EZXN0cm95IHtcclxuICBwcml2YXRlIF9kZXN0cm95JCA9IG5ldyBTdWJqZWN0KCk7XHJcbiAgdGhlbWU6IGFueTtcclxuXHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBAT3B0aW9uYWwoKSBASW5qZWN0KFwiVGhlbWVTZXJ2aWNlXCIpIHByaXZhdGUgX3RoZW1lU2VydmljZTogVGhlbWVTZXJ2aWNlXHJcbiAgKSB7fVxyXG5cclxuICBuZ09uSW5pdCgpIHtcclxuICAgIHRoaXMuZ2V0VGhlbWUoKTtcclxuICB9XHJcblxyXG4gIG5nT25EZXN0cm95KCkge1xyXG4gICAgdGhpcy5fZGVzdHJveSQubmV4dCgpO1xyXG4gICAgdGhpcy5fZGVzdHJveSQuY29tcGxldGUoKTtcclxuICB9XHJcblxyXG4gIHVwZGF0ZVRoZW1lKHRoZW1lOiBhbnkpIHtcclxuICAgIHRoaXMudGhlbWUgPSB0aGVtZTtcclxuICAgIHRoaXMuc2V0UHJvcGVydGllc0Nzcyh0aGlzLnRoZW1lKTtcclxuICAgIHRoaXMuc2V0VmFyaWFibGVMaW5rcyh0aGlzLnRoZW1lKTtcclxuICB9XHJcblxyXG4gIHNldFByb3BlcnRpZXNDc3ModGhlbWU6IGFueSkge1xyXG4gICAgY29uc3QgY3R4ID0gbmV3IEJpbmRpbmdDb250ZXh0KG5ldyBDb21wbGV4VGhlbWVCaW5kaW5nU3RyYXRlZ3koKSk7XHJcbiAgICBsZXQgcHJvY2Vzc2VkVG9rZW5zID0gY3R4LmJpbmRQcm9wZXJ0aWVzKHRoZW1lKTtcclxuICAgIGZvciAoY29uc3Qga2V5IGluIHByb2Nlc3NlZFRva2Vucykge1xyXG4gICAgICBkb2N1bWVudC5ib2R5LnN0eWxlLnNldFByb3BlcnR5KGtleSwgcHJvY2Vzc2VkVG9rZW5zW2tleV0pO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbiAgc2V0VmFyaWFibGVMaW5rcyh0aGVtZTogYW55KTogdm9pZCB7XHJcbiAgICBjb25zdCBmb290ZXJMb2dvID0gdGhlbWU/LmZvb3Rlcj8ubG9nbyA/PyBjb21wb25lbnRJY29ucy5mb290ZXIubG9nbztcclxuICAgIGNvbnN0IGhlYWRlckxvZ28gPSB0aGVtZT8uaGVhZGVyPy5sb2dvID8/IGNvbXBvbmVudEljb25zLmhlYWRlci5sb2dvO1xyXG4gICAgY29uc3QgaGVhZGVyTG9nb1Jlc3BvbnNpdmUgPVxyXG4gICAgICB0aGVtZT8uaGVhZGVyPy5sb2dvUmVzcG9uc2l2ZSA/PyBjb21wb25lbnRJY29ucy5oZWFkZXIubG9nb1Jlc3BvbnNpdmU7XHJcbiAgICBkb2N1bWVudC5ib2R5LnNldEF0dHJpYnV0ZShcImZvb3Rlci1sb2dvXCIsIGZvb3RlckxvZ28pO1xyXG4gICAgZG9jdW1lbnQuYm9keS5zZXRBdHRyaWJ1dGUoXCJoZWFkZXItbG9nb1wiLCBoZWFkZXJMb2dvKTtcclxuICAgIGRvY3VtZW50LmJvZHkuc2V0QXR0cmlidXRlKFwiaGVhZGVyLWxvZ29SZXNwb25zaXZlXCIsIGhlYWRlckxvZ29SZXNwb25zaXZlKTtcclxuICB9XHJcblxyXG4gIHByaXZhdGUgZ2V0VGhlbWUoKTogdm9pZCB7XHJcbiAgICBpZiAodGhpcy5fdGhlbWVTZXJ2aWNlICE9PSBudWxsICYmIHRoaXMuX3RoZW1lU2VydmljZSAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgIGNvbnN0IGFjdGl2ZSA9IHRoaXMuX3RoZW1lU2VydmljZS5nZXRUaGVtZSgpO1xyXG4gICAgICB0aGlzLnVwZGF0ZVRoZW1lKGFjdGl2ZSk7XHJcblxyXG4gICAgICB0aGlzLl90aGVtZVNlcnZpY2UudGhlbWVDaGFuZ2Uuc3Vic2NyaWJlKCh0aGVtZTogYW55KSA9PiB7XHJcbiAgICAgICAgdGhpcy51cGRhdGVUaGVtZSh0aGVtZSk7XHJcbiAgICAgIH0pO1xyXG4gICAgfVxyXG4gIH1cclxufVxyXG4iXX0=