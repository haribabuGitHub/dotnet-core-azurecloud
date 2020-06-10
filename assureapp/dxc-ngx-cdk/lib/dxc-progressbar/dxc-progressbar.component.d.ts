import { SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcProgressbarComponent {
    private utils;
    mode: string;
    theme: string;
    value: number;
    label: string;
    showValue: boolean;
    overlay: boolean;
    margin: any;
    className: any;
    isLight: boolean;
    isDark: boolean;
    isAbsolute: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnChanges(changes: SimpleChanges): void;
    ngOnInit(): void;
    getDynamicStyle(inputs: any): string;
}
