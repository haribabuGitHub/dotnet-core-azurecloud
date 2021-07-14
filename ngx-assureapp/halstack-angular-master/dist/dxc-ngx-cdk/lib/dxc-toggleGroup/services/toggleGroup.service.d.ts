import { BehaviorSubject } from 'rxjs';
export declare class ToggleGroupService {
    constructor();
    selected: BehaviorSubject<any>;
    values: BehaviorSubject<Array<any>>;
    tabIndexValue: BehaviorSubject<any>;
    setValues(newValues: any): void;
    setSelected(selected: any): void;
    setTabIndexValue(tabindex: any): void;
}
