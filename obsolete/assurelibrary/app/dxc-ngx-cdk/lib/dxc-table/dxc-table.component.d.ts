import { SimpleChanges } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
export declare class DxcTableComponent {
    private utils;
    margin: any;
    className: any;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnChanges(changes: SimpleChanges): void;
    ngOnInit(): void;
    getDynamicStyle(inputs: any): string;
}
