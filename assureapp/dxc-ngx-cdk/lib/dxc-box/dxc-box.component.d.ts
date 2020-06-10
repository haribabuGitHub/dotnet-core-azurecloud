import { OnInit, SimpleChanges } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { CssUtils } from '../utils';
export declare class DxcBoxComponent implements OnInit {
    private utils;
    className: any;
    shadowDepth: number;
    display: string;
    margin: any;
    padding: any;
    size: string;
    sizes: {
        small: string;
        smallplus: string;
        medium: string;
        large: string;
        fillParent: string;
        fitContent: string;
    };
    defaultInputs: BehaviorSubject<any>;
    calculateWidth(inputs: any): string;
    ngOnChanges(changes: SimpleChanges): void;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    getDynamicStyle(inputs: any): string;
}
