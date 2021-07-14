import { ElementRef } from "@angular/core";
import { SortService } from "../../services/sort.service";
export declare class DxcHeaderRowComponent {
    private sortService;
    elementRef: ElementRef;
    columnName: string;
    isSortable: boolean;
    tabIndexValue: number;
    defaultSort: string;
    ascSort: string;
    descSort: string;
    state: string;
    parentClassName: any;
    propertyName: string;
    constructor(sortService: SortService, elementRef: ElementRef);
    ngAfterViewInit(): void;
    /** Paint icon for sorting depending on header state (up for asc, down for desc and default) */
    setSortIcon(): void;
}
