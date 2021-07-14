import { BehaviorSubject } from 'rxjs/internal/BehaviorSubject';
export declare class BackgroundProviderService {
    $changeColor: BehaviorSubject<string>;
    constructor();
    changeBackgroundColor(color: any): void;
}
