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
                        if (error.error != null && !error.error.hasOwnProperty('StatusText') && !error.error.hasOwnProperty('message')) {
                            /** @type {?} */
                            var message = error.error.title === undefined ? error.error : error.error.title;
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
                if (error.status === 401 || error.status === 403) {
                    _this.router.navigateByUrl('/logout?status=' + error.status);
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaW50ZXJjZXB0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3BGLE9BQU8sRUFBRSxVQUFVLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JELE9BQU8sRUFDWSxXQUFXLEVBQUUsWUFBWSxFQUFFLGlCQUFpQixFQUN4QixVQUFVLEVBQ2hELE1BQU0sc0JBQXNCLENBQUM7QUFFOUIsT0FBTyxFQUFlLEdBQUcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQzlELE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUM1RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDMUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG9CQUFvQixDQUFDO0FBQ25ELE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUN6QyxPQUFPLEtBQUsscUJBQXFCLE1BQU0sNEJBQTRCLENBQUM7Ozs7Ozs7QUFFcEU7SUFPRSw0QkFDVSxJQUFnQixFQUNoQixRQUFrQixFQUNsQixvQkFBeUMsRUFDekMsTUFBaUMsRUFDakMsYUFBNEIsRUFDNUIsTUFBYztRQU54QixpQkFVQztRQVRTLFNBQUksR0FBSixJQUFJLENBQVk7UUFDaEIsYUFBUSxHQUFSLFFBQVEsQ0FBVTtRQUNsQix5QkFBb0IsR0FBcEIsb0JBQW9CLENBQXFCO1FBQ3pDLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBQ2pDLGtCQUFhLEdBQWIsYUFBYSxDQUFlO1FBQzVCLFdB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Z0JBakdGLFVBQVUsU0FBQztvQkFDVixVQUFVLEVBQUUsTUFBTTtpQkFDbkI7Ozs7Z0JBYnNDLFVBQVU7Z0JBSDVCLFFBQVE7Z0JBT3BCLG1CQUFtQjtnQkFSbkIseUJBQXlCO2dCQVd6QixhQUFhO2dCQUNiLE1BQU07Ozs2QkFaZjtDQXNNQyxBQXZMRCxJQXVMQztTQXBMWSxrQkFBa0I7Ozs7OztJQUM3QiwyQ0FBc0I7Ozs7O0lBQ3RCLHlDQUFvQjs7Ozs7SUFDcEIsNENBQXVCOztJQTZGdkIsNENBa0ZDOzs7OztJQTdLQyxrQ0FBd0I7Ozs7O0lBQ3hCLHNDQUEwQjs7Ozs7SUFDMUIsa0RBQWlEOzs7OztJQUNqRCxvQ0FBeUM7Ozs7O0lBQ3pDLDJDQUFvQzs7Ozs7SUFDcEMsb0NBQXNCOzs7Ozs7OztBQTJLMUIsU0FBUyxTQUFTLENBQUMsVUFBVSxFQUFFLFdBQVcsRUFBRSxLQUFLOztRQUMzQyxLQUFLLEdBQUcsSUFBSSxJQUFJLEVBQUU7O1FBQ2xCLE1BQU0sR0FBRyxJQUFJLElBQUksRUFBRTtJQUN2QixJQUFJLEtBQUssSUFBSSxJQUFJLElBQUksS0FBSyxJQUFJLENBQUM7UUFBRSxLQUFLLEdBQUcsQ0FBQyxDQUFDO0lBRTNDLE1BQU0sQ0FBQyxPQUFPLENBQUMsS0FBSyxDQUFDLE9BQU8sRUFBRSxHQUFHLE9BQU8sR0FBRyxFQUFFLEdBQUcsS0FBSyxDQUFDLENBQUM7SUFDdkQsUUFBUSxDQUFDLE1BQU0sR0FBRyxVQUFVLEdBQUcsR0FBRyxHQUFHLE1BQU0sQ0FBQyxXQUFXLENBQUM7VUFDcEQsa0JBQWtCLEdBQUcsTUFBTSxDQUFDLGFBQWEsQ0FBQyxFQUFFLENBQUM7QUFDbkQsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlLCBJbmplY3RvciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQge1xyXG4gIEh0dHBJbnRlcmNlcHRvciwgSHR0cEhlYWRlcnMsIEh0dHBSZXNwb25zZSwgSHR0cEVycm9yUmVzcG9uc2UsXHJcbiAgSHR0cFJlcXVlc3QsIEh0dHBIYW5kbGVyLCBIdHRwRXZlbnQsIEh0dHBDbGllbnRcclxufSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBmaWx0ZXIsIHRhcCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLi90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IExvYWRlclNlcnZpY2UgfSBmcm9tICcuLi9zcGlubmVyL2xvYWRlci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29va2llU2VydmljZSB9IGZyb20gJ25neC1jb29raWUtc2VydmljZSc7XHJcbmltcG9ydCB7IFJvdXRlciB9IGZyb20gJ0Bhbmd1bGFyL3JvdXRlcic7XHJcbmltcG9ydCAqIGFzIEFtYXpvbkNvZ25pdG9JZGVudGl0eSBmcm9tICdhbWF6b24tY29nbml0by1pZGVudGl0eS1qcyc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBJbnRlcmNlcHRvclNlcnZpY2UgaW1wbGVtZW50cyBIdHRwSW50ZXJjZXB0b3Ige1xyXG4gIHByaXZhdGUgX2xvY2Fsc3RvcmFnZTtcclxuICBwcml2YXRlIF9sb2dTZXJ2aWNlO1xyXG4gIHByaXZhdGUgX2xvYWRlclNlcnZpY2U7XHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGh0dHA6IEh0dHBDbGllbnQsXHJcbiAgICBwcml2YXRlIGluamVjdG9yOiBJbmplY3RvcixcclxuICAgIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgY29va2llU2VydmljZTogQ29va2llU2VydmljZSxcclxuICAgIHByaXZhdGUgcm91dGVyOiBSb3V0ZXJcclxuICApIHtcclxuICAgIHRoaXMuX2xvYWRlclNlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChMb2FkZXJTZXJ2aWNlKTtcclxuICAgIHRoaXMuX2xvZ1NlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChNZXNzYWdlU2VydmljZSk7XHJcbiAgfVxyXG4gIGludGVyY2VwdChyZXF1ZXN0OiBIdHRwUmVxdWVzdDxhbnk+LCBuZXh0OiBIdHRwSGFuZGxlcik6IE9ic2VydmFibGU8SHR0cEV2ZW50PGFueT4+IHtcclxuICAgIGlmICghcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5zaG93KCk7XHJcbiAgICAgIHRoaXMucHJvY2Vzc1JlcXVlc3QoKTtcclxuICAgIH1cclxuXHJcbiAgICBjb25zdCBoZWFkZXIgPSBuZXcgSHR0cEhlYWRlcnMoKTtcclxuICAgIGNvbnN0IGhlYWRlckpzb24gPSB7XHJcbiAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgIEFjY2VwdDogJ2FwcGxpY2F0aW9uL2pzb24nLFxyXG4gICAgICBBdXRob3JpemF0aW9uOiAnYmVhcmVyICcgKyB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpIGFzIHN0cmluZyxcclxuICAgICAgY2xpZW50SWQ6IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjbGllbnRJZCcpIGFzIHN0cmluZ1xyXG4gICAgfTtcclxuICAgIGNvbnN0IGhlYWRlcnNDb25maWcgPSBuZXcgSHR0cEhlYWRlcnMoaGVhZGVySnNvbik7XHJcblxyXG4gICAgcmVxdWVzdCA9IHJlcXVlc3QuY2xvbmUoe1xyXG4gICAgICBoZWFkZXJzOiBoZWFkZXJzQ29uZmlnXHJcbiAgICB9KTtcclxuXHJcbiAgICByZXR1cm4gbmV4dC5oYW5kbGUocmVxdWVzdCkucGlwZShcclxuICAgICAgdGFwKGV2ID0+IHtcclxuICAgICAgICBpZiAoZXYudHlwZSAhPT0gMCAmJiAhcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgaWYgKGV2LnR5cGUgPT09IDQgJiYgZXZbJ2JvZHknXSAhPT0gdW5kZWZpbmVkICYmIGV2Wydib2R5J10uZXJyb3JzICE9PSB1bmRlZmluZWQgJiYgZXZbJ2JvZHknXS5lcnJvcnMgIT09IG51bGwpIHtcclxuICAgICAgICAgICAgZXZbJ2JvZHknXS5lcnJvcnMuZm9yRWFjaChlcnIgPT4ge1xyXG4gICAgICAgICAgICAgIGlmIChlcnIudHlwZSA9PT0gMikge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihlcnIubWVzc2FnZSwgJycpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSBlbHNlIGlmIChldi50eXBlID09PSAyICYmICFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihldik7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmICghcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRyeSB7XHJcbiAgICAgICAgICAgIGNvbnN0IHNlc3Npb25UaW1lRGF0YSA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdUaW1lT3V0U2V0dGluZ3MnKTtcclxuICAgICAgICAgICAgY29uc3QgdGltZW91dCA9IChzZXNzaW9uVGltZURhdGEgIT09IHVuZGVmaW5lZCAmJiBzZXNzaW9uVGltZURhdGEgIT0gbnVsbCkgPyBzZXNzaW9uVGltZURhdGFbMF0gOlxyXG4gICAgICAgICAgICAgIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuVElNRU9VVDtcclxuICAgICAgICAgICAgY29uc3QgY29va2llV2FybmluZ01lc3NhZ2UgPSB0aGlzLmNvb2tpZVNlcnZpY2UuZ2V0KCdjb29raWVXYXJuaW5nTWVzc2FnZScpO1xyXG4gICAgICAgICAgICBpZiAoY29va2llV2FybmluZ01lc3NhZ2UgIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICAgICAgICAgIGlmIChwYXJzZUludChjb29raWVXYXJuaW5nTWVzc2FnZSkgPCB0aW1lb3V0IC8gMikge1xyXG4gICAgICAgICAgICAgICAgU2V0Q29va2llKCdjb29raWVXYXJuaW5nTWVzc2FnZScsIHRpbWVvdXQgLSAxLCAxKTtcclxuICAgICAgICAgICAgICAgIHRoaXMuaHR0cC5wb3N0KHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU0VSVkVSLlJNVUlTRVJWRVIgKyAnL1JNWFBvcnRhbC9Bc3luY3Job25vdXNDYWxsQmFjay5hc3B4L1JlbmV3QXV0aFRpY2tldEZyb21VWCcsIHsgbWVzc2FnZTogJ1JlbmV3IEF1dGggVGlja2V0JyB9KTtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0gY2F0Y2ggKGV4KSB7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBpZiAoZXYgaW5zdGFuY2VvZiBIdHRwUmVzcG9uc2UpIHtcclxuICAgICAgICB9XHJcbiAgICAgIH0sIGVycm9yID0+IHtcclxuICAgICAgICBpZiAoZXJyb3IgaW5zdGFuY2VvZiBIdHRwRXJyb3JSZXNwb25zZSkge1xyXG4gICAgICAgICAgaWYgKGVycm9yLnVybC5pbmRleE9mKCdjb25maWcuanNvbicpIDwgMCkge1xyXG4gICAgICAgICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLXNoYWRvd2VkLXZhcmlhYmxlXHJcbiAgICAgICAgICAgIC8vL2NvbnN0IGhlYWRlcjogc3RyaW5nID0gZXJyb3Iuc3RhdHVzICsgJzogJyArIGVycm9yLnN0YXR1c1RleHQ7XHJcbiAgICAgICAgICAgIHRyeSB7XHJcbiAgICAgICAgICAgICAgaWYgKGVycm9yLmVycm9yICE9IG51bGwgJiYgIWVycm9yLmVycm9yLmhhc093blByb3BlcnR5KCdTdGF0dXNUZXh0JykgJiYgIWVycm9yLmVycm9yLmhhc093blByb3BlcnR5KCdtZXNzYWdlJykpIHtcclxuICAgICAgICAgICAgICAgIGNvbnN0IG1lc3NhZ2UgPSBlcnJvci5lcnJvci50aXRsZSA9PT0gdW5kZWZpbmVkID8gZXJyb3IuZXJyb3IgOiBlcnJvci5lcnJvci50aXRsZTtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihtZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgICAgICAgXHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLmhpZGUoKTtcclxuICAgICAgICAgICAgICAgXHJcbiAgICAgICAgICAgICAgICBcclxuICAgICAgICAgICAgICB9XHJcblxyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIGNhdGNoIChleCkge1xyXG4gICAgICAgICAgICB9XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgICBpZiAoZXJyb3Iuc3RhdHVzID09PSA0MDEgfHwgZXJyb3Iuc3RhdHVzID09PSA0MDMpIHtcclxuICAgICAgICAgICAgdGhpcy5yb3V0ZXIubmF2aWdhdGVCeVVybCgnL2xvZ291dD9zdGF0dXM9JyArIGVycm9yLnN0YXR1cyk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG4gICAgICB9KVxyXG4gICAgKTtcclxuICB9XHJcblxyXG4gIHByb2Nlc3NSZXF1ZXN0ID0gKCkgPT4ge1xyXG4gICAgdHJ5IHtcclxuICAgICAgY29uc3QgY29uZmlnRGF0YSA9IHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2U7XHJcbiAgICAgIGNvbnN0IG5ld0RhdGVUaW1lID0gbmV3IERhdGUoKS5nZXRUaW1lKCkgLyAxMDAwO1xyXG4gICAgICBjb25zdCBuZXdUaW1lID0gTWF0aC50cnVuYyhuZXdEYXRlVGltZSk7XHJcbiAgICAgIGNvbnN0IGN1cnJlbnRBY2Nlc3NUb2tlbiA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgYXMgc3RyaW5nO1xyXG4gICAgICBjb25zdCBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdpc0NvZ25pdG9BdXRoZW50aWNhdGlvbicpO1xyXG4gICAgICBpZiAoY3VycmVudEFjY2Vzc1Rva2VuICE9IG51bGwgJiYgaXNDb2duaXRvQXV0aGVudGljYXRpb24gIT0gbnVsbCAmJiBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiA9PSBcInRydWVcIikge1xyXG4gICAgICAgIGNvbnN0IHNwbGl0VG9rZW4gPSBjdXJyZW50QWNjZXNzVG9rZW4uc3BsaXQoJy4nKTtcclxuICAgICAgICBjb25zdCBkZWNvZGVUb2tlbiA9IGF0b2Ioc3BsaXRUb2tlblsxXSk7XHJcbiAgICAgICAgY29uc3QgdG9rZW5PYmogPSBKU09OLnBhcnNlKGRlY29kZVRva2VuKTtcclxuICAgICAgICBjb25zdCBuZXdUaW1lTWluID0gKChuZXdUaW1lKSArICg1ICogNjApKTtcclxuICAgICAgICBsZXQgcmVmcmVzaGVkQWNjZXNzVG9rZW47XHJcbiAgICAgICAgbGV0IHJlZnJlc2hlZElkVG9rZW47XHJcbiAgICAgICAgaWYgKG5ld1RpbWVNaW4gPiB0b2tlbk9iai5leHAgJiYgISh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgncmVmcmVzaHRva2Vuc3RhdHVzJykpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgncmVmcmVzaHRva2Vuc3RhdHVzJywgdHJ1ZSk7XHJcbiAgICAgICAgICBjb25zdCB1c2VycG9vbGRhdGE6IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5JQ29nbml0b1VzZXJQb29sRGF0YSA9IHtcclxuICAgICAgICAgICAgVXNlclBvb2xJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tVXNlclBvb2xJZCcpLFxyXG4gICAgICAgICAgICBDbGllbnRJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tVXNlclBvb2xDbGllbnRJZCcpXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IHVzZXJQb29sID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlclBvb2wodXNlcnBvb2xkYXRhKTtcclxuICAgICAgICAgIGNvbnN0IHVzZXJEYXRhID0ge1xyXG4gICAgICAgICAgICBVc2VybmFtZTogdG9rZW5PYmoudXNlcm5hbWUsXHJcbiAgICAgICAgICAgIFBvb2w6IHVzZXJQb29sXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IElkVG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9JZFRva2VuKHsgSWRUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8taWRUb2tlbicpIH0pO1xyXG4gICAgICAgICAgY29uc3QgQWNjZXNzVG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9BY2Nlc3NUb2tlbihcclxuICAgICAgICAgICAgeyBBY2Nlc3NUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tYWNjZXNzdG9rZW4nKSB9KTtcclxuICAgICAgICAgIGNvbnN0IHRva2VuRGF0YSA9IHsgSWRUb2tlbiwgQWNjZXNzVG9rZW4gfTtcclxuICAgICAgICAgIGNvbnN0IHNlc3Npb24gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9Vc2VyU2Vzc2lvbih0b2tlbkRhdGEpO1xyXG5cclxuICAgICAgICAgIGNvbnN0IHNlc3Npb25EYXRhID0ge1xyXG4gICAgICAgICAgICBJZFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1pZFRva2VuJyksXHJcbiAgICAgICAgICAgIEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpLFxyXG4gICAgICAgICAgICBSZWZyZXNoVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLXJlZnJlc2hUb2tlbicpXHJcbiAgICAgICAgICB9O1xyXG5cclxuICAgICAgICAgIGNvbnN0IGNvZ25pdG9Vc2VyID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlcih1c2VyRGF0YSk7XHJcbiAgICAgICAgICBjb2duaXRvVXNlci5zZXRTaWduSW5Vc2VyU2Vzc2lvbihzZXNzaW9uRGF0YSBhcyBhbnkpO1xyXG4gICAgICAgICAgLy8gY29nbml0b1VzZXIuc2V0U2lnbkluVXNlclNlc3Npb24gPSBzZXNzaW9uRGF0YTtcclxuICAgICAgICAgIChjb2duaXRvVXNlciBhcyBhbnkpLnNpZ25JblVzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuXHJcbiAgICAgICAgICBjb25zdCByZWZyZXNoX3Rva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvUmVmcmVzaFRva2VuKHtcclxuICAgICAgICAgICAgUmVmcmVzaFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKVxyXG4gICAgICAgICAgfSk7XHJcbiAgICAgICAgICAvL2NvZ25pdG9Vc2VyLnJlZnJlc2hTZXNzaW9uKHJlZnJlc2hfdG9rZW4sIChyZWZFcnIsIHNlc3Npb24pID0+IHtcclxuICAgICAgICAgIGNvZ25pdG9Vc2VyLnJlZnJlc2hTZXNzaW9uKHJlZnJlc2hfdG9rZW4sIGZ1bmN0aW9uIChyZWZFcnIsIHNlc3Npb24pIHtcclxuICAgICAgICAgICAgaWYgKHJlZkVycikge1xyXG4gICAgICAgICAgICAgIHRocm93IHJlZkVycjtcclxuICAgICAgICAgICAgfSBlbHNlIHtcclxuICAgICAgICAgICAgICBjb25zdCBjb2duaXRvVXNlclNlc3Npb24gPSBzZXNzaW9uO1xyXG4gICAgICAgICAgICAgIHJlZnJlc2hlZElkVG9rZW4gPSBjb2duaXRvVXNlclNlc3Npb24uZ2V0SWRUb2tlbigpLmp3dFRva2VuO1xyXG4gICAgICAgICAgICAgIHJlZnJlc2hlZEFjY2Vzc1Rva2VuID0gY29nbml0b1VzZXJTZXNzaW9uLmdldEFjY2Vzc1Rva2VuKCkuand0VG9rZW47XHJcblxyXG4gICAgICAgICAgICAgIGNvbnN0IGNvbmZpZyA9IHtcclxuICAgICAgICAgICAgICAgIGhlYWRlcnM6IHtcclxuICAgICAgICAgICAgICAgICAgJ0NvbnRlbnQtVHlwZSc6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgICAgICAgICAgICAgJ0F1dGhvcml6YXRpb24nOiAnYmVhcmVyICcgKyB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpLFxyXG4gICAgICAgICAgICAgICAgICAnY2xpZW50SWQnOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY2xpZW50SWQnKSxcclxuICAgICAgICAgICAgICAgICAgJ0lzRnJvbVVYJzogdHJ1ZSxcclxuICAgICAgICAgICAgICAgICAgJ1ZpZXdJZCc6IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjdXJyZW50Vmlld0lkJylcclxuICAgICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgICAgdGhpcy5odHRwLnBvc3QoY29uZmlnRGF0YS5TRVJWRVIuUk1BU0VSVkVSICsgJy9yaXNrbWFzdGVyYXBpL3JlZnJlc2hjb2duaXRvdG9rZW4nLCB7IGN1cnJlbnRSZWZyZXNoVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLXJlZnJlc2hUb2tlbicpLCBuZXdBY2Nlc3NUb2tlbjogcmVmcmVzaGVkQWNjZXNzVG9rZW4sIG9sZEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpIH0sIGNvbmZpZylcclxuICAgICAgICAgICAgICAgIC50aGVuKGZ1bmN0aW9uIChyZXNwb25zZSkge1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnc2Vzc2lvbicsIHJlZnJlc2hlZEFjY2Vzc1Rva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ2NvZ25pdG8taWRUb2tlbicsIHJlZnJlc2hlZElkVG9rZW4pO1xyXG4gICAgICAgICAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnY29nbml0by1hY2Nlc3N0b2tlbicsIHJlZnJlc2hlZEFjY2Vzc1Rva2VuKTtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3JlZnJlc2h0b2tlbnN0YXR1cycsIGZhbHNlKTtcclxuICAgICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ0NvZ25pdG8tUmVmcmVzaEFjdGl2aXR5JywgbmV3IERhdGUoKSk7XHJcblxyXG4gICAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0pO1xyXG5cclxuICAgICAgICB9XHJcbiAgICAgIH1cclxuICAgIH0gY2F0Y2ggKGV4KSB7XHJcbiAgICAgIGNvbnNvbGUubG9nKCdpc0NvZ25pdG9BdXRoZW50aWNhdGlvbicsIGV4KTtcclxuICAgIH1cclxuICB9XHJcblxyXG59XHJcbmZ1bmN0aW9uIFNldENvb2tpZShjb29raWVOYW1lLCBjb29raWVWYWx1ZSwgbkRheXMpIHtcclxuICB2YXIgdG9kYXkgPSBuZXcgRGF0ZSgpO1xyXG4gIHZhciBleHBpcmUgPSBuZXcgRGF0ZSgpO1xyXG4gIGlmIChuRGF5cyA9PSBudWxsIHx8IG5EYXlzID09IDApIG5EYXlzID0gMTtcclxuXHJcbiAgZXhwaXJlLnNldFRpbWUodG9kYXkuZ2V0VGltZSgpICsgMzYwMDAwMCAqIDI0ICogbkRheXMpO1xyXG4gIGRvY3VtZW50LmNvb2tpZSA9IGNvb2tpZU5hbWUgKyBcIj1cIiArIGVzY2FwZShjb29raWVWYWx1ZSlcclxuICAgICsgXCI7cGF0aD0vO2V4cGlyZXM9XCIgKyBleHBpcmVbJ3RvR01UU3RyaW5nJ10oKTtcclxufVxyXG5cclxuXHJcbiJdfQ==