import { Observable } from 'rxjs';
import { SCREEN_SIZE } from '../components/size-detector.enum';
export declare class ResizeService {
    readonly onResize$: Observable<SCREEN_SIZE>;
    private resizeSubject;
    constructor();
    onResize(size: SCREEN_SIZE): void;
}
