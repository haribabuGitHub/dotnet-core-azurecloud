import { QueryList } from "@angular/core";
import { BehaviorSubject } from "rxjs";
import { DxcWizardStepComponent } from "../dxc-wizard-step/dxc-wizard-step.component";
export declare class WizardService {
    steps: QueryList<DxcWizardStepComponent>;
    innerCurrentStep: BehaviorSubject<number>;
    newCurrentStep: BehaviorSubject<number>;
    mode: BehaviorSubject<string>;
    tabIndexValue: BehaviorSubject<number>;
    constructor();
    setSteps(steps: QueryList<DxcWizardStepComponent>): void;
}
