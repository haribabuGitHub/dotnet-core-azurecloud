import { OnInit, EventEmitter } from '@angular/core';
export declare class ListSearchComponent implements OnInit {
    value: string;
    valueChange: EventEmitter<string>;
    onSearchChange: EventEmitter<string>;
    constructor();
    ngOnInit(): void;
    onChange: (event: any) => void;
}
