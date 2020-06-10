import { EventEmitter, OnChanges, ElementRef, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcSliderComponent implements OnChanges {
    private utils;
    className: any;
    isLight: boolean;
    isDark: boolean;
    isDisabled: boolean;
    minValue: number;
    maxValue: number;
    step: number;
    showLimitsValues: boolean;
    showInput: boolean;
    value: number;
    theme: string;
    name: string;
    disabled: boolean;
    required: boolean;
    margin: any;
    size: string;
    dragEnd: EventEmitter<any>;
    valueChange: EventEmitter<any>;
    inputBlur: EventEmitter<any>;
    input: ElementRef;
    tickInterval: any;
    defaultInputs: BehaviorSubject<any>;
    sizes: {
        medium: string;
        large: string;
        fillParent: string;
        fitContent: string;
    };
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    /**
     * Executed while  slider value moves or when user press a key in input
     *  @param $event
     */
    valueChanged($event: any): void;
    /**
     *  Eexecuted once the user has ended dragging
     * @param $event
     */
    mouseUp($event: any): void;
    /**
     *Executed when input lost the focus
     */
    onBlur($event: any): void;
    calculateWidth(inputs: any): string;
    getDynamicStyle(inputs: any): string;
}
