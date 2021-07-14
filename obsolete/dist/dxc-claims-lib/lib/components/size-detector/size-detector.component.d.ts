import { ElementRef, AfterViewInit } from '@angular/core';
import { ResizeService } from '../size-detector.service';
import { SCREEN_SIZE } from '../size-detector.enum';
export declare class SizeDetectorComponent implements AfterViewInit {
    private elementRef;
    private resizeSvc;
    prefix: string;
    sizes: {
        id: SCREEN_SIZE;
        name: string;
        css: string;
    }[];
    constructor(elementRef: ElementRef, resizeSvc: ResizeService);
    onResize(): void;
    ngAfterViewInit(): void;
    private detectScreenSize;
}
