import { SCREEN_SIZE } from './../services/sizedetector/dxc-size-detector.enum';
import { DxcResizeService } from './../services/sizedetector/dxc-size-detector.service';
export declare class DxcSizeDetectorModule {
    static forRoot(): {
        ngModule: typeof DxcSizeDetectorModule;
        providers: (typeof DxcResizeService | typeof SCREEN_SIZE)[];
    };
}
