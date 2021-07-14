import { EventEmitter } from '@angular/core';
export declare class ThemeService {
    themeChange: EventEmitter<any>;
    theme: any;
    constructor();
    getTheme(): any;
    registerTheme(theme: any): void;
}
