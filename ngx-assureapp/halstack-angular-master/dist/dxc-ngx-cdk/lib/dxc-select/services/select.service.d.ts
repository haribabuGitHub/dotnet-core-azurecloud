import { BehaviorSubject } from 'rxjs';
export declare class SelectService {
    constructor();
    /** This value is used when a new option is chosen in a controlled and multiple select */
    selected: BehaviorSubject<any>;
    iconPosition: BehaviorSubject<string>;
}
