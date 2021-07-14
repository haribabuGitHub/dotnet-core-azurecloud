import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { Injectable, Injector } from '@angular/core';
import { HttpHeaders, HttpResponse, HttpErrorResponse, HttpClient } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { LocalStorageService } from '../../services/localstorage/dxc-localstorage.service';
import { MessageService } from '../toaster/message.service';
import { LoaderService } from '../spinner/loader.service';
import { CookieService } from 'ngx-cookie-service';
import { Router } from '@angular/router';
import * as AmazonCognitoIdentity from 'amazon-cognito-identity-js';
import * as i0 from "@angular/core";
import * as i1 from "@angular/common/http";
import * as i2 from "../localstorage/dxc-localstorage.service";
import * as i3 from "../startup/configurationsetup.service";
import * as i4 from "ngx-cookie-service";
import * as i5 from "@angular/router";
export class InterceptorService {
    constructor(http, injector, _localStorageService, config, cookieService, router) {
        this.http = http;
        this.injector = injector;
        this._localStorageService = _localStorageService;
        this.config = config;
        this.cookieService = cookieService;
        this.router = router;
        this._prefixChild = '';
        this.processRequest = () => {
            try {
                this._prefixChild = this._localStorageService['prefixChild'] != null ? this._localStorageService['prefixChild'] : '';
                const configData = this.config.configservice;
                const newDateTime = new Date().getTime() / 1000;
                const newTime = Math.trunc(newDateTime);
                const currentAccessToken = this._localStorageService.get(`${this._prefixChild}session`);
                const isCognitoAuthentication = this._localStorageService.get('isCognitoAuthentication');
                let injector = this.injector;
                if (currentAccessToken != null && isCognitoAuthentication != null && isCognitoAuthentication == "true") {
                    const splitToken = currentAccessToken.split('.');
                    const decodeToken = atob(splitToken[1]);
                    const tokenObj = JSON.parse(decodeToken);
                    const newTimeMin = ((newTime) + (5 * 60));
                    let refreshedAccessToken;
                    let refreshedIdToken;
                    if (newTimeMin > tokenObj.exp && !(this._localStorageService.get('refreshtokenstatus'))) {
                        this._localStorageService.set('refreshtokenstatus', true);
                        const userpooldata = {
                            UserPoolId: this._localStorageService.get('cognito-UserPoolId'),
                            ClientId: this._localStorageService.get('cognito-UserPoolClientId')
                        };
                        const userPool = new AmazonCognitoIdentity.CognitoUserPool(userpooldata);
                        const userData = {
                            Username: tokenObj.username,
                            Pool: userPool
                        };
                        const IdToken = new AmazonCognitoIdentity.CognitoIdToken({ IdToken: this._localStorageService.get('cognito-idToken') });
                        const AccessToken = new AmazonCognitoIdentity.CognitoAccessToken({ AccessToken: this._localStorageService.get('cognito-accesstoken') });
                        const tokenData = { IdToken, AccessToken };
                        const session = new AmazonCognitoIdentity.CognitoUserSession(tokenData);
                        const sessionData = {
                            IdToken: this._localStorageService.get('cognito-idToken'),
                            AccessToken: this._localStorageService.get('cognito-accesstoken'),
                            RefreshToken: this._localStorageService.get('cognito-refreshToken')
                        };
                        const cognitoUser = new AmazonCognitoIdentity.CognitoUser(userData);
                        // cognitoUser.setSignInUserSession = sessionData;
                        // cognitoUser.setSignInUserSession = sessionData;
                        cognitoUser.signInUserSession = session;
                        const refresh_token = new AmazonCognitoIdentity.CognitoRefreshToken({
                            RefreshToken: this._localStorageService.get('cognito-refreshToken')
                        });
                        let vm = this;
                        //cognitoUser.refreshSession(refresh_token, (refErr, session) => {
                        cognitoUser.refreshSession(refresh_token, function (refErr, session) {
                            if (refErr) {
                                throw refErr;
                            }
                            else {
                                const cognitoUserSession = session;
                                refreshedIdToken = cognitoUserSession.getIdToken().jwtToken;
                                refreshedAccessToken = cognitoUserSession.getAccessToken().jwtToken;
                                const config = {
                                    headers: {
                                        'Content-Type': 'application/json',
                                        'Authorization': 'bearer ' + vm._localStorageService.get(`${this._prefixChild}session`),
                                        'clientId': vm._localStorageService.get('clientId'),
                                        'IsFromUX': true,
                                        'ViewId': vm._localStorageService.get('currentViewId')
                                    }
                                };
                                vm.http.post(configData.SERVER.RMASERVER + '/refreshcognitotoken', {
                                    currentRefreshToken: vm._localStorageService.get('cognito-refreshToken'),
                                    newAccessToken: refreshedAccessToken,
                                    oldAccessToken: vm._localStorageService.get('cognito-accesstoken')
                                }, {
                                    headers: {
                                        'Content-Type': 'application/json',
                                        'Authorization': 'bearer ' + vm._localStorageService.get(`${this._prefixChild}session`),
                                        'clientId': vm.
                                            _localStorageService.get('clientId'),
                                        'IsFromUX': 'true',
                                        'ViewId': vm._localStorageService.get('currentViewId')
                                    }
                                }).subscribe(function (response) {
                                    vm._localStorageService.set('session', refreshedAccessToken);
                                    vm._localStorageService.set('cognito-idToken', refreshedIdToken);
                                    vm._localStorageService.set('cognito-accesstoken', refreshedAccessToken);
                                    vm._localStorageService.set('refreshtokenstatus', false);
                                    vm._localStorageService.set('Cognito-RefreshActivity', new Date());
                                });
                            }
                        });
                    }
                }
            }
            catch (ex) {
                console.log('isCognitoAuthentication', ex);
            }
        };
        this._loaderService = this.injector.get(LoaderService);
        this._logService = this.injector.get(MessageService);
    }
    intercept(request, next) {
        this._prefixChild = this._localStorageService['prefixChild'] != null ? this._localStorageService['prefixChild'] : '';
        if (!request.url.endsWith('.json')) {
            this._loaderService.show();
            this.processRequest();
        }
        if (this.config && this.config.configservice && this.config.configservice.SERVER &&
            Object.values(this.config.configservice.SERVER).findIndex((((x) => { return request.url.startsWith(x); })), request.url) > -1) {
            const header = new HttpHeaders();
            const headerJson = {
                'Content-Type': 'application/json',
                Accept: 'application/json',
                Authorization: 'bearer ' + this._localStorageService.get(`${this._prefixChild}session`),
                clientId: this._localStorageService.get('clientId')
            };
            if (this._localStorageService.get('cognito-idToken')) {
                headerJson['cognito-idToken'] = this._localStorageService.get('cognito-idToken');
            }
            const headersConfig = new HttpHeaders(headerJson);
            request = request.clone({
                headers: headersConfig
            });
        }
        return next.handle(request).pipe(tap(ev => {
            let event = ev;
            if (event.type !== 0 && !request.url.endsWith('.json')) {
                this._loaderService.hide();
                if (event.type === 4 && event['body'] !== undefined && event['body'] !== null
                    && event['body'].errors !== undefined && event['body'].errors !== null) {
                    event['body'].errors.forEach(err => {
                        if (err.type === 2) {
                            this._logService.Error(err.message, '');
                        }
                    });
                }
            }
            else if (event.type === 2 && !request.url.endsWith('.json')) {
                this._logService.Error(event);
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
                }
                catch (ex) {
                }
            }
            if (event instanceof HttpResponse) {
            }
        }, error => {
            if (error instanceof HttpErrorResponse) {
                if (error.url.indexOf('config.json') < 0) {
                    // tslint:disable-next-line: no-shadowed-variable
                    // const header: string = error.status + ': ' + error.statusText;
                    try {
                        if (error.error != null && !error.error.hasOwnProperty('message')) {
                            const message = error.error.Message === undefined ? error.error : error.error.Message;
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
                if (error.status === 401) {
                    this.router.navigate(['/logout'], { queryParams: { status: error.status } });
                }
                else if (error.status === 403) {
                    this.router.navigate(['/forbidden'], { queryParams: { status: error.status, message: error.error.Message } });
                }
            }
        }));
    }
}
InterceptorService.ɵprov = i0.ɵɵdefineInjectable({ factory: function InterceptorService_Factory() { return new InterceptorService(i0.ɵɵinject(i1.HttpClient), i0.ɵɵinject(i0.INJECTOR), i0.ɵɵinject(i2.LocalStorageService), i0.ɵɵinject(i3.ConfigurationsetupService), i0.ɵɵinject(i4.CookieService), i0.ɵɵinject(i5.Router)); }, token: InterceptorService, providedIn: "root" });
InterceptorService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
InterceptorService.ctorParameters = () => [
    { type: HttpClient },
    { type: Injector },
    { type: LocalStorageService },
    { type: ConfigurationsetupService },
    { type: CookieService },
    { type: Router }
];
function SetCookie(cookieName, cookieValue, nDays) {
    var today = new Date();
    var expire = new Date();
    if (nDays == null || nDays == 0)
        nDays = 1;
    expire.setTime(today.getTime() + 3600000 * 24 * nDays);
    document.cookie = cookieName + "=" + escape(cookieValue)
        + ";path=/;expires=" + expire['toGMTString']();
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaW50ZXJjZXB0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNyRCxPQUFPLEVBQ1ksV0FBVyxFQUFFLFlBQVksRUFBRSxpQkFBaUIsRUFDeEIsVUFBVSxFQUNoRCxNQUFNLHNCQUFzQixDQUFDO0FBRTlCLE9BQU8sRUFBZSxHQUFHLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxzREFBc0QsQ0FBQztBQUMzRixPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDNUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQzFELE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxvQkFBb0IsQ0FBQztBQUNuRCxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDekMsT0FBTyxLQUFLLHFCQUFxQixNQUFNLDRCQUE0QixDQUFDOzs7Ozs7O0FBS3BFLE1BQU0sT0FBTyxrQkFBa0I7SUFLN0IsWUFDVSxJQUFnQixFQUNoQixRQUFrQixFQUNsQixvQkFBeUMsRUFDekMsTUFBaUMsRUFDakMsYUFBNEIsRUFDNUIsTUFBYztRQUxkLFNBQUksR0FBSixJQUFJLENBQVk7UUFDaEIsYUFBUSxHQUFSLFFBQVEsQ0FBVTtRQUNsQix5QkFBb0Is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O0FBeU5mLFNBQVMsU0FBUyxDQUFDLFVBQVUsRUFBRSxXQUFXLEVBQUUsS0FBSztJQUMvQyxJQUFJLEtBQUssR0FBRyxJQUFJLElBQUksRUFBRSxDQUFDO0lBQ3ZCLElBQUksTUFBTSxHQUFHLElBQUksSUFBSSxFQUFFLENBQUM7SUFDeEIsSUFBSSxLQUFLLElBQUksSUFBSSxJQUFJLEtBQUssSUFBSSxDQUFDO1FBQUUsS0FBSyxHQUFHLENBQUMsQ0FBQztJQUUzQyxNQUFNLENBQUMsT0FBTyxDQUFDLEtBQUssQ0FBQyxPQUFPLEVBQUUsR0FBRyxPQUFPLEdBQUcsRUFBRSxHQUFHLEtBQUssQ0FBQyxDQUFDO0lBQ3ZELFFBQVEsQ0FBQyxNQUFNLEdBQUcsVUFBVSxHQUFHLEdBQUcsR0FBRyxNQUFNLENBQUMsV0FBVyxDQUFDO1VBQ3BELGtCQUFrQixHQUFHLE1BQU0sQ0FBQyxhQUFhLENBQUMsRUFBRSxDQUFDO0FBQ25ELENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSwgSW5qZWN0b3IgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHtcclxuICBIdHRwSW50ZXJjZXB0b3IsIEh0dHBIZWFkZXJzLCBIdHRwUmVzcG9uc2UsIEh0dHBFcnJvclJlc3BvbnNlLFxyXG4gIEh0dHBSZXF1ZXN0LCBIdHRwSGFuZGxlciwgSHR0cEV2ZW50LCBIdHRwQ2xpZW50XHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgZmlsdGVyLCB0YXAgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICcuLi8uLi9zZXJ2aWNlcy9sb2NhbHN0b3JhZ2UvZHhjLWxvY2Fsc3RvcmFnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLi90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IExvYWRlclNlcnZpY2UgfSBmcm9tICcuLi9zcGlubmVyL2xvYWRlci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29va2llU2VydmljZSB9IGZyb20gJ25neC1jb29raWUtc2VydmljZSc7XHJcbmltcG9ydCB7IFJvdXRlciB9IGZyb20gJ0Bhbmd1bGFyL3JvdXRlcic7XHJcbmltcG9ydCAqIGFzIEFtYXpvbkNvZ25pdG9JZGVudGl0eSBmcm9tICdhbWF6b24tY29nbml0by1pZGVudGl0eS1qcyc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBJbnRlcmNlcHRvclNlcnZpY2UgaW1wbGVtZW50cyBIdHRwSW50ZXJjZXB0b3Ige1xyXG4gIHByaXZhdGUgX2xvY2Fsc3RvcmFnZTtcclxuICBwcml2YXRlIF9sb2dTZXJ2aWNlO1xyXG4gIHByaXZhdGUgX2xvYWRlclNlcnZpY2U7XHJcbiAgcHJpdmF0ZSBfcHJlZml4Q2hpbGQgPSAnJztcclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgaHR0cDogSHR0cENsaWVudCxcclxuICAgIHByaXZhdGUgaW5qZWN0b3I6IEluamVjdG9yLFxyXG4gICAgcHJpdmF0ZSBfbG9jYWxTdG9yYWdlU2VydmljZTogTG9jYWxTdG9yYWdlU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb29raWVTZXJ2aWNlOiBDb29raWVTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSByb3V0ZXI6IFJvdXRlclxyXG4gICkge1xyXG4gICAgdGhpcy5fbG9hZGVyU2VydmljZSA9IHRoaXMuaW5qZWN0b3IuZ2V0KExvYWRlclNlcnZpY2UpO1xyXG4gICAgdGhpcy5fbG9nU2VydmljZSA9IHRoaXMuaW5qZWN0b3IuZ2V0KE1lc3NhZ2VTZXJ2aWNlKTtcclxuICB9XHJcbiAgaW50ZXJjZXB0KHJlcXVlc3Q6IEh0dHBSZXF1ZXN0PGFueT4sIG5leHQ6IEh0dHBIYW5kbGVyKTogT2JzZXJ2YWJsZTxIdHRwRXZlbnQ8YW55Pj4ge1xyXG4gICAgdGhpcy5fcHJlZml4Q2hpbGQgPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlWydwcmVmaXhDaGlsZCddICE9IG51bGwgPyB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlWydwcmVmaXhDaGlsZCddIDogJyc7XHJcbiAgICBpZiAoIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2Uuc2hvdygpO1xyXG4gICAgICB0aGlzLnByb2Nlc3NSZXF1ZXN0KCk7XHJcbiAgICB9XHJcblxyXG4gaWYgKHRoaXMuY29uZmlnICYmIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UgJiYgdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TRVJWRVIgJiZcclxuICAgICAgT2JqZWN0LnZhbHVlcyh0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNFUlZFUikuZmluZEluZGV4KCgoXHJcbiAgICAgICh4KSA9PiB7IHJldHVybiByZXF1ZXN0LnVybC5zdGFydHNXaXRoKHgpOyB9KSksIHJlcXVlc3QudXJsKSA+IC0xKSB7XHJcbiAgICAgICAgY29uc3QgaGVhZGVyID0gbmV3IEh0dHBIZWFkZXJzKCk7XHJcbiAgICAgICAgY29uc3QgaGVhZGVySnNvbiA9IHtcclxuICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICBBY2NlcHQ6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgICAgIEF1dGhvcml6YXRpb246ICdiZWFyZXIgJyArIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KGAke3RoaXMuX3ByZWZpeENoaWxkfXNlc3Npb25gKSBhcyBzdHJpbmcsXHJcbiAgICAgICAgICBjbGllbnRJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NsaWVudElkJykgYXMgc3RyaW5nXHJcbiAgICAgICAgfTtcclxuICAgICAgXHJcbiAgICAgICAgaWYodGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpKSB7XHJcbiAgICAgICAgaGVhZGVySnNvblsnY29nbml0by1pZFRva2VuJ10gPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1pZFRva2VuJyk7XHJcbiAgICAgICAgfVxyXG4gICAgICBcclxuICAgICAgICBjb25zdCBoZWFkZXJzQ29uZmlnID0gbmV3IEh0dHBIZWFkZXJzKGhlYWRlckpzb24pO1xyXG4gICAgXHJcbiAgICAgICAgcmVxdWVzdCA9IHJlcXVlc3QuY2xvbmUoe1xyXG4gICAgICAgICAgaGVhZGVyczogaGVhZGVyc0NvbmZpZ1xyXG4gICAgICAgIH0pO1xyXG4gICAgfVxyXG5cclxuICAgIHJldHVybiBuZXh0LmhhbmRsZShyZXF1ZXN0KS5waXBlKFxyXG4gICAgICB0YXAoZXYgPT4ge1xyXG4gICAgICAgIGxldCBldmVudCA9IChldiBhcyB1bmtub3duIGFzIGFueSk7XHJcbiAgICAgICAgaWYgKGV2ZW50LnR5cGUgIT09IDAgJiYgIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLmhpZGUoKTtcclxuICAgICAgICAgIGlmIChldmVudC50eXBlID09PSA0ICYmIGV2ZW50Wydib2R5J10gIT09IHVuZGVmaW5lZCAmJiBldmVudFsnYm9keSddICE9PSBudWxsXHJcbiAgICAgICAgICAgICYmIGV2ZW50Wydib2R5J10uZXJyb3JzICE9PSB1bmRlZmluZWQgJiYgZXZlbnRbJ2JvZHknXS5lcnJvcnMgIT09IG51bGwpIHtcclxuICAgICAgICAgICAgICBldmVudFsnYm9keSddLmVycm9ycy5mb3JFYWNoKGVyciA9PiB7XHJcbiAgICAgICAgICAgICAgaWYgKGVyci50eXBlID09PSAyKSB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGVyci5tZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9IGVsc2UgaWYgKGV2ZW50LnR5cGUgPT09IDIgJiYgIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGV2ZW50KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKCFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdHJ5IHtcclxuICAgICAgICAgICAgY29uc3Qgc2Vzc2lvblRpbWVEYXRhID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ1RpbWVPdXRTZXR0aW5ncycpO1xyXG4gICAgICAgICAgICBjb25zdCB0aW1lb3V0ID0gKHNlc3Npb25UaW1lRGF0YSAhPT0gdW5kZWZpbmVkICYmIHNlc3Npb25UaW1lRGF0YSAhPSBudWxsKSA/IHNlc3Npb25UaW1lRGF0YVswXSA6XHJcbiAgICAgICAgICAgICAgdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5USU1FT1VUO1xyXG4gICAgICAgICAgICBjb25zdCBjb29raWVXYXJuaW5nTWVzc2FnZSA9IHRoaXMuY29va2llU2VydmljZS5nZXQoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJyk7XHJcbiAgICAgICAgICAgIGlmIChjb29raWVXYXJuaW5nTWVzc2FnZSAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgICAgICAgICAgaWYgKHBhcnNlSW50KGNvb2tpZVdhcm5pbmdNZXNzYWdlKSA8IHRpbWVvdXQgLyAyKSB7XHJcbiAgICAgICAgICAgICAgICBTZXRDb29raWUoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJywgdGltZW91dCAtIDEsIDEpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5odHRwLnBvc3QodGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TRVJWRVIuUk1VSVNFUlZFUiArICcvUk1YUG9ydGFsL0FzeW5jcmhvbm91c0NhbGxCYWNrLmFzcHgvUmVuZXdBdXRoVGlja2V0RnJvbVVYJywgeyBtZXNzYWdlOiAnUmVuZXcgQXV0aCBUaWNrZXQnIH0pO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGlmIChldmVudCBpbnN0YW5jZW9mIEh0dHBSZXNwb25zZSkge1xyXG4gICAgICAgIH1cclxuICAgICAgfSwgZXJyb3IgPT4ge1xyXG4gICAgICAgIGlmIChlcnJvciBpbnN0YW5jZW9mIEh0dHBFcnJvclJlc3BvbnNlKSB7XHJcbiAgICAgICAgICBpZiAoZXJyb3IudXJsLmluZGV4T2YoJ2NvbmZpZy5qc29uJykgPCAwKSB7XHJcbiAgICAgICAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc2hhZG93ZWQtdmFyaWFibGVcclxuICAgICAgICAgICAgLy8gY29uc3QgaGVhZGVyOiBzdHJpbmcgPSBlcnJvci5zdGF0dXMgKyAnOiAnICsgZXJyb3Iuc3RhdHVzVGV4dDtcclxuICAgICAgICAgICAgdHJ5IHtcclxuICAgICAgICAgICAgICBpZiAoZXJyb3IuZXJyb3IgIT0gbnVsbCAmJiAhZXJyb3IuZXJyb3IuaGFzT3duUHJvcGVydHkoJ21lc3NhZ2UnKSkge1xyXG4gICAgICAgICAgICAgICAgY29uc3QgbWVzc2FnZSA9IGVycm9yLmVycm9yLk1lc3NhZ2UgPT09IHVuZGVmaW5lZCA/IGVycm9yLmVycm9yIDogZXJyb3IuZXJyb3IuTWVzc2FnZTtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihtZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKGVycm9yLnN0YXR1cyA9PT0gNDAxKSB7XHJcbiAgICAgICAgICAgIHRoaXMucm91dGVyLm5hdmlnYXRlXHJcbiAgICAgICAgICAgICAgKFsnL2xvZ291dCddLCB7IHF1ZXJ5UGFyYW1zOiB7IHN0YXR1czogZXJyb3Iuc3RhdHVzIH0gfSk7XHJcbiAgICAgICAgICB9IGVsc2UgaWYgKGVycm9yLnN0YXR1cyA9PT0gNDAzKSB7XHJcbiAgICAgICAgICAgIHRoaXMucm91dGVyLm5hdmlnYXRlXHJcbiAgICAgICAgICAgICAgKFsnL2ZvcmJpZGRlbiddLCB7IHF1ZXJ5UGFyYW1zOiB7IHN0YXR1czogZXJyb3Iuc3RhdHVzLCBtZXNzYWdlOiBlcnJvci5lcnJvci5NZXNzYWdlIH0gfSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KVxyXG4gICAgKTtcclxuICB9XHJcblxyXG4gIHByb2Nlc3NSZXF1ZXN0ID0gKCkgPT4ge1xyXG4gICAgdHJ5IHtcclxuICAgICAgdGhpcy5fcHJlZml4Q2hpbGQgPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlWydwcmVmaXhDaGlsZCddICE9IG51bGwgPyB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlWydwcmVmaXhDaGlsZCddIDogJyc7XHJcbiAgICAgIGNvbnN0IGNvbmZpZ0RhdGEgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlO1xyXG4gICAgICBjb25zdCBuZXdEYXRlVGltZSA9IG5ldyBEYXRlKCkuZ2V0VGltZSgpIC8gMTAwMDtcclxuICAgICAgY29uc3QgbmV3VGltZSA9IE1hdGgudHJ1bmMobmV3RGF0ZVRpbWUpO1xyXG4gICAgICBjb25zdCBjdXJyZW50QWNjZXNzVG9rZW4gPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldChgJHt0aGlzLl9wcmVmaXhDaGlsZH1zZXNzaW9uYCkgYXMgc3RyaW5nO1xyXG4gICAgICBjb25zdCBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdpc0NvZ25pdG9BdXRoZW50aWNhdGlvbicpO1xyXG4gICAgICBsZXQgaW5qZWN0b3IgPSB0aGlzLmluamVjdG9yO1xyXG4gICAgICBpZiAoY3VycmVudEFjY2Vzc1Rva2VuICE9IG51bGwgJiYgaXNDb2duaXRvQXV0aGVudGljYXRpb24gIT0gbnVsbCAmJiBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiA9PSBcInRydWVcIikge1xyXG4gICAgICAgIGNvbnN0IHNwbGl0VG9rZW4gPSBjdXJyZW50QWNjZXNzVG9rZW4uc3BsaXQoJy4nKTtcclxuICAgICAgICBjb25zdCBkZWNvZGVUb2tlbiA9IGF0b2Ioc3BsaXRUb2tlblsxXSk7XHJcbiAgICAgICAgY29uc3QgdG9rZW5PYmogPSBKU09OLnBhcnNlKGRlY29kZVRva2VuKTtcclxuICAgICAgICBjb25zdCBuZXdUaW1lTWluID0gKChuZXdUaW1lKSArICg1ICogNjApKTtcclxuICAgICAgICBsZXQgcmVmcmVzaGVkQWNjZXNzVG9rZW47XHJcbiAgICAgICAgbGV0IHJlZnJlc2hlZElkVG9rZW47XHJcbiAgICAgICAgaWYgKG5ld1RpbWVNaW4gPiB0b2tlbk9iai5leHAgJiYgISh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgncmVmcmVzaHRva2Vuc3RhdHVzJykpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgncmVmcmVzaHRva2Vuc3RhdHVzJywgdHJ1ZSk7XHJcbiAgICAgICAgICBjb25zdCB1c2VycG9vbGRhdGE6IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5JQ29nbml0b1VzZXJQb29sRGF0YSA9IHtcclxuICAgICAgICAgICAgVXNlclBvb2xJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tVXNlclBvb2xJZCcpLFxyXG4gICAgICAgICAgICBDbGllbnRJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tVXNlclBvb2xDbGllbnRJZCcpXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IHVzZXJQb29sID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlclBvb2wodXNlcnBvb2xkYXRhKTtcclxuICAgICAgICAgIGNvbnN0IHVzZXJEYXRhID0ge1xyXG4gICAgICAgICAgICBVc2VybmFtZTogdG9rZW5PYmoudXNlcm5hbWUsXHJcbiAgICAgICAgICAgIFBvb2w6IHVzZXJQb29sXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IElkVG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9JZFRva2VuKHsgSWRUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpIH0pO1xyXG4gICAgICAgICAgY29uc3QgQWNjZXNzVG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9BY2Nlc3NUb2tlbihcclxuICAgICAgICAgICAgeyBBY2Nlc3NUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nKSB9KTtcclxuICAgICAgICAgIGNvbnN0IHRva2VuRGF0YSA9IHsgSWRUb2tlbiwgQWNjZXNzVG9rZW4gfTtcclxuICAgICAgICAgIGNvbnN0IHNlc3Npb24gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9Vc2VyU2Vzc2lvbih0b2tlbkRhdGEpO1xyXG5cclxuICAgICAgICAgIGNvbnN0IHNlc3Npb25EYXRhID0ge1xyXG4gICAgICAgICAgICBJZFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1pZFRva2VuJyksXHJcbiAgICAgICAgICAgIEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpLFxyXG4gICAgICAgICAgICBSZWZyZXNoVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLXJlZnJlc2hUb2tlbicpXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IGNvZ25pdG9Vc2VyID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlcih1c2VyRGF0YSk7XHJcbiAgICAgICAgICAvLyBjb2duaXRvVXNlci5zZXRTaWduSW5Vc2VyU2Vzc2lvbiA9IHNlc3Npb25EYXRhO1xyXG4gICAgICAgICAgLy8gY29nbml0b1VzZXIuc2V0U2lnbkluVXNlclNlc3Npb24gPSBzZXNzaW9uRGF0YTtcclxuICAgICAgICAgIChjb2duaXRvVXNlciBhcyBhbnkpLnNpZ25JblVzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuXHJcbiAgICAgICAgICBjb25zdCByZWZyZXNoX3Rva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvUmVmcmVzaFRva2VuKHtcclxuICAgICAgICAgICAgUmVmcmVzaFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgICBsZXQgdm0gPSB0aGlzO1xyXG4gICAgICAgICAgLy9jb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCAocmVmRXJyLCBzZXNzaW9uKSA9PiB7XHJcbiAgICAgICAgICBjb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCBmdW5jdGlvbiAocmVmRXJyLCBzZXNzaW9uKSB7XHJcbiAgICAgICAgICAgIGlmIChyZWZFcnIpIHtcclxuICAgICAgICAgICAgICB0aHJvdyByZWZFcnI7XHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgY29uc3QgY29nbml0b1VzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRJZFRva2VuID0gY29nbml0b1VzZXJTZXNzaW9uLmdldElkVG9rZW4oKS5qd3RUb2tlbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRBY2Nlc3NUb2tlbiA9IGNvZ25pdG9Vc2VyU2Vzc2lvbi5nZXRBY2Nlc3NUb2tlbigpLmp3dFRva2VuO1xyXG5cclxuICAgICAgICAgICAgICBjb25zdCBjb25maWcgPSB7XHJcbiAgICAgICAgICAgICAgICBoZWFkZXJzOiB7XHJcbiAgICAgICAgICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICAgICAgICAgICdBdXRob3JpemF0aW9uJzogJ2JlYXJlciAnICsgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KGAke3RoaXMuX3ByZWZpeENoaWxkfXNlc3Npb25gKSxcclxuICAgICAgICAgICAgICAgICAgJ2NsaWVudElkJzogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjbGllbnRJZCcpLFxyXG4gICAgICAgICAgICAgICAgICAnSXNGcm9tVVgnOiB0cnVlLFxyXG4gICAgICAgICAgICAgICAgICAnVmlld0lkJzogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjdXJyZW50Vmlld0lkJylcclxuICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgICAgICB2bS5odHRwLnBvc3QoXHJcbiAgICAgICAgICAgICAgICBjb25maWdEYXRhLlNFUlZFUi5STUFTRVJWRVIgKyAnL3JlZnJlc2hjb2duaXRvdG9rZW4nLFxyXG4gICAgICAgICAgICAgICAge1xyXG4gICAgICAgICAgICAgICAgICBjdXJyZW50UmVmcmVzaFRva2VuOlxyXG4gICAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKSxcclxuICAgICAgICAgICAgICAgICAgbmV3QWNjZXNzVG9rZW46IHJlZnJlc2hlZEFjY2Vzc1Rva2VuLFxyXG4gICAgICAgICAgICAgICAgICBvbGRBY2Nlc3NUb2tlbjogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWFjY2Vzc3Rva2VuJylcclxuICAgICAgICAgICAgICAgIH0sIHtcclxuICAgICAgICAgICAgICAgICAgaGVhZGVyczoge1xyXG4gICAgICAgICAgICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICAgICAgICAgICAgJ0F1dGhvcml6YXRpb24nOiAnYmVhcmVyICcgKyB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoYCR7dGhpcy5fcHJlZml4Q2hpbGR9c2Vzc2lvbmApLFxyXG4gICAgICAgICAgICAgICAgICAgICdjbGllbnRJZCc6IHZtLlxyXG4gICAgICAgICAgICAgICAgICAgIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY2xpZW50SWQnKSxcclxuICAgICAgICAgICAgICAgICAgICAnSXNGcm9tVVgnOiAndHJ1ZScsXHJcbiAgICAgICAgICAgICAgICAgICAgJ1ZpZXdJZCc6IHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY3VycmVudFZpZXdJZCcpXHJcbiAgICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICAgIH0pLnN1YnNjcmliZVxyXG4gICAgICAgICAgICAgICAgKGZ1bmN0aW9uIChyZXNwb25zZSkge1xyXG4gICAgICAgICAgICAgICAgICB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3Nlc3Npb24nLCByZWZyZXNoZWRBY2Nlc3NUb2tlbik7XHJcbiAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnY29nbml0by1pZFRva2VuJywgcmVmcmVzaGVkSWRUb2tlbik7XHJcbiAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnY29nbml0by1hY2Nlc3N0b2tlbicsIHJlZnJlc2hlZEFjY2Vzc1Rva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnLCBmYWxzZSk7XHJcbiAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnQ29nbml0by1SZWZyZXNoQWN0aXZpdHknLCBuZXcgRGF0ZSgpKTtcclxuICAgICAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICBjb25zb2xlLmxvZygnaXNDb2duaXRvQXV0aGVudGljYXRpb24nLCBleCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxufVxyXG5mdW5jdGlvbiBTZXRDb29raWUoY29va2llTmFtZSwgY29va2llVmFsdWUsIG5EYXlzKSB7XHJcbiAgdmFyIHRvZGF5ID0gbmV3IERhdGUoKTtcclxuICB2YXIgZXhwaXJlID0gbmV3IERhdGUoKTtcclxuICBpZiAobkRheXMgPT0gbnVsbCB8fCBuRGF5cyA9PSAwKSBuRGF5cyA9IDE7XHJcblxyXG4gIGV4cGlyZS5zZXRUaW1lKHRvZGF5LmdldFRpbWUoKSArIDM2MDAwMDAgKiAyNCAqIG5EYXlzKTtcclxuICBkb2N1bWVudC5jb29raWUgPSBjb29raWVOYW1lICsgXCI9XCIgKyBlc2NhcGUoY29va2llVmFsdWUpXHJcbiAgICArIFwiO3BhdGg9LztleHBpcmVzPVwiICsgZXhwaXJlWyd0b0dNVFN0cmluZyddKCk7XHJcbn1cclxuXHJcblxyXG4iXX0=