import { SimpleChanges, Injector } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcSpinnerComponent {
    private utils;
    private injector;
    type: string;
    value: number;
    label: string;
    alwaysShow: boolean;
    get showValue(): boolean;
    set showValue(value: boolean);
    private _showValue;
    mode: string;
    margin: any;
    className: any;
    isOverlayed: boolean;
    isSmall: boolean;
    isLarge: boolean;
    private loaderService;
    defaultInputs: BehaviorSubject<any>;
    private subscription;
    show: boolean;
    constructor(utils: CssUtils, injector: Injector);
    ngOnChanges(changes: SimpleChanges): void;
    ngOnInit(): void;
    getDynamicStyle(inputs: any): string;
}
