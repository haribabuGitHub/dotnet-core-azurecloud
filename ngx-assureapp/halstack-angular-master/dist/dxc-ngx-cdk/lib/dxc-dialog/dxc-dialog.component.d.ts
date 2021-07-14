import { EventEmitter, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcDialogComponent {
    private utils;
    get overlay(): boolean;
    set overlay(value: boolean);
    private _overlay;
    get isCloseVisible(): boolean;
    set isCloseVisible(value: boolean);
    private _isCloseVisible;
    padding: any;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    onCloseClick: EventEmitter<any>;
    onBackgroundClick: EventEmitter<any>;
    className: any;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    onCloseHandler($event: any): void;
    onBackgroundClickHandler($event: any): void;
    private overlayStyle;
    getDynamicStyle(inputs: any): string;
}
