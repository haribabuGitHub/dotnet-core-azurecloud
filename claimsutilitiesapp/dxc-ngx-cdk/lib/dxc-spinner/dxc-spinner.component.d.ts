import { SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcSpinnerComponent {
    private utils;
    type: string;
    theme: string;
    value: number;
    label: string;
    showValue: boolean;
    overlay: boolean;
    mode: string;
    margin: any;
    className: any;
    isLight: boolean;
    isDark: boolean;
    isOverlayed: boolean;
    isSmall: boolean;
    isLarge: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnChanges(changes: SimpleChanges): void;
    ngOnInit(): void;
    getDynamicStyle(inputs: any): string;
}
