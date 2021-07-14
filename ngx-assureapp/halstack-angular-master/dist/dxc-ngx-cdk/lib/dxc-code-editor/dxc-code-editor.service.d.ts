import { HttpcallService } from './../services/httpconfiguration/httpcall.service';
export declare class DxcCodeEditorService {
    private callService;
    constructor(callService: HttpcallService);
    getData(url: string): import("rxjs").Observable<unknown>;
}
