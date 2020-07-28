import { Injectable, Injector } from '@angular/core';
import { HttpInterceptor, HttpHeaders, HttpResponse, HttpErrorResponse, HttpRequest, HttpHandler, HttpEvent } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map, filter, tap } from 'rxjs/operators';
import { LocalStorageService } from 'angular-2-local-storage';
import { MessageService } from '../toaster/message.service';
import { LoaderService } from '../spinner/loader.service';

@Injectable({
  providedIn: 'root'
})
export class InterceptorService implements HttpInterceptor {
  private _localstorage;
  private _logService;
  private _loaderService;
  constructor(
    private injector: Injector,
  ) {
    this._loaderService = this.injector.get(LoaderService);
    this._logService = this.injector.get(MessageService);
  }
  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    if (!request.url.endsWith('.json')) {
      this._loaderService.show();
    }

    const header = new HttpHeaders();
    const headerJson = {
      'Content-Type': 'application/json',
      Accept: 'application/json',
      Authorization: 'bearer ' + ((localStorage.getItem('rma.csc.com.session') == null) ?
        '' : localStorage.getItem('rma.csc.com.session').replace(/\"/g, '')),
      clientId: '' + localStorage.getItem('rma.csc.com.clientId') == null ?
        localStorage.getItem('rma.csc.com.clientId') : '0'
      // userName: localStorage.getItem('rma.csc.com.userName').replace(/\"/g, ''),
      // dsnName: localStorage.getItem('rma.csc.com.currentDSN').replace(/\"/g, '')
    };
    const headersConfig = new HttpHeaders(headerJson);

    request = request.clone({
      headers: headersConfig
    });

    return next.handle(request).pipe(
      tap(ev => {
        if (ev.type !== 0 && !request.url.endsWith('.json')) {
          this._loaderService.hide();
          if (ev.type === 4 && ev['body'] !== undefined && ev['body'].errors !== undefined) {
            ev['body'].errors.forEach(err => {
              if (err.type === 2) {
                this._logService.Error(err.message, '');
              }
            });
          }
        } else if (ev.type === 2 && !request.url.endsWith('.json')) {
          this._logService.Error(ev);
        }
        if (ev instanceof HttpResponse) {
        }
      }, error => {
        if (error instanceof HttpErrorResponse) {
          if (error.url.indexOf('config.json') < 0) {
            // tslint:disable-next-line: no-shadowed-variable
            ///const header: string = error.status + ': ' + error.statusText;
            const message: string = error.error.title === undefined ? error.error : error.error.title;
            this._loaderService.hide();
            this._logService.Error(message, '');
          }
        }

      })
    );


  }

}
