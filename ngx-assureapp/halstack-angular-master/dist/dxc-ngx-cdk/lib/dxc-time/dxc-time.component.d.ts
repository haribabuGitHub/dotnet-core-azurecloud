import { ControlValueAccessor } from '@angular/forms';
import { OnInit, EventEmitter } from '@angular/core';
export declare class DxcTimeComponent implements OnInit, ControlValueAccessor {
    disabled: boolean;
    defaultTimeChange: EventEmitter<string>;
    arialabel: string;
    iconarialabel: string;
    get format(): number;
    set format(val: number);
    min: string;
    max: string;
    get defaultTime(): string;
    set defaultTime(val: string);
    userTime: string;
    value: string;
    _format: number;
    onTouched: () => void;
    onChangeRegister: (val: any) => void;
    constructor();
    ngOnInit(): void;
    timeChanged: (val: string) => void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(value: any): void;
    private convertTimeToControlFormat;
    private convertTimeToUserFormat;
}
