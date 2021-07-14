import { ElementRef, EventEmitter, OnInit } from "@angular/core";
import { SidenavService } from '../services/sidenav.service';
export declare class DxcSidenavLinkComponent implements OnInit {
    element: ElementRef;
    private service;
    href: string;
    onClick: EventEmitter<any>;
    tabIndexValue: number;
    constructor(element: ElementRef, service: SidenavService);
    ngOnInit(): void;
    onClickHandler($event: any): void;
}
