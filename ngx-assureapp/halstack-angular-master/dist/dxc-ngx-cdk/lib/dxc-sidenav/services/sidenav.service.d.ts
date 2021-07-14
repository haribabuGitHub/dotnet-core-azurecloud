import { BehaviorSubject } from 'rxjs';
export declare class SidenavService {
    constructor();
    tabIndexValue: BehaviorSubject<any>;
    setTabIndexValue(tabindex: any): void;
}
