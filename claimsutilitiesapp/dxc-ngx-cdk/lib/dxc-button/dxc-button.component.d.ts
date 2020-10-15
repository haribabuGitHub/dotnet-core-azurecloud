import { EventEmitter, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcButtonComponent {
    private utils;
    mode: string;
    theme: string;
    disabled: boolean;
    disableRipple: boolean;
    label: string;
    iconSrc: string;
    iconPosition: string;
    margin: any;
    size: string;
    onClick: EventEmitter<any>;
    className: any;
    isLight: boolean;
    isDark: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnChanges(changes: SimpleChanges): void;
    ngOnInit(): void;
    onClickHandler($event: any): void;
    sizes: {
        small: string;
        medium: string;
        large: string;
        fillParent: string;
        fitContent: string;
    };
    setPadding(size: any): string;
    getDynamicStyle(inputs: any): string;
}
