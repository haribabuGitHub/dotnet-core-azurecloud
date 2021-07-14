import { EventEmitter, SimpleChanges, QueryList } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { CssUtils } from "../utils";
import { DxcWizardStepComponent } from "./dxc-wizard-step/dxc-wizard-step.component";
import { WizardService } from "./services/wizard.service";
import { ChangeDetectorRef } from "@angular/core";
export declare class DxcWizardComponent {
    private cdRef;
    private utils;
    private service;
    mode: string;
    currentStep: number;
    margin: any;
    get tabIndexValue(): number;
    set tabIndexValue(value: number);
    private _tabIndexValue;
    onStepClick: EventEmitter<any>;
    dxcWizardSteps: QueryList<DxcWizardStepComponent>;
    className: any;
    defaultInputs: BehaviorSubject<any>;
    constructor(cdRef: ChangeDetectorRef, utils: CssUtils, service: WizardService);
    ngAfterViewInit(): void;
    ngOnInit(): void;
    ngOnChanges(changes: SimpleChanges): void;
    handleStepClick(i: any): void;
    getDynamicStyle(inputs: any): string;
}
