import { OnInit, EventEmitter } from '@angular/core';
export declare class ButtonComponent implements OnInit {
    iconname: string;
    onclick: EventEmitter<any>;
    constructor();
    ngOnInit(): void;
    onClick: () => void;
}
