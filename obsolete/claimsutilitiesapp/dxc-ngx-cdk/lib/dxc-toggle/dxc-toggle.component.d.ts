import { EventEmitter, OnChanges, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcToggleComponent implements OnChanges {
    private utils;
    mode: string;
    theme: string;
    disabled: boolean;
    disableRipple: boolean;
    label: string;
    iconSrc: string;
    iconPosition: string;
    selected: boolean;
    margin: any;
    size: string;
    className: any;
    isLight: boolean;
    isDark: boolean;
    onClick: EventEmitter<any>;
    renderedSelected: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    onClickHandler($event: any): void;
    sizes: {
        small: string;
        medium: string;
        large: string;
        fillParent: string;
        fitContent: string;
    };
    setPadding(size: any): string;
    calculateWidth(inputs: any): string;
    getDynamicStyle(inputs: any): string;
}
