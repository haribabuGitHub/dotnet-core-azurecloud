import { InjectionToken } from '@angular/core';
export declare const THEMES: InjectionToken<unknown>;
export declare const ACTIVE_THEME: InjectionToken<unknown>;
export interface Theme {
    name: string;
    properties: any;
}
export interface ThemeOptions {
    themes: Theme[];
    active: string;
}
