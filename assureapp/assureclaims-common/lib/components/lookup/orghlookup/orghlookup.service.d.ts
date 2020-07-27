import { IRequest } from './../../../models/startup/configuration.model';
import { HttpcallService } from './../../../services/httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from './../../../services/startup/configurationsetup.service';
import { Observable } from 'rxjs';
export declare class OrghlookupService {
    private config;
    private serviceRequest;
    constructor(config: ConfigurationsetupService, serviceRequest: HttpcallService);
    multiLingualResource(request: IRequest): Observable<any>;
}
