import { OnChanges, SimpleChanges } from "@angular/core";
import { EventEmitter } from '@angular/core';
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcSwitchComponent implements OnChanges {
    private utils;
    className: any;
    isLight: boolean;
    isDark: boolean;
    checked: boolean;
    value: any;
    theme: string;
    disableRipple: boolean;
    disabled: boolean | string;
    required: boolean | string;
    label: string;
    name: string;
    id: string;
    labelPosition: string;
    margin: any;
    size: any;
    onChange: EventEmitter<any>;
    renderedChecked: boolean;
    defaultInputs: BehaviorSubject<any>;
    sizes: {
        small: string;
        medium: string;
        large: string;
        fillParent: string;
        fitContent: string;
    };
    ngOnChanges(changes: SimpleChanges): void;
    ngOnInit(): void;
    constructor(utils: CssUtils);
    onChangeHandler($event: any): void;
    calculateWidth(margin: any, size: any): string;
    setTextAlign(labelPosition: any): string;
    getDynamicStyle(inputs: any): string;
}
