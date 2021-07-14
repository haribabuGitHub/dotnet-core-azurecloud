import { OnInit, EventEmitter } from '@angular/core';
export declare class DxcListSearchComponent implements OnInit {
    value: string;
    valueChange: EventEmitter<string>;
    onSearchChange: EventEmitter<string>;
    constructor();
    ngOnInit(): void;
    onChange: (event: any) => void;
}
