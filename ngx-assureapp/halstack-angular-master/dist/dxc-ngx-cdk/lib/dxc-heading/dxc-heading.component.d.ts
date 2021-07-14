import { CssUtils } from "../utils";
import { BehaviorSubject } from "rxjs";
import { SimpleChanges } from "@angular/core";
export declare class DxcHeadingComponent {
    private utils;
    level: number;
    text: string;
    weight: string;
    margin: string;
    className: any;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    getDynamicStyle(inputs: any): string;
}
