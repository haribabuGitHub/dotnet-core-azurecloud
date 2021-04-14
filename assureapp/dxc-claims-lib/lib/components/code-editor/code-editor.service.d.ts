import { HttpcallService } from './../../services/httpconfiguration/httpcall.service';
import { Observable } from 'rxjs';
export declare class CodeEditorService {
    private callService;
    constructor(callService: HttpcallService);
    getData(url: string): Observable<unknown>;
}
