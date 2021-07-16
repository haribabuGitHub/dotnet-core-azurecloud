import { HttpParams, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { HttpcallService } from '../httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from '../startup/configurationsetup.service';
import { IResource } from '../../models/grid/grid.model';
import { IRequest, IResponse } from '../../models/startup/configuration.model';
export declare class GridService {
    private uxapicall;
    private configuration;
    private gridRequestEvent;
    constructor(uxapicall: HttpcallService, configuration: ConfigurationsetupService);
    getState(gridRequest: IRequest): Observable<string>;
    getData(gridRequest: IRequest, params: HttpParams, headers?: HttpHeaders): Observable<IResponse>;
    getResource(gridRequest: IRequest): Observable<IResource>;
    saveState(gridState: any, gridId: string): Observable<any>;
    restoreState(gridId: string): Observable<any>;
}
