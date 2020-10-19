import { OnInit, EventEmitter, ElementRef } from '@angular/core';
export declare class DialogComponent implements OnInit {
    overlay: boolean;
    isCloseVisible: boolean;
    padding: any;
    arialabelledby: string;
    ariadescribedby: string;
    closeTitle: string;
    onCloseClick: EventEmitter<any>;
    onBackgroundClick: EventEmitter<any>;
    dialogstart: ElementRef;
    returntoend: ElementRef;
    dialogend: ElementRef;
    constructor();
    ngOnInit(): void;
    startKeyPress($event: any): void;
    endFocus($event: any): void;
    returnFocusOut($event: any): void;
    onCloseHandler($event: any): void;
    onBackgroundClickHandler($event: any): void;
}
