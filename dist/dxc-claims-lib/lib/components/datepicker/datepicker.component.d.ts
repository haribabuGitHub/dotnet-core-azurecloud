import { OnInit, EventEmitter } from '@angular/core';
import { ControlValueAccessor } from '@angular/forms';
export declare class DatepickerComponent implements OnInit, ControlValueAccessor {
    disabled: boolean;
    calnview: string;
    btndisabled: boolean;
    startDate: Date;
    btncolor: string;
    min: Date;
    max: Date;
    defaultDateChange: EventEmitter<string>;
    format: string;
    defaultDate: string;
    ctrlLbl: string;
    userDate: string;
    value: Date;
    _format: string;
    onTouched: () => void;
    onChangeRegister: (val: any) => void;
    constructor();
    ngOnInit(): void;
    onChange(event: any): void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(value: any): void;
    private convertDateToControlFormat;
    private convertDateToUserFormat;
}
