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
        this._prefixChild = '';
        this.processRequest = (/**
         * @return {?}
         */
        function () {
            try {
                _this._prefixChild = _this._localStorageService['prefixChild'] != null ? _this._localStorageService['prefixChild'] : '';
                /** @type {?} */
                var configData_1 = _this.config.configservice;
                /** @type {?} */
                var newDateTime = new Date().getTime() / 1000;
                /** @type {?} */
                var newTime = Math.trunc(newDateTime);
                /** @type {?} */
                var currentAccessToken = (/** @type {?} */ (_this._localStorageService.get(_this._prefixChild + "session")));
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
                                        'Authorization': 'bearer ' + vm_1._localStorageService.get(this._prefixChild + "session"),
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
                                        'Authorization': 'bearer ' + vm_1._localStorageService.get(this._prefixChild + "session"),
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
        this._prefixChild = this._localStorageService['prefixChild'] != null ? this._localStorageService['prefixChild'] : '';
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
                Authorization: (/** @type {?} */ ('bearer ' + this._localStorageService.get(this._prefixChild + "session"))),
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
    /**
     * @type {?}
     * @private
     */
    InterceptorService.prototype._prefixChild;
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2ludGVyY2VwdG9yLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNyRCxPQUFPLEVBQ1ksV0FBVyxFQUFFLFlBQVksRUFBRSxpQkFBaUIsRUFDeEIsVUFBVSxFQUNoRCxNQUFNLHNCQUFzQixDQUFDO0FBRTlCLE9BQU8sRUFBZSxHQUFHLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDNUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQzFELE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxvQkFBb0IsQ0FBQztBQUNuRCxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDekMsT0FBTyxLQUFLLHFCQUFxQixNQUFNLDRCQUE0QixDQUFDOzs7Ozs7O0FBRXBFO0lBUUUsNEJBQ1UsSUFBZ0IsRUFDaEIsUUFBa0IsRUFDbEIsb0JBQXlDLEVBQ3pDLE1BQWlDLEVBQ2pDLGFBQTRCLEVBQzVCLE1BQWM7UUFOeEIsaUJBVUM7UUFUUyxTQUFJLEdBQUosSUFBSSxDQUFZO1FBQ2hCLGFBQVEsR0FBUixRQUFRLENBQVU7UUFDbEIseUJBQW9CLEdBQXBCLG9CQUFvQixDQUFxQjtRQUN6QyxXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUNqQyxrQkFBYSxHQUFiLGFBQWEsQ0FBZTtRQUM1QixXQUFNLEdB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LEVBQUU7SUFDdkIsSUFBSSxLQUFLLElBQUksSUFBSSxJQUFJLEtBQUssSUFBSSxDQUFDO1FBQUUsS0FBSyxHQUFHLENBQUMsQ0FBQztJQUUzQyxNQUFNLENBQUMsT0FBTyxDQUFDLEtBQUssQ0FBQyxPQUFPLEVBQUUsR0FBRyxPQUFPLEdBQUcsRUFBRSxHQUFHLEtBQUssQ0FBQyxDQUFDO0lBQ3ZELFFBQVEsQ0FBQyxNQUFNLEdBQUcsVUFBVSxHQUFHLEdBQUcsR0FBRyxNQUFNLENBQUMsV0FBVyxDQUFDO1VBQ3BELGtCQUFrQixHQUFHLE1BQU0sQ0FBQyxhQUFhLENBQUMsRUFBRSxDQUFDO0FBQ25ELENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSwgSW5qZWN0b3IgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHtcclxuICBIdHRwSW50ZXJjZXB0b3IsIEh0dHBIZWFkZXJzLCBIdHRwUmVzcG9uc2UsIEh0dHBFcnJvclJlc3BvbnNlLFxyXG4gIEh0dHBSZXF1ZXN0LCBIdHRwSGFuZGxlciwgSHR0cEV2ZW50LCBIdHRwQ2xpZW50XHJcbn0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgZmlsdGVyLCB0YXAgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi4vdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMb2FkZXJTZXJ2aWNlIH0gZnJvbSAnLi4vc3Bpbm5lci9sb2FkZXIuc2VydmljZSc7XHJcbmltcG9ydCB7IENvb2tpZVNlcnZpY2UgfSBmcm9tICduZ3gtY29va2llLXNlcnZpY2UnO1xyXG5pbXBvcnQgeyBSb3V0ZXIgfSBmcm9tICdAYW5ndWxhci9yb3V0ZXInO1xyXG5pbXBvcnQgKiBhcyBBbWF6b25Db2duaXRvSWRlbnRpdHkgZnJvbSAnYW1hem9uLWNvZ25pdG8taWRlbnRpdHktanMnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgSW50ZXJjZXB0b3JTZXJ2aWNlIGltcGxlbWVudHMgSHR0cEludGVyY2VwdG9yIHtcclxuICBwcml2YXRlIF9sb2NhbHN0b3JhZ2U7XHJcbiAgcHJpdmF0ZSBfbG9nU2VydmljZTtcclxuICBwcml2YXRlIF9sb2FkZXJTZXJ2aWNlO1xyXG4gIHByaXZhdGUgX3ByZWZpeENoaWxkID0gJyc7XHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGh0dHA6IEh0dHBDbGllbnQsXHJcbiAgICBwcml2YXRlIGluamVjdG9yOiBJbmplY3RvcixcclxuICAgIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgY29va2llU2VydmljZTogQ29va2llU2VydmljZSxcclxuICAgIHByaXZhdGUgcm91dGVyOiBSb3V0ZXJcclxuICApIHtcclxuICAgIHRoaXMuX2xvYWRlclNlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChMb2FkZXJTZXJ2aWNlKTtcclxuICAgIHRoaXMuX2xvZ1NlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChNZXNzYWdlU2VydmljZSk7XHJcbiAgfVxyXG4gIGludGVyY2VwdChyZXF1ZXN0OiBIdHRwUmVxdWVzdDxhbnk+LCBuZXh0OiBIdHRwSGFuZGxlcik6IE9ic2VydmFibGU8SHR0cEV2ZW50PGFueT4+IHtcclxuICAgIHRoaXMuX3ByZWZpeENoaWxkID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZVsncHJlZml4Q2hpbGQnXSAhPSBudWxsID8gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZVsncHJlZml4Q2hpbGQnXSA6ICcnO1xyXG4gICAgaWYgKCFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLnNob3coKTtcclxuICAgICAgdGhpcy5wcm9jZXNzUmVxdWVzdCgpO1xyXG4gICAgfVxyXG5cclxuIGlmICh0aGlzLmNvbmZpZyAmJiB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlICYmIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU0VSVkVSICYmXHJcbiAgICAgIE9iamVjdC52YWx1ZXModGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TRVJWRVIpLmZpbmRJbmRleCgoKFxyXG4gICAgICAoeCkgPT4geyByZXR1cm4gcmVxdWVzdC51cmwuc3RhcnRzV2l0aCh4KTsgfSkpLCByZXF1ZXN0LnVybCkgPiAtMSkge1xyXG4gICAgICAgIGNvbnN0IGhlYWRlciA9IG5ldyBIdHRwSGVhZGVycygpO1xyXG4gICAgICAgIGNvbnN0IGhlYWRlckpzb24gPSB7XHJcbiAgICAgICAgICAnQ29udGVudC1UeXBlJzogJ2FwcGxpY2F0aW9uL2pzb24nLFxyXG4gICAgICAgICAgQWNjZXB0OiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICBBdXRob3JpemF0aW9uOiAnYmVhcmVyICcgKyB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldChgJHt0aGlzLl9wcmVmaXhDaGlsZH1zZXNzaW9uYCkgYXMgc3RyaW5nLFxyXG4gICAgICAgICAgY2xpZW50SWQ6IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjbGllbnRJZCcpIGFzIHN0cmluZ1xyXG4gICAgICAgIH07XHJcbiAgICAgIFxyXG4gICAgICAgIGlmKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWlkVG9rZW4nKSkge1xyXG4gICAgICAgIGhlYWRlckpzb25bJ2NvZ25pdG8taWRUb2tlbiddID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpO1xyXG4gICAgICAgIH1cclxuICAgICAgXHJcbiAgICAgICAgY29uc3QgaGVhZGVyc0NvbmZpZyA9IG5ldyBIdHRwSGVhZGVycyhoZWFkZXJKc29uKTtcclxuICAgIFxyXG4gICAgICAgIHJlcXVlc3QgPSByZXF1ZXN0LmNsb25lKHtcclxuICAgICAgICAgIGhlYWRlcnM6IGhlYWRlcnNDb25maWdcclxuICAgICAgICB9KTtcclxuICAgIH1cclxuXHJcbiAgICByZXR1cm4gbmV4dC5oYW5kbGUocmVxdWVzdCkucGlwZShcclxuICAgICAgdGFwKGV2ID0+IHtcclxuICAgICAgICBpZiAoZXYudHlwZSAhPT0gMCAmJiAhcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgaWYgKGV2LnR5cGUgPT09IDQgJiYgZXZbJ2JvZHknXSAhPT0gdW5kZWZpbmVkICYmIGV2Wydib2R5J10gIT09IG51bGxcclxuICAgICAgICAgICAgJiYgZXZbJ2JvZHknXS5lcnJvcnMgIT09IHVuZGVmaW5lZCAmJiBldlsnYm9keSddLmVycm9ycyAhPT0gbnVsbCkge1xyXG4gICAgICAgICAgICBldlsnYm9keSddLmVycm9ycy5mb3JFYWNoKGVyciA9PiB7XHJcbiAgICAgICAgICAgICAgaWYgKGVyci50eXBlID09PSAyKSB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGVyci5tZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9IGVsc2UgaWYgKGV2LnR5cGUgPT09IDIgJiYgIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGV2KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKCFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdHJ5IHtcclxuICAgICAgICAgICAgY29uc3Qgc2Vzc2lvblRpbWVEYXRhID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ1RpbWVPdXRTZXR0aW5ncycpO1xyXG4gICAgICAgICAgICBjb25zdCB0aW1lb3V0ID0gKHNlc3Npb25UaW1lRGF0YSAhPT0gdW5kZWZpbmVkICYmIHNlc3Npb25UaW1lRGF0YSAhPSBudWxsKSA/IHNlc3Npb25UaW1lRGF0YVswXSA6XHJcbiAgICAgICAgICAgICAgdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5USU1FT1VUO1xyXG4gICAgICAgICAgICBjb25zdCBjb29raWVXYXJuaW5nTWVzc2FnZSA9IHRoaXMuY29va2llU2VydmljZS5nZXQoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJyk7XHJcbiAgICAgICAgICAgIGlmIChjb29raWVXYXJuaW5nTWVzc2FnZSAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgICAgICAgICAgaWYgKHBhcnNlSW50KGNvb2tpZVdhcm5pbmdNZXNzYWdlKSA8IHRpbWVvdXQgLyAyKSB7XHJcbiAgICAgICAgICAgICAgICBTZXRDb29raWUoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJywgdGltZW91dCAtIDEsIDEpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5odHRwLnBvc3QodGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TRVJWRVIuUk1VSVNFUlZFUiArICcvUk1YUG9ydGFsL0FzeW5jcmhvbm91c0NhbGxCYWNrLmFzcHgvUmVuZXdBdXRoVGlja2V0RnJvbVVYJywgeyBtZXNzYWdlOiAnUmVuZXcgQXV0aCBUaWNrZXQnIH0pO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGlmIChldiBpbnN0YW5jZW9mIEh0dHBSZXNwb25zZSkge1xyXG4gICAgICAgIH1cclxuICAgICAgfSwgZXJyb3IgPT4ge1xyXG4gICAgICAgIGlmIChlcnJvciBpbnN0YW5jZW9mIEh0dHBFcnJvclJlc3BvbnNlKSB7XHJcbiAgICAgICAgICBpZiAoZXJyb3IudXJsLmluZGV4T2YoJ2NvbmZpZy5qc29uJykgPCAwKSB7XHJcbiAgICAgICAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc2hhZG93ZWQtdmFyaWFibGVcclxuICAgICAgICAgICAgLy8gY29uc3QgaGVhZGVyOiBzdHJpbmcgPSBlcnJvci5zdGF0dXMgKyAnOiAnICsgZXJyb3Iuc3RhdHVzVGV4dDtcclxuICAgICAgICAgICAgdHJ5IHtcclxuICAgICAgICAgICAgICBpZiAoZXJyb3IuZXJyb3IgIT0gbnVsbCAmJiAhZXJyb3IuZXJyb3IuaGFzT3duUHJvcGVydHkoJ21lc3NhZ2UnKSkge1xyXG4gICAgICAgICAgICAgICAgY29uc3QgbWVzc2FnZSA9IGVycm9yLmVycm9yLk1lc3NhZ2UgPT09IHVuZGVmaW5lZCA/IGVycm9yLmVycm9yIDogZXJyb3IuZXJyb3IuTWVzc2FnZTtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihtZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfVxyXG4gICAgICAgICAgaWYgKGVycm9yLnN0YXR1cyA9PT0gNDAxKSB7XHJcbiAgICAgICAgICAgIHRoaXMucm91dGVyLm5hdmlnYXRlXHJcbiAgICAgICAgICAgICAgKFsnL2xvZ291dCddLCB7IHF1ZXJ5UGFyYW1zOiB7IHN0YXR1czogZXJyb3Iuc3RhdHVzIH0gfSk7XHJcbiAgICAgICAgICB9IGVsc2UgaWYgKGVycm9yLnN0YXR1cyA9PT0gNDAzKSB7XHJcbiAgICAgICAgICAgIHRoaXMucm91dGVyLm5hdmlnYXRlXHJcbiAgICAgICAgICAgICAgKFsnL2ZvcmJpZGRlbiddLCB7IHF1ZXJ5UGFyYW1zOiB7IHN0YXR1czogZXJyb3Iuc3RhdHVzLCBtZXNzYWdlOiBlcnJvci5lcnJvci5NZXNzYWdlIH0gfSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KVxyXG4gICAgKTtcclxuICB9XHJcblxyXG4gIHByb2Nlc3NSZXF1ZXN0ID0gKCkgPT4ge1xyXG4gICAgdHJ5IHtcclxuICAgICAgdGhpcy5fcHJlZml4Q2hpbGQgPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlWydwcmVmaXhDaGlsZCddICE9IG51bGwgPyB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlWydwcmVmaXhDaGlsZCddIDogJyc7XHJcbiAgICAgIGNvbnN0IGNvbmZpZ0RhdGEgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlO1xyXG4gICAgICBjb25zdCBuZXdEYXRlVGltZSA9IG5ldyBEYXRlKCkuZ2V0VGltZSgpIC8gMTAwMDtcclxuICAgICAgY29uc3QgbmV3VGltZSA9IE1hdGgudHJ1bmMobmV3RGF0ZVRpbWUpO1xyXG4gICAgICBjb25zdCBjdXJyZW50QWNjZXNzVG9rZW4gPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldChgJHt0aGlzLl9wcmVmaXhDaGlsZH1zZXNzaW9uYCkgYXMgc3RyaW5nO1xyXG4gICAgICBjb25zdCBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdpc0NvZ25pdG9BdXRoZW50aWNhdGlvbicpO1xyXG4gICAgICBsZXQgaW5qZWN0b3IgPSB0aGlzLmluamVjdG9yO1xyXG4gICAgICBpZiAoY3VycmVudEFjY2Vzc1Rva2VuICE9IG51bGwgJiYgaXNDb2duaXRvQXV0aGVudGljYXRpb24gIT0gbnVsbCAmJiBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiA9PSBcInRydWVcIikge1xyXG4gICAgICAgIGNvbnN0IHNwbGl0VG9rZW4gPSBjdXJyZW50QWNjZXNzVG9rZW4uc3BsaXQoJy4nKTtcclxuICAgICAgICBjb25zdCBkZWNvZGVUb2tlbiA9IGF0b2Ioc3BsaXRUb2tlblsxXSk7XHJcbiAgICAgICAgY29uc3QgdG9rZW5PYmogPSBKU09OLnBhcnNlKGRlY29kZVRva2VuKTtcclxuICAgICAgICBjb25zdCBuZXdUaW1lTWluID0gKChuZXdUaW1lKSArICg1ICogNjApKTtcclxuICAgICAgICBsZXQgcmVmcmVzaGVkQWNjZXNzVG9rZW47XHJcbiAgICAgICAgbGV0IHJlZnJlc2hlZElkVG9rZW47XHJcbiAgICAgICAgaWYgKG5ld1RpbWVNaW4gPiB0b2tlbk9iai5leHAgJiYgISh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgncmVmcmVzaHRva2Vuc3RhdHVzJykpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgncmVmcmVzaHRva2Vuc3RhdHVzJywgdHJ1ZSk7XHJcbiAgICAgICAgICBjb25zdCB1c2VycG9vbGRhdGE6IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5JQ29nbml0b1VzZXJQb29sRGF0YSA9IHtcclxuICAgICAgICAgICAgVXNlclBvb2xJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tVXNlclBvb2xJZCcpLFxyXG4gICAgICAgICAgICBDbGllbnRJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tVXNlclBvb2xDbGllbnRJZCcpXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IHVzZXJQb29sID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlclBvb2wodXNlcnBvb2xkYXRhKTtcclxuICAgICAgICAgIGNvbnN0IHVzZXJEYXRhID0ge1xyXG4gICAgICAgICAgICBVc2VybmFtZTogdG9rZW5PYmoudXNlcm5hbWUsXHJcbiAgICAgICAgICAgIFBvb2w6IHVzZXJQb29sXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IElkVG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9JZFRva2VuKHsgSWRUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpIH0pO1xyXG4gICAgICAgICAgY29uc3QgQWNjZXNzVG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9BY2Nlc3NUb2tlbihcclxuICAgICAgICAgICAgeyBBY2Nlc3NUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nKSB9KTtcclxuICAgICAgICAgIGNvbnN0IHRva2VuRGF0YSA9IHsgSWRUb2tlbiwgQWNjZXNzVG9rZW4gfTtcclxuICAgICAgICAgIGNvbnN0IHNlc3Npb24gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9Vc2VyU2Vzc2lvbih0b2tlbkRhdGEpO1xyXG5cclxuICAgICAgICAgIGNvbnN0IHNlc3Npb25EYXRhID0ge1xyXG4gICAgICAgICAgICBJZFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1pZFRva2VuJyksXHJcbiAgICAgICAgICAgIEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpLFxyXG4gICAgICAgICAgICBSZWZyZXNoVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLXJlZnJlc2hUb2tlbicpXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IGNvZ25pdG9Vc2VyID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlcih1c2VyRGF0YSk7XHJcbiAgICAgICAgICAvLyBjb2duaXRvVXNlci5zZXRTaWduSW5Vc2VyU2Vzc2lvbiA9IHNlc3Npb25EYXRhO1xyXG4gICAgICAgICAgLy8gY29nbml0b1VzZXIuc2V0U2lnbkluVXNlclNlc3Npb24gPSBzZXNzaW9uRGF0YTtcclxuICAgICAgICAgIChjb2duaXRvVXNlciBhcyBhbnkpLnNpZ25JblVzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuXHJcbiAgICAgICAgICBjb25zdCByZWZyZXNoX3Rva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvUmVmcmVzaFRva2VuKHtcclxuICAgICAgICAgICAgUmVmcmVzaFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgICBsZXQgdm0gPSB0aGlzO1xyXG4gICAgICAgICAgLy9jb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCAocmVmRXJyLCBzZXNzaW9uKSA9PiB7XHJcbiAgICAgICAgICBjb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCBmdW5jdGlvbiAocmVmRXJyLCBzZXNzaW9uKSB7XHJcbiAgICAgICAgICAgIGlmIChyZWZFcnIpIHtcclxuICAgICAgICAgICAgICB0aHJvdyByZWZFcnI7XHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgY29uc3QgY29nbml0b1VzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRJZFRva2VuID0gY29nbml0b1VzZXJTZXNzaW9uLmdldElkVG9rZW4oKS5qd3RUb2tlbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRBY2Nlc3NUb2tlbiA9IGNvZ25pdG9Vc2VyU2Vzc2lvbi5nZXRBY2Nlc3NUb2tlbigpLmp3dFRva2VuO1xyXG5cclxuICAgICAgICAgICAgICBjb25zdCBjb25maWcgPSB7XHJcbiAgICAgICAgICAgICAgICBoZWFkZXJzOiB7XHJcbiAgICAgICAgICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICAgICAgICAgICdBdXRob3JpemF0aW9uJzogJ2JlYXJlciAnICsgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KGAke3RoaXMuX3ByZWZpeENoaWxkfXNlc3Npb25gKSxcclxuICAgICAgICAgICAgICAgICAgJ2NsaWVudElkJzogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjbGllbnRJZCcpLFxyXG4gICAgICAgICAgICAgICAgICAnSXNGcm9tVVgnOiB0cnVlLFxyXG4gICAgICAgICAgICAgICAgICAnVmlld0lkJzogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjdXJyZW50Vmlld0lkJylcclxuICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgICAgICB2bS5odHRwLnBvc3QoXHJcbiAgICAgICAgICAgICAgICBjb25maWdEYXRhLlNFUlZFUi5STUFTRVJWRVIgKyAnL3JlZnJlc2hjb2duaXRvdG9rZW4nLFxyXG4gICAgICAgICAgICAgICAge1xyXG4gICAgICAgICAgICAgICAgICBjdXJyZW50UmVmcmVzaFRva2VuOlxyXG4gICAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKSxcclxuICAgICAgICAgICAgICAgICAgbmV3QWNjZXNzVG9rZW46IHJlZnJlc2hlZEFjY2Vzc1Rva2VuLFxyXG4gICAgICAgICAgICAgICAgICBvbGRBY2Nlc3NUb2tlbjogdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWFjY2Vzc3Rva2VuJylcclxuICAgICAgICAgICAgICAgIH0sIHtcclxuICAgICAgICAgICAgICAgICAgaGVhZGVyczoge1xyXG4gICAgICAgICAgICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICAgICAgICAgICAgJ0F1dGhvcml6YXRpb24nOiAnYmVhcmVyICcgKyB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoYCR7dGhpcy5fcHJlZml4Q2hpbGR9c2Vzc2lvbmApLFxyXG4gICAgICAgICAgICAgICAgICAgICdjbGllbnRJZCc6IHZtLlxyXG4gICAgICAgICAgICAgICAgICAgIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY2xpZW50SWQnKSxcclxuICAgICAgICAgICAgICAgICAgICAnSXNGcm9tVVgnOiAndHJ1ZScsXHJcbiAgICAgICAgICAgICAgICAgICAgJ1ZpZXdJZCc6IHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY3VycmVudFZpZXdJZCcpXHJcbiAgICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICAgIH0pLnN1YnNjcmliZVxyXG4gICAgICAgICAgICAgICAgKGZ1bmN0aW9uIChyZXNwb25zZSkge1xyXG4gICAgICAgICAgICAgICAgICB2bS5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3Nlc3Npb24nLCByZWZyZXNoZWRBY2Nlc3NUb2tlbik7XHJcbiAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnY29nbml0by1pZFRva2VuJywgcmVmcmVzaGVkSWRUb2tlbik7XHJcbiAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnY29nbml0by1hY2Nlc3N0b2tlbicsIHJlZnJlc2hlZEFjY2Vzc1Rva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdm0uX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnLCBmYWxzZSk7XHJcbiAgICAgICAgICAgICAgICAgIHZtLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnQ29nbml0by1SZWZyZXNoQWN0aXZpdHknLCBuZXcgRGF0ZSgpKTtcclxuICAgICAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICBjb25zb2xlLmxvZygnaXNDb2duaXRvQXV0aGVudGljYXRpb24nLCBleCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxufVxyXG5mdW5jdGlvbiBTZXRDb29raWUoY29va2llTmFtZSwgY29va2llVmFsdWUsIG5EYXlzKSB7XHJcbiAgdmFyIHRvZGF5ID0gbmV3IERhdGUoKTtcclxuICB2YXIgZXhwaXJlID0gbmV3IERhdGUoKTtcclxuICBpZiAobkRheXMgPT0gbnVsbCB8fCBuRGF5cyA9PSAwKSBuRGF5cyA9IDE7XHJcblxyXG4gIGV4cGlyZS5zZXRUaW1lKHRvZGF5LmdldFRpbWUoKSArIDM2MDAwMDAgKiAyNCAqIG5EYXlzKTtcclxuICBkb2N1bWVudC5jb29raWUgPSBjb29raWVOYW1lICsgXCI9XCIgKyBlc2NhcGUoY29va2llVmFsdWUpXHJcbiAgICArIFwiO3BhdGg9LztleHBpcmVzPVwiICsgZXhwaXJlWyd0b0dNVFN0cmluZyddKCk7XHJcbn1cclxuXHJcblxyXG4iXX0=