import { EventEmitter } from '@angular/core';
import { Theme } from './symbols';
export declare class ThemeService {
    themeChange: EventEmitter<Theme>;
    theme: Theme;
    constructor();
    getTheme(): Theme;
    getProperty(propName: string): any;
    registerTheme(theme: Theme): void;
}
