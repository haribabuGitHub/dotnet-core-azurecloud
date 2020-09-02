import { Observable } from 'rxjs';
import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { HttpcallService } from './../httpconfiguration/httpcall.service';
import { IRequest } from '../../models/startup/configuration.model';
export declare class CrudTableService {
    private callService;
    private configuration;
    constructor(callService: HttpcallService, configuration: ConfigurationsetupService);
    getData(request: IRequest): Observable<any>;
    saveData(request: IRequest, data: any): Observable<any>;
    deleteData(request: IRequest, identifier: any, row: any): Observable<any>;
}
