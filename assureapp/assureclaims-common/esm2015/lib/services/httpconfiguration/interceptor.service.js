/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/httpconfiguration/interceptor.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { Injectable, Injector } from '@angular/core';
import { HttpHeaders, HttpResponse, HttpErrorResponse, HttpClient } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { LocalStorageService } from 'angular-2-local-storage';
import { MessageService } from '../toaster/message.service';
import { LoaderService } from '../spinner/loader.service';
import { CookieService } from 'ngx-cookie-service';
import { Router } from '@angular/router';
import * as AmazonCognitoIdentity from 'amazon-cognito-identity-js';
import * as i0 from "@angular/core";
import * as i1 from "@angular/common/http";
import * as i2 from "angular-2-local-storage";
import * as i3 from "../startup/configurationsetup.service";
import * as i4 from "ngx-cookie-service";
import * as i5 from "@angular/router";
export class InterceptorService {
    /**
     * @param {?} http
     * @param {?} injector
     * @param {?} _localStorageService
     * @param {?} config
     * @param {?} cookieService
     * @param {?} router
     */
    constructor(http, injector, _localStorageService, config, cookieService, router) {
        this.http = http;
        this.injector = injector;
        this._localStorageService = _localStorageService;
        this.config = config;
        this.cookieService = cookieService;
        this.router = router;
        this.processRequest = (/**
         * @return {?}
         */
        () => {
            try {
                /** @type {?} */
                const configData = this.config.configservice;
                /** @type {?} */
                const newDateTime = new Date().getTime() / 1000;
                /** @type {?} */
                const newTime = Math.trunc(newDateTime);
                /** @type {?} */
                const currentAccessToken = (/** @type {?} */ (this._localStorageService.get('session')));
                /** @type {?} */
                const isCognitoAuthentication = this._localStorageService.get('isCognitoAuthentication');
                if (currentAccessToken != null && isCognitoAuthentication != null && isCognitoAuthentication == "true") {
                    /** @type {?} */
                    const splitToken = currentAccessToken.split('.');
                    /** @type {?} */
                    const decodeToken = atob(splitToken[1]);
                    /** @type {?} */
                    const tokenObj = JSON.parse(decodeToken);
                    /** @type {?} */
                    const newTimeMin = ((newTime) + (5 * 60));
                    /** @type {?} */
                    let refreshedAccessToken;
                    /** @type {?} */
                    let refreshedIdToken;
                    if (newTimeMin > tokenObj.exp && !(this._localStorageService.get('refreshtokenstatus'))) {
                        this._localStorageService.set('refreshtokenstatus', true);
                        /** @type {?} */
                        const userpooldata = {
                            UserPoolId: this._localStorageService.get('cognito-UserPoolId'),
                            ClientId: this._localStorageService.get('cognito-UserPoolClientId')
                        };
                        /** @type {?} */
                        const userPool = new AmazonCognitoIdentity.CognitoUserPool(userpooldata);
                        /** @type {?} */
                        const userData = {
                            Username: tokenObj.username,
                            Pool: userPool
                        };
                        /** @type {?} */
                        const IdToken = new AmazonCognitoIdentity.CognitoIdToken({ IdToken: this._localStorageService.get('cognito-idToken') });
                        /** @type {?} */
                        const AccessToken = new AmazonCognitoIdentity.CognitoAccessToken({ AccessToken: this._localStorageService.get('cognito-accesstoken') });
                        /** @type {?} */
                        const tokenData = { IdToken, AccessToken };
                        /** @type {?} */
                        const session = new AmazonCognitoIdentity.CognitoUserSession(tokenData);
                        /** @type {?} */
                        const sessionData = {
                            IdToken: this._localStorageService.get('cognito-idToken'),
                            AccessToken: this._localStorageService.get('cognito-accesstoken'),
                            RefreshToken: this._localStorageService.get('cognito-refreshToken')
                        };
                        /** @type {?} */
                        const cognitoUser = new AmazonCognitoIdentity.CognitoUser(userData);
                        cognitoUser.setSignInUserSession((/** @type {?} */ (sessionData)));
                        // cognitoUser.setSignInUserSession = sessionData;
                        ((/** @type {?} */ (cognitoUser))).signInUserSession = session;
                        /** @type {?} */
                        const refresh_token = new AmazonCognitoIdentity.CognitoRefreshToken({
                            RefreshToken: this._localStorageService.get('cognito-refreshToken')
                        });
                        //cognitoUser.refreshSession(refresh_token, (refErr, session) => {
                        cognitoUser.refreshSession(refresh_token, (/**
                         * @param {?} refErr
                         * @param {?} session
                         * @return {?}
                         */
                        function (refErr, session) {
                            if (refErr) {
                                throw refErr;
                            }
                            else {
                                /** @type {?} */
                                const cognitoUserSession = session;
                                refreshedIdToken = cognitoUserSession.getIdToken().jwtToken;
                                refreshedAccessToken = cognitoUserSession.getAccessToken().jwtToken;
                                /** @type {?} */
                                const config = {
                                    headers: {
                                        'Content-Type': 'application/json',
                                        'Authorization': 'bearer ' + this._localStorageService.get('session'),
                                        'clientId': this._localStorageService.get('clientId'),
                                        'IsFromUX': true,
                                        'ViewId': this._localStorageService.get('currentViewId')
                                    }
                                };
                                this.http.post(configData.SERVER.RMASERVER + '/riskmasterapi/refreshcognitotoken', { currentRefreshToken: this._localStorageService.get('cognito-refreshToken'), newAccessToken: refreshedAccessToken, oldAccessToken: this._localStorageService.get('cognito-accesstoken') }, config)
                                    .then((/**
                                 * @param {?} response
                                 * @return {?}
                                 */
                                function (response) {
                                    this._localStorageService.set('session', refreshedAccessToken);
                                    this._localStorageService.set('cognito-idToken', refreshedIdToken);
                                    this._localStorageService.set('cognito-accesstoken', refreshedAccessToken);
                                    this._localStorageService.set('refreshtokenstatus', false);
                                    this._localStorageService.set('Cognito-RefreshActivity', new Date());
                                }));
                            }
                        }));
                    }
                }
            }
            catch (ex) {
                console.log('isCognitoAuthentication', ex);
            }
        });
        this._loaderService = this.injector.get(LoaderService);
        this._logService = this.injector.get(MessageService);
    }
    /**
     * @param {?} request
     * @param {?} next
     * @return {?}
     */
    intercept(request, next) {
        if (!request.url.endsWith('.json')) {
            this._loaderService.show();
            this.processRequest();
        }
        /** @type {?} */
        const header = new HttpHeaders();
        /** @type {?} */
        const headerJson = {
            'Content-Type': 'application/json',
            Accept: 'application/json',
            Authorization: (/** @type {?} */ ('bearer ' + this._localStorageService.get('session'))),
            clientId: (/** @type {?} */ (this._localStorageService.get('clientId')))
        };
        /** @type {?} */
        const headersConfig = new HttpHeaders(headerJson);
        request = request.clone({
            headers: headersConfig
        });
        return next.handle(request).pipe(tap((/**
         * @param {?} ev
         * @return {?}
         */
        ev => {
            if (ev.type !== 0 && !request.url.endsWith('.json')) {
                this._loaderService.hide();
                if (ev.type === 4 && ev['body'] !== undefined && ev['body'].errors !== undefined && ev['body'].errors !== null) {
                    ev['body'].errors.forEach((/**
                     * @param {?} err
                     * @return {?}
                     */
                    err => {
                        if (err.type === 2) {
                            this._logService.Error(err.message, '');
                        }
                    }));
                }
            }
            else if (ev.type === 2 && !request.url.endsWith('.json')) {
                this._logService.Error(ev);
            }
            if (!request.url.endsWith('.json')) {
                try {
                    /** @type {?} */
                    const sessionTimeData = this._localStorageService.get('TimeOutSettings');
                    /** @type {?} */
                    const timeout = (sessionTimeData !== undefined && sessionTimeData != null) ? sessionTimeData[0] :
                        this.config.configservice.TIMEOUT;
                    /** @type {?} */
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
            if (ev instanceof HttpResponse) {
            }
        }), (/**
         * @param {?} error
         * @return {?}
         */
        error => {
            if (error instanceof HttpErrorResponse) {
                if (error.url.indexOf('config.json') < 0) {
                    // tslint:disable-next-line: no-shadowed-variable
                    ///const header: string = error.status + ': ' + error.statusText;
                    try {
                        if (error.error != null && !error.error.hasOwnProperty('StatusText') && !error.error.hasOwnProperty('message')) {
                            /** @type {?} */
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
                if (error.status === 401) {
                    this.router.navigate(['/logout'], { queryParams: { status: error.status } });
                }
                else if (error.status === 403) {
                    this.router.navigate(['/forbidden'], { queryParams: { status: error.status } });
                }
            }
        })));
    }
}
InterceptorService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
/** @nocollapse */
InterceptorService.ctorParameters = () => [
    { type: HttpClient },
    { type: Injector },
    { type: LocalStorageService },
    { type: ConfigurationsetupService },
    { type: CookieService },
    { type: Router }
];
/** @nocollapse */ InterceptorService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function InterceptorService_Factory() { return new InterceptorService(i0.ɵɵinject(i1.HttpClient), i0.ɵɵinject(i0.INJECTOR), i0.ɵɵinject(i2.LocalStorageService), i0.ɵɵinject(i3.ConfigurationsetupService), i0.ɵɵinject(i4.CookieService), i0.ɵɵinject(i5.Router)); }, token: InterceptorService, providedIn: "root" });
if (false) {
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._localstorage;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._logService;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._loaderService;
    /** @type {?} */
    InterceptorService.prototype.processRequest;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.http;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.injector;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._localStorageService;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.config;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.cookieService;
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype.router;
}
/**
 * @param {?} cookieName
 * @param {?} cookieValue
 * @param {?} nDays
 * @return {?}
 */
function SetCookie(cookieName, cookieValue, nDays) {
    /** @type {?} */
    var today = new Date();
    /** @type {?} */
    var expire = new Date();
    if (nDays == null || nDays == 0)
        nDays = 1;
    expire.setTime(today.getTime() + 3600000 * 24 * nDays);
    document.cookie = cookieName + "=" + escape(cookieValue)
        + ";path=/;expires=" + expire['toGMTString']();
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaW50ZXJjZXB0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3BGLE9BQU8sRUFBRSxVQUFVLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JELE9BQU8sRUFDWSxXQUFXLEVBQUUsWUFBWSxFQUFFLGlCQUFpQixFQUN4QixVQUFVLEVBQ2hELE1BQU0sc0JBQXNCLENBQUM7QUFFOUIsT0FBTyxFQUFlLEdBQUcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQzlELE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUM1RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDMUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG9CQUFvQixDQUFDO0FBQ25ELE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUN6QyxPQUFPLEtBQUsscUJBQXFCLE1BQU0sNEJBQTRCLENBQUM7Ozs7Ozs7QUFLcEUsTUFBTSxPQUFPLGtCQUFrQjs7Ozs7Ozs7O0lBSTdCLFlBQ1UsSUFBZ0IsRUFDaEIsUUFBa0IsRUFDbEIsb0JBQXlDLEVBQ3pDLE1BQWlDLEVBQ2pDLGFBQTRCLEVBQzVCLE1BQWM7UUFMZCxTQUFJLEdBQUosSUFBSSxDQUFZO1FBQ2hCLGFBQVEsR0FBUixRQUFRLENBQVU7UUFDbEIseUJBQW9CLEdBQXBCLG9CQUFvQixDQUFxQjtRQUN6QyxXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUNqQyxrQkFBYSxHQUFiLGFBQWEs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WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSwgSW5qZWN0b3IgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHtcclxuICBIdHRwSW50ZXJjZXB0b3IsIEh0dHBIZWFkZXJzLCBIdHRwUmVzcG9uc2UsIEh0dHBFcnJvclJlc3BvbnNlLFxyXG4gIEh0dHBSZXF1ZXN0LCBIdHRwSGFuZGxlciwgSHR0cEV2ZW50LCBIdHRwQ2xpZW50XHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgZmlsdGVyLCB0YXAgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi4vdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMb2FkZXJTZXJ2aWNlIH0gZnJvbSAnLi4vc3Bpbm5lci9sb2FkZXIuc2VydmljZSc7XHJcbmltcG9ydCB7IENvb2tpZVNlcnZpY2UgfSBmcm9tICduZ3gtY29va2llLXNlcnZpY2UnO1xyXG5pbXBvcnQgeyBSb3V0ZXIgfSBmcm9tICdAYW5ndWxhci9yb3V0ZXInO1xyXG5pbXBvcnQgKiBhcyBBbWF6b25Db2duaXRvSWRlbnRpdHkgZnJvbSAnYW1hem9uLWNvZ25pdG8taWRlbnRpdHktanMnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgSW50ZXJjZXB0b3JTZXJ2aWNlIGltcGxlbWVudHMgSHR0cEludGVyY2VwdG9yIHtcclxuICBwcml2YXRlIF9sb2NhbHN0b3JhZ2U7XHJcbiAgcHJpdmF0ZSBfbG9nU2VydmljZTtcclxuICBwcml2YXRlIF9sb2FkZXJTZXJ2aWNlO1xyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSBodHRwOiBIdHRwQ2xpZW50LFxyXG4gICAgcHJpdmF0ZSBpbmplY3RvcjogSW5qZWN0b3IsXHJcbiAgICBwcml2YXRlIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlOiBMb2NhbFN0b3JhZ2VTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvb2tpZVNlcnZpY2U6IENvb2tpZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIHJvdXRlcjogUm91dGVyXHJcbiAgKSB7XHJcbiAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlID0gdGhpcy5pbmplY3Rvci5nZXQoTG9hZGVyU2VydmljZSk7XHJcbiAgICB0aGlzLl9sb2dTZXJ2aWNlID0gdGhpcy5pbmplY3Rvci5nZXQoTWVzc2FnZVNlcnZpY2UpO1xyXG4gIH1cclxuICBpbnRlcmNlcHQocmVxdWVzdDogSHR0cFJlcXVlc3Q8YW55PiwgbmV4dDogSHR0cEhhbmRsZXIpOiBPYnNlcnZhYmxlPEh0dHBFdmVudDxhbnk+PiB7XHJcbiAgICBpZiAoIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2Uuc2hvdygpO1xyXG4gICAgICB0aGlzLnByb2Nlc3NSZXF1ZXN0KCk7XHJcbiAgICB9XHJcblxyXG4gICAgY29uc3QgaGVhZGVyID0gbmV3IEh0dHBIZWFkZXJzKCk7XHJcbiAgICBjb25zdCBoZWFkZXJKc29uID0ge1xyXG4gICAgICAnQ29udGVudC1UeXBlJzogJ2FwcGxpY2F0aW9uL2pzb24nLFxyXG4gICAgICBBY2NlcHQ6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgQXV0aG9yaXphdGlvbjogJ2JlYXJlciAnICsgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSBhcyBzdHJpbmcsXHJcbiAgICAgIGNsaWVudElkOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY2xpZW50SWQnKSBhcyBzdHJpbmdcclxuICAgIH07XHJcbiAgICBjb25zdCBoZWFkZXJzQ29uZmlnID0gbmV3IEh0dHBIZWFkZXJzKGhlYWRlckpzb24pO1xyXG5cclxuICAgIHJlcXVlc3QgPSByZXF1ZXN0LmNsb25lKHtcclxuICAgICAgaGVhZGVyczogaGVhZGVyc0NvbmZpZ1xyXG4gICAgfSk7XHJcblxyXG4gICAgcmV0dXJuIG5leHQuaGFuZGxlKHJlcXVlc3QpLnBpcGUoXHJcbiAgICAgIHRhcChldiA9PiB7XHJcbiAgICAgICAgaWYgKGV2LnR5cGUgIT09IDAgJiYgIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLmhpZGUoKTtcclxuICAgICAgICAgIGlmIChldi50eXBlID09PSA0ICYmIGV2Wydib2R5J10gIT09IHVuZGVmaW5lZCAmJiBldlsnYm9keSddLmVycm9ycyAhPT0gdW5kZWZpbmVkICYmIGV2Wydib2R5J10uZXJyb3JzICE9PSBudWxsKSB7XHJcbiAgICAgICAgICAgIGV2Wydib2R5J10uZXJyb3JzLmZvckVhY2goZXJyID0+IHtcclxuICAgICAgICAgICAgICBpZiAoZXJyLnR5cGUgPT09IDIpIHtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvZ1NlcnZpY2UuRXJyb3IoZXJyLm1lc3NhZ2UsICcnKTtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0gZWxzZSBpZiAoZXYudHlwZSA9PT0gMiAmJiAhcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRoaXMuX2xvZ1NlcnZpY2UuRXJyb3IoZXYpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAoIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0cnkge1xyXG4gICAgICAgICAgICBjb25zdCBzZXNzaW9uVGltZURhdGEgPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnVGltZU91dFNldHRpbmdzJyk7XHJcbiAgICAgICAgICAgIGNvbnN0IHRpbWVvdXQgPSAoc2Vzc2lvblRpbWVEYXRhICE9PSB1bmRlZmluZWQgJiYgc2Vzc2lvblRpbWVEYXRhICE9IG51bGwpID8gc2Vzc2lvblRpbWVEYXRhWzBdIDpcclxuICAgICAgICAgICAgICB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlRJTUVPVVQ7XHJcbiAgICAgICAgICAgIGNvbnN0IGNvb2tpZVdhcm5pbmdNZXNzYWdlID0gdGhpcy5jb29raWVTZXJ2aWNlLmdldCgnY29va2llV2FybmluZ01lc3NhZ2UnKTtcclxuICAgICAgICAgICAgaWYgKGNvb2tpZVdhcm5pbmdNZXNzYWdlICE9PSB1bmRlZmluZWQpIHtcclxuICAgICAgICAgICAgICBpZiAocGFyc2VJbnQoY29va2llV2FybmluZ01lc3NhZ2UpIDwgdGltZW91dCAvIDIpIHtcclxuICAgICAgICAgICAgICAgIFNldENvb2tpZSgnY29va2llV2FybmluZ01lc3NhZ2UnLCB0aW1lb3V0IC0gMSwgMSk7XHJcbiAgICAgICAgICAgICAgICB0aGlzLmh0dHAucG9zdCh0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNFUlZFUi5STVVJU0VSVkVSICsgJy9STVhQb3J0YWwvQXN5bmNyaG9ub3VzQ2FsbEJhY2suYXNweC9SZW5ld0F1dGhUaWNrZXRGcm9tVVgnLCB7IG1lc3NhZ2U6ICdSZW5ldyBBdXRoIFRpY2tldCcgfSk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgaWYgKGV2IGluc3RhbmNlb2YgSHR0cFJlc3BvbnNlKSB7XHJcbiAgICAgICAgfVxyXG4gICAgICB9LCBlcnJvciA9PiB7XHJcbiAgICAgICAgaWYgKGVycm9yIGluc3RhbmNlb2YgSHR0cEVycm9yUmVzcG9uc2UpIHtcclxuICAgICAgICAgIGlmIChlcnJvci51cmwuaW5kZXhPZignY29uZmlnLmpzb24nKSA8IDApIHtcclxuICAgICAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1zaGFkb3dlZC12YXJpYWJsZVxyXG4gICAgICAgICAgICAvLy9jb25zdCBoZWFkZXI6IHN0cmluZyA9IGVycm9yLnN0YXR1cyArICc6ICcgKyBlcnJvci5zdGF0dXNUZXh0O1xyXG4gICAgICAgICAgICB0cnkge1xyXG4gICAgICAgICAgICAgIGlmIChlcnJvci5lcnJvciAhPSBudWxsICYmICFlcnJvci5lcnJvci5oYXNPd25Qcm9wZXJ0eSgnU3RhdHVzVGV4dCcpICYmICFlcnJvci5lcnJvci5oYXNPd25Qcm9wZXJ0eSgnbWVzc2FnZScpKSB7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBtZXNzYWdlID0gZXJyb3IuZXJyb3IudGl0bGUgPT09IHVuZGVmaW5lZCA/IGVycm9yLmVycm9yIDogZXJyb3IuZXJyb3IudGl0bGU7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLmhpZGUoKTtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvZ1NlcnZpY2UuRXJyb3IobWVzc2FnZSwgJycpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICBlbHNlIHtcclxuXHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLmhpZGUoKTtcclxuXHJcblxyXG4gICAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgY2F0Y2ggKGV4KSB7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChlcnJvci5zdGF0dXMgPT09IDQwMSkge1xyXG4gICAgICAgICAgICB0aGlzLnJvdXRlci5uYXZpZ2F0ZVxyXG4gICAgICAgICAgICAgIChbJy9sb2dvdXQnXSwgeyBxdWVyeVBhcmFtczogeyBzdGF0dXM6IGVycm9yLnN0YXR1cyB9IH0pO1xyXG4gICAgICAgICAgfSBlbHNlIGlmIChlcnJvci5zdGF0dXMgPT09IDQwMykge1xyXG4gICAgICAgICAgICB0aGlzLnJvdXRlci5uYXZpZ2F0ZVxyXG4gICAgICAgICAgICAgIChbJy9mb3JiaWRkZW4nXSwgeyBxdWVyeVBhcmFtczogeyBzdGF0dXM6IGVycm9yLnN0YXR1cyB9IH0pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSlcclxuICAgICk7XHJcbiAgfVxyXG5cclxuICBwcm9jZXNzUmVxdWVzdCA9ICgpID0+IHtcclxuICAgIHRyeSB7XHJcbiAgICAgIGNvbnN0IGNvbmZpZ0RhdGEgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlO1xyXG4gICAgICBjb25zdCBuZXdEYXRlVGltZSA9IG5ldyBEYXRlKCkuZ2V0VGltZSgpIC8gMTAwMDtcclxuICAgICAgY29uc3QgbmV3VGltZSA9IE1hdGgudHJ1bmMobmV3RGF0ZVRpbWUpO1xyXG4gICAgICBjb25zdCBjdXJyZW50QWNjZXNzVG9rZW4gPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpIGFzIHN0cmluZztcclxuICAgICAgY29uc3QgaXNDb2duaXRvQXV0aGVudGljYXRpb24gPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnaXNDb2duaXRvQXV0aGVudGljYXRpb24nKTtcclxuICAgICAgaWYgKGN1cnJlbnRBY2Nlc3NUb2tlbiAhPSBudWxsICYmIGlzQ29nbml0b0F1dGhlbnRpY2F0aW9uICE9IG51bGwgJiYgaXNDb2duaXRvQXV0aGVudGljYXRpb24gPT0gXCJ0cnVlXCIpIHtcclxuICAgICAgICBjb25zdCBzcGxpdFRva2VuID0gY3VycmVudEFjY2Vzc1Rva2VuLnNwbGl0KCcuJyk7XHJcbiAgICAgICAgY29uc3QgZGVjb2RlVG9rZW4gPSBhdG9iKHNwbGl0VG9rZW5bMV0pO1xyXG4gICAgICAgIGNvbnN0IHRva2VuT2JqID0gSlNPTi5wYXJzZShkZWNvZGVUb2tlbik7XHJcbiAgICAgICAgY29uc3QgbmV3VGltZU1pbiA9ICgobmV3VGltZSkgKyAoNSAqIDYwKSk7XHJcbiAgICAgICAgbGV0IHJlZnJlc2hlZEFjY2Vzc1Rva2VuO1xyXG4gICAgICAgIGxldCByZWZyZXNoZWRJZFRva2VuO1xyXG4gICAgICAgIGlmIChuZXdUaW1lTWluID4gdG9rZW5PYmouZXhwICYmICEodGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3JlZnJlc2h0b2tlbnN0YXR1cycpKSkge1xyXG4gICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3JlZnJlc2h0b2tlbnN0YXR1cycsIHRydWUpO1xyXG4gICAgICAgICAgY29uc3QgdXNlcnBvb2xkYXRhOiBBbWF6b25Db2duaXRvSWRlbnRpdHkuSUNvZ25pdG9Vc2VyUG9vbERhdGEgPSB7XHJcbiAgICAgICAgICAgIFVzZXJQb29sSWQ6IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLVVzZXJQb29sSWQnKSxcclxuICAgICAgICAgICAgQ2xpZW50SWQ6IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLVVzZXJQb29sQ2xpZW50SWQnKVxyXG4gICAgICAgICAgfTtcclxuXHJcbiAgICAgICAgICBjb25zdCB1c2VyUG9vbCA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1VzZXJQb29sKHVzZXJwb29sZGF0YSk7XHJcbiAgICAgICAgICBjb25zdCB1c2VyRGF0YSA9IHtcclxuICAgICAgICAgICAgVXNlcm5hbWU6IHRva2VuT2JqLnVzZXJuYW1lLFxyXG4gICAgICAgICAgICBQb29sOiB1c2VyUG9vbFxyXG4gICAgICAgICAgfTtcclxuXHJcbiAgICAgICAgICBjb25zdCBJZFRva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvSWRUb2tlbih7IElkVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWlkVG9rZW4nKSB9KTtcclxuICAgICAgICAgIGNvbnN0IEFjY2Vzc1Rva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvQWNjZXNzVG9rZW4oXHJcbiAgICAgICAgICAgIHsgQWNjZXNzVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWFjY2Vzc3Rva2VuJykgfSk7XHJcbiAgICAgICAgICBjb25zdCB0b2tlbkRhdGEgPSB7IElkVG9rZW4sIEFjY2Vzc1Rva2VuIH07XHJcbiAgICAgICAgICBjb25zdCBzZXNzaW9uID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlclNlc3Npb24odG9rZW5EYXRhKTtcclxuXHJcbiAgICAgICAgICBjb25zdCBzZXNzaW9uRGF0YSA9IHtcclxuICAgICAgICAgICAgSWRUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpLFxyXG4gICAgICAgICAgICBBY2Nlc3NUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nKSxcclxuICAgICAgICAgICAgUmVmcmVzaFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKVxyXG4gICAgICAgICAgfTtcclxuXHJcbiAgICAgICAgICBjb25zdCBjb2duaXRvVXNlciA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1VzZXIodXNlckRhdGEpO1xyXG4gICAgICAgICAgY29nbml0b1VzZXIuc2V0U2lnbkluVXNlclNlc3Npb24oc2Vzc2lvbkRhdGEgYXMgYW55KTtcclxuICAgICAgICAgIC8vIGNvZ25pdG9Vc2VyLnNldFNpZ25JblVzZXJTZXNzaW9uID0gc2Vzc2lvbkRhdGE7XHJcbiAgICAgICAgICAoY29nbml0b1VzZXIgYXMgYW55KS5zaWduSW5Vc2VyU2Vzc2lvbiA9IHNlc3Npb247XHJcblxyXG4gICAgICAgICAgY29uc3QgcmVmcmVzaF90b2tlbiA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1JlZnJlc2hUb2tlbih7XHJcbiAgICAgICAgICAgIFJlZnJlc2hUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tcmVmcmVzaFRva2VuJylcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgLy9jb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCAocmVmRXJyLCBzZXNzaW9uKSA9PiB7XHJcbiAgICAgICAgICBjb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCBmdW5jdGlvbiAocmVmRXJyLCBzZXNzaW9uKSB7XHJcbiAgICAgICAgICAgIGlmIChyZWZFcnIpIHtcclxuICAgICAgICAgICAgICB0aHJvdyByZWZFcnI7XHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgY29uc3QgY29nbml0b1VzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRJZFRva2VuID0gY29nbml0b1VzZXJTZXNzaW9uLmdldElkVG9rZW4oKS5qd3RUb2tlbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRBY2Nlc3NUb2tlbiA9IGNvZ25pdG9Vc2VyU2Vzc2lvbi5nZXRBY2Nlc3NUb2tlbigpLmp3dFRva2VuO1xyXG5cclxuICAgICAgICAgICAgICBjb25zdCBjb25maWcgPSB7XHJcbiAgICAgICAgICAgICAgICBoZWFkZXJzOiB7XHJcbiAgICAgICAgICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICAgICAgICAgICdBdXRob3JpemF0aW9uJzogJ2JlYXJlciAnICsgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSxcclxuICAgICAgICAgICAgICAgICAgJ2NsaWVudElkJzogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NsaWVudElkJyksXHJcbiAgICAgICAgICAgICAgICAgICdJc0Zyb21VWCc6IHRydWUsXHJcbiAgICAgICAgICAgICAgICAgICdWaWV3SWQnOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY3VycmVudFZpZXdJZCcpXHJcbiAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIHRoaXMuaHR0cC5wb3N0KGNvbmZpZ0RhdGEuU0VSVkVSLlJNQVNFUlZFUiArICcvcmlza21hc3RlcmFwaS9yZWZyZXNoY29nbml0b3Rva2VuJywgeyBjdXJyZW50UmVmcmVzaFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKSwgbmV3QWNjZXNzVG9rZW46IHJlZnJlc2hlZEFjY2Vzc1Rva2VuLCBvbGRBY2Nlc3NUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nKSB9LCBjb25maWcpXHJcbiAgICAgICAgICAgICAgICAudGhlbihmdW5jdGlvbiAocmVzcG9uc2UpIHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3Nlc3Npb24nLCByZWZyZXNoZWRBY2Nlc3NUb2tlbik7XHJcbiAgICAgICAgICAgICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdjb2duaXRvLWlkVG9rZW4nLCByZWZyZXNoZWRJZFRva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nLCByZWZyZXNoZWRBY2Nlc3NUb2tlbik7XHJcbiAgICAgICAgICAgICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnLCBmYWxzZSk7XHJcbiAgICAgICAgICAgICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdDb2duaXRvLVJlZnJlc2hBY3Rpdml0eScsIG5ldyBEYXRlKCkpO1xyXG5cclxuICAgICAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICBjb25zb2xlLmxvZygnaXNDb2duaXRvQXV0aGVudGljYXRpb24nLCBleCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxufVxyXG5mdW5jdGlvbiBTZXRDb29raWUoY29va2llTmFtZSwgY29va2llVmFsdWUsIG5EYXlzKSB7XHJcbiAgdmFyIHRvZGF5ID0gbmV3IERhdGUoKTtcclxuICB2YXIgZXhwaXJlID0gbmV3IERhdGUoKTtcclxuICBpZiAobkRheXMgPT0gbnVsbCB8fCBuRGF5cyA9PSAwKSBuRGF5cyA9IDE7XHJcblxyXG4gIGV4cGlyZS5zZXRUaW1lKHRvZGF5LmdldFRpbWUoKSArIDM2MDAwMDAgKiAyNCAqIG5EYXlzKTtcclxuICBkb2N1bWVudC5jb29raWUgPSBjb29raWVOYW1lICsgXCI9XCIgKyBlc2NhcGUoY29va2llVmFsdWUpXHJcbiAgICArIFwiO3BhdGg9LztleHBpcmVzPVwiICsgZXhwaXJlWyd0b0dNVFN0cmluZyddKCk7XHJcbn1cclxuXHJcblxyXG4iXX0=