import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { HttpcallService, ConfigurationsetupService, IRequest, EMethod,  ServiceRequest} from 'assureclaims-common';
// import { ServiceRequest } from '../../core/services/service-request.enum';
import { Method } from 'ag-grid-community/dist/lib/widgets/componentAnnotations';

@Injectable({
  providedIn: 'root'
})
export class ResourceRequestService {

  constructor(private config: ConfigurationsetupService,
    private serviceRequest: HttpcallService) { }

  claimResource(request: IRequest): Observable<any> {
    request.url = this.config.configservice.SERVER[ServiceRequest.CLAIMSERVER] + '/' + request.url;
    return this.resourceRequest(request);
  }

  utilityResource(request: IRequest): Observable<any> {
    request.url = this.config.configservice.SERVER[ServiceRequest.UTITILTYSERVER] + '/' + request.url;
    return this.resourceRequest(request);
  }

  codesResource(request: IRequest): Observable<any> {
    request.url = this.config.configservice.SERVER[ServiceRequest.CODESERVER] + '/' + request.url;
    return this.resourceRequest(request);
  }

  multiLingualResource(request: IRequest): Observable<any> {
    request.url = this.config.configservice.SERVER[ServiceRequest.RESOURCESERVER] + '/' + request.url;
    return this.resourceRequest(request);
  }

  claimAPIResource(request: IRequest): Observable<any> {
    request.url = this.config.configservice.SERVER[ServiceRequest.BASEAPISERVER] + '/' + request.url;
    return this.resourceRequest(request);
  }

  createClaimAPIPath(href: string): string {
    return this.config.configservice.SERVER[ServiceRequest.BASEAPISERVER] + '/' + href;
  }

  createClaimPath(href: string): string {
    return this.config.configservice.SERVER[ServiceRequest.CLAIMSERVER] + '/' + href;
  }

  createCodePath(href: string): string {
    return this.config.configservice.SERVER[ServiceRequest.CODESERVER] + '/' + href;
  }

  createUtiltyPath(href: string): string {
    return this.config.configservice.SERVER[ServiceRequest.UTITILTYSERVER] + '/' + href;
  }

  createResourcePath(href: string): string {
    return this.config.configservice.SERVER[ServiceRequest.RESOURCESERVER] + '/' + href;
  }

  createEnitiyPath(href: string): string {
    return this.config.configservice.SERVER[ServiceRequest.ENTITYSERVER] + '/' + href;
  }


  private resourceRequest(request: IRequest): Observable<any> {

    switch (request.methodtype) {
      case EMethod.GET:
        return this.serviceRequest.get(request.url, request.params);
        break;
      case EMethod.PATCH:
        return this.serviceRequest.patch(request.url, request.body);
        break;
      case EMethod.POST:
        return this.serviceRequest.post(request.url, request.body, request.params);
        break;
      default:
        break;
    }

  }
}
