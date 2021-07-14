import { Observable } from 'rxjs';
export declare class SidenavService {
    constructor();
    private _isShown;
    isMenuShown: Observable<boolean>;
    private _isPushMode;
    isPushMode: Observable<boolean>;
    showMenu(state: boolean): void;
    setPushMode(isPushMode: any): void;
}
