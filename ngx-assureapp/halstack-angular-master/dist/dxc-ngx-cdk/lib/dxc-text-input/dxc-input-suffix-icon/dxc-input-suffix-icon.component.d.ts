import { InputTextService } from '../services/inputText.service';
import { EventEmitter, OnChanges } from "@angular/core";
export declare class DxcInputSuffixIconComponent implements OnChanges {
    private service;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    onClickSuffix: EventEmitter<any>;
    hasOnClick: boolean;
    isDisabled: boolean;
    suffixClicked(): void;
    ngOnInit(): void;
    constructor(service: InputTextService);
    ngOnChanges(): void;
}
