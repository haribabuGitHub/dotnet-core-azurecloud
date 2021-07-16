import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { SimpleChanges } from "@angular/core";
export declare class DxcLinkComponent {
    private utils;
    theme: string;
    underlined: boolean;
    inheritColor: boolean;
    disabled: boolean;
    text: string;
    iconSrc: string;
    iconPosition: string;
    href: string;
    newWindow: boolean;
    margin: string;
    className: any;
    isLight: boolean;
    isDark: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    getDynamicStyle(inputs: any): string;
    private getStateStyles;
}
