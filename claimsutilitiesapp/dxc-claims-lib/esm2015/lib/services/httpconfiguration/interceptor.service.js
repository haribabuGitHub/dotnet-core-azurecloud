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
                /** @type {?} */
                let injector = this.injector;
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
                        // cognitoUser.setSignInUserSession = sessionData;
                        // cognitoUser.setSignInUserSession = sessionData;
                        ((/** @type {?} */ (cognitoUser))).signInUserSession = session;
                        /** @type {?} */
                        const refresh_token = new AmazonCognitoIdentity.CognitoRefreshToken({
                            RefreshToken: this._localStorageService.get('cognito-refreshToken')
                        });
                        /** @type {?} */
                        let vm = this;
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
                                        'Authorization': 'bearer ' + vm._localStorageService.get('session'),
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
                                        'Authorization': 'bearer ' + vm._localStorageService.get('session'),
                                        'clientId': vm.
                                            _localStorageService.get('clientId'),
                                        'IsFromUX': 'true',
                                        'ViewId': vm._localStorageService.get('currentViewId')
                                    }
                                }).subscribe((/**
                                 * @param {?} response
                                 * @return {?}
                                 */
                                function (response) {
                                    vm._localStorageService.set('session', refreshedAccessToken);
                                    vm._localStorageService.set('cognito-idToken', refreshedIdToken);
                                    vm._localStorageService.set('cognito-accesstoken', refreshedAccessToken);
                                    vm._localStorageService.set('refreshtokenstatus', false);
                                    vm._localStorageService.set('Cognito-RefreshActivity', new Date());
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
        if (this.config && this.config.configservice && this.config.configservice.SERVER &&
            Object.values(this.config.configservice.SERVER).findIndex((((/**
             * @param {?} x
             * @return {?}
             */
            (x) => { return request.url.startsWith(x); }))), request.url) > -1) {
            /** @type {?} */
            const header = new HttpHeaders();
            /** @type {?} */
            const headerJson = {
                'Content-Type': 'application/json',
                Accept: 'application/json',
                Authorization: (/** @type {?} */ ('bearer ' + this._localStorageService.get('session'))),
                clientId: (/** @type {?} */ (this._localStorageService.get('clientId')))
            };
            if (this._localStorageService.get('cognito-idToken')) {
                headerJson['cognito-idToken'] = this._localStorageService.get('cognito-idToken');
            }
            /** @type {?} */
            const headersConfig = new HttpHeaders(headerJson);
            request = request.clone({
                headers: headersConfig
            });
        }
        return next.handle(request).pipe(tap((/**
         * @param {?} ev
         * @return {?}
         */
        ev => {
            if (ev.type !== 0 && !request.url.endsWith('.json')) {
                this._loaderService.hide();
                if (ev.type === 4 && ev['body'] !== undefined && ev['body'] !== null
                    && ev['body'].errors !== undefined && ev['body'].errors !== null) {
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
                    // const header: string = error.status + ': ' + error.statusText;
                    try {
                        if (error.error != null && !error.error.hasOwnProperty('message')) {
                            /** @type {?} */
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2ludGVyY2VwdG9yLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNyRCxPQUFPLEVBQ1ksV0FBVyxFQUFFLFlBQVksRUFBRSxpQkFBaUIsRUFDeEIsVUFBVSxFQUNoRCxNQUFNLHNCQUFzQixDQUFDO0FBRTlCLE9BQU8sRUFBZSxHQUFHLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDNUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQzFELE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxvQkFBb0IsQ0FBQztBQUNuRCxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDekMsT0FBTyxLQUFLLHFCQUFxQixNQUFNLDRCQUE0QixDQUFDOzs7Ozs7O0FBS3BFLE1BQU0sT0FBTyxrQkFBa0I7Ozs7Ozs7OztJQUk3QixZQUNVLElBQWdCLEVBQ2hCLFFBQWtCLEVBQ2xCLG9CQUF5QyxFQUN6QyxNQUFpQyxFQUNqQyxhQUE0QixFQUM1QixNQUFjO1FBTGQsU0FBSSxHQUFKLElBQUksQ0FBWTtRQUNoQixhQUFRLEdBQVIsUUFBUSxDQUFVO1FBQ2xCLHlCQUFvQixHQUFwQixvQkFBb0IsQ0FBcUI7UUFDekMsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUFDakMsa0JBQWEsR0FBYixhQUFhLENBQWU7UUFDNUIsV0FBTSxHQUFOLE1BQU0sQ0FBUTtRQThGeEIsbUJBQWM7OztRQUFHLEdBQUcsRUFBRTtZQUNwQixJQUFJOztzQkFDSSxVQUFVLEdBQUcsSUFBSSxDQUFDLE1BQU0sQ0FBQyxhQUFhOztzQkFDdEMsV0FBVyxHQUFHLElBQUksSUFBSSxFQUFFLENBQUMsT0FBTyxFQUFFLEdBQUcsSUFBSTs7c0JBQ3pDLE9BQU8sR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFDLFdBQVcsQ0FBQzs7c0JBQ2pDLGtCQUFrQixHQUFHLG1CQUFBLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxDQUFDLEVBQVU7O3NCQUN2RSx1QkFBdUIsR0FBRyxJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLHlCQUF5QixDQUFDOztvQkFDcEYsUUFBUSxHQUFHLElBQUksQ0FBQyxRQUFRO2dCQUM1QixJQUFJLGtCQUFrQixJQUFJLElBQUksSUFBSSx1QkFBdUIsSUFBSSxJQUFJLElBQUksdUJBQXVCLElBQUksTUFBTSxFQUFFOzswQkFDaEcsVUFBVSxHQUFHLGtCQUFrQixDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUM7OzBCQUMxQyxXQUFXLEdBQUcsSUFBSSxDQUFDLFVBQVUsQ0FBQyxDQUFDLENBQUMsQ0FBQzs7MEJBQ2pDLFFBQVEsR0FBRyxJQUFJLENBQUMsS0FBSyxDQUFDLFdBQVcsQ0FBQzs7MEJBQ2xDLFVBQVUsR0FBRyxDQUFDLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxDQUFDLEdBQUcsRUFBRSxDQUFDLENBQUM7O3dCQUNyQyxvQkFBb0I7O3dCQUNwQixnQkFBZ0I7b0JBQ3BCLElBQUksVUFBVSxHQUFHLFFBQVEsQ0FBQyxHQUFHLElBQUksQ0FBQyxDQUFDLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsb0JBQW9CLENBQUMsQ0FBQyxFQUFFO3dCQUN2RixJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLG9CQUFvQixFQUFFLElBQUksQ0FBQyxDQUFDOzs4QkFDcEQsWUFBWSxHQUErQzs0QkFDL0QsVUFBVSxFQUFFLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsb0JBQW9CLENBQUM7NEJBQy9ELFFBQVEsRUFBRSxJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLDBCQUEwQixDQUFDO3lCQUNwRTs7OEJBRUssUUFBUSxHQUFHLElBQUkscUJBQXFCLENBQUMsZUFBZSxDQUFDLFlBQVksQ0FBQzs7OEJBQ2xFLFFBQVEsR0FBRzs0QkFDZixRQUFRLEVBQUUsUUFBUSxDQUFDLFFBQVE7NEJBQzNCLElBQUksRUFBRSxRQUFRO3lCQUNmOzs4QkFFSyxPQUFPLEdBQUcsSUFBSSxxQkFBcUIsQ0FBQyxjQUFjLENBQUMsRUFBRSxPQUFPLEVBQUUsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxpQkFBaUIsQ0FBQyxFQUFFLENBQUM7OzhCQUNqSCxXQUFXLEdBQUcsSUFBSSxxQkFBcUIsQ0FBQyxrQkFBa0IsQ0FDOUQsRUFBRSxXQUFXLEVBQUUsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxxQkFBcUIsQ0FBQyxFQUFFLENBQUM7OzhCQUNsRSxTQUFTLEdBQUcsRUFBRSxPQUFPLEVBQUUsV0FBVyxFQUFFOzs4QkFDcEMsT0FBTyxHQUFHLElBQUkscUJBQXFCLENBQUMsa0JBQWtCLENBQUMsU0FBUyxDQUFDOzs4QkFFakUsV0FBVyxHQUFHOzRCQUNsQixPQUFPLEVBQUUsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxpQkFBaUIsQ0FBQzs0QkFDekQsV0FBVyxFQUFFLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMscUJBQXFCLENBQUM7NEJBQ2pFLFlBQVksRUFBRSxJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLHNCQUFzQixDQUFDO3lCQUNwRTs7OEJBRUssV0FBVyxHQUFHLElBQUkscUJBQXFCLENBQUMsV0FBVyxDQUFDLFFBQVEsQ0FBQzt3QkFDbkUsa0RBQWtEO3dCQUNsRCxrREFBa0Q7d0JBQ2xELENBQUMsbUJBQUEsV0FBVyxFQUFPLENBQUMsQ0FBQyxpQkFBaUIsR0FBRyxPQUFPLENBQUM7OzhCQUUzQyxhQUFhLEdBQUcsSUFBSSxxQkFBcUIsQ0FBQyxtQkFBbUIsQ0FBQzs0QkFDbEUsWUFBWSxFQUFFLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsc0JBQXNCLENBQUM7eUJBQ3BFLENBQUM7OzRCQUNFLEVBQUUsR0FBRyxJQUFJO3dCQUNiLGtFQUFrRTt3QkFDbEUsV0FBVyxDQUFDLGNBQWMsQ0FBQyxhQUFhOzs7Ozt3QkFBRSxVQUFVLE1BQU0sRUFBRSxPQUFPOzRCQUNqRSxJQUFJLE1BQU0sRUFBRTtnQ0FDVixNQUFNLE1BQU0sQ0FBQzs2QkFDZDtpQ0FBTTs7c0NBQ0Msa0JBQWtCLEdBQUcsT0FBTztnQ0FDbEMsZ0JBQWdCLEdBQUcsa0JBQWtCLENBQUMsVUFBVSxFQUFFLENBQUMsUUFBUSxDQUFDO2dDQUM1RCxvQkFBb0IsR0FBRyxrQkFBa0IsQ0FBQyxjQUFjLEVBQUUsQ0FBQyxRQUFRLENBQUM7O3NDQUU5RCxNQUFNLEdBQUc7b0NBQ2IsT0FBTyxFQUFFO3dDQUNQLGNBQWMsRUFBRSxrQkFBa0I7d0NBQ2xDLGVBQWUsRUFBRSxTQUFTLEdBQUcsRUFBRSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUM7d0NBQ25FLFVBQVUsRUFBRSxFQUFFLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFVBQVUsQ0FBQzt3Q0FDbkQsVUFBVSxFQUFFLElBQUk7d0NBQ2hCLFFBQVEsRUFBRSxFQUFFLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLGVBQWUsQ0FBQztxQ0FDdkQ7aUNBQ0Y7Z0NBRUQsRUFBRSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQ1YsVUFBVSxDQUFDLE1BQU0sQ0FBQyxTQUFTLEdBQUcsc0JBQXNCLEVBQ3BEO29DQUNFLG1CQUFtQixFQUNqQixFQUFFLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLHNCQUFzQixDQUFDO29DQUNyRCxjQUFjLEVBQUUsb0JBQW9CO29DQUNwQyxjQUFjLEVBQUUsRUFBRSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxxQkFBcUIsQ0FBQztpQ0FDbkUsRUFBRTtvQ0FDRCxPQUFPLEVBQUU7d0NBQ1AsY0FBYyxFQUFFLGtCQUFrQjt3Q0FDbEMsZUFBZSxFQUFFLFNBQVMsR0FBRyxFQUFFLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsQ0FBQzt3Q0FDbkUsVUFBVSxFQUFFLEVBQUU7NENBQ2Qsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFVBQVUsQ0FBQzt3Q0FDcEMsVUFBVSxFQUFFLE1BQU07d0NBQ2xCLFFBQVEsRUFBRSxFQUFFLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLGVBQWUsQ0FBQztxQ0FDdkQ7aUNBQ0YsQ0FBQyxDQUFDLFNBQVM7Ozs7Z0NBQ1gsVUFBVSxRQUFRO29DQUNqQixFQUFFLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsRUFBRSxvQkFBb0IsQ0FBQyxDQUFDO29DQUM3RCxFQUFFLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLGlCQUFpQixFQUFFLGdCQUFnQixDQUFDLENBQUM7b0NBQ2pFLEVBQUUsQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMscUJBQXFCLEVBQUUsb0JBQW9CLENBQUMsQ0FBQztvQ0FDekUsRUFBRSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxvQkFBb0IsRUFBRSxLQUFLLENBQUMsQ0FBQztvQ0FDekQsRUFBRSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyx5QkFBeUIsRUFBRSxJQUFJLElBQUksRUFBRSxDQUFDLENBQUM7Z0NBQ3JFLENBQUMsRUFBQyxDQUFDOzZCQUNOO3dCQUNILENBQUMsRUFBQyxDQUFDO3FCQUVKO2lCQUNGO2FBQ0Y7WUFBQyxPQUFPLEVBQUUsRUFBRTtnQkFDWCxPQUFPLENBQUMsR0FBRyxDQUFDLHlCQUF5QixFQUFFLEVBQUUsQ0FBQyxDQUFDO2FBQzVDO1FBQ0gsQ0FBQyxFQUFBO1FBaE1DLElBQUksQ0FBQyxjQUFjLEdBQUcsSUFBSSxDQUFDLFFBQVEsQ0FBQyxHQUFHLENBQUMsYUFBYSxDQUFDLENBQUM7UUFDdkQsSUFBSSxDQUFDLFdBQVcsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDLEdBQUcsQ0FBQyxjQUFjLENBQUMsQ0FBQztJQUN2RCxDQUFDOzs7Ozs7SUFDRCxTQUFTLENBQUMsT0FBeUIsRUFBRSxJQUFpQjtRQUNwRCxJQUFJLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxRQUFRLENBQUMsT0FBTyxDQUFDLEVBQUU7WUFDbEMsSUFBSSxDQUFDLGNBQWMsQ0FBQyxJQUFJLEVBQUUsQ0FBQztZQUMzQixJQUFJLENBQUMsY0FBYyxFQUFFLENBQUM7U0FDdkI7UUFFSixJQUFJLElBQUksQ0FBQyxNQUFNLElBQUksSUFBSSxDQUFDLE1BQU0sQ0FBQyxhQUFhLElBQUksSUFBSSxDQUFDLE1BQU0sQ0FBQyxhQUFhLENBQUMsTUFBTTtZQUMzRSxNQUFNLENBQUMsTUFBTSxDQUFDLElBQUksQ0FBQyxNQUFNLENBQUMsYUFBYSxDQUFDLE1BQU0sQ0FBQyxDQUFDLFNBQVMsQ0FBQyxDQUFDOzs7O1lBQzNELENBQUMsQ0FBQyxFQUFFLEVBQUUsR0FBRyxPQUFPLE9BQU8sQ0FBQyxHQUFHLENBQUMsVUFBVSxDQUFDLENBQUMsQ0FBQyxDQUFDLENBQUMsQ0FBQyxFQUFDLENBQUMsRUFBRSxPQUFPLENBQUMsR0FBRyxDQUFDLEdBQUcsQ0FBQyxDQUFDLEVBQUU7O2tCQUMzRCxNQUFNLEdBQUcsSUFBSSxXQUFXLEVBQUU7O2tCQUMxQixVQUFVLEdBQUc7Z0JBQ2pCLGNBQWMsRUFBRSxrQkFBa0I7Z0JBQ2xDLE1BQU0sRUFBRSxrQkFBa0I7Z0JBQzFCLGFBQWEsRUFBRSxtQkFBQSxTQUFTLEdBQUcsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUMsRUFBVTtnQkFDN0UsUUFBUSxFQUFFLG1CQUFBLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsVUFBVSxDQUFDLEVBQVU7YUFDOUQ7WUFFRCxJQUFHLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsaUJBQWlCLENBQUMsRUFBRTtnQkFDckQsVUFBVSxDQUFDLGlCQUFpQixDQUFDLEdBQUcsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxpQkFBaUIsQ0FBQyxDQUFDO2FBQ2hGOztrQkFFSyxhQUFhLEdBQUcsSUFBSSxXQUFXLENBQUMsVUFBVSxDQUFDO1lBRWpELE9BQU8sR0FBRyxPQUFPLENBQUMsS0FBSyxDQUFDO2dCQUN0QixPQUFPLEVBQUUsYUFBYTthQUN2QixDQUFDLENBQUM7U0FDTjtRQUVELE9BQU8sSUFBSSxDQUFDLE1BQU0sQ0FBQyxPQUFPLENBQUMsQ0FBQyxJQUFJLENBQzlCLEdBQUc7Ozs7UUFBQyxFQUFFLENBQUMsRUFBRTtZQUNQLElBQUksRUFBRSxDQUFDLElBQUksS0FBSyxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsR0FBRyxDQUFDLFFBQVEsQ0FBQyxPQUFPLENBQUMsRUFBRTtnQkFDbkQsSUFBSSxDQUFDLGNBQWMsQ0FBQyxJQUFJLEVBQUUsQ0FBQztnQkFDM0IsSUFBSSxFQUFFLENBQUMsSUFBSSxLQUFLLENBQUMsSUFBSSxFQUFFLENBQUMsTUFBTSxDQUFDLEtBQUssU0FBUyxJQUFJLEVBQUUsQ0FBQyxNQUFNLENBQUMsS0FBSyxJQUFJO3VCQUMvRCxFQUFFLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxLQUFLLFNBQVMsSUFBSSxFQUFFLENBQUMsTUFBTSxDQUFDLENBQUMsTUFBTSxLQUFLLElBQUksRUFBRTtvQkFDbEUsRUFBRSxDQUFDLE1BQU0sQ0FBQyxDQUFDLE1BQU0sQ0FBQyxPQUFPOzs7O29CQUFDLEdBQUcsQ0FBQyxFQUFFO3dCQUM5QixJQUFJLEdBQUcsQ0FBQyxJQUFJLEtBQUssQ0FBQyxFQUFFOzRCQUNsQixJQUFJLENBQUMsV0FBVyxDQUFDLEtBQUssQ0FBQyxHQUFHLENBQUMsT0FBTyxFQUFFLEVBQUUsQ0FBQyxDQUFDO3lCQUN6QztvQkFDSCxDQUFDLEVBQUMsQ0FBQztpQkFDSjthQUNGO2lCQUFNLElBQUksRUFBRSxDQUFDLElBQUksS0FBSyxDQUFDLElBQUksQ0FBQyxPQUFPLENBQUMsR0FBRyxDQUFDLFFBQVEsQ0FBQyxPQUFPLENBQUMsRUFBRTtnQkFDMUQsSUFBSSxDQUFDLFdBQVcsQ0FBQyxLQUFLLENBQUMsRUFBRSxDQUFDLENBQUM7YUFDNUI7WUFDRCxJQUFJLENBQUMsT0FBTyxDQUFDLEdBQUcsQ0FBQyxRQUFRLENBQUMsT0FBTyxDQUFDLEVBQUU7Z0JBQ2xDLElBQUk7OzBCQUNJLGVBQWUsR0FBRyxJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLGlCQUFpQixDQUFDOzswQkFDbEUsT0FBTyxHQUFHLENBQUMsZUFBZSxLQUFLLFNBQVMsSUFBSSxlQUFlLElBQUksSUFBSSxDQUFDLENBQUMsQ0FBQyxDQUFDLGVBQWUsQ0FBQyxDQUFDLENBQUMsQ0FBQyxDQUFDO3dCQUMvRixJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxPQUFPOzswQkFDN0Isb0JBQW9CLEdBQUcsSUFBSSxDQUFDLGFBQWEsQ0FBQyxHQUFHLENBQUMsc0JBQXNCLENBQUM7b0JBQzNFLElBQUksb0JBQW9CLEtBQUssU0FBUyxFQUFFO3dCQUN0QyxJQUFJLFFBQVEsQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLE9BQU8sR0FBRyxDQUFDLEVBQUU7NEJBQ2hELFNBQVMsQ0FBQyxzQkFBc0IsRUFBRSxPQUFPLEdBQUcsQ0FBQyxFQUFFLENBQUMsQ0FBQyxDQUFDOzRCQUNsRCxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxJQUFJLENBQUMsTUFBTSxDQUFDLGFBQWEsQ0FBQyxNQUFNLENBQUMsVUFBVSxHQUFHLDREQUE0RCxFQUFFLEVBQUUsT0FBTyxFQUFFLG1CQUFtQixFQUFFLENBQUMsQ0FBQzt5QkFDOUo7cUJBQ0Y7aUJBQ0Y7Z0JBQUMsT0FBTyxFQUFFLEVBQUU7aUJBQ1o7YUFDRjtZQUVELElBQUksRUFBRSxZQUFZLFlBQVksRUFBRTthQUMvQjtRQUNILENBQUM7Ozs7UUFBRSxLQUFLLENBQUMsRUFBRTtZQUNULElBQUksS0FBSyxZQUFZLGlCQUFpQixFQUFFO2dCQUN0QyxJQUFJLEtBQUssQ0FBQyxHQUFHLENBQUMsT0FBTyxDQUFDLGFBQWEsQ0FBQyxHQUFHLENBQUMsRUFBRTtvQkFDeEMsaURBQWlEO29CQUNqRCxpRUFBaUU7b0JBQ2pFLElBQUk7d0JBQ0YsSUFBSSxLQUFLLENBQUMsS0FBSyxJQUFJLElBQUksSUFBSSxDQUFDLEtBQUssQ0FBQyxLQUFLLENBQUMsY0FBYyxDQUFDLFNBQVMsQ0FBQyxFQUFFOztrQ0FDM0QsT0FBTyxHQUFHLEtBQUssQ0FBQyxLQUFLLENBQUMsT0FBTyxLQUFLLFNBQVMsQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxDQUFDLENBQUMsS0FBSyxDQUFDLEtBQUssQ0FBQyxPQUFPOzRCQUNyRixJQUFJLENBQUMsY0FBYyxDQUFDLElBQUksRUFBRSxDQUFDOzRCQUMzQixJQUFJLENBQUMsV0FBVyxDQUFDLEtBQUssQ0FBQyxPQUFPLEVBQUUsRUFBRSxDQUFDLENBQUM7eUJBQ3JDOzZCQUFNOzRCQUNMLElBQUksQ0FBQyxjQUFjLENBQUMsSUFBSSxFQUFFLENBQUM7eUJBQzVCO3FCQUNGO29CQUFDLE9BQU8sRUFBRSxFQUFFO3FCQUNaO2lCQUNGO2dCQUNELElBQUksS0FBSyxDQUFDLE1BQU0sS0FBSyxHQUFHLEVBQUU7b0JBQ3hCLElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUNqQixDQUFDLFNBQVMsQ0FBQyxFQUFFLEVBQUUsV0FBVyxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssQ0FBQyxNQUFNLEVBQUUsRUFBRSxDQUFDLENBQUM7aUJBQzVEO3FCQUFNLElBQUksS0FBSyxDQUFDLE1BQU0sS0FBSyxHQUFHLEVBQUU7b0JBQy9CLElBQUksQ0FBQyxNQUFNLENBQUMsUUFBUSxDQUNqQixDQUFDLFlBQVksQ0FBQyxFQUFFLEVBQUUsV0FBVyxFQUFFLEVBQUUsTUFBTSxFQUFFLEtBQUssQ0FBQyxNQUFNLEVBQUUsT0FBTyxFQUFFLEtBQUssQ0FBQyxLQUFLLENBQUMsT0FBTyxFQUFFLEVBQUUsQ0FBQyxDQUFDO2lCQUM3RjthQUNGO1FBQ0gsQ0FBQyxFQUFDLENBQ0gsQ0FBQztJQUNKLENBQUM7OztZQXpHRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7Ozs7WUFic0MsVUFBVTtZQUg1QixRQUFRO1lBT3BCLG1CQUFtQjtZQVJuQix5QkFBeUI7WUFXekIsYUFBYTtZQUNiLE1BQU07Ozs7Ozs7O0lBT2IsMkNBQXNCOzs7OztJQUN0Qix5Q0FBb0I7Ozs7O0lBQ3BCLDRDQUF1Qjs7SUFxR3ZCLDRDQW9HQzs7Ozs7SUF2TUMsa0NBQXdCOzs7OztJQUN4QixzQ0FBMEI7Ozs7O0lBQzFCLGtEQUFpRDs7Ozs7SUFDakQsb0NBQXlDOzs7OztJQUN6QywyQ0FBb0M7Ozs7O0lBQ3BDLG9DQUFzQjs7Ozs7Ozs7QUFxTTFCLFNBQVMsU0FBUyxDQUFDLFVBQVUsRUFBRSxXQUFXLEVBQUUsS0FBSzs7UUFDM0MsS0FBSyxHQUFHLElBQUksSUFBSSxFQUFFOztRQUNsQixNQUFNLEdBQUcsSUFBSSxJQUFJLEVBQUU7SUFDdkIsSUFBSSxLQUFLLElBQUksSUFBSSxJQUFJLEtBQUssSUFBSSxDQUFDO1FBQUUsS0FBSyxHQUFHLENBQUMsQ0FBQztJQUUzQyxNQUFNLENBQUMsT0FBTyxDQUFDLEtBQUssQ0FBQyxPQUFPLEVBQUUsR0FBRyxPQUFPLEdBQUcsRUFBRSxHQUFHLEtBQUssQ0FBQyxDQUFDO0lBQ3ZELFFBQVEsQ0FBQyxNQUFNLEdBQUcsVUFBVSxHQUFHLEdBQUcsR0FBRyxNQUFNLENBQUMsV0FBVyxDQUFDO1VBQ3BELGtCQUFrQixHQUFHLE1BQU0sQ0FBQyxhQUFhLENBQUMsRUFBRSxDQUFDO0FBQ25ELENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSwgSW5qZWN0b3IgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHtcclxuICBIdHRwSW50ZXJjZXB0b3IsIEh0dHBIZWFkZXJzLCBIdHRwUmVzcG9uc2UsIEh0dHBFcnJvclJlc3BvbnNlLFxyXG4gIEh0dHBSZXF1ZXN0LCBIdHRwSGFuZGxlciwgSHR0cEV2ZW50LCBIdHRwQ2xpZW50XHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgZmlsdGVyLCB0YXAgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi4vdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMb2FkZXJTZXJ2aWNlIH0gZnJvbSAnLi4vc3Bpbm5lci9sb2FkZXIuc2VydmljZSc7XHJcbmltcG9ydCB7IENvb2tpZVNlcnZpY2UgfSBmcm9tICduZ3gtY29va2llLXNlcnZpY2UnO1xyXG5pbXBvcnQgeyBSb3V0ZXIgfSBmcm9tICdAYW5ndWxhci9yb3V0ZXInO1xyXG5pbXBvcnQgKiBhcyBBbWF6b25Db2duaXRvSWRlbnRpdHkgZnJvbSAnYW1hem9uLWNvZ25pdG8taWRlbnRpdHktanMnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgSW50ZXJjZXB0b3JTZXJ2aWNlIGltcGxlbWVudHMgSHR0cEludGVyY2VwdG9yIHtcclxuICBwcml2YXRlIF9sb2NhbHN0b3JhZ2U7XHJcbiAgcHJpdmF0ZSBfbG9nU2VydmljZTtcclxuICBwcml2YXRlIF9sb2FkZXJTZXJ2aWNlO1xyXG4gIGNvbnN0cnVjdG9yKFxyXG4gICAgcHJpdmF0ZSBodHRwOiBIdHRwQ2xpZW50LFxyXG4gICAgcHJpdmF0ZSBpbmplY3RvcjogSW5qZWN0b3IsXHJcbiAgICBwcml2YXRlIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlOiBMb2NhbFN0b3JhZ2VTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb25maWc6IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvb2tpZVNlcnZpY2U6IENvb2tpZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIHJvdXRlcjogUm91dGVyXHJcbiAgKSB7XHJcbiAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlID0gdGhpcy5pbmplY3Rvci5nZXQoTG9hZGVyU2VydmljZSk7XHJcbiAgICB0aGlzLl9sb2dTZXJ2aWNlID0gdGhpcy5pbmplY3Rvci5nZXQoTWVzc2FnZVNlcnZpY2UpO1xyXG4gIH1cclxuICBpbnRlcmNlcHQocmVxdWVzdDogSHR0cFJlcXVlc3Q8YW55PiwgbmV4dDogSHR0cEhhbmRsZXIpOiBPYnNlcnZhYmxlPEh0dHBFdmVudDxhbnk+PiB7XHJcbiAgICBpZiAoIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2Uuc2hvdygpO1xyXG4gICAgICB0aGlzLnByb2Nlc3NSZXF1ZXN0KCk7XHJcbiAgICB9XHJcblxyXG4gaWYgKHRoaXMuY29uZmlnICYmIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UgJiYgdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TRVJWRVIgJiZcclxuICAgICAgT2JqZWN0LnZhbHVlcyh0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNFUlZFUikuZmluZEluZGV4KCgoXHJcbiAgICAgICh4KSA9PiB7IHJldHVybiByZXF1ZXN0LnVybC5zdGFydHNXaXRoKHgpOyB9KSksIHJlcXVlc3QudXJsKSA+IC0xKSB7XHJcbiAgICAgICAgY29uc3QgaGVhZGVyID0gbmV3IEh0dHBIZWFkZXJzKCk7XHJcbiAgICAgICAgY29uc3QgaGVhZGVySnNvbiA9IHtcclxuICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICBBY2NlcHQ6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgICAgIEF1dGhvcml6YXRpb246ICdiZWFyZXIgJyArIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgYXMgc3RyaW5nLFxyXG4gICAgICAgICAgY2xpZW50SWQ6IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjbGllbnRJZCcpIGFzIHN0cmluZ1xyXG4gICAgICAgIH07XHJcbiAgICAgIFxyXG4gICAgICAgIGlmKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWlkVG9rZW4nKSkge1xyXG4gICAgICAgIGhlYWRlckpzb25bJ2NvZ25pdG8taWRUb2tlbiddID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpO1xyXG4gICAgICAgIH1cclxuICAgICAgXHJcbiAgICAgICAgY29uc3QgaGVhZGVyc0NvbmZpZyA9IG5ldyBIdHRwSGVhZGVycyhoZWFkZXJKc29uKTtcclxuICAgIFxyXG4gICAgICAgIHJlcXVlc3QgPSByZXF1ZXN0LmNsb25lKHtcclxuICAgICAgICAgIGhlYWRlcnM6IGhlYWRlcnNDb25maWdcclxuICAgICAgICB9KTtcclxuICAgIH1cclxuXHJcbiAgICByZXR1cm4gbmV4dC5oYW5kbGUocmVxdWVzdCkucGlwZShcclxuICAgICAgdGFwKGV2ID0+IHtcclxuICAgICAgICBpZiAoZXYudHlwZSAhPT0gMCAmJiAhcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgaWYgKGV2LnR5cGUgPT09IDQgJiYgZXZbJ2JvZHknXSAhPT0gdW5kZWZpbmVkICYmIGV2Wydib2R5J10gIT09IG51bGxcclxuICAgICAgICAgICAgJiYgZXZbJ2JvZHknXS5lcnJvcnMgIT09IHVuZGVmaW5lZCAmJiBldlsnYm9keSddLmVycm9ycyAhPT0gbnVsbCkge1xyXG4gICAgICAgICAgICBldlsnYm9keSddLmVycm9ycy5mb3JFYWNoKGVyciA9PiB7XHJcbiAgICAgICAgICAgICAgaWYgKGVyci50eXBlID09PSAyKSB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGVyci5tZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9IGVsc2UgaWYgKGV2LnR5cGUgPT09IDIgJiYgIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGV2KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKCFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdHJ5IHtcclxuICAgICAgICAgICAgY29uc3Qgc2Vzc2lvblRpbWVEYXRhID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ1RpbWVPdXRTZXR0aW5ncycpO1xyXG4gICAgICAgICAgICBjb25zdCB0aW1lb3V0ID0gKHNlc3Npb25UaW1lRGF0YSAhPT0gdW5kZWZpbmVkICYmIHNlc3Npb25UaW1lRGF0YSAhPSBudWxsKSA/IHNlc3Npb25UaW1lRGF0YVswXSA6XHJcbiAgICAgICAgICAgICAgdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5USU1FT1VUO1xyXG4gICAgICAgICAgICBjb25zdCBjb29raWVXYXJuaW5nTWVzc2FnZSA9IHRoaXMuY29va2llU2VydmljZS5nZXQoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJyk7XHJcbiAgICAgICAgICAgIGlmIChjb29raWVXYXJuaW5nTWVzc2FnZSAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgICAgICAgICAgaWYgKHBhcnNlSW50KGNvb2tpZVdhcm5pbmdNZXNzYWdlKSA8IHRpbWVvdXQgLyAyKSB7XHJcbiAgICAgICAgICAgICAgICBTZXRDb29raWUoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJywgdGltZW91dCAtIDEsIDEpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5odHRwLnBvc3QodGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TRVJWRVIuUk1VSVNFUlZFUiArICcvUk1YUG9ydGFsL0FzeW5jcmhvbm91c0NhbGxCYWNrLmFzcHgvUmVuZXdBdXRoVGlja2V0RnJvbVVYJywgeyBtZXNzYWdlOiAnUmVuZXcgQXV0aCBUaWNrZXQnIH0pO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGlmIChldiBpbnN0YW5jZW9mIEh0dHBSZXNwb25zZSkge1xyXG4gICAgICAgIH1cclxuICAgICAgfSwgZXJyb3IgPT4ge1xyXG4gICAgICAgIGlmIChlcnJvciBpbnN0YW5jZW9mIEh0dHBFcnJvclJlc3BvbnNlKSB7XHJcbiAgICAgICAgICBpZiAoZXJyb3IudXJsLmluZGV4T2YoJ2NvbmZpZy5qc29uJykgPCAwKSB7XHJcbiAgICAgICAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc2hhZG93ZWQtdmFyaWFibGVcclxuICAgICAgICAgICAgLy8gY29uc3QgaGVhZGVyOiBzdHJpbmcgPSBlcnJvci5zdGF0dXMgKyAnOiAnICsgZXJyb3Iuc3RhdHVzVGV4dDtcclxuICAgICAgICAgICAgdHJ5IHtcclxuICAgICAgICAgICAgICBpZiAoZXJyb3IuZXJyb3IgIT0gbnVsbCAmJiAhZXJyb3IuZXJyb3IuaGFzT3duUHJvcGVydHkoJ21lc3NhZ2UnKSkge1xyXG4gICAgICAgICAgICAgICAgY29uc3QgbWVzc2FnZSA9IGVycm9yLmVycm9yLk1lc3NhZ2UgPT09IHVuZGVmaW5lZCA/IGVycm9yLmVycm9yIDogZXJyb3IuZXJyb3IuTWVzc2FnZTtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihtZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKGVycm9yLnN0YXR1cyA9PT0gNDAxKSB7XHJcbiAgICAgICAgICAgIHRoaXMucm91dGVyLm5hdmlnYXRlXHJcbiAgICAgICAgICAgICAgKFsnL2xvZ291dCddLCB7IHF1ZXJ5UGFyYW1zOiB7IHN0YXR1czogZXJyb3Iuc3RhdHVzIH0gfSk7XHJcbiAgICAgICAgICB9IGVsc2UgaWYgKGVycm9yLnN0YXR1cyA9PT0gNDAzKSB7XHJcbiAgICAgICAgICAgIHRoaXMucm91dGVyLm5hdmlnYXRlXHJcbiAgICAgICAgICAgICAgKFsnL2ZvcmJpZGRlbiddLCB7IHF1ZXJ5UGFyYW1zOiB7IHN0YXR1czogZXJyb3Iuc3RhdHVzLCBtZXNzYWdlOiBlcnJvci5lcnJvci5NZXNzYWdlIH0gfSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KVxyXG4gICAgKTtcclxuICB9XHJcblxyXG4gIHByb2Nlc3NSZXF1ZXN0ID0gKCkgPT4ge1xyXG4gICAgdHJ5IHtcclxuICAgICAgY29uc3QgY29uZmlnRGF0YSA9IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2U7XHJcbiAgICAgIGNvbnN0IG5ld0RhdGVUaW1lID0gbmV3IERhdGUoKS5nZXRUaW1lKCkgLyAxMDAwO1xyXG4gICAgICBjb25zdCBuZXdUaW1lID0gTWF0aC50cnVuYyhuZXdEYXRlVGltZSk7XHJcbiAgICAgIGNvbnN0IGN1cnJlbnRBY2Nlc3NUb2tlbiA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgYXMgc3RyaW5nO1xyXG4gICAgICBjb25zdCBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdpc0NvZ25pdG9BdXRoZW50aWNhdGlvbicpO1xyXG4gICAgICBsZXQgaW5qZWN0b3IgPSB0aGlzLmluamVjdG9yO1xyXG4gICAgICBpZiAoY3VycmVudEFjY2Vzc1Rva2VuICE9IG51bGwgJiYgaXNDb2duaXRvQXV0aGVudGljYXRpb24gIT0gbnVsbCAmJiBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiA9PSBcInRydWVcIikge1xyXG4gICAgICAgIGNvbnN0IHNwbGl0VG9rZW4gPSBjdXJyZW50QWNjZXNzVG9rZW4uc3BsaXQoJy4nKTtcclxuICAgICAgICBjb25zdCBkZWNvZGVUb2tlbiA9IGF0b2Ioc3BsaXRUb2tlblsxXSk7XHJcbiAgICAgICAgY29uc3QgdG9rZW5PYmogPSBKU09OLnBhcnNlKGRlY29kZVRva2VuKTtcclxuICAgICAgICBjb25zdCBuZXdUaW1lTWluID0gKChuZXdUaW1lKSArICg1ICogNjApKTtcclxuICAgICAgICBsZXQgcmVmcmVzaGVkQWNjZXNzVG9rZW47XHJcbiAgICAgICAgbGV0IHJlZnJlc2hlZElkVG9rZW47XHJcbiAgICAgICAgaWYgKG5ld1RpbWVNaW4gPiB0b2tlbk9iai5leHAgJiYgISh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgncmVmcmVzaHRva2Vuc3RhdHVzJykpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgncmVmcmVzaHRva2Vuc3RhdHVzJywgdHJ1ZSk7XHJcbiAgICAgICAgICBjb25zdCB1c2VycG9vbGRhdGE6IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5JQ29nbml0b1VzZXJQb29sRGF0YSA9IHtcclxuICAgICAgICAgICAgVXNlclBvb2xJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tVXNlclBvb2xJZCcpLFxyXG4gICAgICAgICAgICBDbGllbnRJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tVXNlclBvb2xDbGllbnRJZCcpXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IHVzZXJQb29sID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlclBvb2wodXNlcnBvb2xkYXRhKTtcclxuICAgICAgICAgIGNvbnN0IHVzZXJEYXRhID0ge1xyXG4gICAgICAgICAgICBVc2VybmFtZTogdG9rZW5PYmoudXNlcm5hbWUsXHJcbiAgICAgICAgICAgIFBvb2w6IHVzZXJQb29sXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IElkVG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9JZFRva2VuKHsgSWRUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpIH0pO1xyXG4gICAgICAgICAgY29uc3QgQWNjZXNzVG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9BY2Nlc3NUb2tlbihcclxuICAgICAgICAgICAgeyBBY2Nlc3NUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nKSB9KTtcclxuICAgICAgICAgIGNvbnN0IHRva2VuRGF0YSA9IHsgSWRUb2tlbiwgQWNjZXNzVG9rZW4gfTtcclxuICAgICAgICAgIGNvbnN0IHNlc3Npb24gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9Vc2VyU2Vzc2lvbih0b2tlbkRhdGEpO1xyXG5cclxuICAgICAgICAgIGNvbnN0IHNlc3Npb25EYXRhID0ge1xyXG4gICAgICAgICAgICBJZFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1pZFRva2VuJyksXHJcbiAgICAgICAgICAgIEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpLFxyXG4gICAgICAgICAgICBSZWZyZXNoVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLXJlZnJlc2hUb2tlbicpXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IGNvZ25pdG9Vc2VyID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlcih1c2VyRGF0YSk7XHJcbiAgICAgICAgICAvLyBjb2duaXRvVXNlci5zZXRTaWduSW5Vc2VyU2Vzc2lvbiA9IHNlc3Npb25EYXRhO1xyXG4gICAgICAgICAgLy8gY29nbml0b1VzZXIuc2V0U2lnbkluVXNlclNlc3Npb24gPSBzZXNzaW9uRGF0YTtcclxuICAgICAgICAgIChjb2duaXRvVXNlciBhcyBhbnkpLnNpZ25JblVzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuXHJcbiAgICAgICAgICBjb25zdCByZWZyZXNoX3Rva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvUmVmcmVzaFRva2VuKHtcclxuICAgICAgICAgICAgUmVmcmVzaFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgICBsZXQgdm0gPSB0aGlzO1xyXG4gICAgICAgICAgLy9jb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCAocmVmRXJyLCBzZXNzaW9uKSA9PiB7XHJcbiAgICAgICAgICBjb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCBmdW5jdGlvbiAocmVmRXJyLCBzZXNzaW9uKSB7XHJcbiAgICAgICAgICAgIGlmIChyZWZFcnIpIHtcclxuICAgICAgICAgICAgICB0aHJvdyByZWZFcnI7XHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgY29uc3QgY29nbml0b1VzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRJZFRva2VuID0gY29nbml0b1VzZXJTZXNzaW9uLmdldElkVG9rZW4oKS5qd3RUb2tlbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRBY2Nlc3NUb2tlbiA9IGNvZ25pdG9Vc2VyU2Vzc2lvbi5nZXRBY2Nlc3NUb2tlbigpLmp3dFRva2VuO1xyXG5cclxuICAgICAgICAgICAgICBjb25zdCBjb25maWcgPSB7XHJcbiAgICAgICAgICAgICAgICBoZWFkZXJzOiB7XHJcbiAgICAgICAgICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICAgICAgICAgICdBdXRob3JpemF0aW9uJzogJ2JlYXJlciAnICsgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJyksXHJcbiAgICAgICAgICAgICAgICAgICdjbGllbnRJZCc6IHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY2xpZW50SWQnKSxcclxuICAgICAgICAgICAgICAgICAgJ0lzRnJvbVVYJzogdHJ1ZSxcclxuICAgICAgICAgICAgICAgICAgJ1ZpZXdJZCc6IHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY3VycmVudFZpZXdJZCcpXHJcbiAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgfTtcclxuXHJcbiAgICAgICAgICAgICAgdm0uaHR0cC5wb3N0KFxyXG4gICAgICAgICAgICAgICAgY29uZmlnRGF0YS5TRVJWRVIuUk1BU0VSVkVSICsgJy9yZWZyZXNoY29nbml0b3Rva2VuJyxcclxuICAgICAgICAgICAgICAgIHtcclxuICAgICAgICAgICAgICAgICAgY3VycmVudFJlZnJlc2hUb2tlbjpcclxuICAgICAgICAgICAgICAgICAgICB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tcmVmcmVzaFRva2VuJyksXHJcbiAgICAgICAgICAgICAgICAgIG5ld0FjY2Vzc1Rva2VuOiByZWZyZXNoZWRBY2Nlc3NUb2tlbixcclxuICAgICAgICAgICAgICAgICAgb2xkQWNjZXNzVG9rZW46IHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpXHJcbiAgICAgICAgICAgICAgICB9LCB7XHJcbiAgICAgICAgICAgICAgICAgIGhlYWRlcnM6IHtcclxuICAgICAgICAgICAgICAgICAgICAnQ29udGVudC1UeXBlJzogJ2FwcGxpY2F0aW9uL2pzb24nLFxyXG4gICAgICAgICAgICAgICAgICAgICdBdXRob3JpemF0aW9uJzogJ2JlYXJlciAnICsgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJyksXHJcbiAgICAgICAgICAgICAgICAgICAgJ2NsaWVudElkJzogdm0uXHJcbiAgICAgICAgICAgICAgICAgICAgX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjbGllbnRJZCcpLFxyXG4gICAgICAgICAgICAgICAgICAgICdJc0Zyb21VWCc6ICd0cnVlJyxcclxuICAgICAgICAgICAgICAgICAgICAnVmlld0lkJzogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjdXJyZW50Vmlld0lkJylcclxuICAgICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgICAgfSkuc3Vic2NyaWJlXHJcbiAgICAgICAgICAgICAgICAoZnVuY3Rpb24gKHJlc3BvbnNlKSB7XHJcbiAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnc2Vzc2lvbicsIHJlZnJlc2hlZEFjY2Vzc1Rva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdjb2duaXRvLWlkVG9rZW4nLCByZWZyZXNoZWRJZFRva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdjb2duaXRvLWFjY2Vzc3Rva2VuJywgcmVmcmVzaGVkQWNjZXNzVG9rZW4pO1xyXG4gICAgICAgICAgICAgICAgICB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3JlZnJlc2h0b2tlbnN0YXR1cycsIGZhbHNlKTtcclxuICAgICAgICAgICAgICAgICAgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdDb2duaXRvLVJlZnJlc2hBY3Rpdml0eScsIG5ldyBEYXRlKCkpO1xyXG4gICAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG5cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0gY2F0Y2ggKGV4KSB7XHJcbiAgICAgIGNvbnNvbGUubG9nKCdpc0NvZ25pdG9BdXRoZW50aWNhdGlvbicsIGV4KTtcclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbmZ1bmN0aW9uIFNldENvb2tpZShjb29raWVOYW1lLCBjb29raWVWYWx1ZSwgbkRheXMpIHtcclxuICB2YXIgdG9kYXkgPSBuZXcgRGF0ZSgpO1xyXG4gIHZhciBleHBpcmUgPSBuZXcgRGF0ZSgpO1xyXG4gIGlmIChuRGF5cyA9PSBudWxsIHx8IG5EYXlzID09IDApIG5EYXlzID0gMTtcclxuXHJcbiAgZXhwaXJlLnNldFRpbWUodG9kYXkuZ2V0VGltZSgpICsgMzYwMDAwMCAqIDI0ICogbkRheXMpO1xyXG4gIGRvY3VtZW50LmNvb2tpZSA9IGNvb2tpZU5hbWUgKyBcIj1cIiArIGVzY2FwZShjb29raWVWYWx1ZSlcclxuICAgICsgXCI7cGF0aD0vO2V4cGlyZXM9XCIgKyBleHBpcmVbJ3RvR01UU3RyaW5nJ10oKTtcclxufVxyXG5cclxuXHJcbiJdfQ==