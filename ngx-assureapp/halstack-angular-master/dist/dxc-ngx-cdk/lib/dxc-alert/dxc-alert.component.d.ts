import { OnChanges, EventEmitter, ElementRef, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcAlertComponent implements OnChanges {
    private utils;
    className: any;
    type: string;
    mode: string;
    inlineText: string;
    margin: any;
    size: string;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    onClose: EventEmitter<any>;
    isCloseVisible: boolean;
    content: ElementRef;
    sizes: {
        small: string;
        medium: string;
        large: string;
        fitContent: string;
    };
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    getDynamicStyle(inputs: any): string;
    setBackgroundColorByAlertType(type: string): string;
    onCloseHandler($event: any): void;
    ngAfterViewChecked(): void;
}
