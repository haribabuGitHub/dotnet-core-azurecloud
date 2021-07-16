import { Observable } from 'rxjs';
import { HttpcallService } from '../httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from '../startup/configurationsetup.service';
import { IRequest } from '../../models/startup/configuration.model';
export declare class LookupService {
    private callService;
    private configuration;
    constructor(callService: HttpcallService, configuration: ConfigurationsetupService);
    getData(request: IRequest): Observable<any>;
    updateFavoriteUser(request: IRequest): Observable<any>;
    getResource(gridRequest: IRequest): Observable<any>;
}
