import { EventEmitter, OnChanges, OnInit, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcSliderComponent implements OnInit, OnChanges {
    private utils;
    className: any;
    isDisabled: boolean;
    minValue: number;
    maxValue: number;
    step: number;
    get showLimitsValues(): boolean;
    set showLimitsValues(value: boolean);
    private _showLimitsValues;
    get showInput(): boolean;
    set showInput(value: boolean);
    private _showInput;
    value: number;
    name: string;
    get disabled(): boolean;
    set disabled(value: boolean);
    private _disabled;
    get required(): boolean;
    set required(value: boolean);
    private _required;
    margin: any;
    size: string;
    labelFormatCallback: (value: number) => string | number;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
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
    minValueLabel: any;
    maxValueLabel: any;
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
