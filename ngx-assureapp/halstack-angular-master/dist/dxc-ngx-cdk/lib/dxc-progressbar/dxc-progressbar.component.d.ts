import { SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcProgressbarComponent {
    private utils;
    mode: string;
    value: number;
    label: string;
    get showValue(): boolean;
    set showValue(value: boolean);
    private _showValue;
    get overlay(): boolean;
    set overlay(value: boolean);
    private _overlay;
    margin: any;
    className: any;
    isAbsolute: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnChanges(changes: SimpleChanges): void;
    ngOnInit(): void;
    getDynamicStyle(inputs: any): string;
}
