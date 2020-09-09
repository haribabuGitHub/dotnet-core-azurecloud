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
                                this.http.post(configData_1.SERVER.RMASERVER + '/refreshcognitotoken', { currentRefreshToken: this._localStorageService.get('cognito-refreshToken'), newAccessToken: refreshedAccessToken_1, oldAccessToken: this._localStorageService.get('cognito-accesstoken') }, config)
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2R4Yy1jbGFpbXMtbGliLyIsInNvdXJjZXMiOlsibGliL3NlcnZpY2VzL2h0dHBjb25maWd1cmF0aW9uL2ludGVyY2VwdG9yLnNlcnZpY2UudHMiXSwibmFtZXMiOltdLCJtYXBwaW5ncyI6Ijs7Ozs7QUFBQSxPQUFPLEVBQUUseUJBQXlCLEVBQUUsTUFBTSx5Q0FBeUMsQ0FBQztBQUNwRixPQUFPLEVBQUUsVUFBVSxFQUFFLFFBQVEsRUFBRSxNQUFNLGVBQWUsQ0FBQztBQUNyRCxPQUFPLEVBQ1ksV0FBVyxFQUFFLFlBQVksRUFBRSxpQkFBaUIsRUFDeEIsVUFBVSxFQUNoRCxNQUFNLHNCQUFzQixDQUFDO0FBRTlCLE9BQU8sRUFBZSxHQUFHLEVBQUUsTUFBTSxnQkFBZ0IsQ0FBQztBQUNsRCxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSx5QkFBeUIsQ0FBQztBQUM5RCxPQUFPLEVBQUUsY0FBYyxFQUFFLE1BQU0sNEJBQTRCLENBQUM7QUFDNUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLDJCQUEyQixDQUFDO0FBQzFELE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSxvQkFBb0IsQ0FBQztBQUNuRCxPQUFPLEVBQUUsTUFBTSxFQUFFLE1BQU0saUJBQWlCLENBQUM7QUFDekMsT0FBTyxLQUFLLHFCQUFxQixNQUFNLDRCQUE0QixDQUFDOzs7Ozs7O0FBRXBFO0lBT0UsNEJBQ1UsSUFBZ0IsRUFDaEIsUUFBa0IsRUFDbEIsb0JBQXlDLEVBQ3pDLE1BQWlDLEVBQ2pDLGFBQTRCLEVBQzVCLE1BQWM7UUFOeEIsaUJBVUM7UUFUUyxTQUFJLEdBQUosSUFBSSxDQUFZO1FBQ2hCLGFBQVEsR0FBUixRQUFRLENBQVU7UUFDbEIseUJBQW9CLEdBQXBCLG9CQUFvQixDQUFxQjtRQUN6QyxXQUFNLEdBQU4sTUFBTSxDQUEyQjtRQUNqQyxrQkFBYSxHQUFiLGFBQWEsQ0FBZTtRQUM1QixXQUFNLEdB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RyxNQUFNLENBQUMsYUFBYSxDQUFDLEVBQUUsQ0FBQztBQUNuRCxDQUFDIiwic291cmNlc0NvbnRlbnQiOlsiaW1wb3J0IHsgQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSB9IGZyb20gJy4vLi4vc3RhcnR1cC9jb25maWd1cmF0aW9uc2V0dXAuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUsIEluamVjdG9yIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7XHJcbiAgSHR0cEludGVyY2VwdG9yLCBIdHRwSGVhZGVycywgSHR0cFJlc3BvbnNlLCBIdHRwRXJyb3JSZXNwb25zZSxcclxuICBIdHRwUmVxdWVzdCwgSHR0cEhhbmRsZXIsIEh0dHBFdmVudCwgSHR0cENsaWVudFxyXG59IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5pbXBvcnQgeyBtYXAsIGZpbHRlciwgdGFwIH0gZnJvbSAncnhqcy9vcGVyYXRvcnMnO1xyXG5pbXBvcnQgeyBMb2NhbFN0b3JhZ2VTZXJ2aWNlIH0gZnJvbSAnYW5ndWxhci0yLWxvY2FsLXN0b3JhZ2UnO1xyXG5pbXBvcnQgeyBNZXNzYWdlU2VydmljZSB9IGZyb20gJy4uL3RvYXN0ZXIvbWVzc2FnZS5zZXJ2aWNlJztcclxuaW1wb3J0IHsgTG9hZGVyU2VydmljZSB9IGZyb20gJy4uL3NwaW5uZXIvbG9hZGVyLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBDb29raWVTZXJ2aWNlIH0gZnJvbSAnbmd4LWNvb2tpZS1zZXJ2aWNlJztcclxuaW1wb3J0IHsgUm91dGVyIH0gZnJvbSAnQGFuZ3VsYXIvcm91dGVyJztcclxuaW1wb3J0ICogYXMgQW1hem9uQ29nbml0b0lkZW50aXR5IGZyb20gJ2FtYXpvbi1jb2duaXRvLWlkZW50aXR5LWpzJztcclxuXHJcbkBJbmplY3RhYmxlKHtcclxuICBwcm92aWRlZEluOiAncm9vdCdcclxufSlcclxuZXhwb3J0IGNsYXNzIEludGVyY2VwdG9yU2VydmljZSBpbXBsZW1lbnRzIEh0dHBJbnRlcmNlcHRvciB7XHJcbiAgcHJpdmF0ZSBfbG9jYWxzdG9yYWdlO1xyXG4gIHByaXZhdGUgX2xvZ1NlcnZpY2U7XHJcbiAgcHJpdmF0ZSBfbG9hZGVyU2VydmljZTtcclxuICBjb25zdHJ1Y3RvcihcclxuICAgIHByaXZhdGUgaHR0cDogSHR0cENsaWVudCxcclxuICAgIHByaXZhdGUgaW5qZWN0b3I6IEluamVjdG9yLFxyXG4gICAgcHJpdmF0ZSBfbG9jYWxTdG9yYWdlU2VydmljZTogTG9jYWxTdG9yYWdlU2VydmljZSxcclxuICAgIHByaXZhdGUgY29uZmlnOiBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSBjb29raWVTZXJ2aWNlOiBDb29raWVTZXJ2aWNlLFxyXG4gICAgcHJpdmF0ZSByb3V0ZXI6IFJvdXRlclxyXG4gICkge1xyXG4gICAgdGhpcy5fbG9hZGVyU2VydmljZSA9IHRoaXMuaW5qZWN0b3IuZ2V0KExvYWRlclNlcnZpY2UpO1xyXG4gICAgdGhpcy5fbG9nU2VydmljZSA9IHRoaXMuaW5qZWN0b3IuZ2V0KE1lc3NhZ2VTZXJ2aWNlKTtcclxuICB9XHJcbiAgaW50ZXJjZXB0KHJlcXVlc3Q6IEh0dHBSZXF1ZXN0PGFueT4sIG5leHQ6IEh0dHBIYW5kbGVyKTogT2JzZXJ2YWJsZTxIdHRwRXZlbnQ8YW55Pj4ge1xyXG4gICAgaWYgKCFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLnNob3coKTtcclxuICAgICAgdGhpcy5wcm9jZXNzUmVxdWVzdCgpO1xyXG4gICAgfVxyXG5cclxuICAgIGNvbnN0IGhlYWRlciA9IG5ldyBIdHRwSGVhZGVycygpO1xyXG4gICAgY29uc3QgaGVhZGVySnNvbiA9IHtcclxuICAgICAgJ0NvbnRlbnQtVHlwZSc6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgQWNjZXB0OiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgIEF1dGhvcml6YXRpb246ICdiZWFyZXIgJyArIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgYXMgc3RyaW5nLFxyXG4gICAgICBjbGllbnRJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NsaWVudElkJykgYXMgc3RyaW5nXHJcbiAgICB9O1xyXG4gICAgY29uc3QgaGVhZGVyc0NvbmZpZyA9IG5ldyBIdHRwSGVhZGVycyhoZWFkZXJKc29uKTtcclxuXHJcbiAgICByZXF1ZXN0ID0gcmVxdWVzdC5jbG9uZSh7XHJcbiAgICAgIGhlYWRlcnM6IGhlYWRlcnNDb25maWdcclxuICAgIH0pO1xyXG5cclxuICAgIHJldHVybiBuZXh0LmhhbmRsZShyZXF1ZXN0KS5waXBlKFxyXG4gICAgICB0YXAoZXYgPT4ge1xyXG4gICAgICAgIGlmIChldi50eXBlICE9PSAwICYmICFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5oaWRlKCk7XHJcbiAgICAgICAgICBpZiAoZXYudHlwZSA9PT0gNCAmJiBldlsnYm9keSddICE9PSB1bmRlZmluZWQgJiYgZXZbJ2JvZHknXSAhPT0gbnVsbFxyXG4gICAgICAgICAgICAmJiBldlsnYm9keSddLmVycm9ycyAhPT0gdW5kZWZpbmVkICYmIGV2Wydib2R5J10uZXJyb3JzICE9PSBudWxsKSB7XHJcbiAgICAgICAgICAgIGV2Wydib2R5J10uZXJyb3JzLmZvckVhY2goZXJyID0+IHtcclxuICAgICAgICAgICAgICBpZiAoZXJyLnR5cGUgPT09IDIpIHtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvZ1NlcnZpY2UuRXJyb3IoZXJyLm1lc3NhZ2UsICcnKTtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH0pO1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH0gZWxzZSBpZiAoZXYudHlwZSA9PT0gMiAmJiAhcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRoaXMuX2xvZ1NlcnZpY2UuRXJyb3IoZXYpO1xyXG4gICAgICAgIH1cclxuICAgICAgICBpZiAoIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0cnkge1xyXG4gICAgICAgICAgICBjb25zdCBzZXNzaW9uVGltZURhdGEgPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnVGltZU91dFNldHRpbmdzJyk7XHJcbiAgICAgICAgICAgIGNvbnN0IHRpbWVvdXQgPSAoc2Vzc2lvblRpbWVEYXRhICE9PSB1bmRlZmluZWQgJiYgc2Vzc2lvblRpbWVEYXRhICE9IG51bGwpID8gc2Vzc2lvblRpbWVEYXRhWzBdIDpcclxuICAgICAgICAgICAgICB0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlRJTUVPVVQ7XHJcbiAgICAgICAgICAgIGNvbnN0IGNvb2tpZVdhcm5pbmdNZXNzYWdlID0gdGhpcy5jb29raWVTZXJ2aWNlLmdldCgnY29va2llV2FybmluZ01lc3NhZ2UnKTtcclxuICAgICAgICAgICAgaWYgKGNvb2tpZVdhcm5pbmdNZXNzYWdlICE9PSB1bmRlZmluZWQpIHtcclxuICAgICAgICAgICAgICBpZiAocGFyc2VJbnQoY29va2llV2FybmluZ01lc3NhZ2UpIDwgdGltZW91dCAvIDIpIHtcclxuICAgICAgICAgICAgICAgIFNldENvb2tpZSgnY29va2llV2FybmluZ01lc3NhZ2UnLCB0aW1lb3V0IC0gMSwgMSk7XHJcbiAgICAgICAgICAgICAgICB0aGlzLmh0dHAucG9zdCh0aGlzLmNvbmZpZy5jb25maWdzZXJ2aWNlLlNFUlZFUi5STVVJU0VSVkVSICsgJy9STVhQb3J0YWwvQXN5bmNyaG9ub3VzQ2FsbEJhY2suYXNweC9SZW5ld0F1dGhUaWNrZXRGcm9tVVgnLCB7IG1lc3NhZ2U6ICdSZW5ldyBBdXRoIFRpY2tldCcgfSk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICAgICAgfVxyXG4gICAgICAgIH1cclxuXHJcbiAgICAgICAgaWYgKGV2IGluc3RhbmNlb2YgSHR0cFJlc3BvbnNlKSB7XHJcbiAgICAgICAgfVxyXG4gICAgICB9LCBlcnJvciA9PiB7XHJcbiAgICAgICAgaWYgKGVycm9yIGluc3RhbmNlb2YgSHR0cEVycm9yUmVzcG9uc2UpIHtcclxuICAgICAgICAgIGlmIChlcnJvci51cmwuaW5kZXhPZignY29uZmlnLmpzb24nKSA8IDApIHtcclxuICAgICAgICAgICAgLy8gdHNsaW50OmRpc2FibGUtbmV4dC1saW5lOiBuby1zaGFkb3dlZC12YXJpYWJsZVxyXG4gICAgICAgICAgICAvLyBjb25zdCBoZWFkZXI6IHN0cmluZyA9IGVycm9yLnN0YXR1cyArICc6ICcgKyBlcnJvci5zdGF0dXNUZXh0O1xyXG4gICAgICAgICAgICB0cnkge1xyXG4gICAgICAgICAgICAgIGlmIChlcnJvci5lcnJvciAhPSBudWxsICYmICFlcnJvci5lcnJvci5oYXNPd25Qcm9wZXJ0eSgnbWVzc2FnZScpKSB7XHJcbiAgICAgICAgICAgICAgICBjb25zdCBtZXNzYWdlID0gZXJyb3IuZXJyb3IuTWVzc2FnZSA9PT0gdW5kZWZpbmVkID8gZXJyb3IuZXJyb3IgOiBlcnJvci5lcnJvci5NZXNzYWdlO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5oaWRlKCk7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKG1lc3NhZ2UsICcnKTtcclxuICAgICAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5oaWRlKCk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9IGNhdGNoIChleCkge1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoZXJyb3Iuc3RhdHVzID09PSA0MDEpIHtcclxuICAgICAgICAgICAgdGhpcy5yb3V0ZXIubmF2aWdhdGVcclxuICAgICAgICAgICAgICAoWycvbG9nb3V0J10sIHsgcXVlcnlQYXJhbXM6IHsgc3RhdHVzOiBlcnJvci5zdGF0dXMgfSB9KTtcclxuICAgICAgICAgIH0gZWxzZSBpZiAoZXJyb3Iuc3RhdHVzID09PSA0MDMpIHtcclxuICAgICAgICAgICAgdGhpcy5yb3V0ZXIubmF2aWdhdGVcclxuICAgICAgICAgICAgICAoWycvZm9yYmlkZGVuJ10sIHsgcXVlcnlQYXJhbXM6IHsgc3RhdHVzOiBlcnJvci5zdGF0dXMsIG1lc3NhZ2U6IGVycm9yLmVycm9yLk1lc3NhZ2UgfSB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pXHJcbiAgICApO1xyXG4gIH1cclxuXHJcbiAgcHJvY2Vzc1JlcXVlc3QgPSAoKSA9PiB7XHJcbiAgICB0cnkge1xyXG4gICAgICBjb25zdCBjb25maWdEYXRhID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZTtcclxuICAgICAgY29uc3QgbmV3RGF0ZVRpbWUgPSBuZXcgRGF0ZSgpLmdldFRpbWUoKSAvIDEwMDA7XHJcbiAgICAgIGNvbnN0IG5ld1RpbWUgPSBNYXRoLnRydW5jKG5ld0RhdGVUaW1lKTtcclxuICAgICAgY29uc3QgY3VycmVudEFjY2Vzc1Rva2VuID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSBhcyBzdHJpbmc7XHJcbiAgICAgIGNvbnN0IGlzQ29nbml0b0F1dGhlbnRpY2F0aW9uID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2lzQ29nbml0b0F1dGhlbnRpY2F0aW9uJyk7XHJcbiAgICAgIGlmIChjdXJyZW50QWNjZXNzVG9rZW4gIT0gbnVsbCAmJiBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiAhPSBudWxsICYmIGlzQ29nbml0b0F1dGhlbnRpY2F0aW9uID09IFwidHJ1ZVwiKSB7XHJcbiAgICAgICAgY29uc3Qgc3BsaXRUb2tlbiA9IGN1cnJlbnRBY2Nlc3NUb2tlbi5zcGxpdCgnLicpO1xyXG4gICAgICAgIGNvbnN0IGRlY29kZVRva2VuID0gYXRvYihzcGxpdFRva2VuWzFdKTtcclxuICAgICAgICBjb25zdCB0b2tlbk9iaiA9IEpTT04ucGFyc2UoZGVjb2RlVG9rZW4pO1xyXG4gICAgICAgIGNvbnN0IG5ld1RpbWVNaW4gPSAoKG5ld1RpbWUpICsgKDUgKiA2MCkpO1xyXG4gICAgICAgIGxldCByZWZyZXNoZWRBY2Nlc3NUb2tlbjtcclxuICAgICAgICBsZXQgcmVmcmVzaGVkSWRUb2tlbjtcclxuICAgICAgICBpZiAobmV3VGltZU1pbiA+IHRva2VuT2JqLmV4cCAmJiAhKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnKSkpIHtcclxuICAgICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnLCB0cnVlKTtcclxuICAgICAgICAgIGNvbnN0IHVzZXJwb29sZGF0YTogQW1hem9uQ29nbml0b0lkZW50aXR5LklDb2duaXRvVXNlclBvb2xEYXRhID0ge1xyXG4gICAgICAgICAgICBVc2VyUG9vbElkOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1Vc2VyUG9vbElkJyksXHJcbiAgICAgICAgICAgIENsaWVudElkOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1Vc2VyUG9vbENsaWVudElkJylcclxuICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgY29uc3QgdXNlclBvb2wgPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9Vc2VyUG9vbCh1c2VycG9vbGRhdGEpO1xyXG4gICAgICAgICAgY29uc3QgdXNlckRhdGEgPSB7XHJcbiAgICAgICAgICAgIFVzZXJuYW1lOiB0b2tlbk9iai51c2VybmFtZSxcclxuICAgICAgICAgICAgUG9vbDogdXNlclBvb2xcclxuICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgY29uc3QgSWRUb2tlbiA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b0lkVG9rZW4oeyBJZFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1pZFRva2VuJykgfSk7XHJcbiAgICAgICAgICBjb25zdCBBY2Nlc3NUb2tlbiA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b0FjY2Vzc1Rva2VuKFxyXG4gICAgICAgICAgICB7IEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpIH0pO1xyXG4gICAgICAgICAgY29uc3QgdG9rZW5EYXRhID0geyBJZFRva2VuLCBBY2Nlc3NUb2tlbiB9O1xyXG4gICAgICAgICAgY29uc3Qgc2Vzc2lvbiA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1VzZXJTZXNzaW9uKHRva2VuRGF0YSk7XHJcblxyXG4gICAgICAgICAgY29uc3Qgc2Vzc2lvbkRhdGEgPSB7XHJcbiAgICAgICAgICAgIElkVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWlkVG9rZW4nKSxcclxuICAgICAgICAgICAgQWNjZXNzVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWFjY2Vzc3Rva2VuJyksXHJcbiAgICAgICAgICAgIFJlZnJlc2hUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tcmVmcmVzaFRva2VuJylcclxuICAgICAgICAgIH07XHJcblxyXG4gICAgICAgICAgY29uc3QgY29nbml0b1VzZXIgPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9Vc2VyKHVzZXJEYXRhKTtcclxuICAgICAgICAgIGNvZ25pdG9Vc2VyLnNldFNpZ25JblVzZXJTZXNzaW9uKHNlc3Npb25EYXRhIGFzIGFueSk7XHJcbiAgICAgICAgICAvLyBjb2duaXRvVXNlci5zZXRTaWduSW5Vc2VyU2Vzc2lvbiA9IHNlc3Npb25EYXRhO1xyXG4gICAgICAgICAgKGNvZ25pdG9Vc2VyIGFzIGFueSkuc2lnbkluVXNlclNlc3Npb24gPSBzZXNzaW9uO1xyXG5cclxuICAgICAgICAgIGNvbnN0IHJlZnJlc2hfdG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9SZWZyZXNoVG9rZW4oe1xyXG4gICAgICAgICAgICBSZWZyZXNoVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLXJlZnJlc2hUb2tlbicpXHJcbiAgICAgICAgICB9KTtcclxuICAgICAgICAgIC8vY29nbml0b1VzZXIucmVmcmVzaFNlc3Npb24ocmVmcmVzaF90b2tlbiwgKHJlZkVyciwgc2Vzc2lvbikgPT4ge1xyXG4gICAgICAgICAgY29nbml0b1VzZXIucmVmcmVzaFNlc3Npb24ocmVmcmVzaF90b2tlbiwgZnVuY3Rpb24gKHJlZkVyciwgc2Vzc2lvbikge1xyXG4gICAgICAgICAgICBpZiAocmVmRXJyKSB7XHJcbiAgICAgICAgICAgICAgdGhyb3cgcmVmRXJyO1xyXG4gICAgICAgICAgICB9IGVsc2Uge1xyXG4gICAgICAgICAgICAgIGNvbnN0IGNvZ25pdG9Vc2VyU2Vzc2lvbiA9IHNlc3Npb247XHJcbiAgICAgICAgICAgICAgcmVmcmVzaGVkSWRUb2tlbiA9IGNvZ25pdG9Vc2VyU2Vzc2lvbi5nZXRJZFRva2VuKCkuand0VG9rZW47XHJcbiAgICAgICAgICAgICAgcmVmcmVzaGVkQWNjZXNzVG9rZW4gPSBjb2duaXRvVXNlclNlc3Npb24uZ2V0QWNjZXNzVG9rZW4oKS5qd3RUb2tlbjtcclxuXHJcbiAgICAgICAgICAgICAgY29uc3QgY29uZmlnID0ge1xyXG4gICAgICAgICAgICAgICAgaGVhZGVyczoge1xyXG4gICAgICAgICAgICAgICAgICAnQ29udGVudC1UeXBlJzogJ2FwcGxpY2F0aW9uL2pzb24nLFxyXG4gICAgICAgICAgICAgICAgICAnQXV0aG9yaXphdGlvbic6ICdiZWFyZXIgJyArIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJyksXHJcbiAgICAgICAgICAgICAgICAgICdjbGllbnRJZCc6IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjbGllbnRJZCcpLFxyXG4gICAgICAgICAgICAgICAgICAnSXNGcm9tVVgnOiB0cnVlLFxyXG4gICAgICAgICAgICAgICAgICAnVmlld0lkJzogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2N1cnJlbnRWaWV3SWQnKVxyXG4gICAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB0aGlzLmh0dHAucG9zdChjb25maWdEYXRhLlNFUlZFUi5STUFTRVJWRVIgKyAnL3JlZnJlc2hjb2duaXRvdG9rZW4nLCB7IGN1cnJlbnRSZWZyZXNoVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLXJlZnJlc2hUb2tlbicpLCBuZXdBY2Nlc3NUb2tlbjogcmVmcmVzaGVkQWNjZXNzVG9rZW4sIG9sZEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpIH0sIGNvbmZpZylcclxuICAgICAgICAgICAgICAgIC50aGVuKGZ1bmN0aW9uIChyZXNwb25zZSkge1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnc2Vzc2lvbicsIHJlZnJlc2hlZEFjY2Vzc1Rva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ2NvZ25pdG8taWRUb2tlbicsIHJlZnJlc2hlZElkVG9rZW4pO1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnY29nbml0by1hY2Nlc3N0b2tlbicsIHJlZnJlc2hlZEFjY2Vzc1Rva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3JlZnJlc2h0b2tlbnN0YXR1cycsIGZhbHNlKTtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ0NvZ25pdG8tUmVmcmVzaEFjdGl2aXR5JywgbmV3IERhdGUoKSk7XHJcblxyXG4gICAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG5cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0gY2F0Y2ggKGV4KSB7XHJcbiAgICAgIGNvbnNvbGUubG9nKCdpc0NvZ25pdG9BdXRoZW50aWNhdGlvbicsIGV4KTtcclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbmZ1bmN0aW9uIFNldENvb2tpZShjb29raWVOYW1lLCBjb29raWVWYWx1ZSwgbkRheXMpIHtcclxuICB2YXIgdG9kYXkgPSBuZXcgRGF0ZSgpO1xyXG4gIHZhciBleHBpcmUgPSBuZXcgRGF0ZSgpO1xyXG4gIGlmIChuRGF5cyA9PSBudWxsIHx8IG5EYXlzID09IDApIG5EYXlzID0gMTtcclxuXHJcbiAgZXhwaXJlLnNldFRpbWUodG9kYXkuZ2V0VGltZSgpICsgMzYwMDAwMCAqIDI0ICogbkRheXMpO1xyXG4gIGRvY3VtZW50LmNvb2tpZSA9IGNvb2tpZU5hbWUgKyBcIj1cIiArIGVzY2FwZShjb29raWVWYWx1ZSlcclxuICAgICsgXCI7cGF0aD0vO2V4cGlyZXM9XCIgKyBleHBpcmVbJ3RvR01UU3RyaW5nJ10oKTtcclxufVxyXG5cclxuXHJcbiJdfQ==