import { BehaviorSubject } from 'rxjs';
export declare class DropdownService {
    constructor();
    selected: BehaviorSubject<any>;
    setSelected(selected: any): void;
}
