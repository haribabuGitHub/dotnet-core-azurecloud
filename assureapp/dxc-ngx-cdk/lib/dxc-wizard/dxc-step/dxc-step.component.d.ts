import { SimpleChanges } from "@angular/core";
import { CssUtils } from '../../utils';
import { BehaviorSubject } from 'rxjs';
export declare class DxcStepComponent {
    private utils;
    label: string;
    description: string;
    iconSrc: string;
    disabled: boolean;
    valid: boolean;
    position: number;
    isCurrent: boolean;
    isFirst: boolean;
    isLast: boolean;
    mode: string;
    theme: string;
    currentStep: number;
    validIcon: string;
    invalidIcon: string;
    className: any;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    ngDoCheck(): void;
    getDynamicStyle(inputs: any): string;
}
