import { ControlValueAccessor } from '@angular/forms';
import { OnInit, EventEmitter } from '@angular/core';
export declare class TimepickerComponent implements OnInit, ControlValueAccessor {
    timeModel: any;
    disabled: boolean;
    defaultTime: string;
    defaultTimeChange: EventEmitter<string>;
    format: number;
    min: number;
    max: number;
    onTouched: () => void;
    onChangeRegister: (val: any) => void;
    constructor();
    ngOnInit(): void;
    timeChanged: (val: string) => void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
}
