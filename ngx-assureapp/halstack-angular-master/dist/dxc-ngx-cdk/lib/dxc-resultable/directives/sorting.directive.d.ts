import { ElementRef, ViewContainerRef } from "@angular/core";
import { DxcResultTable } from "../table";
/**
 * Provides a handle for sorting rows using table's headers.
 * @docs-private
 */
export declare class Ordering {
    elementRef: ElementRef;
    viewContainerRef: ViewContainerRef;
    state: string;
    ordering: string;
    propertyname: string;
    parent: DxcResultTable<any>;
    click(): void;
    constructor(elementRef: ElementRef, viewContainerRef: ViewContainerRef, parent: DxcResultTable<any>);
}
