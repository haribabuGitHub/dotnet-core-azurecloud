import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
export declare class HttpcallService {
    private http;
    constructor(http: HttpClient);
    get<T>(url: string, paramsQ?: HttpParams): Observable<T>;
    post<T>(url: string, body: any, paramsQ?: HttpParams): Observable<T>;
    put<T>(url: string, body: any): Observable<T>;
    delete<T>(url: string): Observable<T>;
    patch<T>(url: string, body: string): Observable<T>;
}
