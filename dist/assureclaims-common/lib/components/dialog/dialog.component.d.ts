import { OnInit, EventEmitter } from '@angular/core';
export declare class DialogComponent implements OnInit {
    overlay: boolean;
    isCloseVisible: boolean;
    padding: any;
    onCloseClick: EventEmitter<any>;
    onBackgroundClick: EventEmitter<any>;
    constructor();
    ngOnInit(): void;
    onCloseHandler($event: any): void;
    onBackgroundClickHandler($event: any): void;
}
