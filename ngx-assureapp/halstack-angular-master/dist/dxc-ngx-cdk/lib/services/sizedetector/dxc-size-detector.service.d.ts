import { Observable } from 'rxjs';
import { SCREEN_SIZE } from './dxc-size-detector.enum';
export declare class DxcResizeService {
    get onResize$(): Observable<SCREEN_SIZE>;
    private resizeSubject;
    constructor();
    onResize(size: SCREEN_SIZE): void;
}
