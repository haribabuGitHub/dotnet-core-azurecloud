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
            /** @type {?} */
            var configData = _this.config.configservice;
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
                    var tokenData = { 'IdToken': IdToken, 'AccessToken': AccessToken };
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
                            this.http.post(configData.SERVER.RMASERVER + '/riskmasterapi/refreshcognitotoken', { currentRefreshToken: this._localStorageService.get('cognito-refreshToken'), newAccessToken: refreshedAccessToken_1, oldAccessToken: this._localStorageService.get('cognito-accesstoken') }, config)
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
        }
        /** @type {?} */
        var header = new HttpHeaders();
        /** @type {?} */
        var headerJson = {
            'Content-Type': 'application/json',
            Accept: 'application/json',
            Authorization: 'bearer ' + ((localStorage.getItem('rma.csc.com.session') == null) ?
                '' : localStorage.getItem('rma.csc.com.session').replace(/\"/g, '')),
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
                        if (error.error != null) {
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
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaW50ZXJjZXB0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3BGLE9BQU8sRUFBRSxVQUFVLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JELE9BQU8sRUFDWSxXQUFXLEVBQUUsWUFBWSxFQUFFLGlCQUFpQixFQUN4QixVQUFVLEVBQ2hELE1BQU0sc0JBQXNCLENBQUM7QUFFOUIsT0FBTyxFQUFlLEdBQUcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQzlELE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUM1RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDMUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG9CQUFvQixDQUFDO0FBQ25ELE9BQU8sRUFBRSxNQUFNLEVBQUUsTUFBTSxpQkFBaUIsQ0FBQztBQUN6QyxPQUFPLEtBQUsscUJBQXFCLE1BQU0sNEJBQTRCLENBQUM7Ozs7Ozs7QUFFcEU7SUFPRSw0QkFDVSxJQUFnQixFQUNoQixRQUFrQixFQUNsQixvQkFBeUMsRUFDekMsTUFBaUMsRUFDakMsYUFBNEIsRUFDNUIsTUFBYztRQU54QixpQkFVQztRQVRTLFNBQUksR0FBSixJQUFJLENBQVk7UUFDaEIsYUFBUSxHQUFSLFFBQVEsQ0FBVTtRQUNsQix5QkFBb0IsR0FBcEIsb0JBQW9CLENBQXFCO1FBQ3pDLFdBQU0sR0FBTixNQUFNLENBQTJCO1FBQ2pDLGtCQUFhLEdBQWIsYUFBYSxDQUFlO1FBQzVCLFdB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Q0FBc0I7Ozs7O0lBQ3RCLHlDQUFvQjs7Ozs7SUFDcEIsNENBQXVCOztJQTRGdkIsNENBOEVDOzs7OztJQXhLQyxrQ0FBd0I7Ozs7O0lBQ3hCLHNDQUEwQjs7Ozs7SUFDMUIsa0RBQWlEOzs7OztJQUNqRCxvQ0FBeUM7Ozs7O0lBQ3pDLDJDQUFvQzs7Ozs7SUFDcEMsb0NBQXNCOzs7Ozs7OztBQXNLMUIsU0FBUyxTQUFTLENBQUMsVUFBVSxFQUFFLFdBQVcsRUFBRSxLQUFLOztRQUMzQyxLQUFLLEdBQUcsSUFBSSxJQUFJLEVBQUU7O1FBQ2xCLE1BQU0sR0FBRyxJQUFJLElBQUksRUFBRTtJQUN2QixJQUFJLEtBQUssSUFBSSxJQUFJLElBQUksS0FBSyxJQUFJLENBQUM7UUFBRSxLQUFLLEdBQUcsQ0FBQyxDQUFDO0lBRTNDLE1BQU0sQ0FBQyxPQUFPLENBQUMsS0FBSyxDQUFDLE9BQU8sRUFBRSxHQUFHLE9BQU8sR0FBRyxFQUFFLEdBQUcsS0FBSyxDQUFDLENBQUM7SUFDdkQsUUFBUSxDQUFDLE1BQU0sR0FBRyxVQUFVLEdBQUcsR0FBRyxHQUFHLE1BQU0sQ0FBQyxXQUFXLENBQUM7VUFDcEQsa0JBQWtCLEdBQUcsTUFBTSxDQUFDLGFBQWEsQ0FBQyxFQUFFLENBQUM7QUFDbkQsQ0FBQyIsInNvdXJjZXNDb250ZW50IjpbImltcG9ydCB7IENvbmZpZ3VyYXRpb25zZXR1cFNlcnZpY2UgfSBmcm9tICcuLy4uL3N0YXJ0dXAvY29uZmlndXJhdGlvbnNldHVwLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBJbmplY3RhYmxlLCBJbmplY3RvciB9IGZyb20gJ0Bhbmd1bGFyL2NvcmUnO1xyXG5pbXBvcnQge1xyXG4gIEh0dHBJbnRlcmNlcHRvciwgSHR0cEhlYWRlcnMsIEh0dHBSZXNwb25zZSwgSHR0cEVycm9yUmVzcG9uc2UsXHJcbiAgSHR0cFJlcXVlc3QsIEh0dHBIYW5kbGVyLCBIdHRwRXZlbnQsIEh0dHBDbGllbnRcclxufSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBmaWx0ZXIsIHRhcCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLi90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IExvYWRlclNlcnZpY2UgfSBmcm9tICcuLi9zcGlubmVyL2xvYWRlci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29va2llU2VydmljZSB9IGZyb20gJ25neC1jb29raWUtc2VydmljZSc7XHJcbmltcG9ydCB7IFJvdXRlciB9IGZyb20gJ0Bhbmd1bGFyL3JvdXRlcic7XHJcbmltcG9ydCAqIGFzIEFtYXpvbkNvZ25pdG9JZGVudGl0eSBmcm9tICdhbWF6b24tY29nbml0by1pZGVudGl0eS1qcyc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBJbnRlcmNlcHRvclNlcnZpY2UgaW1wbGVtZW50cyBIdHRwSW50ZXJjZXB0b3Ige1xyXG4gIHByaXZhdGUgX2xvY2Fsc3RvcmFnZTtcclxuICBwcml2YXRlIF9sb2dTZXJ2aWNlO1xyXG4gIHByaXZhdGUgX2xvYWRlclNlcnZpY2U7XHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGh0dHA6IEh0dHBDbGllbnQsXHJcbiAgICBwcml2YXRlIGluamVjdG9yOiBJbmplY3RvcixcclxuICAgIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgY29va2llU2VydmljZTogQ29va2llU2VydmljZSxcclxuICAgIHByaXZhdGUgcm91dGVyOiBSb3V0ZXJcclxuICApIHtcclxuICAgIHRoaXMuX2xvYWRlclNlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChMb2FkZXJTZXJ2aWNlKTtcclxuICAgIHRoaXMuX2xvZ1NlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChNZXNzYWdlU2VydmljZSk7XHJcbiAgfVxyXG4gIGludGVyY2VwdChyZXF1ZXN0OiBIdHRwUmVxdWVzdDxhbnk+LCBuZXh0OiBIdHRwSGFuZGxlcik6IE9ic2VydmFibGU8SHR0cEV2ZW50PGFueT4+IHtcclxuICAgIGlmICghcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5zaG93KCk7XHJcbiAgICB9XHJcblxyXG4gICAgY29uc3QgaGVhZGVyID0gbmV3IEh0dHBIZWFkZXJzKCk7XHJcbiAgICBjb25zdCBoZWFkZXJKc29uID0ge1xyXG4gICAgICAnQ29udGVudC1UeXBlJzogJ2FwcGxpY2F0aW9uL2pzb24nLFxyXG4gICAgICBBY2NlcHQ6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgQXV0aG9yaXphdGlvbjogJ2JlYXJlciAnICsgKChsb2NhbFN0b3JhZ2UuZ2V0SXRlbSgncm1hLmNzYy5jb20uc2Vzc2lvbicpID09IG51bGwpID9cclxuICAgICAgICAnJyA6IGxvY2FsU3RvcmFnZS5nZXRJdGVtKCdybWEuY3NjLmNvbS5zZXNzaW9uJykucmVwbGFjZSgvXFxcIi9nLCAnJykpLFxyXG4gICAgICAvLyBjbGllbnRJZDogJycgKyBsb2NhbFN0b3JhZ2UuZ2V0SXRlbSgncm1hLmNzYy5jb20uY2xpZW50SWQnKSA9PSBudWxsID9cclxuICAgICAgLy8gICBsb2NhbFN0b3JhZ2UuZ2V0SXRlbSgncm1hLmNzYy5jb20uY2xpZW50SWQnKSA6ICcwJ1xyXG4gICAgfTtcclxuICAgIGNvbnN0IGhlYWRlcnNDb25maWcgPSBuZXcgSHR0cEhlYWRlcnMoaGVhZGVySnNvbik7XHJcblxyXG4gICAgcmVxdWVzdCA9IHJlcXVlc3QuY2xvbmUoe1xyXG4gICAgICBoZWFkZXJzOiBoZWFkZXJzQ29uZmlnXHJcbiAgICB9KTtcclxuXHJcbiAgICByZXR1cm4gbmV4dC5oYW5kbGUocmVxdWVzdCkucGlwZShcclxuICAgICAgdGFwKGV2ID0+IHtcclxuICAgICAgICBpZiAoZXYudHlwZSAhPT0gMCAmJiAhcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgaWYgKGV2LnR5cGUgPT09IDQgJiYgZXZbJ2JvZHknXSAhPT0gdW5kZWZpbmVkICYmIGV2Wydib2R5J10uZXJyb3JzICE9PSB1bmRlZmluZWQgJiYgZXZbJ2JvZHknXS5lcnJvcnMgIT09IG51bGwpIHtcclxuICAgICAgICAgICAgZXZbJ2JvZHknXS5lcnJvcnMuZm9yRWFjaChlcnIgPT4ge1xyXG4gICAgICAgICAgICAgIGlmIChlcnIudHlwZSA9PT0gMikge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihlcnIubWVzc2FnZSwgJycpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSBlbHNlIGlmIChldi50eXBlID09PSAyICYmICFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihldik7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmICghcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRyeSB7XHJcbiAgICAgICAgICAgIGNvbnN0IHNlc3Npb25UaW1lRGF0YSA9IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdUaW1lT3V0U2V0dGluZ3MnKTtcclxuICAgICAgICAgICAgY29uc3QgdGltZW91dCA9IChzZXNzaW9uVGltZURhdGEgIT09IHVuZGVmaW5lZCAmJiBzZXNzaW9uVGltZURhdGEgIT0gbnVsbCkgPyBzZXNzaW9uVGltZURhdGFbMF0gOlxyXG4gICAgICAgICAgICAgIHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuVElNRU9VVDtcclxuICAgICAgICAgICAgY29uc3QgY29va2llV2FybmluZ01lc3NhZ2UgPSB0aGlzLmNvb2tpZVNlcnZpY2UuZ2V0KCdjb29raWVXYXJuaW5nTWVzc2FnZScpO1xyXG4gICAgICAgICAgICBpZiAoY29va2llV2FybmluZ01lc3NhZ2UgIT09IHVuZGVmaW5lZCkge1xyXG4gICAgICAgICAgICAgIGlmIChwYXJzZUludChjb29raWVXYXJuaW5nTWVzc2FnZSkgPCB0aW1lb3V0IC8gMikge1xyXG4gICAgICAgICAgICAgICAgU2V0Q29va2llKCdjb29raWVXYXJuaW5nTWVzc2FnZScsIHRpbWVvdXQgLSAxLCAxKTtcclxuICAgICAgICAgICAgICAgIHRoaXMuaHR0cC5wb3N0KHRoaXMuY29uZmlnLmNvbmZpZ3NlcnZpY2UuU0VSVkVSLlJNVUlTRVJWRVIgKyAnL1JNWFBvcnRhbC9Bc3luY3Job25vdXNDYWxsQmFjay5hc3B4L1JlbmV3QXV0aFRpY2tldEZyb21VWCcsIHsgbWVzc2FnZTogJ1JlbmV3IEF1dGggVGlja2V0JyB9KTtcclxuICAgICAgICAgICAgICB9XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH0gY2F0Y2ggKGV4KSB7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfVxyXG5cclxuICAgICAgICBpZiAoZXYgaW5zdGFuY2VvZiBIdHRwUmVzcG9uc2UpIHtcclxuICAgICAgICB9XHJcbiAgICAgIH0sIGVycm9yID0+IHtcclxuICAgICAgICBpZiAoZXJyb3IgaW5zdGFuY2VvZiBIdHRwRXJyb3JSZXNwb25zZSkge1xyXG4gICAgICAgICAgaWYgKGVycm9yLnVybC5pbmRleE9mKCdjb25maWcuanNvbicpIDwgMCkge1xyXG4gICAgICAgICAgICAvLyB0c2xpbnQ6ZGlzYWJsZS1uZXh0LWxpbmU6IG5vLXNoYWRvd2VkLXZhcmlhYmxlXHJcbiAgICAgICAgICAgIC8vL2NvbnN0IGhlYWRlcjogc3RyaW5nID0gZXJyb3Iuc3RhdHVzICsgJzogJyArIGVycm9yLnN0YXR1c1RleHQ7XHJcbiAgICAgICAgICAgIHRyeSB7XHJcbiAgICAgICAgICAgICAgaWYgKGVycm9yLmVycm9yICE9IG51bGwpIHtcclxuICAgICAgICAgICAgICAgIGNvbnN0IG1lc3NhZ2UgPSBlcnJvci5lcnJvci50aXRsZSA9PT0gdW5kZWZpbmVkID8gZXJyb3IuZXJyb3IgOiBlcnJvci5lcnJvci50aXRsZTtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihtZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICAgIGVsc2Uge1xyXG5cclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICAgIH1cclxuXHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgY2F0Y2ggKGV4KSB7XHJcbiAgICAgICAgICAgIH1cclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGlmIChlcnJvci5zdGF0dXMgPT09IDQwMSB8fCBlcnJvci5zdGF0dXMgPT09IDQwMykge1xyXG4gICAgICAgICAgICB0aGlzLnJvdXRlci5uYXZpZ2F0ZUJ5VXJsKCcvbG9nb3V0P3N0YXR1cz0nICsgZXJyb3Iuc3RhdHVzKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcbiAgICAgIH0pXHJcbiAgICApO1xyXG4gIH1cclxuXHJcbiAgcHJvY2Vzc1JlcXVlc3QgPSAoKSA9PiB7XHJcbiAgICBjb25zdCBjb25maWdEYXRhID0gdGhpcy5jb25maWcuY29uZmlnc2VydmljZTtcclxuICAgIGxldCBuZXdEYXRlVGltZSA9IG5ldyBEYXRlKCkuZ2V0VGltZSgpIC8gMTAwMDtcclxuICAgIGxldCBuZXdUaW1lID0gTWF0aC50cnVuYyhuZXdEYXRlVGltZSk7XHJcbiAgICBsZXQgY3VycmVudEFjY2Vzc1Rva2VuID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSBhcyBzdHJpbmc7XHJcbiAgICBsZXQgaXNDb2duaXRvQXV0aGVudGljYXRpb24gPSB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnaXNDb2duaXRvQXV0aGVudGljYXRpb24nKTtcclxuICAgIGlmIChjdXJyZW50QWNjZXNzVG9rZW4gIT0gbnVsbCAmJiBpc0NvZ25pdG9BdXRoZW50aWNhdGlvbiAhPSBudWxsICYmIGlzQ29nbml0b0F1dGhlbnRpY2F0aW9uID09IFwidHJ1ZVwiKSB7XHJcbiAgICAgIGxldCBzcGxpdFRva2VuID0gY3VycmVudEFjY2Vzc1Rva2VuLnNwbGl0KCcuJyk7XHJcbiAgICAgIGxldCBkZWNvZGVUb2tlbiA9IGF0b2Ioc3BsaXRUb2tlblsxXSk7XHJcbiAgICAgIGxldCB0b2tlbk9iaiA9IEpTT04ucGFyc2UoZGVjb2RlVG9rZW4pO1xyXG4gICAgICBsZXQgbmV3VGltZU1pbiA9ICgobmV3VGltZSkgKyAoNSAqIDYwKSk7XHJcbiAgICAgIGxldCByZWZyZXNoZWRBY2Nlc3NUb2tlbjtcclxuICAgICAgbGV0IHJlZnJlc2hlZElkVG9rZW47XHJcbiAgICAgIGlmIChuZXdUaW1lTWluID4gdG9rZW5PYmouZXhwICYmICEodGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3JlZnJlc2h0b2tlbnN0YXR1cycpKSkge1xyXG4gICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnLCB0cnVlKTtcclxuICAgICAgICBsZXQgdXNlcnBvb2xkYXRhOiBBbWF6b25Db2duaXRvSWRlbnRpdHkuSUNvZ25pdG9Vc2VyUG9vbERhdGEgPSB7XHJcbiAgICAgICAgICBVc2VyUG9vbElkOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1Vc2VyUG9vbElkJyksXHJcbiAgICAgICAgICBDbGllbnRJZDogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tVXNlclBvb2xDbGllbnRJZCcpXHJcbiAgICAgICAgfTtcclxuXHJcbiAgICAgICAgdmFyIHVzZXJQb29sID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvVXNlclBvb2wodXNlcnBvb2xkYXRhKTtcclxuICAgICAgICB2YXIgdXNlckRhdGEgPSB7XHJcbiAgICAgICAgICBVc2VybmFtZTogdG9rZW5PYmoudXNlcm5hbWUsXHJcbiAgICAgICAgICBQb29sOiB1c2VyUG9vbFxyXG4gICAgICAgIH07XHJcblxyXG4gICAgICAgIHZhciBJZFRva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvSWRUb2tlbih7IElkVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWlkVG9rZW4nKSB9KTtcclxuICAgICAgICB2YXIgQWNjZXNzVG9rZW4gPSBuZXcgQW1hem9uQ29nbml0b0lkZW50aXR5LkNvZ25pdG9BY2Nlc3NUb2tlbih7IEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpIH0pO1xyXG4gICAgICAgIHZhciB0b2tlbkRhdGEgPSB7ICdJZFRva2VuJzogSWRUb2tlbiwgJ0FjY2Vzc1Rva2VuJzogQWNjZXNzVG9rZW4gfTtcclxuICAgICAgICB2YXIgc2Vzc2lvbiA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1VzZXJTZXNzaW9uKHRva2VuRGF0YSk7XHJcblxyXG4gICAgICAgIHZhciBzZXNzaW9uRGF0YSA9IHtcclxuICAgICAgICAgIElkVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWlkVG9rZW4nKSxcclxuICAgICAgICAgIEFjY2Vzc1Rva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1hY2Nlc3N0b2tlbicpLFxyXG4gICAgICAgICAgUmVmcmVzaFRva2VuOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY29nbml0by1yZWZyZXNoVG9rZW4nKVxyXG4gICAgICAgIH07XHJcblxyXG4gICAgICAgIGxldCBjb2duaXRvVXNlciA9IG5ldyBBbWF6b25Db2duaXRvSWRlbnRpdHkuQ29nbml0b1VzZXIodXNlckRhdGEpO1xyXG4gICAgICAgIGNvZ25pdG9Vc2VyLnNldFNpZ25JblVzZXJTZXNzaW9uKHNlc3Npb25EYXRhIGFzIGFueSk7XHJcbiAgICAgICAgLy8gY29nbml0b1VzZXIuc2V0U2lnbkluVXNlclNlc3Npb24gPSBzZXNzaW9uRGF0YTtcclxuICAgICAgICAoY29nbml0b1VzZXIgYXMgYW55KS5zaWduSW5Vc2VyU2Vzc2lvbiA9IHNlc3Npb247XHJcblxyXG4gICAgICAgIHZhciByZWZyZXNoX3Rva2VuID0gbmV3IEFtYXpvbkNvZ25pdG9JZGVudGl0eS5Db2duaXRvUmVmcmVzaFRva2VuKHtcclxuICAgICAgICAgIFJlZnJlc2hUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tcmVmcmVzaFRva2VuJylcclxuICAgICAgICB9KTtcclxuICAgICAgICAvL2NvZ25pdG9Vc2VyLnJlZnJlc2hTZXNzaW9uKHJlZnJlc2hfdG9rZW4sIChyZWZFcnIsIHNlc3Npb24pID0+IHtcclxuICAgICAgICBjb2duaXRvVXNlci5yZWZyZXNoU2Vzc2lvbihyZWZyZXNoX3Rva2VuLCBmdW5jdGlvbiAocmVmRXJyLCBzZXNzaW9uKSB7XHJcbiAgICAgICAgICBpZiAocmVmRXJyKSB7XHJcbiAgICAgICAgICAgIHRocm93IHJlZkVycjtcclxuICAgICAgICAgIH1cclxuICAgICAgICAgIGVsc2Uge1xyXG4gICAgICAgICAgICB2YXIgY29nbml0b1VzZXJTZXNzaW9uID0gc2Vzc2lvbjtcclxuICAgICAgICAgICAgcmVmcmVzaGVkSWRUb2tlbiA9IGNvZ25pdG9Vc2VyU2Vzc2lvbi5nZXRJZFRva2VuKCkuand0VG9rZW47XHJcbiAgICAgICAgICAgIHJlZnJlc2hlZEFjY2Vzc1Rva2VuID0gY29nbml0b1VzZXJTZXNzaW9uLmdldEFjY2Vzc1Rva2VuKCkuand0VG9rZW47XHJcblxyXG4gICAgICAgICAgICB2YXIgY29uZmlnID0ge1xyXG4gICAgICAgICAgICAgIGhlYWRlcnM6IHtcclxuICAgICAgICAgICAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgICAgICAgICAgICAnQXV0aG9yaXphdGlvbic6ICdiZWFyZXIgJyArIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJyksXHJcbiAgICAgICAgICAgICAgICAnY2xpZW50SWQnOiB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnY2xpZW50SWQnKSxcclxuICAgICAgICAgICAgICAgICdJc0Zyb21VWCc6IHRydWUsXHJcbiAgICAgICAgICAgICAgICAnVmlld0lkJzogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2N1cnJlbnRWaWV3SWQnKVxyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB0aGlzLmh0dHAucG9zdChjb25maWdEYXRhLlNFUlZFUi5STUFTRVJWRVIgKyAnL3Jpc2ttYXN0ZXJhcGkvcmVmcmVzaGNvZ25pdG90b2tlbicsIHsgY3VycmVudFJlZnJlc2hUb2tlbjogdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ2NvZ25pdG8tcmVmcmVzaFRva2VuJyksIG5ld0FjY2Vzc1Rva2VuOiByZWZyZXNoZWRBY2Nlc3NUb2tlbiwgb2xkQWNjZXNzVG9rZW46IHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdjb2duaXRvLWFjY2Vzc3Rva2VuJykgfSwgY29uZmlnKVxyXG4gICAgICAgICAgICAgIC50aGVuKGZ1bmN0aW9uIChyZXNwb25zZSkge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3Nlc3Npb24nLCByZWZyZXNoZWRBY2Nlc3NUb2tlbik7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnY29nbml0by1pZFRva2VuJywgcmVmcmVzaGVkSWRUb2tlbik7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnY29nbml0by1hY2Nlc3N0b2tlbicsIHJlZnJlc2hlZEFjY2Vzc1Rva2VuKTtcclxuICAgICAgICAgICAgICAgIHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2Uuc2V0KCdyZWZyZXNodG9rZW5zdGF0dXMnLCBmYWxzZSk7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLnNldCgnQ29nbml0by1SZWZyZXNoQWN0aXZpdHknLCBuZXcgRGF0ZSgpKTtcclxuXHJcbiAgICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSk7XHJcblxyXG4gICAgICB9XHJcbiAgICB9XHJcbiAgfVxyXG5cclxufVxyXG5mdW5jdGlvbiBTZXRDb29raWUoY29va2llTmFtZSwgY29va2llVmFsdWUsIG5EYXlzKSB7XHJcbiAgdmFyIHRvZGF5ID0gbmV3IERhdGUoKTtcclxuICB2YXIgZXhwaXJlID0gbmV3IERhdGUoKTtcclxuICBpZiAobkRheXMgPT0gbnVsbCB8fCBuRGF5cyA9PSAwKSBuRGF5cyA9IDE7XHJcblxyXG4gIGV4cGlyZS5zZXRUaW1lKHRvZGF5LmdldFRpbWUoKSArIDM2MDAwMDAgKiAyNCAqIG5EYXlzKTtcclxuICBkb2N1bWVudC5jb29raWUgPSBjb29raWVOYW1lICsgXCI9XCIgKyBlc2NhcGUoY29va2llVmFsdWUpXHJcbiAgICArIFwiO3BhdGg9LztleHBpcmVzPVwiICsgZXhwaXJlWyd0b0dNVFN0cmluZyddKCk7XHJcbn1cclxuXHJcblxyXG4iXX0=