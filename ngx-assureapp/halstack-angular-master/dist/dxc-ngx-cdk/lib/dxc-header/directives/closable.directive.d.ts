import { ElementRef, ViewContainerRef } from "@angular/core";
import { DxcHeaderComponent } from "../dxc-header.component";
export declare class ClosableDirective {
    elementRef: ElementRef;
    viewContainerRef: ViewContainerRef;
    parent: DxcHeaderComponent;
    click(): void;
    constructor(elementRef: ElementRef, viewContainerRef: ViewContainerRef, parent: DxcHeaderComponent);
}
