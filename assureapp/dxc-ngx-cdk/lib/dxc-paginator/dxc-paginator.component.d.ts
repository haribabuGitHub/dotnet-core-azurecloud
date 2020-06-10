import { OnInit, EventEmitter, SimpleChanges } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
export declare class DxcPaginatorComponent implements OnInit {
    currentPage: number;
    itemsPerPage: number;
    totalItems: number;
    paginationActions: Array<string>;
    firstFunction: EventEmitter<any>;
    nextFunction: EventEmitter<any>;
    prevFunction: EventEmitter<any>;
    lastFunction: EventEmitter<any>;
    buttonMargin: {
        left: string;
        right: string;
    };
    firstImgSrc: string;
    prevImgSrc: string;
    nextImgSrc: string;
    lastImgSrc: string;
    totalPages: number;
    currentPageInternal: number;
    minItemsPerPage: number;
    maxItemsPerPage: number;
    showFirst: boolean;
    showLast: boolean;
    showNext: boolean;
    showPrev: boolean;
    defaultInputs: BehaviorSubject<any>;
    constructor();
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    onFirstHandler($event: any): void;
    onNextHandler($event: any): void;
    onPrevHandler($event: any): void;
    onLastHandler($event: any): void;
    private setButtonVisibility;
    private calculateInternalValues;
}
