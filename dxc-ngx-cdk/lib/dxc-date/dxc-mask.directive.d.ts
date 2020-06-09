import { ElementRef, OnDestroy, OnInit, OnChanges } from "@angular/core";
export declare class DXCMaskDirective implements OnInit, OnDestroy, OnChanges {
    private element;
    dxcMask: any;
    private maskConfig;
    maskedInputController: any;
    constructor(element: ElementRef);
    ngOnInit(): void;
    ngOnDestroy(): void;
    ngOnChanges(): void;
    private createRegExFromFormat;
}
