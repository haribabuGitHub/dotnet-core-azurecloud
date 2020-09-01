import { EventEmitter, OnChanges, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { MatSelect } from '@angular/material/select';
import { ControlValueAccessor } from '@angular/forms';
export declare class DropdownComponent implements OnChanges, ControlValueAccessor {
    className: any;
    isLight: boolean;
    isDark: boolean;
    onlyHasIcons: boolean;
    theme: string;
    multiple: boolean;
    value: string | string[];
    options: {
        label?: string;
        value: any;
        iconSrc?: string;
    }[];
    disableRipple: boolean;
    disabled: boolean;
    required: boolean;
    name: string;
    iconPosition: string;
    label: string;
    margin: any;
    size: string;
    arialabelledby: string;
    onChange: EventEmitter<any>;
    renderedValue: string | string[];
    onSelect: (val: any) => void;
    onTouched: () => void;
    iconsToShow: string[];
    labeltoShow: string[];
    _dxcSelect: MatSelect;
    defaultInputs: BehaviorSubject<any>;
    sizes: {
        small: string;
        medium: string;
        large: string;
        fillParent: string;
    };
    constructor();
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    valueChanged($event: any): void;
    writeValue(val: any): void;
    registerOnChange(fn: any): void;
    registerOnTouched(fn: any): void;
    setDisabledState(boolV: any): void;
}
