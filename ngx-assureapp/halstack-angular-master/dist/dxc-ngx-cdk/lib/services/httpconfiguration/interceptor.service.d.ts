import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { Injector } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent, HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { LocalStorageService } from '../../services/localstorage/dxc-localstorage.service';
import { CookieService } from 'ngx-cookie-service';
import { Router } from '@angular/router';
export declare class InterceptorService implements HttpInterceptor {
    private http;
    private injector;
    private _localStorageService;
    private config;
    private cookieService;
    private router;
    private _localstorage;
    private _logService;
    private _loaderService;
    private _prefixChild;
    constructor(http: HttpClient, injector: Injector, _localStorageService: LocalStorageService, config: ConfigurationsetupService, cookieService: CookieService, router: Router);
    intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>>;
    processRequest: () => void;
}
