import { OnInit, SimpleChanges, ElementRef, ChangeDetectorRef } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcSidenavComponent implements OnInit {
    private utils;
    private cdr;
    className: any;
    arrowDistance: string;
    mode: string;
    padding: any;
    displayArrow: boolean;
    private _displayArrow;
    innerWidth: any;
    isResponsive: any;
    isShown: boolean;
    defaultInputs: BehaviorSubject<any>;
    sidenav: ElementRef;
    sidenavArrow: any;
    constructor(utils: CssUtils, cdr: ChangeDetectorRef);
    onResize(event: any): void;
    ngOnInit(): void;
    arrowClicked(): void;
    ngOnChanges(changes: SimpleChanges): void;
    ngAfterViewInit(): void;
    updateCss(): void;
    getDynamicStyle(inputs: any): string;
}
