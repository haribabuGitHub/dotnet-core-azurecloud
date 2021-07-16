import { EventEmitter, OnChanges, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { MatSelect } from '@angular/material/select';
export declare class DxcSelectComponent implements OnChanges {
    private utils;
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
        iconName?: string;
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
    disableOptionCentering: boolean;
    onChange: EventEmitter<any>;
    renderedValue: any;
    iconsToShow: string[];
    labeltoShow: string[];
    showIcon: boolean;
    _dxcSelect: MatSelect;
    defaultInputs: BehaviorSubject<any>;
    sizes: {
        small: string;
        medium: string;
        large: string;
        fillParent: string;
    };
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    valueChanged($event: any): void;
    hasOptionsOnlyIcons(): void;
    getIconAndLabelByValue(value: any): void;
    getDynamicStyle(inputs: any): string;
}
