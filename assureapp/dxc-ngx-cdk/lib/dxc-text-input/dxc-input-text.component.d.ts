import { OnChanges, EventEmitter, SimpleChanges } from "@angular/core";
import { ErrorStateMatcher } from "@angular/material";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { ElementRef, OnInit, AfterViewChecked, ChangeDetectorRef } from "@angular/core";
import { FormGroup, FormBuilder } from "@angular/forms";
export declare class DxcTextInputComponent implements OnInit, OnChanges, AfterViewChecked {
    private fb;
    private utils;
    private ref;
    className: any;
    isLight: boolean;
    isDark: boolean;
    isDisabled: boolean;
    prefix: string;
    suffix: string;
    prefixIconSrc: string;
    suffixIconSrc: string;
    type: string;
    theme: string;
    disabled: boolean;
    required: boolean;
    invalid: boolean;
    label: String;
    assistiveText: string;
    name: string;
    value: string;
    placeholder: string;
    autocompleteOptions: any;
    max: number;
    maxLength: number;
    minLength: number;
    min: number;
    margin: any;
    size: string;
    toolTip: string;
    toolTipPosition: string;
    arialabelledby: string;
    allowDecimalValue: boolean;
    onClickSuffix: EventEmitter<any>;
    onClickPrefix: EventEmitter<any>;
    onChange: EventEmitter<string>;
    onBlur: EventEmitter<any>;
    loading: BehaviorSubject<boolean>;
    renderedValue: string;
    private _valueChangeTrack;
    options: any[];
    dxcAutocompleteMenu: string;
    singleInput: ElementRef;
    selectionStart: number;
    selectionEnd: number;
    clicked: boolean;
    sizes: {
        small: string;
        medium: string;
        large: string;
        fillParent: string;
    };
    defaultInputs: BehaviorSubject<any>;
    formControl: any;
    matcher: InvalidStateMatcher;
    form: FormGroup;
    constructor(fb: FormBuilder, utils: CssUtils, ref: ChangeDetectorRef);
    ngOnInit(): void;
    private bindAutocompleteOptions;
    ngAfterViewChecked(): void;
    ngOnChanges(changes: SimpleChanges): void;
    onChanged($event: any): void;
    onClickOption($event: any): void;
    autocompleteFunction(value: any): void;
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
    getAutoCompleteStyle(): string;
}
/** Error when invalid control is dirty, touched, or submitted. */
declare class InvalidStateMatcher implements ErrorStateMatcher {
    private invalid;
    isErrorState(): boolean;
    setInvalid(invalid: boolean): void;
}
export {};
