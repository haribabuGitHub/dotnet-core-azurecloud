import { LocalStorageService } from 'angular-2-local-storage';
import { ResourceRequestService } from './../../services/service-request.service';
import { IRequest, EMethod } from 'assureclaims-common';
import { of, Observable } from 'rxjs';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class HeaderService {

  constructor(private _reqResource: ResourceRequestService, private _localStorageService: LocalStorageService) { }

  getUserLogo(): Observable<string> {
    const _request: IRequest = {
      url: '/riskmasterapi/image',
      methodtype: EMethod.GET
    };
    return this._reqResource.claimAPIResource(_request);
  }

  ssologout(): Observable<any> {
    let ssoLogouError = false;
    //rupal:sso stuff
    let selectedIdp = this._localStorageService.get('selectedIdp');
    let ssOEnabled = this._localStorageService.get('isSsOEnabled');
    let clientid = this._localStorageService.get('clientId');
    let userName = this._localStorageService.get('alpha');
    let session = this._localStorageService.get('session');
    let ssoLaunchedFromUI = this._localStorageService.get('ssoLaunchedFromUI');
    let singleLogOutUrl = '';
    let ssoLogOutEnabled = '';
    this.isSingleLogOutEnabled().subscribe((data) => {
      if (data) {
        ssoLogOutEnabled = 'true';
      } else {
        ssoLogOutEnabled = 'false';
      }
      if (ssOEnabled === 'true' && ssoLogOutEnabled === 'true') {
        if (selectedIdp === null || selectedIdp === undefined || selectedIdp === '' || selectedIdp != '0') {
          of();
        } else {
          this.redirectSsoLogout(selectedIdp, ssoLaunchedFromUI, clientid, userName, session).subscribe(
            (data) => {
              if (data.error != '') {
                ssoLogouError = true;
                data.ssoLogOutError = true;
                data.ssologgedout = false;
                return of(data);
              } else {
                ssoLogouError = false;
                data.ssoLogOutError = false;
                data.ssologgedout = true;
                return of(data);
              }
            }, (error) => {
              error.ssoLogOutError = true;
              error.ssologgedout = false;
              return of(error);
            });
        }
      } else {
        //this.setLocalStorage('ssologgedout', 'false');
        return of();
      }
    });
    return of({});
  }

  isSingleLogOutEnabled(): Observable<any> {
    let queryString = '';
    let selectedIdp = this._localStorageService.get('selectedIdp');
    let ssOEnabled = this._localStorageService.get('isSsOEnabled');
    let clientid = this._localStorageService.get('clientId');
    let reqdata = {
      UserName: '',
      Password: '',
      newPassword: '',
      CaptchaInformation: '',
      captchaText: '',
      ClientId: clientid,
      isFromUX: 'true',
      IsSAMLSSOEnabled: ssOEnabled,
      SelectedIdp: selectedIdp === '' ? 0 : selectedIdp
    };

    if (clientid !== 0 && clientid != null) {
      queryString = '?ClientToken=' + clientid;
    }
    const request: IRequest = {
      url: '/riskmasterapi/authentications/SingleLogOutEnabled',
      methodtype: EMethod.POST,
      body: reqdata
    };
    return this._reqResource.claimAPIResource(request);
  }

  redirectSsoLogout(selectedIdp, ssoLaunchedFromUI, clientid, sUserName, session): Observable<any> {
    let spResourceUrl = '';
    if (ssoLaunchedFromUI === 'true')
      spResourceUrl = this._reqResource.createClaimAPIPath('/RiskmasterUI/UI/Home/LogOut.aspx');
    else
      spResourceUrl = window.location.href;

    const ssoLoginParams = {
      clientId: clientid,
      spResourceUrl: spResourceUrl,
      selectedIdp: selectedIdp,
      ssoLaunchedFromUI: ssoLaunchedFromUI
    };

    const urls = this._reqResource.createClaimAPIPath('/riskmasterapi/dashboard/singlelogout');

    const request: IRequest = {
      url: urls,
      methodtype: EMethod.POST,
      body: ssoLoginParams
    }
    return this._reqResource.claimAPIResource(request);
  }

  cognitologout = () => {
    const request: IRequest = {
      url: '/riskmasterapi/authentications/cognitologout',
      methodtype: EMethod.DELETE,
    };

    return this._reqResource.claimAPIResource(request);
  }

  logout = () => {
    const request: IRequest = {
      url: '/riskmasterapi/authentications/logout',
      methodtype: EMethod.GET,
    };
    return this._reqResource.claimAPIResource(request);
  }

}
