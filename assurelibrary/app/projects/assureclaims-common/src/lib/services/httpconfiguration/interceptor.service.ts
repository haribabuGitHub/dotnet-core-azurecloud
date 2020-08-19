import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { Injectable, Injector } from '@angular/core';
import {
  HttpInterceptor, HttpHeaders, HttpResponse, HttpErrorResponse,
  HttpRequest, HttpHandler, HttpEvent, HttpClient
} from '@angular/common/http';
import { Observable } from 'rxjs';
import { map, filter, tap } from 'rxjs/operators';
import { LocalStorageService } from 'angular-2-local-storage';
import { MessageService } from '../toaster/message.service';
import { LoaderService } from '../spinner/loader.service';
import { CookieService } from 'ngx-cookie-service';
import { Router } from '@angular/router';
import * as AmazonCognitoIdentity from 'amazon-cognito-identity-js';

@Injectable({
  providedIn: 'root'
})
export class InterceptorService implements HttpInterceptor {
  private _localstorage;
  private _logService;
  private _loaderService;
  constructor(
    private http: HttpClient,
    private injector: Injector,
    private _localStorageService: LocalStorageService,
    private config: ConfigurationsetupService,
    private cookieService: CookieService,
    private router: Router
  ) {
    this._loaderService = this.injector.get(LoaderService);
    this._logService = this.injector.get(MessageService);
  }
  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    if (!request.url.endsWith('.json')) {
      this._loaderService.show();
    }

