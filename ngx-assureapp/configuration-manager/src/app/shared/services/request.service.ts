import { HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ConfigurationsetupService, ELookupType, EMethod, HttpcallService, IConfig, IRequest, ServiceRequest } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { baseCodesPath, baseGridStatePath, baseResourcePath } from '../consts/app.consts';
import { LookupRequest } from '../models/app-models';

@Injectable({
  providedIn: 'root'
})
export class RequestService {

  constructor(private config: ConfigurationsetupService,
    private serviceRequest: HttpcallService) { }

  claimResource(request: IRequest): Observable<any> {
    const server = this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice);
    request.url = server + '/' + request.url;
    return this.resourceRequest(request);
  }

  utilityResource(request: IRequest, allowOverideServer = false): Observable<any> {
    if (!allowOverideServer) {
      const server = this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice);
      request.url = server + '/' + request.url;
    }
    return this.resourceRequest(request);
  }

  workFlowResource(request: IRequest, allowOverideServer = false): Observable<any> {
    if (!allowOverideServer) {
      const server = this.getServer(ServiceRequest.WORKFLOW, this.config.configservice);
      request.url = server + '/' + request.url;
    }
    return this.resourceRequest(request);
  }

  codesResource(request: IRequest): Observable<any> {
    const server = this.getServer(ServiceRequest.CODESERVER, this.config.configservice);
    request.url = server + '/' + request.url;
    return this.resourceRequest(request);
  }

  userResource(request: IRequest): Observable<any> {
    const server = this.getServer(ServiceRequest.USERSERVER, this.config.configservice);
    request.url = server + '/' + request.url;
    return this.resourceRequest(request);
  }

  multiLingualResource(request: IRequest): Observable<any> {
    const server = this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice);
    request.url = server + '/' + request.url;
    return this.resourceRequest(request);
  }

  claimAPIResource(request: IRequest): Observable<any> {
    const server = this.getServer(ServiceRequest.RMASERVER, this.config.configservice);
    request.url = server + '/' + request.url;
    return this.resourceRequest(request);
  }

  createClaimAPIPath(href: string): string {
    return this.getServer(ServiceRequest.RMASERVER, this.config.configservice) + '/' + href;
  }

  createClaimPath(href: string): string {
    return this.getServer(ServiceRequest.CLAIMSERVER, this.config.configservice) + '/' + href;
  }

  createUserPath(href: string): string {
    return this.getServer(ServiceRequest.USERSERVER, this.config.configservice) + '/' + href;
  }

  createCodePath(href: string): string {
    return this.getServer(ServiceRequest.CODESERVER, this.config.configservice) + '/' + href;
  }

  createUtiltyPath(href: string): string {
    return this.getServer(ServiceRequest.UTITILTYSERVER, this.config.configservice) + '/' + href;
  }

  createResourcePath(href: string): string {
    return this.getServer(ServiceRequest.RESOURCESERVER, this.config.configservice) + '/' + href;
  }

  createWorkFlowPath(href: string): string {
    return this.getServer(ServiceRequest.WORKFLOW, this.config.configservice) + '/' + href;
  }

  createEnitiyPath(href: string): string {
    return this.getServer(ServiceRequest.ENTITYSERVER, this.config.configservice) + '/' + href;
  }

  getLookupRequests = (field, pageId?) => {
    let params = new HttpParams();
    let gridId = '';
    switch (field?.type) {
      case 'codelookup':
        gridId = field?.selectionType == ELookupType.MULTI ? 'codelookuptextnew' : 'codelookuptextnew';
        pageId = pageId == null ? '559' : pageId;
        break;
      case 'orgh':
        gridId = field?.selectionType == ELookupType.MULTI ? 'orghierarchyGridNew' : 'orghierarchyGridNew';
        params = params.append('format', 'ux');
        params = params.append('defaultlevel', 'DT');
        params = params.append('isfromlookup', 'true');
        pageId =  pageId == null ? '1018' : pageId;
        break;
    }

    let lookupRequest: LookupRequest = {
      resources: {
        methodtype: EMethod.GET,
        url: this.createResourcePath(baseResourcePath.replace('{pageid}', pageId)),
        params: new HttpParams()
      },
      lookupData: {
        methodtype: EMethod.GET,
        url: this.createCodePath(baseCodesPath.replace('{codetable}', field?.params?.tableName)),
        params: new HttpParams()
      },
      state: {
        methodtype: EMethod.GET,
        url: this.createResourcePath(baseGridStatePath.replace('{gridid}', gridId)),
        params: new HttpParams()
      }
    };
    lookupRequest.lookupData.url = field?.type != 'orgh' ? lookupRequest.lookupData.url : this.createEnitiyPath('organisationhierarchy');
    lookupRequest.lookupData.params = params;
    return lookupRequest;
  }

  getUserLookupRequest = () =>{
    // case 'user':
    //   //let params = new HttpParams();
    //   params = params.append('start', '0');
    //   params = params.append('view', 'myuser');
    //   userLookupRequest = {
    //     userLookupResources: {
    //       methodtype: EMethod.GET,
    //       url: this.requestService.createResourcePath(baseGridStatePath.replace('{pageid}', pageId)) //559
    //     },
    //     otherResources: {
    //       methodtype: EMethod.GET,
    //       url: this.requestService.createResourcePath(baseGridStatePath.replace('{pageid}', pageId)) //9112
    //     },
    //     myUserData: {
    //       methodtype: EMethod.GET,
    //       url: this.requestService.createCodePath(baseCodesPath.replace('{codetable}', tableName)) //.set('start', '0').set('view', 'myuser')
    //     },
    //     userData: {
    //       methodtype: EMethod.GET,
    //       url: this.requestService.createCodePath(baseCodesPath.replace('{codetable}', tableName)) //.set('start', '0')
    //     },
    //     groupData: {
    //       methodtype: EMethod.GET,
    //       url: this.requestService.createCodePath(baseGroupsPath.replace('{codetable}', tableName)) //.set('start', '0')
    //     },
    //     userState: {
    //       methodtype: EMethod.GET,
    //       url: this.requestService.createResourcePath(baseGridStatePath.replace('{gridid}', gridId)) //userlookupmultitextnew
    //     },
    //     groupState: {
    //       methodtype: EMethod.GET,
    //       url: this.requestService.createResourcePath(baseGridStatePath.replace('{gridid}', gridId)) //grouplookupmultitextnew
    //     }
    //   }
    //   //this.lookupRequest.data.params = params;
    //   break;
  }

  private resourceRequest(request: IRequest): Observable<any> {

    switch (request.methodtype) {
      case EMethod.GET:
        return this.serviceRequest.get(request.url, request.params);
        break;
      case EMethod.PATCH:
        return this.serviceRequest.patch(request.url, request.body);
        break;
      case EMethod.PUT:
        return this.serviceRequest.put(request.url, request.body);
        break;
      case EMethod.POST:
        return this.serviceRequest.post(request.url, request.body, request.params);
      case EMethod.DELETE:
        return this.serviceRequest.delete(request.url);
        break;
      default:
        break;
    }
  }

  private getServer(serviceRequest: ServiceRequest, config: IConfig) {
    let server = '';
    server = config.SERVER[serviceRequest];
    if (server === undefined || server === null) {
      server = config.SERVER[ServiceRequest.CLAIMSROOTURI];
    }
    return server;
  }
}
