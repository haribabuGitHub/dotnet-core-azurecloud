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
import * as i0 from "@angular/core";
import * as i1 from "@angular/common/http";
import * as i2 from "angular-2-local-storage";
import * as i3 from "../startup/configurationsetup.service";
import * as i4 from "ngx-cookie-service";
export class InterceptorService {
    /**
     * @param {?} http
     * @param {?} injector
     * @param {?} _localStorageService
     * @param {?} config
     * @param {?} cookieService
     */
    constructor(http, injector, _localStorageService, config, cookieService) {
        this.http = http;
        this.injector = injector;
        this._localStorageService = _localStorageService;
        this.config = config;
        this.cookieService = cookieService;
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
        }
        /** @type {?} */
        const header = new HttpHeaders();
        /** @type {?} */
        const headerJson = {
            'Content-Type': 'application/json',
            Accept: 'application/json',
            Authorization: 'bearer ' + ((localStorage.getItem('rma.csc.com.session') == null) ?
                '' : localStorage.getItem('rma.csc.com.session').replace(/\"/g, '')),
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
                    /** @type {?} */
                    const message = error.error.title === undefined ? error.error : error.error.title;
                    this._loaderService.hide();
                    this._logService.Error(message, '');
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
    { type: CookieService }
];
/** @nocollapse */ InterceptorService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function InterceptorService_Factory() { return new InterceptorService(i0.ɵɵinject(i1.HttpClient), i0.ɵɵinject(i0.INJECTOR), i0.ɵɵinject(i2.LocalStorageService), i0.ɵɵinject(i3.ConfigurationsetupService), i0.ɵɵinject(i4.CookieService)); }, token: InterceptorService, providedIn: "root" });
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
        + ";path=/;expires=" + expire.toString();
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaW50ZXJjZXB0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSx5QkFBeUIsRUFBRSxNQUFNLHlDQUF5QyxDQUFDO0FBQ3BGLE9BQU8sRUFBRSxVQUFVLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JELE9BQU8sRUFBbUIsV0FBVyxFQUFFLFlBQVksRUFBRSxpQkFBaUIsRUFBdUMsVUFBVSxFQUFFLE1BQU0sc0JBQXNCLENBQUM7QUFFdEosT0FBTyxFQUFlLEdBQUcsRUFBRSxNQUFNLGdCQUFnQixDQUFDO0FBQ2xELE9BQU8sRUFBRSxtQkFBbUIsRUFBRSxNQUFNLHlCQUF5QixDQUFDO0FBQzlELE9BQU8sRUFBRSxjQUFjLEVBQUUsTUFBTSw0QkFBNEIsQ0FBQztBQUM1RCxPQUFPLEVBQUUsYUFBYSxFQUFFLE1BQU0sMkJBQTJCLENBQUM7QUFDMUQsT0FBTyxFQUFFLGFBQWEsRUFBRSxNQUFNLG9CQUFvQixDQUFDOzs7Ozs7QUFLbkQsTUFBTSxPQUFPLGtCQUFrQjs7Ozs7Ozs7SUFJN0IsWUFDVSxJQUFnQixFQUNoQixRQUFrQixFQUNsQixvQkFBeUMsRUFDekMsTUFBaUMsRUFDakMsYUFBNEI7UUFKNUIsU0FBSSxHQUFKLElBQUksQ0FBWTtRQUNoQixhQUFRLEdBQVIsUUFBUSxDQUFVO1FBQ2xCLHlCQUFvQixHQUFwQixvQkFBb0IsQ0FBcUI7UUFDekMsV0FBTSxHQUFOLE1BQU0sQ0FBMkI7UUFDakMsa0JBQWEsR0FBYixhQUFhLENBQWU7UUFFcEMsSUFBSSxDQUFDLGNBQWMsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDLEdBQUcsQ0FBQyxhQUFhLENBQUMsQ0FBQztRQUN2RCxJQUFJLENBQUMsV0FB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OztJQUMxQixrREFBaUQ7Ozs7O0lBQ2pELG9DQUF5Qzs7Ozs7SUFDekMsMkNBQW9DOzs7Ozs7OztBQTJFeEMsU0FBUyxTQUFTLENBQUMsVUFBVSxFQUFFLFdBQVcsRUFBRSxLQUFLOztRQUMzQyxLQUFLLEdBQUcsSUFBSSxJQUFJLEVBQUU7O1FBQ2xCLE1BQU0sR0FBRyxJQUFJLElBQUksRUFBRTtJQUN2QixJQUFJLEtBQUssSUFBSSxJQUFJLElBQUksS0FBSyxJQUFJLENBQUM7UUFBRSxLQUFLLEdBQUcsQ0FBQyxDQUFDO0lBRTNDLE1BQU0sQ0FBQyxPQUFPLENBQUMsS0FBSyxDQUFDLE9BQU8sRUFBRSxHQUFHLE9BQU8sR0FBRyxFQUFFLEdBQUcsS0FBSyxDQUFDLENBQUM7SUFDdkQsUUFBUSxDQUFDLE1BQU0sR0FBRyxVQUFVLEdBQUcsR0FBRyxHQUFHLE1BQU0sQ0FBQyxXQUFXLENBQUM7VUFDcEQsa0JBQWtCLEdBQUcsTUFBTSxDQUFDLFFBQVEsRUFBRSxDQUFDO0FBQzdDLENBQUMiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBDb25maWd1cmF0aW9uc2V0dXBTZXJ2aWNlIH0gZnJvbSAnLi8uLi9zdGFydHVwL2NvbmZpZ3VyYXRpb25zZXR1cC5zZXJ2aWNlJztcclxuaW1wb3J0IHsgSW5qZWN0YWJsZSwgSW5qZWN0b3IgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSHR0cEludGVyY2VwdG9yLCBIdHRwSGVhZGVycywgSHR0cFJlc3BvbnNlLCBIdHRwRXJyb3JSZXNwb25zZSwgSHR0cFJlcXVlc3QsIEh0dHBIYW5kbGVyLCBIdHRwRXZlbnQsIEh0dHBDbGllbnQgfSBmcm9tICdAYW5ndWxhci9jb21tb24vaHR0cCc7XHJcbmltcG9ydCB7IE9ic2VydmFibGUgfSBmcm9tICdyeGpzJztcclxuaW1wb3J0IHsgbWFwLCBmaWx0ZXIsIHRhcCB9IGZyb20gJ3J4anMvb3BlcmF0b3JzJztcclxuaW1wb3J0IHsgTG9jYWxTdG9yYWdlU2VydmljZSB9IGZyb20gJ2FuZ3VsYXItMi1sb2NhbC1zdG9yYWdlJztcclxuaW1wb3J0IHsgTWVzc2FnZVNlcnZpY2UgfSBmcm9tICcuLi90b2FzdGVyL21lc3NhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IExvYWRlclNlcnZpY2UgfSBmcm9tICcuLi9zcGlubmVyL2xvYWRlci5zZXJ2aWNlJztcclxuaW1wb3J0IHsgQ29va2llU2VydmljZSB9IGZyb20gJ25neC1jb29raWUtc2VydmljZSc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBJbnRlcmNlcHRvclNlcnZpY2UgaW1wbGVtZW50cyBIdHRwSW50ZXJjZXB0b3Ige1xyXG4gIHByaXZhdGUgX2xvY2Fsc3RvcmFnZTtcclxuICBwcml2YXRlIF9sb2dTZXJ2aWNlO1xyXG4gIHByaXZhdGUgX2xvYWRlclNlcnZpY2U7XHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGh0dHA6IEh0dHBDbGllbnQsXHJcbiAgICBwcml2YXRlIGluamVjdG9yOiBJbmplY3RvcixcclxuICAgIHByaXZhdGUgX2xvY2FsU3RvcmFnZVNlcnZpY2U6IExvY2FsU3RvcmFnZVNlcnZpY2UsXHJcbiAgICBwcml2YXRlIGNvbmZpZzogQ29uZmlndXJhdGlvbnNldHVwU2VydmljZSxcclxuICAgIHByaXZhdGUgY29va2llU2VydmljZTogQ29va2llU2VydmljZVxyXG4gICkge1xyXG4gICAgdGhpcy5fbG9hZGVyU2VydmljZSA9IHRoaXMuaW5qZWN0b3IuZ2V0KExvYWRlclNlcnZpY2UpO1xyXG4gICAgdGhpcy5fbG9nU2VydmljZSA9IHRoaXMuaW5qZWN0b3IuZ2V0KE1lc3NhZ2VTZXJ2aWNlKTtcclxuICB9XHJcbiAgaW50ZXJjZXB0KHJlcXVlc3Q6IEh0dHBSZXF1ZXN0PGFueT4sIG5leHQ6IEh0dHBIYW5kbGVyKTogT2JzZXJ2YWJsZTxIdHRwRXZlbnQ8YW55Pj4ge1xyXG4gICAgaWYgKCFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICB0aGlzLl9sb2FkZXJTZXJ2aWNlLnNob3coKTtcclxuICAgIH1cclxuXHJcbiAgICBjb25zdCBoZWFkZXIgPSBuZXcgSHR0cEhlYWRlcnMoKTtcclxuICAgIGNvbnN0IGhlYWRlckpzb24gPSB7XHJcbiAgICAgICdDb250ZW50LVR5cGUnOiAnYXBwbGljYXRpb24vanNvbicsXHJcbiAgICAgIEFjY2VwdDogJ2FwcGxpY2F0aW9uL2pzb24nLFxyXG4gICAgICBBdXRob3JpemF0aW9uOiAnYmVhcmVyICcgKyAoKGxvY2FsU3RvcmFnZS5nZXRJdGVtKCdybWEuY3NjLmNvbS5zZXNzaW9uJykgPT0gbnVsbCkgP1xyXG4gICAgICAgICcnIDogbG9jYWxTdG9yYWdlLmdldEl0ZW0oJ3JtYS5jc2MuY29tLnNlc3Npb24nKS5yZXBsYWNlKC9cXFwiL2csICcnKSksXHJcbiAgICAgIC8vIGNsaWVudElkOiAnJyArIGxvY2FsU3RvcmFnZS5nZXRJdGVtKCdybWEuY3NjLmNvbS5jbGllbnRJZCcpID09IG51bGwgP1xyXG4gICAgICAvLyAgIGxvY2FsU3RvcmFnZS5nZXRJdGVtKCdybWEuY3NjLmNvbS5jbGllbnRJZCcpIDogJzAnXHJcbiAgICB9O1xyXG4gICAgY29uc3QgaGVhZGVyc0NvbmZpZyA9IG5ldyBIdHRwSGVhZGVycyhoZWFkZXJKc29uKTtcclxuXHJcbiAgICByZXF1ZXN0ID0gcmVxdWVzdC5jbG9uZSh7XHJcbiAgICAgIGhlYWRlcnM6IGhlYWRlcnNDb25maWdcclxuICAgIH0pO1xyXG5cclxuICAgIHJldHVybiBuZXh0LmhhbmRsZShyZXF1ZXN0KS5waXBlKFxyXG4gICAgICB0YXAoZXYgPT4ge1xyXG4gICAgICAgIGlmIChldi50eXBlICE9PSAwICYmICFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5oaWRlKCk7XHJcbiAgICAgICAgICBpZiAoZXYudHlwZSA9PT0gNCAmJiBldlsnYm9keSddICE9PSB1bmRlZmluZWQgJiYgZXZbJ2JvZHknXS5lcnJvcnMgIT09IHVuZGVmaW5lZCAmJiBldlsnYm9keSddLmVycm9ycyAhPT0gbnVsbCkge1xyXG4gICAgICAgICAgICBldlsnYm9keSddLmVycm9ycy5mb3JFYWNoKGVyciA9PiB7XHJcbiAgICAgICAgICAgICAgaWYgKGVyci50eXBlID09PSAyKSB7XHJcbiAgICAgICAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGVyci5tZXNzYWdlLCAnJyk7XHJcbiAgICAgICAgICAgICAgfVxyXG4gICAgICAgICAgICB9KTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9IGVsc2UgaWYgKGV2LnR5cGUgPT09IDIgJiYgIXJlcXVlc3QudXJsLmVuZHNXaXRoKCcuanNvbicpKSB7XHJcbiAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKGV2KTtcclxuICAgICAgICB9XHJcbiAgICAgICAgaWYgKCFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdHJ5IHtcclxuICAgICAgICAgICAgY29uc3Qgc2Vzc2lvblRpbWVEYXRhID0gdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ1RpbWVPdXRTZXR0aW5ncycpO1xyXG4gICAgICAgICAgICBjb25zdCB0aW1lb3V0ID0gKHNlc3Npb25UaW1lRGF0YSAhPT0gdW5kZWZpbmVkICYmIHNlc3Npb25UaW1lRGF0YSAhPSBudWxsKSA/IHNlc3Npb25UaW1lRGF0YVswXSA6XHJcbiAgICAgICAgICAgICAgdGhpcy5jb25maWcuY29uZmlnc2VydmljZS5USU1FT1VUO1xyXG4gICAgICAgICAgICBjb25zdCBjb29raWVXYXJuaW5nTWVzc2FnZSA9IHRoaXMuY29va2llU2VydmljZS5nZXQoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJyk7XHJcbiAgICAgICAgICAgIGlmIChjb29raWVXYXJuaW5nTWVzc2FnZSAhPT0gdW5kZWZpbmVkKSB7XHJcbiAgICAgICAgICAgICAgaWYgKHBhcnNlSW50KGNvb2tpZVdhcm5pbmdNZXNzYWdlKSA8IHRpbWVvdXQgLyAyKSB7XHJcbiAgICAgICAgICAgICAgICBTZXRDb29raWUoJ2Nvb2tpZVdhcm5pbmdNZXNzYWdlJywgdGltZW91dCAtIDEsIDEpO1xyXG4gICAgICAgICAgICAgICAgdGhpcy5odHRwLnBvc3QodGhpcy5jb25maWcuY29uZmlnc2VydmljZS5TRVJWRVIuUk1VSVNFUlZFUiArICcvUk1YUG9ydGFsL0FzeW5jcmhvbm91c0NhbGxCYWNrLmFzcHgvUmVuZXdBdXRoVGlja2V0RnJvbVVYJywgeyBtZXNzYWdlOiAnUmVuZXcgQXV0aCBUaWNrZXQnIH0pO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfVxyXG4gICAgICAgICAgfSBjYXRjaCAoZXgpIHtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICAgIGlmIChldiBpbnN0YW5jZW9mIEh0dHBSZXNwb25zZSkge1xyXG4gICAgICAgIH1cclxuICAgICAgfSwgZXJyb3IgPT4ge1xyXG4gICAgICAgIGlmIChlcnJvciBpbnN0YW5jZW9mIEh0dHBFcnJvclJlc3BvbnNlKSB7XHJcbiAgICAgICAgICBpZiAoZXJyb3IudXJsLmluZGV4T2YoJ2NvbmZpZy5qc29uJykgPCAwKSB7XHJcbiAgICAgICAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc2hhZG93ZWQtdmFyaWFibGVcclxuICAgICAgICAgICAgLy8vY29uc3QgaGVhZGVyOiBzdHJpbmcgPSBlcnJvci5zdGF0dXMgKyAnOiAnICsgZXJyb3Iuc3RhdHVzVGV4dDtcclxuICAgICAgICAgICAgY29uc3QgbWVzc2FnZTogc3RyaW5nID0gZXJyb3IuZXJyb3IudGl0bGUgPT09IHVuZGVmaW5lZCA/IGVycm9yLmVycm9yIDogZXJyb3IuZXJyb3IudGl0bGU7XHJcbiAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKG1lc3NhZ2UsICcnKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICB9KVxyXG4gICAgKTtcclxuXHJcblxyXG4gIH1cclxuXHJcbn1cclxuZnVuY3Rpb24gU2V0Q29va2llKGNvb2tpZU5hbWUsIGNvb2tpZVZhbHVlLCBuRGF5cykge1xyXG4gIHZhciB0b2RheSA9IG5ldyBEYXRlKCk7XHJcbiAgdmFyIGV4cGlyZSA9IG5ldyBEYXRlKCk7XHJcbiAgaWYgKG5EYXlzID09IG51bGwgfHwgbkRheXMgPT0gMCkgbkRheXMgPSAxO1xyXG5cclxuICBleHBpcmUuc2V0VGltZSh0b2RheS5nZXRUaW1lKCkgKyAzNjAwMDAwICogMjQgKiBuRGF5cyk7XHJcbiAgZG9jdW1lbnQuY29va2llID0gY29va2llTmFtZSArIFwiPVwiICsgZXNjYXBlKGNvb2tpZVZhbHVlKVxyXG4gICAgKyBcIjtwYXRoPS87ZXhwaXJlcz1cIiArIGV4cGlyZS50b1N0cmluZygpO1xyXG59XHJcbiJdfQ==