    const header = new HttpHeaders();
    const headerJson = {
      'Content-Type': 'application/json',
      Accept: 'application/json',
      Authorization: 'bearer ' + ((localStorage.getItem('rma.csc.com.session') == null) ?
        '' : localStorage.getItem('rma.csc.com.session').replace(/\"/g, '')),
      // clientId: '' + localStorage.getItem('rma.csc.com.clientId') == null ?
      //   localStorage.getItem('rma.csc.com.clientId') : '0'
    };
    const headersConfig = new HttpHeaders(headerJson);

    request = request.clone({
      headers: headersConfig
    });

    return next.handle(request).pipe(
      tap(ev => {
        if (ev.type !== 0 && !request.url.endsWith('.json')) {
          this._loaderService.hide();
          if (ev.type === 4 && ev['body'] !== undefined && ev['body'].errors !== undefined && ev['body'].errors !== null) {
            ev['body'].errors.forEach(err => {
              if (err.type === 2) {
                this._logService.Error(err.message, '');
              }
            });
          }
        } else if (ev.type === 2 && !request.url.endsWith('.json')) {
          this._logService.Error(ev);
        }
        if (!request.url.endsWith('.json')) {
          try {
            const sessionTimeData = this._localStorageService.get('TimeOutSettings');
            const timeout = (sessionTimeData !== undefined && sessionTimeData != null) ? sessionTimeData[0] :
              this.config.configservice.TIMEOUT;
            const cookieWarningMessage = this.cookieService.get('cookieWarningMessage');
            if (cookieWarningMessage !== undefined) {
              if (parseInt(cookieWarningMessage) < timeout / 2) {
                SetCookie('cookieWarningMessage', timeout - 1, 1);
                this.http.post(this.config.configservice.SERVER.RMUISERVER + '/RMXPortal/AsyncrhonousCallBack.aspx/RenewAuthTicketFromUX', { message: 'Renew Auth Ticket' });
              }
            }
          } catch (ex) {
          }
        }

        if (ev instanceof HttpResponse) {
        }
      }, error => {
        if (error instanceof HttpErrorResponse) {
          if (error.url.indexOf('config.json') < 0) {
            // tslint:disable-next-line: no-shadowed-variable
            ///const header: string = error.status + ': ' + error.statusText;
            try {
              if (error.error != null) {
                const message = error.error.title === undefined ? error.error : error.error.title;
                this._loaderService.hide();
                this._logService.Error(message, '');
              }
              else {

                this._loaderService.hide();
              }

            }
            catch (ex) {
            }
          }
          if (error.status === 401 || error.status === 403) {
            this.router.navigateByUrl('/logout?status=' + error.status);
          }
        }
      })
    );
  }

  processRequest = () => {
    const configData = this.config.configservice;
    let newDateTime = new Date().getTime() / 1000;
    let newTime = Math.trunc(newDateTime);
    let currentAccessToken = this._localStorageService.get('session') as string;
    let isCognitoAuthentication = this._localStorageService.get('isCognitoAuthentication');
    if (currentAccessToken != null && isCognitoAuthentication != null && isCognitoAuthentication == "true") {
      let splitToken = currentAccessToken.split('.');
      let decodeToken = atob(splitToken[1]);
      let tokenObj = JSON.parse(decodeToken);
      let newTimeMin = ((newTime) + (5 * 60));
      let refreshedAccessToken;
      let refreshedIdToken;
      if (newTimeMin > tokenObj.exp && !(this._localStorageService.get('refreshtokenstatus'))) {
        this._localStorageService.set('refreshtokenstatus', true);
        let userpooldata: AmazonCognitoIdentity.ICognitoUserPoolData = {
          UserPoolId: this._localStorageService.get('cognito-UserPoolId'),
          ClientId: this._localStorageService.get('cognito-UserPoolClientId')
        };

        var userPool = new AmazonCognitoIdentity.CognitoUserPool(userpooldata);
        var userData = {
          Username: tokenObj.username,
          Pool: userPool
        };

        var IdToken = new AmazonCognitoIdentity.CognitoIdToken({ IdToken: this._localStorageService.get('cognito-idToken') });
        var AccessToken = new AmazonCognitoIdentity.CognitoAccessToken({ AccessToken: this._localStorageService.get('cognito-accesstoken') });
        var tokenData = { 'IdToken': IdToken, 'AccessToken': AccessToken };
        var session = new AmazonCognitoIdentity.CognitoUserSession(tokenData);

        var sessionData = {
          IdToken: this._localStorageService.get('cognito-idToken'),
          AccessToken: this._localStorageService.get('cognito-accesstoken'),
          RefreshToken: this._localStorageService.get('cognito-refreshToken')
        };

        let cognitoUser = new AmazonCognitoIdentity.CognitoUser(userData);
        cognitoUser.setSignInUserSession(sessionData as any);
        // cognitoUser.setSignInUserSession = sessionData;
        (cognitoUser as any).signInUserSession = session;

        var refresh_token = new AmazonCognitoIdentity.CognitoRefreshToken({
          RefreshToken: this._localStorageService.get('cognito-refreshToken')
        });
        //cognitoUser.refreshSession(refresh_token, (refErr, session) => {
        cognitoUser.refreshSession(refresh_token, function (refErr, session) {
          if (refErr) {
            throw refErr;
          }
          else {
            var cognitoUserSession = session;
            refreshedIdToken = cognitoUserSession.getIdToken().jwtToken;
            refreshedAccessToken = cognitoUserSession.getAccessToken().jwtToken;

            var config = {
              headers: {
                'Content-Type': 'application/json',
                'Authorization': 'bearer ' + this._localStorageService.get('session'),
                'clientId': this._localStorageService.get('clientId'),
                'IsFromUX': true,
                'ViewId': this._localStorageService.get('currentViewId')
              }
            }
            this.http.post(configData.SERVER.RMASERVER + '/riskmasterapi/refreshcognitotoken', { currentRefreshToken: this._localStorageService.get('cognito-refreshToken'), newAccessToken: refreshedAccessToken, oldAccessToken: this._localStorageService.get('cognito-accesstoken') }, config)
              .then(function (response) {
                this._localStorageService.set('session', refreshedAccessToken);
                this._localStorageService.set('cognito-idToken', refreshedIdToken);
                this._localStorageService.set('cognito-accesstoken', refreshedAccessToken);
                this._localStorageService.set('refreshtokenstatus', false);
                this._localStorageService.set('Cognito-RefreshActivity', new Date());

              });
          }
        });

      }
    }
  }

}
function SetCookie(cookieName, cookieValue, nDays) {
  var today = new Date();
  var expire = new Date();
  if (nDays == null || nDays == 0) nDays = 1;

  expire.setTime(today.getTime() + 3600000 * 24 * nDays);
  document.cookie = cookieName + "=" + escape(cookieValue)
    + ";path=/;expires=" + expire['toGMTString']();
}


