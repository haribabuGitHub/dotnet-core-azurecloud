import { OnChanges, EventEmitter, SimpleChanges } from "@angular/core";
import { FormControl } from "@angular/forms";
import { ErrorStateMatcher } from "@angular/material";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcTextInputComponent implements OnChanges {
    private utils;
    className: any;
    isLight: boolean;
    isDark: boolean;
    isDisabled: boolean;
    prefix: string;
    suffix: string;
    prefixIconSrc: string;
    suffixIconSrc: string;
    theme: string;
    disabled: boolean;
    required: boolean;
    multiline: boolean;
    invalid: boolean;
    label: String;
    assistiveText: string;
    name: string;
    value: string;
    margin: any;
    size: string;
    onClickSuffix: EventEmitter<any>;
    onClickPrefix: EventEmitter<any>;
    onChange: EventEmitter<any>;
    onBlur: EventEmitter<any>;
    sizes: {
        small: string;
        medium: string;
        large: string;
        fillParent: string;
    };
    defaultInputs: BehaviorSubject<any>;
    formControl: FormControl;
    matcher: InvalidStateMatcher;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    onChanged($event: any): void;
    /**
     *Executed when input lost the focus
     */
    onBlurHandle($event: any): void;
    onClickSuffixHandler($event: any): void;
    onClickPrefixHandler($event: any): void;
    calculateWidth(inputs: any): string;
    getDynamicStyle(inputs: any): string;
}
/** Error when invalid control is dirty, touched, or submitted. */
declare class InvalidStateMatcher implements ErrorStateMatcher {
    private invalid;
    isErrorState(): boolean;
    setInvalid(invalid: boolean): void;
}
export {};
