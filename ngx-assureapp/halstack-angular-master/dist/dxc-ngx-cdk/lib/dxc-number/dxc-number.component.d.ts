import { EventEmitter, SimpleChanges } from "@angular/core";
import { ErrorStateMatcher } from "@angular/material/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../scss/utils";
import { ElementRef, OnInit } from '@angular/core';
import { FormControl, ControlValueAccessor } from '@angular/forms';
export declare class DxcNumberComponent implements OnInit, ControlValueAccessor {
    private utils;
    className: any;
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
    placeholder: string;
    allowVisibility: boolean;
    margin: any;
    size: string;
    minValue: number;
    maxValue: number;
    decimalPlace: number;
    allowDecimal: boolean;
    onClickSuffix: EventEmitter<any>;
    onClickPrefix: EventEmitter<any>;
    onChange: EventEmitter<string>;
    onBlur: EventEmitter<any>;
    renderedValue: string;
    private _valueChangeTrack;
    singleInput: ElementRef;
    multiInput: ElementRef;
    selectionStart: number;
    selectionEnd: number;
    clicked: boolean;
    type: string;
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
    onTouched: () => void;
    onChangeRegister: (val: any) => void;
    ngOnInit(): void;
    ngAfterViewChecked(): void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(value: any): void;
    ngOnChanges(changes: SimpleChanges): void;
    onChanged($event: any): void;
    /**
     * internal click event handler
     *
     * @param $event
     */
    onClickHandle($event: any): void;
    /**
     *Executed when input lost the focus
     */
    onBlurHandle($event: any): void;
    onClickSuffixHandler($event: any): void;
    onClickPrefixHandler($event: any): void;
    private setCursorSelection;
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
