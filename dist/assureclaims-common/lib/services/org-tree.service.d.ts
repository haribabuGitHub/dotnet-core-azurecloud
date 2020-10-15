import { IRequest } from './../models/startup/configuration.model';
import { Observable } from 'rxjs';
import { HttpcallService } from './httpconfiguration/httpcall.service';
export declare class OrgTreeService {
    private uxapicall;
    constructor(uxapicall: HttpcallService);
    getTreeList(request: IRequest): Observable<any>;
    childNodeList(request: IRequest): Observable<any>;
}
