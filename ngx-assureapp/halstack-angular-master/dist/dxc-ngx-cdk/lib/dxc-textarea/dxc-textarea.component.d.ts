import { OnInit, EventEmitter, SimpleChanges, OnChanges, AfterViewChecked } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { FormControl } from "@angular/forms";
import { CssUtils } from "../utils";
import { ControlValueAccessor } from '@angular/forms';
export declare class DxcTextareaComponent implements OnInit, OnChanges, AfterViewChecked, ControlValueAccessor {
    private utils;
    className: any;
    isDisabled: boolean;
    isInvalid: boolean;
    isRequired: boolean;
    value: string;
    autosizeMaxRows: number;
    autosizeMinRows: number;
    textareaAutosize: boolean;
    maxLength: number;
    arialabelledby: string;
    label: String;
    assistiveText: string;
    name: string;
    placeholder: string;
    get disabled(): boolean;
    set disabled(value: boolean);
    private _disabled;
    get required(): boolean;
    set required(value: boolean);
    private _required;
    get invalid(): boolean;
    set invalid(value: boolean);
    private _invalid;
    margin: any;
    size: string;
    get numRows(): number;
    set numRows(value: number);
    private _numRows;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    onChange: EventEmitter<string>;
    onBlur: EventEmitter<any>;
    renderedValue: string;
    private _valueChangeTrack;
    options: any;
    type: string;
    clicked: boolean;
    sizes: {
        small: string;
        medium: string;
        large: string;
        fillParent: string;
    };
    defaultInputs: BehaviorSubject<any>;
    formControl: FormControl;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngAfterViewChecked(): void;
    onTouched: () => void;
    onChangeRegister: (val: any) => void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(boolv: boolean): void;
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
    calculateWidth(inputs: any): string;
    getDynamicStyle(inputs: any): string;
}
