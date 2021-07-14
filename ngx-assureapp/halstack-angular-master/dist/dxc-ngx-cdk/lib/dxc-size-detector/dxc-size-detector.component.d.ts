import { ElementRef, AfterViewInit } from '@angular/core';
import { DxcResizeService } from './../services/sizedetector/dxc-size-detector.service';
import { SCREEN_SIZE } from './../services/sizedetector/dxc-size-detector.enum';
export declare class DxcSizeDetectorComponent implements AfterViewInit {
    private elementRef;
    private resizeSvc;
    prefix: string;
    sizes: {
        id: SCREEN_SIZE;
        name: string;
        css: string;
    }[];
    constructor(elementRef: ElementRef, resizeSvc: DxcResizeService);
    onResize(): void;
    ngAfterViewInit(): void;
    private detectScreenSize;
}
