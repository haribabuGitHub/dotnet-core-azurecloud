import { OnInit, SimpleChanges } from "@angular/core";
import { EventEmitter } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from '../utils';
export declare class DxcRadioComponent implements OnInit {
    private utils;
    checked: boolean;
    theme: string;
    disableRipple: boolean;
    disabled: boolean | string;
    label: string;
    name: string;
    required: boolean | string;
    labelPosition: string;
    margin: string;
    size: string;
    value: string;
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
    calculateWidth(inputs: any): string;
    ngOnInit(): void;
    onValueChange($event: any): void;
    setTextAlign(labelPosition: any): string;
    getDynamicStyle(inputs: any): string;
    ngOnDestroy(): void;
}
