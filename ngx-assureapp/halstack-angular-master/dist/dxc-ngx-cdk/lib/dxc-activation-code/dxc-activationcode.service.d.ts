import { ResourceRequestService } from './../services/httpconfiguration/resourcerequest.service';
import { Observable } from 'rxjs';
export declare class DxcActivationcodeService {
    private _reqResource;
    constructor(_reqResource: ResourceRequestService);
    activateModuleLicence(activateCode: any): Observable<any>;
}
