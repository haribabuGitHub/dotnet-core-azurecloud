import { OnInit, OnDestroy } from "@angular/core";
import { ThemeService } from "./theme.service";
export declare class ThemeDirective implements OnInit, OnDestroy {
    private _themeService;
    private _destroy$;
    theme: any;
    constructor(_themeService: ThemeService);
    ngOnInit(): void;
    ngOnDestroy(): void;
    updateTheme(theme: any): void;
    setPropertiesCss(theme: any): void;
    setVariableLinks(theme: any): void;
    private getTheme;
}
