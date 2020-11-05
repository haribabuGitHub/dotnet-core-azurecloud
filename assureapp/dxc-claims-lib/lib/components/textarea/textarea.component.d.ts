import { ControlValueAccessor } from '@angular/forms';
import { EventEmitter } from '@angular/core';
export declare class TextareaComponent implements ControlValueAccessor {
    id: string;
    autosizeMaxRows: number;
    autosizeMinRows: number;
    textareaAutosize: boolean;
    value: string;
    valueChange: EventEmitter<string>;
    arialabelledby: string;
    label: String;
    disabled: boolean;
    maxLength: number;
    onTouched: () => void;
    onChangeRegister: (val: any) => void;
    constructor();
    onChanged($event: any): void;
    onChanges: (value: any) => void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(boolv: boolean): void;
}
