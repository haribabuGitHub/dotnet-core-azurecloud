import { EventEmitter, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcDialogComponent {
    private utils;
    overlay: boolean;
    isCloseVisible: boolean;
    closeTitle: string;
    minimizeTitle: string;
    maximizeTitle: string;
    padding: any;
    onCloseClick: EventEmitter<any>;
    onBackgroundClick: EventEmitter<any>;
    className: any;
    isMinimize: boolean;
    cdkDragDisabled: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    onCloseHandler($event: any): void;
    onMinimizeHandler($event: any): void;
    onMaxmimizeHandler($event: any): void;
    cdkDragEnded: (event: any) => void;
    onBackgroundClickHandler($event: any): void;
    private overlayStyle;
    getDynamicStyle(inputs: any): string;
}
