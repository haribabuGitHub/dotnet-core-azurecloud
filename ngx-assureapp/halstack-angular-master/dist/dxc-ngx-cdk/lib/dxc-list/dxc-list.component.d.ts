import { ScrollService } from './../services/scroll.service';
import { OnInit, EventEmitter, SimpleChanges } from '@angular/core';
export declare class DxcListComponent implements OnInit {
    private scrollService;
    list: any;
    sortOrder: string;
    sortField: string;
    hrefContent: string;
    infoToolTipPos: string;
    modeState: {};
    currentselectionChange: EventEmitter<any>;
    selectEvent: EventEmitter<any>;
    currentselection: any;
    constructor(scrollService: ScrollService);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    selected: (item: any) => void;
    scrollToId(id: string): void;
    scrollToElement(element: HTMLElement): void;
}
