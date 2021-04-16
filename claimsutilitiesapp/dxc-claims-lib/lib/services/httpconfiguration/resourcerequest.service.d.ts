import { Observable } from 'rxjs';
import { IRequest } from '../../models/startup/configuration.model';
import { HttpcallService } from '../httpconfiguration/httpcall.service';
import { ConfigurationsetupService } from '../startup/configurationsetup.service';
export declare class ResourceRequestService {
    private config;
    private serviceRequest;
    constructor(config: ConfigurationsetupService, serviceRequest: HttpcallService);
    claimResource(request: IRequest): Observable<any>;
    utilityResource(request: IRequest, allowOverideServer?: boolean): Observable<any>;
    workFlowResource(request: IRequest, allowOverideServer?: boolean): Observable<any>;
    codesResource(request: IRequest): Observable<any>;
    userResource(request: IRequest): Observable<any>;
    multiLingualResource(request: IRequest): Observable<any>;
    claimAPIResource(request: IRequest): Observable<any>;
    createClaimAPIPath(href: string): string;
    createClaimPath(href: string): string;
    createUserPath(href: string): string;
    createCodePath(href: string): string;
    createUtiltyPath(href: string): string;
    createResourcePath(href: string): string;
    createWorkFlowPath(href: string): string;
    createEnitiyPath(href: string): string;
    private resourceRequest;
    private getServer;
}
