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
                        cognitoUser.setSignInUserSession((/** @type {?} */ (sessionData)));
                        // cognitoUser.setSignInUserSession = sessionData;
                        ((/** @type {?} */ (cognitoUser))).signInUserSession = session;
                        /** @type {?} */
                        var refresh_token = new AmazonCognitoIdentity.CognitoRefreshToken({
                            RefreshToken: _this._localStorageService.get('cognito-refreshToken')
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
                                var cognitoUserSession = session;
                                refreshedIdToken_1 = cognitoUserSession.getIdToken().jwtToken;
                                refreshedAccessToken_1 = cognitoUserSession.getAccessToken().jwtToken;
                                /** @type {?} */
                                var config = {
                                    headers: {
                                        'Content-Type': 'application/json',
                                        'Authorization': 'bearer ' + this._localStorageService.get('session'),
                                        'clientId': this._localStorageService.get('clientId'),
                                        'IsFromUX': true,
                                        'ViewId': this._localStorageService.get('currentViewId')
                                    }
                                };
                                this.http.post(configData_1.SERVER.RMASERVER + '/riskmasterapi/refreshcognitotoken', { currentRefreshToken: this._localStorageService.get('cognito-refreshToken'), newAccessToken: refreshedAccessToken_1, oldAccessToken: this._localStorageService.get('cognito-accesstoken') }, config)
                                    .then((/**
                                 * @param {?} response
                                 * @return {?}
                                 */
                                function (response) {
                                    this._localStorageService.set('session', refreshedAccessToken_1);
                                    this._localStorageService.set('cognito-idToken', refreshedIdToken_1);
                                    this._localStorageService.set('cognito-accesstoken', refreshedAccessToken_1);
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
        /** @type {?} */
        var header = new HttpHeaders();
        /** @type {?} */
        var headerJson = {
            'Content-Type': 'application/json',
            Accept: 'application/json',
            Authorization: (/** @type {?} */ ('bearer ' + this._localStorageService.get('session'))),
            clientId: (/** @type {?} */ (this._localStorageService.get('clientId')))
        };
        /** @type {?} */
        var headersConfig = new HttpHeaders(headerJson);
        request = request.clone({
            headers: headersConfig
        });
        return next.handle(request).pipe(tap((/**
         * @param {?} ev
         * @return {?}
         */
        function (ev) {
            if (ev.type !== 0 && !request.url.endsWith('.json')) {
                _this._loaderService.hide();
                if (ev.type === 4 && ev['body'] !== undefined && ev['body'].errors !== undefined && ev['body'].errors !== null) {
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
                    ///const header: string = error.status + ': ' + error.statusText;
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
                    _this.router.navigate(['/forbidden'], { queryParams: { status: error.status } });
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaW50ZXJjZXB0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3BGLE9BQU8sRUFBRSxVQUFVLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JELE9BQU8sRUFDWSxXQUFXLEVBQUUsWUFBWSxFQUFFLGlCQUFpQixFQUN4QixVQUFVLEVBQ2hELE1BQU0sc0JBQXNCLENBQUM7QUFFOUIsT0FBTyxFQUFlLEdBQUcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQzlELE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUM1RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDMUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG9CQUFvQixDQUFDO0FBQ25ELE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUN6QyxPQUFPLEtBQUsscUJBQXFCLE1BQU0sNEJBQTRCLENBQUM7Ozs7Ozs7QUFFcEU7SUFPRSw0QkFDVSxJQUFnQixFQUNoQixRQUFrQixFQUNsQixvQkFBeUMsRUFDekMsTUFBaUMsRUFDakMsYUFBNEIsRUFDNUIsTUFBYztRQU54QixpQkFVQztRQVRTLFNBQUksR0FBSixJQUFJLENBQVk7UUFDaEIsYUFBUSxHQUFSLFFBQVEsQ0FBVTtRQUNsQix5QkFBb0IsR0FBcEIsb0JBQW9CLENBQXFCO1FBQ3pDLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBQ2pDLGtCQUFhLEdBQWIsYUFBYSxDQUFlO1FBQzVCLFdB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Q29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUsIEluamVjdG9yIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7XHJcbiAgSHR0cEludGVyY2VwdG9yLCBIdHRwSGVhZGVycywgSHR0cFJlc3BvbnNlLCBIdHRwRXJyb3JSZXNwb25zZSxcclxuICBIdHRwUmVxdWVzdCwgSHR0cEhhbmRsZXIsIEh0dHBFdmVudCwgSHR0cENsaWVudFxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBtYXAsIGZpbHRlciwgdGFwIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBMb2NhbFN0b3JhZ2VTZXJ2aWNlIH0gZnJvbSAnYW5ndWxhci0yLWxvY2FsLXN0b3JhZ2UnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4uL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTG9hZGVyU2VydmljZSB9IGZyb20gJy4uL3NwaW5uZXIvbG9hZGVyLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb29raWVTZXJ2aWNlIH0gZnJvbSAnbmd4LWNvb2tpZS1zZXJ2aWNlJztcclxuaW1wb3J0IHsgUm91dGVyIH0gZnJvbSAnQGFuZ3VsYXIvcm91dGVyJztcclxuaW1wb3J0ICogYXMgQW1hem9uQ29nbml0b0lkZW50aXR5IGZyb20gJ2FtYXpvbi1jb2duaXRvLWlkZW50aXR5LWpzJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIEludGVyY2VwdG9yU2VydmljZSBpbXBsZW1lbnRzIEh0dHBJbnRlcmNlcHRvciB7XHJcbiAgcHJpdmF0ZSBfbG9jYWxzdG9yYWdlO1xyXG4gIHByaXZhdGUgX2xvZ1NlcnZpY2U7XHJcbiAgcHJpdmF0ZSBfbG9hZGVyU2VydmljZTtcclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgaHR0cDogSHR0cENsaWVudCxcclxuICAgIHByaXZhdGUgaW5qZWN0b3I6IEluamVjdG9yLFxyXG4gICAgcHJpdmF0ZSBfbG9jYWxTdG9yYWdlU2VydmljZTogTG9jYWxTdG9yYWdlU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb29raWVTZXJ2aWNlOiBDb29raWVTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSByb3V0ZXI6IFJvdXRlclxyXG4gICkge1xyXG4gICAgdGhpcy5fbG9hZGVyU2VydmljZSA9IHRoaXMuaW5qZWN0b3IuZ2V0KExvYWRlclNlcnZpY2UpO1xyXG4gICAgdGhpcy5fbG9nU2VydmljZSA9IHRoaXMuaW5qZWN0b3IuZ2V0KE1lc3NhZ2VTZXJ2aWNlKTtcclxuICB9XHJcbiAgaW50ZXJjZXB0KHJlcXVlc3Q6IEh0dHBSZXF1ZXN0PGFueT4sIG5leHQ6IEh0dHBIYW5kbGVyKTogT2JzZXJ2YWJsZTxIdHRwRXZlbnQ8YW55Pj4ge1xyXG4gICAgaWYgKCFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLnNob3coKTtcclxuICAgICAgdGhpcy5wcm9jZXNzUmVxdWVzdCgpO1xyXG4gICAgfVxyXG5cclxuICAgIGNvbnN0IGhlYWRlciA9IG5ldyBIdHRwSGVhZGVycygpO1xyXG4gICAgY29uc3QgaGVhZGVySnNvbiA9IHtcclxuICAgICAgJ0NvbnRlbnQtVHlwZSc6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgQWNjZXB0OiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgIEF1dGhvcml6YXRpb246ICdiZWFyZXIgJyArIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgYXMgc3RyaW5nLFxyXG4gICAgICBjbGllbnRJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NsaWVudElkJykgYXMgc3RyaW5nXHJcbiAgICB9O1xyXG4gICAgY29uc3QgaGVhZGVyc0NvbmZpZyA9IG5ldyBIdHRwSGVhZGVycyhoZWFkZXJKc29uKTtcclxuXHJcbiAgICByZXF1ZXN0ID0gcmVxdWVzdC5jbG9uZSh7XHJcbiAgICAgIGhlYWRlcnM6IGhlYWRlcnNDb25maWdcclxuICAgIH0pO1xyXG5cclxuICAgIHJldHVybiBuZXh0LmhhbmRsZShyZXF1ZXN0KS5waXBlKFxyXG4gICAgICB0YXAoZXYgPT4ge1xyXG4gICAgICAgIGlmIChldi50eXBlICE9PSAwICYmICFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5oaWRlKCk7XHJcbiAgICAgICAgICBpZiAoZXYudHlwZSA9PT0gNCAmJiBldlsnYm9keSddICE9PSB1bmRlZmluZWQgJiYgZXZbJ2JvZHknXS5lcnJvcnMgIT09IHVuZGVmaW5lZCAmJiBldlsnYm9keSddLmVycm9ycyAhPT0gbnVsbCkge1xyXG4gICAgICAgICAgICBldlsnYm9keSddLmVycm9ycy5mb3JFYWNoKGVyciA9PiB7XHJcbiAgICAgICAgICAgICAgaWYgKGVyci50eXBlID09PSAyKSB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGVyci5tZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9IGVsc2UgaWYgKGV2LnR5cGUgPT09IDIgJiYgIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGV2KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKCFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdHJ5IHtcclxuICAgICAgICAgICAgY29uc3Qgc2Vzc2lvblRpbWVEYXRhID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ1RpbWVPdXRTZXR0aW5ncycpO1xyXG4gICAgICAgICAgICBjb25zdCB0aW1lb3V0ID0gKHNlc3Npb25UaW1lRGF0YSAhPT0gdW5kZWZpbmVkICYmIHNlc3Npb25UaW1lRGF0YSAhPSBudWxsKSA/IHNlc3Npb25UaW1lRGF0YVswXSA6XHJcbiAgICAgICAgICAgICAgdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5USU1FT1VUO1xyXG4gICAgICAgICAgICBjb25zdCBjb29raWVXYXJuaW5nTWVzc2FnZSA9IHRoaXMuY29va2llU2VydmljZS5nZXQoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJyk7XHJcbiAgICAgICAgICAgIGlmIChjb29raWVXYXJuaW5nTWVzc2FnZSAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgICAgICAgICAgaWYgKHBhcnNlSW50KGNvb2tpZVdhcm5pbmdNZXNzYWdlKSA8IHRpbWVvdXQgLyAyKSB7XHJcbiAgICAgICAgICAgICAgICBTZXRDb29raWUoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJywgdGltZW91dCAtIDEsIDEpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5odHRwLnBvc3QodGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TRVJWRVIuUk1VSVNFUlZFUiArICcvUk1YUG9ydGFsL0FzeW5jcmhvbm91c0NhbGxCYWNrLmFzcHgvUmVuZXdBdXRoVGlja2V0RnJvbVVYJywgeyBtZXNzYWdlOiAnUmVuZXcgQXV0aCBUaWNrZXQnIH0pO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGlmIChldiBpbnN0YW5jZW9mIEh0dHBSZXNwb25zZSkge1xyXG4gICAgICAgIH1cclxuICAgICAgfSwgZXJyb3IgPT4ge1xyXG4gICAgICAgIGlmIChlcnJvciBpbnN0YW5jZW9mIEh0dHBFcnJvclJlc3BvbnNlKSB7XHJcbiAgICAgICAgICBpZiAoZXJyb3IudXJsLmluZGV4T2YoJ2NvbmZpZy5qc29uJykgPCAwKSB7XHJcbiAgICAgICAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc2hhZG93ZWQtdmFyaWFibGVcclxuICAgICAgICAgICAgLy8vY29uc3QgaGVhZGVyOiBzdHJpbmcgPSBlcnJvci5zdGF0dXMgKyAnOiAnICsgZXJyb3Iuc3RhdHVzVGV4dDtcclxuICAgICAgICAgICAgdHJ5IHtcclxuICAgICAgICAgICAgICBpZiAoZXJyb3IuZXJyb3IgIT0gbnVsbCAmJiAhZXJyb3IuZXJyb3IuaGFzT3duUHJvcGVydHkoJ21lc3NhZ2UnKSkge1xyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgY29uc3QgbWVzc2FnZSA9IGVycm9yLmVycm9yLk1lc3NhZ2UgPT09IHVuZGVmaW5lZCA/IGVycm9yLmVycm9yIDogZXJyb3IuZXJyb3IuTWVzc2FnZTtcclxuICAgICAgICAgICAgICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgICAgICAgICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihtZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgZWxzZSB7XHJcbiAgICAgICAgICAgICAgICAgICAgICAgICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLmhpZGUoKTtcclxuICAgICAgICAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgY2F0Y2ggKGV4KSB7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChlcnJvci5zdGF0dXMgPT09IDQwMSkge1xyXG4gICAgICAgICAgICB0aGlzLnJvdXRlci5uYXZpZ2F0ZVxyXG4gICAgICAgICAgICAgIChbJy9sb2dvdXQnXSwgeyBxdWVyeVBhcmFtczogeyBzdGF0dXM6IGVycm9yLnN0YXR1cyB9IH0pO1xyXG4gICAgICAgICAgfSBlbHNlIGlmIChlcnJvci5zdGF0dXMgPT09IDQwMykge1xyXG4gICAgICAgICAgICB0aGlzLnJvdXRlci5uYXZpZ2F0ZVxyXG4gICAgICAgICAgICAgIChbJy9mb3JiaWRkZW4nXSwgeyBxdWVyeVBhcmFtczogeyBzdGF0dXM6IGVycm9yLnN0YXR1cyB9IH0pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuICAgICAgfSlcclxuICAgICk7XHJcbiAgfVxyXG5cclxuICBwcm9jZXNzUmVxdWVzdCA9ICgpID0+IHtcclxuICAgIHRyeSB7XHJcbiAgICAgIGNvbnN0IGNvbmZpZ0RhdGEgPSB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlO1xyXG4gICAgICBjb25zdCBuZXdEYXRlVGltZSA9IG5ldyBEYXRlKCkuZ2V0VGltZSgpIC8gMTAwMDtcclxuICAgICAgY29uc3QgbmV3VGltZSA9IE1hdGgudHJ1bmMobmV3RGF0ZVRpbWUpO1xyXG4gICAgICBjb25zdCBjdXJyZW50QWNjZXNzVG9rZW4gPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpIGFzIHN0cmluZztcclxuICAgICAgY29uc3QgaXNDb2duaXRvQXV0aGVudGljYXRpb24gPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnaXNDb2duaXRvQXV0aGVudGljYXRpb24nKTtcclxuICAgICAgaWYgKGN1cnJlbnRBY2Nlc3NUb2tlbiAhPSBudWxsICYmIGlzQ29nbml0b0F1dGhlbnRpY2F0aW9uICE9IG51bGwgJiYgaXNDb2duaXRvQXV0aGVudGljYXRpb24gPT0gXCJ0cnVlXCIpIHtcclxuICAgICAgICBjb25zdCBzcGxpdFRva2VuID0gY3VycmVudEFjY2Vzc1Rva2VuLnNwbGl0KCcuJyk7XHJcbiAgICAgICAgY29uc3QgZGVjb2RlVG9rZW4gPSBhdG9iKHNwbGl0VG9rZW5bMV0pO1xyXG4gICAgICAgIGNvbnN0IHRva2VuT2JqID0gSlNPTi5wYXJzZShkZWNvZGVUb2tlbik7XHJcbiAgICAgICAgY29uc3QgbmV3VGltZU1pbiA9ICgobmV3VGltZSkgKyAoNSAqIDYwKSk7XHJcbiAgICAgICAgbGV0IHJlZnJlc2hlZEFjY2Vzc1Rva2VuO1xyXG4gICAgICAgIGxldCByZWZyZXNoZWRJZFRva2VuO1xyXG4gICAgICAgIGlmIChuZXdUaW1lTWluID4gdG9rZW5PYmouZXhwICYmICEodGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3JlZnJlc2h0b2tlbnN0YXR1cycpKSkge1xyXG4gICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3JlZnJlc2h0b2tlbnN0YXR1cycsIHRydWUpO1xyXG4gICAgICAgICAgY29uc3QgdXNlcnBvb2xkYXRhOiBBbWF6b25Db2duaXRvSWRlbnRpdHkuSUNvZ25pdG9Vc2VyUG9vbERhdGEgPSB7XHJcbiAgICAgICAgICAgIFVzZXJQb29sSWQ6IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLVVzZXJQb29sSWQnKSxcclxuICAgICAgICAgICAgQ2xpZW50SWQ6IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLVVzZXJQb29sQ2xpZW50SWQnKVxyXG4gICAgICAgICAgfTtcclxuXHJcbiAgICAgICAgICBjb25zdCB1c2VyUG9vbCA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1VzZXJQb29sKHVzZXJwb29sZGF0YSk7XHJcbiAgICAgICAgICBjb25zdCB1c2VyRGF0YSA9IHtcclxuICAgICAgICAgICAgVXNlcm5hbWU6IHRva2VuT2JqLnVzZXJuYW1lLFxyXG4gICAgICAgICAgICBQb29sOiB1c2VyUG9vbFxyXG4gICAgICAgICAgfTtcclxuXHJcbiAgICAgICAgICBjb25zdCBJZFRva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvSWRUb2tlbih7IElkVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWlkVG9rZW4nKSB9KTtcclxuICAgICAgICAgIGNvbnN0IEFjY2Vzc1Rva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvQWNjZXNzVG9rZW4oXHJcbiAgICAgICAgICAgIHsgQWNjZXNzVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWFjY2Vzc3Rva2VuJykgfSk7XHJcbiAgICAgICAgICBjb25zdCB0b2tlbkRhdGEgPSB7IElkVG9rZW4sIEFjY2Vzc1Rva2VuIH07XHJcbiAgICAgICAgICBjb25zdCBzZXNzaW9uID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlclNlc3Npb24odG9rZW5EYXRhKTtcclxuXHJcbiAgICAgICAgICBjb25zdCBzZXNzaW9uRGF0YSA9IHtcclxuICAgICAgICAgICAgSWRUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpLFxyXG4gICAgICAgICAgICBBY2Nlc3NUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nKSxcclxuICAgICAgICAgICAgUmVmcmVzaFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKVxyXG4gICAgICAgICAgfTtcclxuXHJcbiAgICAgICAgICBjb25zdCBjb2duaXRvVXNlciA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1VzZXIodXNlckRhdGEpO1xyXG4gICAgICAgICAgY29nbml0b1VzZXIuc2V0U2lnbkluVXNlclNlc3Npb24oc2Vzc2lvbkRhdGEgYXMgYW55KTtcclxuICAgICAgICAgIC8vIGNvZ25pdG9Vc2VyLnNldFNpZ25JblVzZXJTZXNzaW9uID0gc2Vzc2lvbkRhdGE7XHJcbiAgICAgICAgICAoY29nbml0b1VzZXIgYXMgYW55KS5zaWduSW5Vc2VyU2Vzc2lvbiA9IHNlc3Npb247XHJcblxyXG4gICAgICAgICAgY29uc3QgcmVmcmVzaF90b2tlbiA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1JlZnJlc2hUb2tlbih7XHJcbiAgICAgICAgICAgIFJlZnJlc2hUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tcmVmcmVzaFRva2VuJylcclxuICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgLy9jb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCAocmVmRXJyLCBzZXNzaW9uKSA9PiB7XHJcbiAgICAgICAgICBjb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCBmdW5jdGlvbiAocmVmRXJyLCBzZXNzaW9uKSB7XHJcbiAgICAgICAgICAgIGlmIChyZWZFcnIpIHtcclxuICAgICAgICAgICAgICB0aHJvdyByZWZFcnI7XHJcbiAgICAgICAgICAgIH0gZWxzZSB7XHJcbiAgICAgICAgICAgICAgY29uc3QgY29nbml0b1VzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRJZFRva2VuID0gY29nbml0b1VzZXJTZXNzaW9uLmdldElkVG9rZW4oKS5qd3RUb2tlbjtcclxuICAgICAgICAgICAgICByZWZyZXNoZWRBY2Nlc3NUb2tlbiA9IGNvZ25pdG9Vc2VyU2Vzc2lvbi5nZXRBY2Nlc3NUb2tlbigpLmp3dFRva2VuO1xyXG5cclxuICAgICAgICAgICAgICBjb25zdCBjb25maWcgPSB7XHJcbiAgICAgICAgICAgICAgICBoZWFkZXJzOiB7XHJcbiAgICAgICAgICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICAgICAgICAgICdBdXRob3JpemF0aW9uJzogJ2JlYXJlciAnICsgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSxcclxuICAgICAgICAgICAgICAgICAgJ2NsaWVudElkJzogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NsaWVudElkJyksXHJcbiAgICAgICAgICAgICAgICAgICdJc0Zyb21VWCc6IHRydWUsXHJcbiAgICAgICAgICAgICAgICAgICdWaWV3SWQnOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY3VycmVudFZpZXdJZCcpXHJcbiAgICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIHRoaXMuaHR0cC5wb3N0KGNvbmZpZ0RhdGEuU0VSVkVSLlJNQVNFUlZFUiArICcvcmlza21hc3RlcmFwaS9yZWZyZXNoY29nbml0b3Rva2VuJywgeyBjdXJyZW50UmVmcmVzaFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKSwgbmV3QWNjZXNzVG9rZW46IHJlZnJlc2hlZEFjY2Vzc1Rva2VuLCBvbGRBY2Nlc3NUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nKSB9LCBjb25maWcpXHJcbiAgICAgICAgICAgICAgICAudGhlbihmdW5jdGlvbiAocmVzcG9uc2UpIHtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3Nlc3Npb24nLCByZWZyZXNoZWRBY2Nlc3NUb2tlbik7XHJcbiAgICAgICAgICAgICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdjb2duaXRvLWlkVG9rZW4nLCByZWZyZXNoZWRJZFRva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nLCByZWZyZXNoZWRBY2Nlc3NUb2tlbik7XHJcbiAgICAgICAgICAgICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnLCBmYWxzZSk7XHJcbiAgICAgICAgICAgICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdDb2duaXRvLVJlZnJlc2hBY3Rpdml0eScsIG5ldyBEYXRlKCkpO1xyXG5cclxuICAgICAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9KTtcclxuXHJcbiAgICAgICAgfVxyXG4gICAgICB9XHJcbiAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICBjb25zb2xlLmxvZygnaXNDb2duaXRvQXV0aGVudGljYXRpb24nLCBleCk7XHJcbiAgICB9XHJcbiAgfVxyXG5cclxufVxyXG5mdW5jdGlvbiBTZXRDb29raWUoY29va2llTmFtZSwgY29va2llVmFsdWUsIG5EYXlzKSB7XHJcbiAgdmFyIHRvZGF5ID0gbmV3IERhdGUoKTtcclxuICB2YXIgZXhwaXJlID0gbmV3IERhdGUoKTtcclxuICBpZiAobkRheXMgPT0gbnVsbCB8fCBuRGF5cyA9PSAwKSBuRGF5cyA9IDE7XHJcblxyXG4gIGV4cGlyZS5zZXRUaW1lKHRvZGF5LmdldFRpbWUoKSArIDM2MDAwMDAgKiAyNCAqIG5EYXlzKTtcclxuICBkb2N1bWVudC5jb29raWUgPSBjb29raWVOYW1lICsgXCI9XCIgKyBlc2NhcGUoY29va2llVmFsdWUpXHJcbiAgICArIFwiO3BhdGg9LztleHBpcmVzPVwiICsgZXhwaXJlWyd0b0dNVFN0cmluZyddKCk7XHJcbn1cclxuXHJcblxyXG4iXX0=