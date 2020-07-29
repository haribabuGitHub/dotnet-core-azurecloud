/**
 * @fileoverview added by tsickle
 * Generated from: lib/services/httpconfiguration/interceptor.service.ts
 * @suppress {checkTypes,constantProperty,extraRequire,missingOverride,missingReturn,unusedPrivateMembers,uselessCode} checked by tsc
 */
import { Injectable, Injector } from '@angular/core';
import { HttpHeaders, HttpResponse, HttpErrorResponse } from '@angular/common/http';
import { tap } from 'rxjs/operators';
import { MessageService } from '../toaster/message.service';
import { LoaderService } from '../spinner/loader.service';
import * as i0 from "@angular/core";
export class InterceptorService {
    /**
     * @param {?} injector
     */
    constructor(injector) {
        this.injector = injector;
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
            clientId: '' + localStorage.getItem('rma.csc.com.clientId') == null ?
                localStorage.getItem('rma.csc.com.clientId') : '0'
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
    { type: Injector }
];
/** @nocollapse */ InterceptorService.ngInjectableDef = i0.ɵɵdefineInjectable({ factory: function InterceptorService_Factory() { return new InterceptorService(i0.ɵɵinject(i0.INJECTOR)); }, token: InterceptorService, providedIn: "root" });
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
    InterceptorService.prototype.injector;
}
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaW50ZXJjZXB0b3Iuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJuZzovL2Fzc3VyZWNsYWltcy1jb21tb24vIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaW50ZXJjZXB0b3Iuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiOzs7OztBQUFBLE9BQU8sRUFBRSxVQUFVLEVBQUUsUUFBUSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQ3JELE9BQU8sRUFBbUIsV0FBVyxFQUFFLFlBQVksRUFBRSxpQkFBaUIsRUFBdUMsTUFBTSxzQkFBc0IsQ0FBQztBQUUxSSxPQUFPLEVBQWUsR0FBRyxFQUFFLE1BQU0sZ0JBQWdCLENBQUM7QUFFbEQsT0FBTyxFQUFFLGNBQWMsRUFBRSxNQUFNLDRCQUE0QixDQUFDO0FBQzVELE9BQU8sRUFBRSxhQUFhLEVBQUUsTUFBTSwyQkFBMkIsQ0FBQzs7QUFLMUQsTUFBTSxPQUFPLGtCQUFrQjs7OztJQUk3QixZQUNVLFFBQWtCO1FBQWxCLGFBQVEsR0FBUixRQUFRLENBQVU7UUFFMUIsSUFBSSxDQUFDLGNBQWMsR0FBRyxJQUFJLENBQUMsUUFBUSxDQUFDLEdBQUcsQ0FBQyxhQUFhLENBQUMsQ0FBQztRQUN2RCxJQUFJLENBQUMsV0FBVyxHQUFHLElBQUksQ0FBQyxRQUFRLENBQUMsR0FBRyxDQUFDLGNBQWMsQ0FBQyxDQUFDO0lBQ3ZELENBQUM7Ozs7OztJQUNELFNBQVMsQ0FBQyxPQUF5QixFQUFFLElBQWlCO1FBQ3BELElBQUksQ0FBQyxPQUFPLENBQUMsR0FBRyxDQUFDLFFBQVEsQ0FBQyxPQUFPLENBQUMsRUFBRTtZQUNsQyxJQUFJLENBQUMsY0FBYyxDQUFDLElBQUksRUFBRSxDQUFDO1NBQzVCOztjQUVLLE1BQU0sR0FBRyxJQUFJLFdBQVcsRUFBRTs7Y0FDMUIsVUFBVSxHQUFHO1lBQ2pCLGNBQWMsRUFBRSxrQkFBa0I7WUFDbEMsTUFBTSxFQUFFLGtCQUFrQjtZQUMxQixhQUFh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amVjdGFibGUsIEluamVjdG9yIH0gZnJvbSAnQGFuZ3VsYXIvY29yZSc7XHJcbmltcG9ydCB7IEh0dHBJbnRlcmNlcHRvciwgSHR0cEhlYWRlcnMsIEh0dHBSZXNwb25zZSwgSHR0cEVycm9yUmVzcG9uc2UsIEh0dHBSZXF1ZXN0LCBIdHRwSGFuZGxlciwgSHR0cEV2ZW50IH0gZnJvbSAnQGFuZ3VsYXIvY29tbW9uL2h0dHAnO1xyXG5pbXBvcnQgeyBPYnNlcnZhYmxlIH0gZnJvbSAncnhqcyc7XHJcbmltcG9ydCB7IG1hcCwgZmlsdGVyLCB0YXAgfSBmcm9tICdyeGpzL29wZXJhdG9ycyc7XHJcbmltcG9ydCB7IExvY2FsU3RvcmFnZVNlcnZpY2UgfSBmcm9tICdhbmd1bGFyLTItbG9jYWwtc3RvcmFnZSc7XHJcbmltcG9ydCB7IE1lc3NhZ2VTZXJ2aWNlIH0gZnJvbSAnLi4vdG9hc3Rlci9tZXNzYWdlLnNlcnZpY2UnO1xyXG5pbXBvcnQgeyBMb2FkZXJTZXJ2aWNlIH0gZnJvbSAnLi4vc3Bpbm5lci9sb2FkZXIuc2VydmljZSc7XHJcblxyXG5ASW5qZWN0YWJsZSh7XHJcbiAgcHJvdmlkZWRJbjogJ3Jvb3QnXHJcbn0pXHJcbmV4cG9ydCBjbGFzcyBJbnRlcmNlcHRvclNlcnZpY2UgaW1wbGVtZW50cyBIdHRwSW50ZXJjZXB0b3Ige1xyXG4gIHByaXZhdGUgX2xvY2Fsc3RvcmFnZTtcclxuICBwcml2YXRlIF9sb2dTZXJ2aWNlO1xyXG4gIHByaXZhdGUgX2xvYWRlclNlcnZpY2U7XHJcbiAgY29uc3RydWN0b3IoXHJcbiAgICBwcml2YXRlIGluamVjdG9yOiBJbmplY3RvcixcclxuICApIHtcclxuICAgIHRoaXMuX2xvYWRlclNlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChMb2FkZXJTZXJ2aWNlKTtcclxuICAgIHRoaXMuX2xvZ1NlcnZpY2UgPSB0aGlzLmluamVjdG9yLmdldChNZXNzYWdlU2VydmljZSk7XHJcbiAgfVxyXG4gIGludGVyY2VwdChyZXF1ZXN0OiBIdHRwUmVxdWVzdDxhbnk+LCBuZXh0OiBIdHRwSGFuZGxlcik6IE9ic2VydmFibGU8SHR0cEV2ZW50PGFueT4+IHtcclxuICAgIGlmICghcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgdGhpcy5fbG9hZGVyU2VydmljZS5zaG93KCk7XHJcbiAgICB9XHJcblxyXG4gICAgY29uc3QgaGVhZGVyID0gbmV3IEh0dHBIZWFkZXJzKCk7XHJcbiAgICBjb25zdCBoZWFkZXJKc29uID0ge1xyXG4gICAgICAnQ29udGVudC1UeXBlJzogJ2FwcGxpY2F0aW9uL2pzb24nLFxyXG4gICAgICBBY2NlcHQ6ICdhcHBsaWNhdGlvbi9qc29uJyxcclxuICAgICAgQXV0aG9yaXphdGlvbjogJ2JlYXJlciAnICsgKChsb2NhbFN0b3JhZ2UuZ2V0SXRlbSgncm1hLmNzYy5jb20uc2Vzc2lvbicpID09IG51bGwpID9cclxuICAgICAgICAnJyA6IGxvY2FsU3RvcmFnZS5nZXRJdGVtKCdybWEuY3NjLmNvbS5zZXNzaW9uJykucmVwbGFjZSgvXFxcIi9nLCAnJykpLFxyXG4gICAgICBjbGllbnRJZDogJycgKyBsb2NhbFN0b3JhZ2UuZ2V0SXRlbSgncm1hLmNzYy5jb20uY2xpZW50SWQnKSA9PSBudWxsID9cclxuICAgICAgICBsb2NhbFN0b3JhZ2UuZ2V0SXRlbSgncm1hLmNzYy5jb20uY2xpZW50SWQnKSA6ICcwJ1xyXG4gICAgfTtcclxuICAgIGNvbnN0IGhlYWRlcnNDb25maWcgPSBuZXcgSHR0cEhlYWRlcnMoaGVhZGVySnNvbik7XHJcblxyXG4gICAgcmVxdWVzdCA9IHJlcXVlc3QuY2xvbmUoe1xyXG4gICAgICBoZWFkZXJzOiBoZWFkZXJzQ29uZmlnXHJcbiAgICB9KTtcclxuXHJcbiAgICByZXR1cm4gbmV4dC5oYW5kbGUocmVxdWVzdCkucGlwZShcclxuICAgICAgdGFwKGV2ID0+IHtcclxuICAgICAgICBpZiAoZXYudHlwZSAhPT0gMCAmJiAhcmVxdWVzdC51cmwuZW5kc1dpdGgoJy5qc29uJykpIHtcclxuICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgaWYgKGV2LnR5cGUgPT09IDQgJiYgZXZbJ2JvZHknXSAhPT0gdW5kZWZpbmVkICYmIGV2Wydib2R5J10uZXJyb3JzICE9PSB1bmRlZmluZWQgJiYgZXZbJ2JvZHknXS5lcnJvcnMgIT09IG51bGwpIHtcclxuICAgICAgICAgICAgZXZbJ2JvZHknXS5lcnJvcnMuZm9yRWFjaChlcnIgPT4ge1xyXG4gICAgICAgICAgICAgIGlmIChlcnIudHlwZSA9PT0gMikge1xyXG4gICAgICAgICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihlcnIubWVzc2FnZSwgJycpO1xyXG4gICAgICAgICAgICAgIH1cclxuICAgICAgICAgICAgfSk7XHJcbiAgICAgICAgICB9XHJcbiAgICAgICAgfSBlbHNlIGlmIChldi50eXBlID09PSAyICYmICFyZXF1ZXN0LnVybC5lbmRzV2l0aCgnLmpzb24nKSkge1xyXG4gICAgICAgICAgdGhpcy5fbG9nU2VydmljZS5FcnJvcihldik7XHJcbiAgICAgICAgfVxyXG4gICAgICAgIGlmIChldiBpbnN0YW5jZW9mIEh0dHBSZXNwb25zZSkge1xyXG4gICAgICAgIH1cclxuICAgICAgfSwgZXJyb3IgPT4ge1xyXG4gICAgICAgIGlmIChlcnJvciBpbnN0YW5jZW9mIEh0dHBFcnJvclJlc3BvbnNlKSB7XHJcbiAgICAgICAgICBpZiAoZXJyb3IudXJsLmluZGV4T2YoJ2NvbmZpZy5qc29uJykgPCAwKSB7XHJcbiAgICAgICAgICAgIC8vIHRzbGludDpkaXNhYmxlLW5leHQtbGluZTogbm8tc2hhZG93ZWQtdmFyaWFibGVcclxuICAgICAgICAgICAgLy8vY29uc3QgaGVhZGVyOiBzdHJpbmcgPSBlcnJvci5zdGF0dXMgKyAnOiAnICsgZXJyb3Iuc3RhdHVzVGV4dDtcclxuICAgICAgICAgICAgY29uc3QgbWVzc2FnZTogc3RyaW5nID0gZXJyb3IuZXJyb3IudGl0bGUgPT09IHVuZGVmaW5lZCA/IGVycm9yLmVycm9yIDogZXJyb3IuZXJyb3IudGl0bGU7XHJcbiAgICAgICAgICAgIHRoaXMuX2xvYWRlclNlcnZpY2UuaGlkZSgpO1xyXG4gICAgICAgICAgICB0aGlzLl9sb2dTZXJ2aWNlLkVycm9yKG1lc3NhZ2UsICcnKTtcclxuICAgICAgICAgIH1cclxuICAgICAgICB9XHJcblxyXG4gICAgICB9KVxyXG4gICAgKTtcclxuXHJcblxyXG4gIH1cclxuXHJcbn1cclxuIl19