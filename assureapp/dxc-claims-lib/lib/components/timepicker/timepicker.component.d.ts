import { ControlValueAccessor } from '@angular/forms';
import { OnInit, EventEmitter } from '@angular/core';
export declare class TimepickerComponent implements OnInit, ControlValueAccessor {
    disabled: boolean;
    defaultTimeChange: EventEmitter<string>;
    format: number;
    min: number;
    max: number;
    defaultTime: string;
    userTime: string;
    value: string;
    onTouched: () => void;
    onChangeRegister: (val: any) => void;
    constructor();
    ngOnInit(): void;
    timeChanged: (val: string) => void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    private convertTimeToControlFormat;
    private convertTimeToUserFormat;
}
