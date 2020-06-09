import { EventEmitter } from '@angular/core';
import { Theme } from './symbols';
export declare class ThemeService {
    themes: Theme[];
    theme: string;
    themeChange: EventEmitter<Theme>;
    constructor(themes: Theme[], theme: string);
    getTheme(name: string): Theme;
    getActiveTheme(): Theme;
    getProperty(propName: string): any;
    setTheme(name: string): void;
    registerTheme(theme: Theme): void;
    updateTheme(name: string, properties: {
        [key: string]: string;
    }): void;
}
