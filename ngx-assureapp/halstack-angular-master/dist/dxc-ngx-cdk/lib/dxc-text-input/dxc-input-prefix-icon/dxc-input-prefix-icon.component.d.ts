import { InputTextService } from '../services/inputText.service';
import { EventEmitter, OnChanges } from "@angular/core";
export declare class DxcInputPrefixIconComponent implements OnChanges {
    private service;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    onClickPrefix: EventEmitter<any>;
    hasOnClick: boolean;
    prefixClicked(): void;
    isDisabled: boolean;
    constructor(service: InputTextService);
    ngOnChanges(): void;
    ngOnInit(): void;
}
