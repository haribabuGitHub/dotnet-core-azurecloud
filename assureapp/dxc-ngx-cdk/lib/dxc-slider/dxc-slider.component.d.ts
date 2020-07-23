import { EventEmitter, OnChanges, OnInit, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcSliderComponent implements OnInit, OnChanges {
    private utils;
    className: any;
    isLight: boolean;
    isDark: boolean;
    isDisabled: boolean;
    minValue: number;
    maxValue: number;
    step: number;
    showLimitsValues: boolean;
    private _showLimitsValues;
    showInput: boolean;
    private _showInput;
    theme: string;
    value: number;
    name: string;
    disabled: boolean;
    required: boolean;
    margin: any;
    size: string;
    onDragEnd: EventEmitter<any>;
    onChange: EventEmitter<any>;
    tickInterval: any;
    renderedValue: number;
    minValueClass: any;
    maxValueClass: any;
    inputMargin: {
        left: string;
        top: string;
    };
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
    private updateStyles;
    /**
     * Executed while  slider value moves or when user press a key in input
     *  @param $event
     */
    valueChanged($event: any): void;
    /**
     * controlled dxc-input behaviour
     *
     * @param $event
     */
    inputValueChanged($event: any): void;
    /**
     *  Eexecuted once the user has ended dragging
     * @param $event
     */
    mouseUp($event: any): void;
    calculateWidth(inputs: any): string;
    getDynamicStyle(inputs: any): string;
    getMinLabelContainerClass(): string;
    getMaxLabelContainerClass(inputs: any): string;
}
