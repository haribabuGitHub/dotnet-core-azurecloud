import { LocalStorageService } from '../../services/localstorage/dxc-localstorage.service';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
export declare class HttpcallService {
    private http;
    private _localStorageService;
    constructor(http: HttpClient, _localStorageService: LocalStorageService);
    get<T>(url: string, paramsQ?: HttpParams): Observable<T>;
    post<T>(url: string, body: any, paramsQ?: HttpParams): Observable<T>;
    put<T>(url: string, body: any): Observable<T>;
    delete<T>(url: string): Observable<T>;
    patch<T>(url: string, body: string): Observable<T>;
    getWithHeaders<T>(url: string, optionsData?: object): Observable<T>;
    postWithHeaders<T>(url: string, body: any, optionsData?: object): Observable<T>;
    processExecution: () => void;
}
