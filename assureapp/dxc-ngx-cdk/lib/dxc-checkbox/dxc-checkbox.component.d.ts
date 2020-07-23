import { OnInit, SimpleChanges } from "@angular/core";
import { EventEmitter } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcCheckboxComponent implements OnInit {
    private utils;
    value: string;
    theme: string;
    checked: boolean;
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
    className: any;
    isLight: boolean;
    isDark: boolean;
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
    constructor(utils: CssUtils);
    ngOnInit(): void;
    onValueChange($event: any): void;
    calculateWidth(margin: any, size: any): string;
    setTextAlign(labelPosition: any): string;
    getDynamicStyle(inputs: any): string;
}
