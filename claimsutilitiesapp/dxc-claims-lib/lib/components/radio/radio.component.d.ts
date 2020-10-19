import { OnInit, EventEmitter, SimpleChanges } from '@angular/core';
import { ControlValueAccessor } from '@angular/forms';
export declare class RadioComponent implements OnInit, ControlValueAccessor {
    checked: boolean;
    theme: string;
    disableRipple: boolean;
    disabled: boolean | string;
    label: string;
    name: string;
    required: boolean | string;
    labelPosition: string;
    margin: string;
    size: string;
    value: string;
    onChange: EventEmitter<any>;
    renderedChecked: boolean;
    constructor();
    registerOnChangeFn: (val: any) => void;
    registerOnTouchFn: () => void;
    ngOnInit(): void;
    onCheckedChange: (value: any) => void;
    onValueChange($event: any): void;
    ngOnChanges(changes: SimpleChanges): void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(boolV: any): void;
}
