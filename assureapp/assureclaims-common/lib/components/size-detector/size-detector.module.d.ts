import { SCREEN_SIZE } from './../size-detector.enum';
import { ResizeService } from './../size-detector.service';
export declare class SizeDetectorModule {
    static forRoot(): {
        ngModule: typeof SizeDetectorModule;
        providers: (typeof ResizeService | typeof SCREEN_SIZE)[];
    };
}
