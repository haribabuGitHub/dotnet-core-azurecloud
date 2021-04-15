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
var InterceptorService = /** @class */ (function () {
    function InterceptorService(http, injector, _localStorageService, config, cookieService, router) {
        var _this = this;
        this.http = http;
        this.injector = injector;
        this._localStorageService = _localStorageService;
        this.config = config;
        this.cookieService = cookieService;
        this.router = router;
        this.processRequest = (/**
         * @return {?}
         */
        function () {
            try {
                /** @type {?} */
                var configData_1 = _this.config.configservice;
                /** @type {?} */
                var newDateTime = new Date().getTime() / 1000;
                /** @type {?} */
                var newTime = Math.trunc(newDateTime);
                /** @type {?} */
                var currentAccessToken = (/** @type {?} */ (_this._localStorageService.get('session')));
                /** @type {?} */
                var isCognitoAuthentication = _this._localStorageService.get('isCognitoAuthentication');
                /** @type {?} */
                var injector = _this.injector;
                if (currentAccessToken != null && isCognitoAuthentication != null && isCognitoAuthentication == "true") {
                    /** @type {?} */
                    var splitToken = currentAccessToken.split('.');
                    /** @type {?} */
                    var decodeToken = atob(splitToken[1]);
                    /** @type {?} */
                    var tokenObj = JSON.parse(decodeToken);
                    /** @type {?} */
                    var newTimeMin = ((newTime) + (5 * 60));
                    /** @type {?} */
                    var refreshedAccessToken_1;
                    /** @type {?} */
                    var refreshedIdToken_1;
                    if (newTimeMin > tokenObj.exp && !(_this._localStorageService.get('refreshtokenstatus'))) {
                        _this._localStorageService.set('refreshtokenstatus', true);
                        /** @type {?} */
                        var userpooldata = {
                            UserPoolId: _this._localStorageService.get('cognito-UserPoolId'),
                            ClientId: _this._localStorageService.get('cognito-UserPoolClientId')
                        };
                        /** @type {?} */
                        var userPool = new AmazonCognitoIdentity.CognitoUserPool(userpooldata);
                        /** @type {?} */
                        var userData = {
                            Username: tokenObj.username,
                            Pool: userPool
                        };
                        /** @type {?} */
                        var IdToken = new AmazonCognitoIdentity.CognitoIdToken({ IdToken: _this._localStorageService.get('cognito-idToken') });
                        /** @type {?} */
                        var AccessToken = new AmazonCognitoIdentity.CognitoAccessToken({ AccessToken: _this._localStorageService.get('cognito-accesstoken') });
                        /** @type {?} */
                        var tokenData = { IdToken: IdToken, AccessToken: AccessToken };
                        /** @type {?} */
                        var session = new AmazonCognitoIdentity.CognitoUserSession(tokenData);
                        /** @type {?} */
                        var sessionData = {
                            IdToken: _this._localStorageService.get('cognito-idToken'),
                            AccessToken: _this._localStorageService.get('cognito-accesstoken'),
                            RefreshToken: _this._localStorageService.get('cognito-refreshToken')
                        };
                        /** @type {?} */
                        var cognitoUser = new AmazonCognitoIdentity.CognitoUser(userData);
                        // cognitoUser.setSignInUserSession = sessionData;
                        // cognitoUser.setSignInUserSession = sessionData;
                        ((/** @type {?} */ (cognitoUser))).signInUserSession = session;
                        /** @type {?} */
                        var refresh_token = new AmazonCognitoIdentity.CognitoRefreshToken({
                            RefreshToken: _this._localStorageService.get('cognito-refreshToken')
                        });
                        /** @type {?} */
                        var vm_1 = _this;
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
                                var cognitoUserSession = session;
                                refreshedIdToken_1 = cognitoUserSession.getIdToken().jwtToken;
                                refreshedAccessToken_1 = cognitoUserSession.getAccessToken().jwtToken;
                                /** @type {?} */
                                var config = {
                                    headers: {
                                        'Content-Type': 'application/json',
                                        'Authorization': 'bearer ' + vm_1._localStorageService.get('session'),
                                        'clientId': vm_1._localStorageService.get('clientId'),
                                        'IsFromUX': true,
                                        'ViewId': vm_1._localStorageService.get('currentViewId')
                                    }
                                };
                                vm_1.http.post(configData_1.SERVER.RMASERVER + '/refreshcognitotoken', {
                                    currentRefreshToken: vm_1._localStorageService.get('cognito-refreshToken'),
                                    newAccessToken: refreshedAccessToken_1,
                                    oldAccessToken: vm_1._localStorageService.get('cognito-accesstoken')
                                }, {
                                    headers: {
                                        'Content-Type': 'application/json',
                                        'Authorization': 'bearer ' + vm_1._localStorageService.get('session'),
                                        'clientId': vm_1.
                                            _localStorageService.get('clientId'),
                                        'IsFromUX': 'true',
                                        'ViewId': vm_1._localStorageService.get('currentViewId')
                                    }
                                }).subscribe((/**
                                 * @param {?} response
                                 * @return {?}
                                 */
                                function (response) {
                                    vm_1._localStorageService.set('session', refreshedAccessToken_1);
                                    vm_1._localStorageService.set('cognito-idToken', refreshedIdToken_1);
                                    vm_1._localStorageService.set('cognito-accesstoken', refreshedAccessToken_1);
                                    vm_1._localStorageService.set('refreshtokenstatus', false);
                                    vm_1._localStorageService.set('Cognito-RefreshActivity', new Date());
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
    InterceptorService.prototype.intercept = /**
     * @param {?} request
     * @param {?} next
     * @return {?}
     */
    function (request, next) {
        var _this = this;
        if (!request.url.endsWith('.json')) {
            this._loaderService.show();
            this.processRequest();
        }
        if (this.config && this.config.configservice && this.config.configservice.SERVER &&
            Object.values(this.config.configservice.SERVER).findIndex((((/**
             * @param {?} x
             * @return {?}
             */
            function (x) { return request.url.startsWith(x); }))), request.url) > -1) {
            /** @type {?} */
            var header = new HttpHeaders();
            /** @type {?} */
            var headerJson = {
                'Content-Type': 'application/json',
                Accept: 'application/json',
                Authorization: (/** @type {?} */ ('bearer ' + this._localStorageService.get('session'))),
                clientId: (/** @type {?} */ (this._localStorageService.get('clientId')))
            };
            if (this._localStorageService.get('cognito-idToken')) {
                headerJson['cognito-idToken'] = this._localStorageService.get('cognito-idToken');
            }
            /** @type {?} */
            var headersConfig = new HttpHeaders(headerJson);
            request = request.clone({
                headers: headersConfig
            });
        }
        return next.handle(request).pipe(tap((/**
         * @param {?} ev
         * @return {?}
         */
        function (ev) {
            if (ev.type !== 0 && !request.url.endsWith('.json')) {
                _this._loaderService.hide();
                if (ev.type === 4 && ev['body'] !== undefined && ev['body'] !== null
                    && ev['body'].errors !== undefined && ev['body'].errors !== null) {
                    ev['body'].errors.forEach((/**
                     * @param {?} err
                     * @return {?}
                     */
                    function (err) {
                        if (err.type === 2) {
                            _this._logService.Error(err.message, '');
                        }
                    }));
                }
            }
            else if (ev.type === 2 && !request.url.endsWith('.json')) {
                _this._logService.Error(ev);
            }
            if (!request.url.endsWith('.json')) {
                try {
                    /** @type {?} */
                    var sessionTimeData = _this._localStorageService.get('TimeOutSettings');
                    /** @type {?} */
                    var timeout = (sessionTimeData !== undefined && sessionTimeData != null) ? sessionTimeData[0] :
                        _this.config.configservice.TIMEOUT;
                    /** @type {?} */
                    var cookieWarningMessage = _this.cookieService.get('cookieWarningMessage');
                    if (cookieWarningMessage !== undefined) {
                        if (parseInt(cookieWarningMessage) < timeout / 2) {
                            SetCookie('cookieWarningMessage', timeout - 1, 1);
                            _this.http.post(_this.config.configservice.SERVER.RMUISERVER + '/RMXPortal/AsyncrhonousCallBack.aspx/RenewAuthTicketFromUX', { message: 'Renew Auth Ticket' });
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
        function (error) {
            if (error instanceof HttpErrorResponse) {
                if (error.url.indexOf('config.json') < 0) {
                    // tslint:disable-next-line: no-shadowed-variable
                    // const header: string = error.status + ': ' + error.statusText;
                    try {
                        if (error.error != null && !error.error.hasOwnProperty('message')) {
                            /** @type {?} */
                            var message = error.error.Message === undefined ? error.error : error.error.Message;
                            _this._loaderService.hide();
                            _this._logService.Error(message, '');
                        }
                        else {
                            _this._loaderService.hide();
                        }
                    }
                    catch (ex) {
                    }
                }
                if (error.status === 401) {
                    _this.router.navigate(['/logout'], { queryParams: { status: error.status } });
                }
                else if (error.status === 403) {
                    _this.router.navigate(['/forbidden'], { queryParams: { status: error.status, message: error.error.Message } });
                }
            }
        })));
    };
    InterceptorService.decorators = [
        { type: Injectable, args: [{
                    providedIn: 'root'
                },] }
    ];
    /** @nocollapse */
    InterceptorService.ctorParameters = function () { return [
        { type: HttpClient },
        { type: Injector },
        { type: LocalStorageService },
        { type: ConfigurationsetupService },
        { type: CookieService },
        { type: Router }
    ]; };
    /** @nocollapse */ InterceptorService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function InterceptorService_Factory() { return new InterceptorService(i0.ɵɵinject(i1.HttpClient), i0.ɵɵinject(i0.INJECTOR), i0.ɵɵinject(i2.LocalStorageService), i0.ɵɵinject(i3.ConfigurationsetupService), i0.ɵɵinject(i4.CookieService), i0.ɵɵinject(i5.Router)); }, token: InterceptorService, providedIn: "root" });
    return InterceptorService;
}());
export { InterceptorService };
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2ludGVyY2VwdG9yLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNyRCxPQUFPLEVBQ1ksV0FBVyxFQUFFLFlBQVksRUFBRSxpQkFBaUIsRUFDeEIsVUFBVSxFQUNoRCxNQUFNLHNCQUFzQixDQUFDO0FBRTlCLE9BQU8sRUFBZSxHQUFHLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDNUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQzFELE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxvQkFBb0IsQ0FBQztBQUNuRCxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDekMsT0FBTyxLQUFLLHFCQUFxQixNQUFNLDRCQUE0QixDQUFDOzs7Ozs7O0FBRXBFO0lBT0UsNEJBQ1UsSUFBZ0IsRUFDaEIsUUFBa0IsRUFDbEIsb0JBQXlDLEVBQ3pDLE1BQWlDLEVBQ2pDLGFBQTRCLEVBQzVCLE1BQWM7UUFOeEIsaUJBVUM7UUFUUyxTQUFJLEdBQUosSUFBSSxDQUFZO1FBQ2hCLGFBQVEsR0FBUixRQUFRLENBQVU7UUFDbEIseUJBQW9CLEdBQXBCLG9CQUFvQixDQUFxQjtRQUN6QyxXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUNqQyxrQkFBYSxHQUFiLGFBQWEsQ0FBZTtRQUM1QixXQUFNLEdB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QUFPLEVBQUUsRUFBRSxDQUFDLENBQUM7aUJBQzdGO2FBQ0Y7UUFDSCxDQUFDLEVBQUMsQ0FDSCxDQUFDO0lBQ0osQ0FBQzs7Z0JBekdGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7Z0JBYnNDLFVBQVU7Z0JBSDVCLFFBQVE7Z0JBT3BCLG1CQUFtQjtnQkFSbkIseUJBQXlCO2dCQVd6QixhQUFhO2dCQUNiLE1BQU07Ozs2QkFaZjtDQWdPQyxBQWpORCxJQWlOQztTQTlNWSxrQkFBa0I7Ozs7OztJQUM3QiwyQ0FBc0I7Ozs7O0lBQ3RCLHlDQUFvQjs7Ozs7SUFDcEIsNENBQXVCOztJQXFHdkIsNENBb0dDOzs7OztJQXZNQyxrQ0FBd0I7Ozs7O0lBQ3hCLHNDQUEwQjs7Ozs7SUFDMUIsa0RBQWlEOzs7OztJQUNqRCxvQ0FBeUM7Ozs7O0lBQ3pDLDJDQUFvQzs7Ozs7SUFDcEMsb0NBQXNCOzs7Ozs7OztBQXFNMUIsU0FBUyxTQUFTLENBQUMsVUFBVSxFQUFFLFdBQVcsRUFBRSxLQUFLOztRQUMzQyxLQUFLLEdBQUcsSUFBSSxJQUFJLEVBQUU7O1FBQ2xCLE1BQU0sR0FBRyxJQUFJLElBQUksRUFBRTtJQUN2QixJQUFJLEtBQUssSUFBSSxJQUFJLElBQUksS0FBSyxJQUFJLENBQUM7UUFBRSxLQUFLLEdBQUcsQ0FBQyxDQUFDO0lBRTNDLE1BQU0sQ0FBQyxPQUFPLENBQUMsS0FBSyxDQUFDLE9BQU8sRUFBRSxHQUFHLE9BQU8sR0FBRyxFQUFFLEdBQUcsS0FBSyxDQUFDLENBQUM7SUFDdkQsUUFBUSxDQUFDLE1BQU0sR0FBRyxVQUFVLEdBQUcsR0FBRyxHQUFHLE1BQU0sQ0FBQyxXQUFXLENBQUM7VUFDcEQsa0JBQWtCLEdBQUcsTUFBTSxDQUFDLGFBQWEsQ0FBQyxFQUFFLENBQUM7QUFDbkQsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlLCBJbmplY3RvciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQge1xyXG4gIEh0dHBJbnRlcmNlcHRvciwgSHR0cEhlYWRlcnMsIEh0dHBSZXNwb25zZSwgSHR0cEVycm9yUmVzcG9uc2UsXHJcbiAgSHR0cFJlcXVlc3QsIEh0dHBIYW5kbGVyLCBIdHRwRXZlbnQsIEh0dHBDbGllbnRcclxufSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBmaWx0ZXIsIHRhcCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLi90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IExvYWRlclNlcnZpY2UgfSBmcm9tICcuLi9zcGlubmVyL2xvYWRlci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29va2llU2VydmljZSB9IGZyb20gJ25neC1jb29raWUtc2VydmljZSc7XHJcbmltcG9ydCB7IFJvdXRlciB9IGZyb20gJ0Bhbmd1bGFyL3JvdXRlcic7XHJcbmltcG9ydCAqIGFzIEFtYXpvbkNvZ25pdG9JZGVudGl0eSBmcm9tICdhbWF6b24tY29nbml0by1pZGVudGl0eS1qcyc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBJbnRlcmNlcHRvclNlcnZpY2UgaW1wbGVtZW50cyBIdHRwSW50ZXJjZXB0b3Ige1xyXG4gIHByaXZhdGUgX2xvY2Fsc3RvcmFnZTtcclxuICBwcml2YXRlIF9sb2dTZXJ2aWNlO1xyXG4gIHByaXZhdGUgX2xvYWRlclNlcnZpY2U7XHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGh0dHA6IEh0dHBDbGllbnQsXHJcbiAgICBwcml2YXRlIGluamVjdG9yOiBJbmplY3RvcixcclxuICAgIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgY29va2llU2VydmljZTogQ29va2llU2VydmljZSxcclxuICAgIHByaXZhdGUgcm91dGVyOiBSb3V0ZXJcclxuICApIHtcclxuICAgIHRoaXMuX2xvYWRlclNlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChMb2FkZXJTZXJ2aWNlKTtcclxuICAgIHRoaXMuX2xvZ1NlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChNZXNzYWdlU2VydmljZSk7XHJcbiAgfVxyXG4gIGludGVyY2VwdChyZXF1ZXN0OiBIdHRwUmVxdWVzdDxhbnk+LCBuZXh0OiBIdHRwSGFuZGxlcik6IE9ic2VydmFibGU8SHR0cEV2ZW50PGFueT4+IHtcclxuICAgIGlmICghcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5zaG93KCk7XHJcbiAgICAgIHRoaXMucHJvY2Vzc1JlcXVlc3QoKTtcclxuICAgIH1cclxuXHJcbiBpZiAodGhpcy5jb25maWcgJiYgdGhpcy5jb25maWcuY29uZmlnc2VydmljZSAmJiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNFUlZFUiAmJlxyXG4gICAgICBPYmplY3QudmFsdWVzKHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU0VSVkVSKS5maW5kSW5kZXgoKChcclxuICAgICAgKHgpID0+IHsgcmV0dXJuIHJlcXVlc3QudXJsLnN0YXJ0c1dpdGgoeCk7IH0pKSwgcmVxdWVzdC51cmwpID4gLTEpIHtcclxuICAgICAgICBjb25zdCBoZWFkZXIgPSBuZXcgSHR0cEhlYWRlcnMoKTtcclxuICAgICAgICBjb25zdCBoZWFkZXJKc29uID0ge1xyXG4gICAgICAgICAgJ0NvbnRlbnQtVHlwZSc6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgICAgIEFjY2VwdDogJ2FwcGxpY2F0aW9uL2pzb24nLFxyXG4gICAgICAgICAgQXV0aG9yaXphdGlvbjogJ2JlYXJlciAnICsgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSBhcyBzdHJpbmcsXHJcbiAgICAgICAgICBjbGllbnRJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NsaWVudElkJykgYXMgc3RyaW5nXHJcbiAgICAgICAgfTtcclxuICAgICAgXHJcbiAgICAgICAgaWYodGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpKSB7XHJcbiAgICAgICAgaGVhZGVySnNvblsnY29nbml0by1pZFRva2VuJ10gPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1pZFRva2VuJyk7XHJcbiAgICAgICAgfVxyXG4gICAgICBcclxuICAgICAgICBjb25zdCBoZWFkZXJzQ29uZmlnID0gbmV3IEh0dHBIZWFkZXJzKGhlYWRlckpzb24pO1xyXG4gICAgXHJcbiAgICAgICAgcmVxdWVzdCA9IHJlcXVlc3QuY2xvbmUoe1xyXG4gICAgICAgICAgaGVhZGVyczogaGVhZGVyc0NvbmZpZ1xyXG4gICAgICAgIH0pO1xyXG4gICAgfVxyXG5cclxuICAgIHJldHVybiBuZXh0LmhhbmRsZShyZXF1ZXN0KS5waXBlKFxyXG4gICAgICB0YXAoZXYgPT4ge1xyXG4gICAgICAgIGlmIChldi50eXBlICE9PSAwICYmICFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5oaWRlKCk7XHJcbiAgICAgICAgICBpZiAoZXYudHlwZSA9PT0gNCAmJiBldlsnYm9keSddICE9PSB1bmRlZmluZWQgJiYgZXZbJ2JvZHknXSAhPT0gbnVsbFxyXG4gICAgICAgICAgICAmJiBldlsnYm9keSddLmVycm9ycyAhPT0gdW5kZWZpbmVkICYmIGV2Wydib2R5J10uZXJyb3JzICE9PSBudWxsKSB7XHJcbiAgICAgICAgICAgIGV2Wydib2R5J10uZXJyb3JzLmZvckVhY2goZXJyID0+IHtcclxuICAgICAgICAgICAgICBpZiAoZXJyLnR5cGUgPT09IDIpIHtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvZ1NlcnZpY2UuRXJyb3IoZXJyLm1lc3NhZ2UsICcnKTtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0gZWxzZSBpZiAoZXYudHlwZSA9PT0gMiAmJiAhcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRoaXMuX2xvZ1NlcnZpY2UuRXJyb3IoZXYpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAoIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0cnkge1xyXG4gICAgICAgICAgICBjb25zdCBzZXNzaW9uVGltZURhdGEgPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnVGltZU91dFNldHRpbmdzJyk7XHJcbiAgICAgICAgICAgIGNvbnN0IHRpbWVvdXQgPSAoc2Vzc2lvblRpbWVEYXRhICE9PSB1bmRlZmluZWQgJiYgc2Vzc2lvblRpbWVEYXRhICE9IG51bGwpID8gc2Vzc2lvblRpbWVEYXRhWzBdIDpcclxuICAgICAgICAgICAgICB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlRJTUVPVVQ7XHJcbiAgICAgICAgICAgIGNvbnN0IGNvb2tpZVdhcm5pbmdNZXNzYWdlID0gdGhpcy5jb29raWVTZXJ2aWNlLmdldCgnY29va2llV2FybmluZ01lc3NhZ2UnKTtcclxuICAgICAgICAgICAgaWYgKGNvb2tpZVdhcm5pbmdNZXNzYWdlICE9PSB1bmRlZmluZWQpIHtcclxuICAgICAgICAgICAgICBpZiAocGFyc2VJbnQoY29va2llV2FybmluZ01lc3NhZ2UpIDwgdGltZW91dCAvIDIpIHtcclxuICAgICAgICAgICAgICAgIFNldENvb2tpZSgnY29va2llV2FybmluZ01lc3NhZ2UnLCB0aW1lb3V0IC0gMSwgMSk7XHJcbiAgICAgICAgICAgICAgICB0aGlzLmh0dHAucG9zdCh0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNFUlZFUi5STVVJU0VSVkVSICsgJy9STVhQb3J0YWwvQXN5bmNyaG9ub3VzQ2FsbEJhY2suYXNweC9SZW5ld0F1dGhUaWNrZXRGcm9tVVgnLCB7IG1lc3NhZ2U6ICdSZW5ldyBBdXRoIFRpY2tldCcgfSk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgaWYgKGV2IGluc3RhbmNlb2YgSHR0cFJlc3BvbnNlKSB7XHJcbiAgICAgICAgfVxyXG4gICAgICB9LCBlcnJvciA9PiB7XHJcbiAgICAgICAgaWYgKGVycm9yIGluc3RhbmNlb2YgSHR0cEVycm9yUmVzcG9uc2UpIHtcclxuICAgICAgICAgIGlmIChlcnJvci51cmwuaW5kZXhPZignY29uZmlnLmpzb24nKSA8IDApIHtcclxuICAgICAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1zaGFkb3dlZC12YXJpYWJsZVxyXG4gICAgICAgICAgICAvLyBjb25zdCBoZWFkZXI6IHN0cmluZyA9IGVycm9yLnN0YXR1cyArICc6ICcgKyBlcnJvci5zdGF0dXNUZXh0O1xyXG4gICAgICAgICAgICB0cnkge1xyXG4gICAgICAgICAgICAgIGlmIChlcnJvci5lcnJvciAhPSBudWxsICYmICFlcnJvci5lcnJvci5oYXNPd25Qcm9wZXJ0eSgnbWVzc2FnZScpKSB7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBtZXNzYWdlID0gZXJyb3IuZXJyb3IuTWVzc2FnZSA9PT0gdW5kZWZpbmVkID8gZXJyb3IuZXJyb3IgOiBlcnJvci5lcnJvci5NZXNzYWdlO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5oaWRlKCk7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKG1lc3NhZ2UsICcnKTtcclxuICAgICAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5oaWRlKCk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoZXJyb3Iuc3RhdHVzID09PSA0MDEpIHtcclxuICAgICAgICAgICAgdGhpcy5yb3V0ZXIubmF2aWdhdGVcclxuICAgICAgICAgICAgICAoWycvbG9nb3V0J10sIHsgcXVlcnlQYXJhbXM6IHsgc3RhdHVzOiBlcnJvci5zdGF0dXMgfSB9KTtcclxuICAgICAgICAgIH0gZWxzZSBpZiAoZXJyb3Iuc3RhdHVzID09PSA0MDMpIHtcclxuICAgICAgICAgICAgdGhpcy5yb3V0ZXIubmF2aWdhdGVcclxuICAgICAgICAgICAgICAoWycvZm9yYmlkZGVuJ10sIHsgcXVlcnlQYXJhbXM6IHsgc3RhdHVzOiBlcnJvci5zdGF0dXMsIG1lc3NhZ2U6IGVycm9yLmVycm9yLk1lc3NhZ2UgfSB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pXHJcbiAgICApO1xyXG4gIH1cclxuXHJcbiAgcHJvY2Vzc1JlcXVlc3QgPSAoKSA9PiB7XHJcbiAgICB0cnkge1xyXG4gICAgICBjb25zdCBjb25maWdEYXRhID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZTtcclxuICAgICAgY29uc3QgbmV3RGF0ZVRpbWUgPSBuZXcgRGF0ZSgpLmdldFRpbWUoKSAvIDEwMDA7XHJcbiAgICAgIGNvbnN0IG5ld1RpbWUgPSBNYXRoLnRydW5jKG5ld0RhdGVUaW1lKTtcclxuICAgICAgY29uc3QgY3VycmVudEFjY2Vzc1Rva2VuID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSBhcyBzdHJpbmc7XHJcbiAgICAgIGNvbnN0IGlzQ29nbml0b0F1dGhlbnRpY2F0aW9uID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2lzQ29nbml0b0F1dGhlbnRpY2F0aW9uJyk7XHJcbiAgICAgIGxldCBpbmplY3RvciA9IHRoaXMuaW5qZWN0b3I7XHJcbiAgICAgIGlmIChjdXJyZW50QWNjZXNzVG9rZW4gIT0gbnVsbCAmJiBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiAhPSBudWxsICYmIGlzQ29nbml0b0F1dGhlbnRpY2F0aW9uID09IFwidHJ1ZVwiKSB7XHJcbiAgICAgICAgY29uc3Qgc3BsaXRUb2tlbiA9IGN1cnJlbnRBY2Nlc3NUb2tlbi5zcGxpdCgnLicpO1xyXG4gICAgICAgIGNvbnN0IGRlY29kZVRva2VuID0gYXRvYihzcGxpdFRva2VuWzFdKTtcclxuICAgICAgICBjb25zdCB0b2tlbk9iaiA9IEpTT04ucGFyc2UoZGVjb2RlVG9rZW4pO1xyXG4gICAgICAgIGNvbnN0IG5ld1RpbWVNaW4gPSAoKG5ld1RpbWUpICsgKDUgKiA2MCkpO1xyXG4gICAgICAgIGxldCByZWZyZXNoZWRBY2Nlc3NUb2tlbjtcclxuICAgICAgICBsZXQgcmVmcmVzaGVkSWRUb2tlbjtcclxuICAgICAgICBpZiAobmV3VGltZU1pbiA+IHRva2VuT2JqLmV4cCAmJiAhKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnKSkpIHtcclxuICAgICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnLCB0cnVlKTtcclxuICAgICAgICAgIGNvbnN0IHVzZXJwb29sZGF0YTogQW1hem9uQ29nbml0b0lkZW50aXR5LklDb2duaXRvVXNlclBvb2xEYXRhID0ge1xyXG4gICAgICAgICAgICBVc2VyUG9vbElkOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1Vc2VyUG9vbElkJyksXHJcbiAgICAgICAgICAgIENsaWVudElkOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1Vc2VyUG9vbENsaWVudElkJylcclxuICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgY29uc3QgdXNlclBvb2wgPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9Vc2VyUG9vbCh1c2VycG9vbGRhdGEpO1xyXG4gICAgICAgICAgY29uc3QgdXNlckRhdGEgPSB7XHJcbiAgICAgICAgICAgIFVzZXJuYW1lOiB0b2tlbk9iai51c2VybmFtZSxcclxuICAgICAgICAgICAgUG9vbDogdXNlclBvb2xcclxuICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgY29uc3QgSWRUb2tlbiA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b0lkVG9rZW4oeyBJZFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1pZFRva2VuJykgfSk7XHJcbiAgICAgICAgICBjb25zdCBBY2Nlc3NUb2tlbiA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b0FjY2Vzc1Rva2VuKFxyXG4gICAgICAgICAgICB7IEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpIH0pO1xyXG4gICAgICAgICAgY29uc3QgdG9rZW5EYXRhID0geyBJZFRva2VuLCBBY2Nlc3NUb2tlbiB9O1xyXG4gICAgICAgICAgY29uc3Qgc2Vzc2lvbiA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1VzZXJTZXNzaW9uKHRva2VuRGF0YSk7XHJcblxyXG4gICAgICAgICAgY29uc3Qgc2Vzc2lvbkRhdGEgPSB7XHJcbiAgICAgICAgICAgIElkVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWlkVG9rZW4nKSxcclxuICAgICAgICAgICAgQWNjZXNzVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWFjY2Vzc3Rva2VuJyksXHJcbiAgICAgICAgICAgIFJlZnJlc2hUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tcmVmcmVzaFRva2VuJylcclxuICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgY29uc3QgY29nbml0b1VzZXIgPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9Vc2VyKHVzZXJEYXRhKTtcclxuICAgICAgICAgIC8vIGNvZ25pdG9Vc2VyLnNldFNpZ25JblVzZXJTZXNzaW9uID0gc2Vzc2lvbkRhdGE7XHJcbiAgICAgICAgICAvLyBjb2duaXRvVXNlci5zZXRTaWduSW5Vc2VyU2Vzc2lvbiA9IHNlc3Npb25EYXRhO1xyXG4gICAgICAgICAgKGNvZ25pdG9Vc2VyIGFzIGFueSkuc2lnbkluVXNlclNlc3Npb24gPSBzZXNzaW9uO1xyXG5cclxuICAgICAgICAgIGNvbnN0IHJlZnJlc2hfdG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9SZWZyZXNoVG9rZW4oe1xyXG4gICAgICAgICAgICBSZWZyZXNoVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLXJlZnJlc2hUb2tlbicpXHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICAgIGxldCB2bSA9IHRoaXM7XHJcbiAgICAgICAgICAvL2NvZ25pdG9Vc2VyLnJlZnJlc2hTZXNzaW9uKHJlZnJlc2hfdG9rZW4sIChyZWZFcnIsIHNlc3Npb24pID0+IHtcclxuICAgICAgICAgIGNvZ25pdG9Vc2VyLnJlZnJlc2hTZXNzaW9uKHJlZnJlc2hfdG9rZW4sIGZ1bmN0aW9uIChyZWZFcnIsIHNlc3Npb24pIHtcclxuICAgICAgICAgICAgaWYgKHJlZkVycikge1xyXG4gICAgICAgICAgICAgIHRocm93IHJlZkVycjtcclxuICAgICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgICBjb25zdCBjb2duaXRvVXNlclNlc3Npb24gPSBzZXNzaW9uO1xyXG4gICAgICAgICAgICAgIHJlZnJlc2hlZElkVG9rZW4gPSBjb2duaXRvVXNlclNlc3Npb24uZ2V0SWRUb2tlbigpLmp3dFRva2VuO1xyXG4gICAgICAgICAgICAgIHJlZnJlc2hlZEFjY2Vzc1Rva2VuID0gY29nbml0b1VzZXJTZXNzaW9uLmdldEFjY2Vzc1Rva2VuKCkuand0VG9rZW47XHJcblxyXG4gICAgICAgICAgICAgIGNvbnN0IGNvbmZpZyA9IHtcclxuICAgICAgICAgICAgICAgIGhlYWRlcnM6IHtcclxuICAgICAgICAgICAgICAgICAgJ0NvbnRlbnQtVHlwZSc6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgICAgICAgICAgICAgJ0F1dGhvcml6YXRpb24nOiAnYmVhcmVyICcgKyB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSxcclxuICAgICAgICAgICAgICAgICAgJ2NsaWVudElkJzogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjbGllbnRJZCcpLFxyXG4gICAgICAgICAgICAgICAgICAnSXNGcm9tVVgnOiB0cnVlLFxyXG4gICAgICAgICAgICAgICAgICAnVmlld0lkJzogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjdXJyZW50Vmlld0lkJylcclxuICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgICAgICB2bS5odHRwLnBvc3QoXHJcbiAgICAgICAgICAgICAgICBjb25maWdEYXRhLlNFUlZFUi5STUFTRVJWRVIgKyAnL3JlZnJlc2hjb2duaXRvdG9rZW4nLFxyXG4gICAgICAgICAgICAgICAge1xyXG4gICAgICAgICAgICAgICAgICBjdXJyZW50UmVmcmVzaFRva2VuOlxyXG4gICAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKSxcclxuICAgICAgICAgICAgICAgICAgbmV3QWNjZXNzVG9rZW46IHJlZnJlc2hlZEFjY2Vzc1Rva2VuLFxyXG4gICAgICAgICAgICAgICAgICBvbGRBY2Nlc3NUb2tlbjogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWFjY2Vzc3Rva2VuJylcclxuICAgICAgICAgICAgICAgIH0sIHtcclxuICAgICAgICAgICAgICAgICAgaGVhZGVyczoge1xyXG4gICAgICAgICAgICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICAgICAgICAgICAgJ0F1dGhvcml6YXRpb24nOiAnYmVhcmVyICcgKyB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSxcclxuICAgICAgICAgICAgICAgICAgICAnY2xpZW50SWQnOiB2bS5cclxuICAgICAgICAgICAgICAgICAgICBfbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NsaWVudElkJyksXHJcbiAgICAgICAgICAgICAgICAgICAgJ0lzRnJvbVVYJzogJ3RydWUnLFxyXG4gICAgICAgICAgICAgICAgICAgICdWaWV3SWQnOiB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2N1cnJlbnRWaWV3SWQnKVxyXG4gICAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgICB9KS5zdWJzY3JpYmVcclxuICAgICAgICAgICAgICAgIChmdW5jdGlvbiAocmVzcG9uc2UpIHtcclxuICAgICAgICAgICAgICAgICAgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdzZXNzaW9uJywgcmVmcmVzaGVkQWNjZXNzVG9rZW4pO1xyXG4gICAgICAgICAgICAgICAgICB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ2NvZ25pdG8taWRUb2tlbicsIHJlZnJlc2hlZElkVG9rZW4pO1xyXG4gICAgICAgICAgICAgICAgICB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nLCByZWZyZXNoZWRBY2Nlc3NUb2tlbik7XHJcbiAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgncmVmcmVzaHRva2Vuc3RhdHVzJywgZmFsc2UpO1xyXG4gICAgICAgICAgICAgICAgICB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ0NvZ25pdG8tUmVmcmVzaEFjdGl2aXR5JywgbmV3IERhdGUoKSk7XHJcbiAgICAgICAgICAgICAgICB9KTtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSk7XHJcblxyXG4gICAgICAgIH1cclxuICAgICAgfVxyXG4gICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgY29uc29sZS5sb2coJ2lzQ29nbml0b0F1dGhlbnRpY2F0aW9uJywgZXgpO1xyXG4gICAgfVxyXG4gIH1cclxuXHJcbn1cclxuZnVuY3Rpb24gU2V0Q29va2llKGNvb2tpZU5hbWUsIGNvb2tpZVZhbHVlLCBuRGF5cykge1xyXG4gIHZhciB0b2RheSA9IG5ldyBEYXRlKCk7XHJcbiAgdmFyIGV4cGlyZSA9IG5ldyBEYXRlKCk7XHJcbiAgaWYgKG5EYXlzID09IG51bGwgfHwgbkRheXMgPT0gMCkgbkRheXMgPSAxO1xyXG5cclxuICBleHBpcmUuc2V0VGltZSh0b2RheS5nZXRUaW1lKCkgKyAzNjAwMDAwICogMjQgKiBuRGF5cyk7XHJcbiAgZG9jdW1lbnQuY29va2llID0gY29va2llTmFtZSArIFwiPVwiICsgZXNjYXBlKGNvb2tpZVZhbHVlKVxyXG4gICAgKyBcIjtwYXRoPS87ZXhwaXJlcz1cIiArIGV4cGlyZVsndG9HTVRTdHJpbmcnXSgpO1xyXG59XHJcblxyXG5cclxuIl19