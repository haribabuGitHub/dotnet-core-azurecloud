import { EventEmitter, SimpleChanges } from "@angular/core";
import { BehaviorSubject } from 'rxjs';
import { CssUtils } from '../utils';
export declare class DxcWizardComponent {
    private utils;
    mode: string;
    theme: string;
    currentStep: number;
    margin: any;
    steps: Array<any>;
    onStepClick: EventEmitter<any>;
    innerCurrentStep: number;
    className: any;
    defaultInputs: BehaviorSubject<any>;
    constructor(utils: CssUtils);
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    handleStepClick(i: any): void;
    getDynamicStyle(inputs: any): string;
}
