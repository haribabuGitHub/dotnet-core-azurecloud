import { OnChanges, EventEmitter, OnInit, SimpleChanges } from "@angular/core";
import { DatePipe } from '@angular/common';
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { ErrorStateMatcher, MatDatepicker } from "@angular/material";
import { FormControl } from "@angular/forms";
export declare enum Formats {
    "MM/DD/YYYY" = 0,
    "DD/MM/YYYY" = 1,
    "YYYY/MM/DD" = 2,
    "YYYY-MM-DD" = 3,
    "DD-MM-YYYY" = 4,
    "MM-DD-YYYY" = 5,
    "DD.MM.YYYY" = 6,
    "MM.DD.YYYY" = 7,
    "YYYY.MM.DD" = 8
}
export declare class DxcDateComponent implements OnChanges, OnInit {
    private utils;
    private datePipe;
    min: any;
    max: any;
    value: any;
    theme: string;
    invalid: boolean;
    disableRipple: boolean;
    disabled: boolean;
    required: boolean;
    assistiveText: string;
    iconSrc: string;
    name: string;
    id: string;
    format: string;
    showMask: boolean;
    label: string;
    margin: any;
    size: string;
    onChange: EventEmitter<any>;
    onInputChange: EventEmitter<any>;
    className: any;
    isLight: boolean;
    isDark: boolean;
    isDisabled: boolean;
    defaultInputs: BehaviorSubject<any>;
    maskObject: {};
    matcher: InvalidStateMatcher;
    formControl: FormControl;
    showValue: any;
    picker: MatDatepicker<any>;
    sizes: {
        medium: string;
        large: string;
        fillParent: string;
    };
    constructor(utils: CssUtils, datePipe: DatePipe);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    valueChanged($event: any): void;
    dateInput($event: any): void;
    dateFormat(): string;
    /**
     * Check the user format and throw an error if it is not compatible
     */
    private checkFormat;
    private getTransformedValue;
    getDynamicStyle(inputs: any): string;
}
/** Error when invalid control is dirty, touched, or submitted. */
declare class InvalidStateMatcher implements ErrorStateMatcher {
    private invalid;
    isErrorState(): boolean;
    setInvalid(invalid: boolean): void;
}
export {};
