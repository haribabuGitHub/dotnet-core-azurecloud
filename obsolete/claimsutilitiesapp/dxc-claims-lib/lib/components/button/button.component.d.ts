import { OnInit, EventEmitter } from '@angular/core';
export declare class ButtonComponent implements OnInit {
    iconname: string;
    name: string;
    title: string;
    position: string;
    disabled: boolean;
    border: boolean;
    onclick: EventEmitter<any>;
    isBtnText: boolean;
    constructor();
    ngOnInit(): void;
    onClick: () => void;
}
