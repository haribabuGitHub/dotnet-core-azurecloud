import { LocalStorageService } from '../../services/localstorage/dxc-localstorage.service';
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import * as i0 from "@angular/core";
import * as i1 from "@angular/common/http";
import * as i2 from "../localstorage/dxc-localstorage.service";
export class HttpcallService {
    constructor(http, _localStorageService) {
        this.http = http;
        this._localStorageService = _localStorageService;
        this.processExecution = () => {
            if (sessionStorage.getItem('session') != null &&
                (this._localStorageService.get('session') == null ||
                    this._localStorageService.get('session') === '')) {
                this._localStorageService.set('session', sessionStorage.getItem('session'));
            }
            if (this._localStorageService.get('session') != null &&
                sessionStorage.getItem('session') == null) {
                //Now we remove localStorage for session if sessionStorage does not have session
                this._localStorageService.remove('session');
            }
            if ((this._localStorageService.get('session') != null && sessionStorage.getItem('session') != null) && (this._localStorageService.get('session') != sessionStorage.getItem('session'))) {
                sessionStorage.setItem('session', this._localStorageService.get('session'));
            }
        };
    }
    get(url, paramsQ) {
        this.processExecution();
        return this.http.get(url, { params: paramsQ });
    }
    post(url, body, paramsQ) {
        this.processExecution();
        return this.http.post(url, body, { params: paramsQ });
    }
    put(url, body) {
        this.processExecution();
        return this.http.put(url, body);
    }
    delete(url) {
        this.processExecution();
        return this.http.delete(url);
    }
    patch(url, body) {
        this.processExecution();
        return this.http.patch(url, body);
    }
    getWithHeaders(url, optionsData) {
        return this.http.get(url, optionsData);
    }
    postWithHeaders(url, body, optionsData) {
        return this.http.post(url, body, optionsData);
    }
}
HttpcallService.ɵprov = i0.ɵɵdefineInjectable({ factory: function HttpcallService_Factory() { return new HttpcallService(i0.ɵɵinject(i1.HttpClient), i0.ɵɵinject(i2.LocalStorageService)); }, token: HttpcallService, providedIn: "root" });
HttpcallService.decorators = [
    { type: Injectable, args: [{
                providedIn: 'root'
            },] }
];
HttpcallService.ctorParameters = () => [
    { type: HttpClient },
    { type: LocalStorageService }
];
//# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJmaWxlIjoiaHR0cGNhbGwuc2VydmljZS5qcyIsInNvdXJjZVJvb3QiOiJDOi9Qcm9qZWN0L0Fzc3VyZUNsYWltc0Rldi9Bc3N1cmVDbGFpbXNEZXYvbmd4LWFzc3VyZWFwcC9oYWxzdGFjay1hbmd1bGFyLW1hc3Rlci9wcm9qZWN0cy9keGMtbmd4LWNkay9zcmMvIiwic291cmNlcyI6WyJsaWIvc2VydmljZXMvaHR0cGNvbmZpZ3VyYXRpb24vaHR0cGNhbGwuc2VydmljZS50cyJdLCJuYW1lcyI6W10sIm1hcHBpbmdzIjoiQUFBQSxPQUFPLEVBQUUsbUJBQW1CLEVBQUUsTUFBTSxzREFBc0QsQ0FBQztBQUMzRixPQUFPLEVBQUUsVUFBVSxFQUFFLE1BQU0sZUFBZSxDQUFDO0FBQzNDLE9BQU8sRUFBRSxVQUFVLEVBQWMsTUFBTSxzQkFBc0IsQ0FBQzs7OztBQU05RCxNQUFNLE9BQU8sZUFBZTtJQUUxQixZQUFvQixJQUFnQixFQUFVLG9CQUF5QztRQUFuRSxTQUFJLEdBQUosSUFBSSxDQUFZO1FBQVUseUJBQW9CLEdBQXBCLG9CQUFvQixDQUFxQjtRQW9DdkYscUJBQWdCLEdBQUcsR0FBRyxFQUFFO1lBQ3RCLElBQUksY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJO2dCQUMzQyxDQUFDLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxDQUFDLElBQUksSUFBSTtvQkFDL0MsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUMsS0FBSyxFQUFFLENBQUMsRUFBRTtnQkFDcEQsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLEVBQUUsY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsQ0FBQyxDQUFDO2FBQzdFO1lBRUQsSUFBSSxJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsQ0FBQyxJQUFJLElBQUk7Z0JBQ2xELGNBQWMsQ0FBQyxPQUFPLENBQUMsU0FBUyxDQUFDLElBQUksSUFBSSxFQUFFO2dCQUMzQyxnRkFBZ0Y7Z0JBQ2hGLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxNQUFNLENBQUMsU0FBUyxDQUFDLENBQUM7YUFDN0M7WUFFRCxJQUFJLENBQUMsSUFBSSxDQUFDLG9CQUFvQixDQUFDLEdBQUcsQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJLElBQUksY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsSUFBSSxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBQyxvQkFBb0IsQ0FBQyxHQUFHLENBQUMsU0FBUyxDQUFDLElBQUksY0FBYyxDQUFDLE9BQU8sQ0FBQyxTQUFTLENBQUMsQ0FBQyxFQUFFO2dCQUN0TCxjQUFjLENBQUMsT0FBTyxDQUFDLFNBQVMsRUFBRSxJQUFJLENBQUMsb0JBQW9CLENBQUMsR0FBRyxDQUFDLFNBQVMsQ0FBQyxDQUFDLENBQUM7YUFDN0U7UUFFSCxDQUFDLENBQUE7SUFuREQsQ0FBQztJQUNELEdBQUcsQ0FBSSxHQUFXLEVBQUUsT0FBb0I7UUFDdEMsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLEdBQUcsQ0FBSSxHQUFHLEVBQUUsRUFBRSxNQUFNLEVBQUUsT0FBTyxFQUFFLENBQUMsQ0FBQztJQUNwRCxDQUFDO0lBRUQsSUFBSSxDQUFJLEdBQVcsRUFBRSxJQUFTLEVBQUUsT0FBb0I7UUFDbEQsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLElBQUksQ0FBSSxHQUFHLEVBQUUsSUFBSSxFQUFFLEVBQUUsTUFBTSxFQUFFLE9BQU8sRUFBRSxDQUFDLENBQUM7SUFDM0QsQ0FBQztJQUVELEdBQUcsQ0FBSSxHQUFXLEVBQUUsSUFBUztRQUMzQixJQUFJLENBQUMsZ0JBQWdCLEVBQUUsQ0FBQztRQUN4QixPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsR0FBRyxDQUFJLEdBQUcsRUFBRSxJQUFJLENBQUMsQ0FBQztJQUNyQyxDQUFDO0lBRUQsTUFBTSxDQUFJLEdBQVc7UUFDbkIsSUFBSSxDQUFDLGdCQUFnQixFQUFFLENBQUM7UUFDeEIsT0FBTyxJQUFJLENBQUMsSUFBSSxDQUFDLE1BQU0sQ0FBSSxHQUFHLENBQUMsQ0FBQztJQUNsQyxDQUFDO0lBRUQsS0FBSyxDQUFJLEdBQVcsRUFBRSxJQUFZO1FBQ2hDLElBQUksQ0FBQyxnQkFBZ0IsRUFBRSxDQUFDO1FBQ3hCLE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxLQUFLLENBQUksR0FBRyxFQUFFLElBQUksQ0FBQyxDQUFDO0lBQ3ZDLENBQUM7SUFFRCxjQUFjLENBQUksR0FBVyxFQUFFLFdBQW9CO1FBQ2pELE9BQU8sSUFBSSxDQUFDLElBQUksQ0FBQyxHQUFHLENBQUksR0FBRyxFQUFFLFdBQVcsQ0FBQyxDQUFDO0lBQzVDLENBQUM7SUFFRCxlQUFlLENBQUksR0FBVyxFQUFFLElBQVMsRUFBRSxXQUFvQjtRQUM3RCxPQUFPLElBQUksQ0FBQyxJQUFJLENBQUMsSUFBSSxDQUFJLEdBQUcsRUFBRSxJQUFJLEVBQUUsV0FBVyxDQUFDLENBQUM7SUFDbkQsQ0FBQzs7OztZQXZDRixVQUFVLFNBQUM7Z0JBQ1YsVUFBVSxFQUFFLE1BQU07YUFDbkI7OztZQUxRLFVBQVU7WUFGVixtQkFBbUIiLCJzb3VyY2VzQ29udGVudCI6WyJpbXBvcnQgeyBMb2NhbFN0b3JhZ2VTZXJ2aWNlIH0gZnJvbSAnLi4vLi4vc2VydmljZXMvbG9jYWxzdG9yYWdlL2R4Yy1sb2NhbHN0b3JhZ2Uuc2VydmljZSc7XHJcbmltcG9ydCB7IEluamVjdGFibGUgfSBmcm9tICdAYW5ndWxhci9jb3JlJztcclxuaW1wb3J0IHsgSHR0cENsaWVudCwgSHR0cFBhcmFtcyB9IGZyb20gJ0Bhbmd1bGFyL2NvbW1vbi9odHRwJztcclxuaW1wb3J0IHsgT2JzZXJ2YWJsZSB9IGZyb20gJ3J4anMnO1xyXG5cclxuQEluamVjdGFibGUoe1xyXG4gIHByb3ZpZGVkSW46ICdyb290J1xyXG59KVxyXG5leHBvcnQgY2xhc3MgSHR0cGNhbGxTZXJ2aWNlIHtcclxuXHJcbiAgY29uc3RydWN0b3IocHJpdmF0ZSBodHRwOiBIdHRwQ2xpZW50LCBwcml2YXRlIF9sb2NhbFN0b3JhZ2VTZXJ2aWNlOiBMb2NhbFN0b3JhZ2VTZXJ2aWNlKSB7XHJcblxyXG4gIH1cclxuICBnZXQ8VD4odXJsOiBzdHJpbmcsIHBhcmFtc1E/OiBIdHRwUGFyYW1zKTogT2JzZXJ2YWJsZTxUPiB7XHJcbiAgICB0aGlzLnByb2Nlc3NFeGVjdXRpb24oKTtcclxuICAgIHJldHVybiB0aGlzLmh0dHAuZ2V0PFQ+KHVybCwgeyBwYXJhbXM6IHBhcmFtc1EgfSk7XHJcbiAgfVxyXG5cclxuICBwb3N0PFQ+KHVybDogc3RyaW5nLCBib2R5OiBhbnksIHBhcmFtc1E/OiBIdHRwUGFyYW1zKTogT2JzZXJ2YWJsZTxUPiB7XHJcbiAgICB0aGlzLnByb2Nlc3NFeGVjdXRpb24oKTtcclxuICAgIHJldHVybiB0aGlzLmh0dHAucG9zdDxUPih1cmwsIGJvZHksIHsgcGFyYW1zOiBwYXJhbXNRIH0pO1xyXG4gIH1cclxuXHJcbiAgcHV0PFQ+KHVybDogc3RyaW5nLCBib2R5OiBhbnkpOiBPYnNlcnZhYmxlPFQ+IHtcclxuICAgIHRoaXMucHJvY2Vzc0V4ZWN1dGlvbigpO1xyXG4gICAgcmV0dXJuIHRoaXMuaHR0cC5wdXQ8VD4odXJsLCBib2R5KTtcclxuICB9XHJcblxyXG4gIGRlbGV0ZTxUPih1cmw6IHN0cmluZyk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgdGhpcy5wcm9jZXNzRXhlY3V0aW9uKCk7XHJcbiAgICByZXR1cm4gdGhpcy5odHRwLmRlbGV0ZTxUPih1cmwpO1xyXG4gIH1cclxuXHJcbiAgcGF0Y2g8VD4odXJsOiBzdHJpbmcsIGJvZHk6IHN0cmluZyk6IE9ic2VydmFibGU8VD4ge1xyXG4gICAgdGhpcy5wcm9jZXNzRXhlY3V0aW9uKCk7XHJcbiAgICByZXR1cm4gdGhpcy5odHRwLnBhdGNoPFQ+KHVybCwgYm9keSk7XHJcbiAgfVxyXG5cclxuICBnZXRXaXRoSGVhZGVyczxUPih1cmw6IHN0cmluZywgb3B0aW9uc0RhdGE/OiBvYmplY3QpOiBPYnNlcnZhYmxlPFQ+IHtcclxuICAgIHJldHVybiB0aGlzLmh0dHAuZ2V0PFQ+KHVybCwgb3B0aW9uc0RhdGEpO1xyXG4gIH1cclxuXHJcbiAgcG9zdFdpdGhIZWFkZXJzPFQ+KHVybDogc3RyaW5nLCBib2R5OiBhbnksIG9wdGlvbnNEYXRhPzogb2JqZWN0KTogT2JzZXJ2YWJsZTxUPiB7XHJcbiAgICByZXR1cm4gdGhpcy5odHRwLnBvc3Q8VD4odXJsLCBib2R5LCBvcHRpb25zRGF0YSk7XHJcbiAgfVxyXG5cclxuICBwcm9jZXNzRXhlY3V0aW9uID0gKCkgPT4ge1xyXG4gICAgaWYgKHNlc3Npb25TdG9yYWdlLmdldEl0ZW0oJ3Nlc3Npb24nKSAhPSBudWxsICYmXHJcbiAgICAgICh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpID09IG51bGwgfHxcclxuICAgICAgICB0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpID09PSAnJykpIHtcclxuICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5zZXQoJ3Nlc3Npb24nLCBzZXNzaW9uU3RvcmFnZS5nZXRJdGVtKCdzZXNzaW9uJykpO1xyXG4gICAgfVxyXG5cclxuICAgIGlmICh0aGlzLl9sb2NhbFN0b3JhZ2VTZXJ2aWNlLmdldCgnc2Vzc2lvbicpICE9IG51bGwgJiZcclxuICAgICAgc2Vzc2lvblN0b3JhZ2UuZ2V0SXRlbSgnc2Vzc2lvbicpID09IG51bGwpIHtcclxuICAgICAgLy9Ob3cgd2UgcmVtb3ZlIGxvY2FsU3RvcmFnZSBmb3Igc2Vzc2lvbiBpZiBzZXNzaW9uU3RvcmFnZSBkb2VzIG5vdCBoYXZlIHNlc3Npb25cclxuICAgICAgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5yZW1vdmUoJ3Nlc3Npb24nKTtcclxuICAgIH1cclxuXHJcbiAgICBpZiAoKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgIT0gbnVsbCAmJiBzZXNzaW9uU3RvcmFnZS5nZXRJdGVtKCdzZXNzaW9uJykgIT0gbnVsbCkgJiYgKHRoaXMuX2xvY2FsU3RvcmFnZVNlcnZpY2UuZ2V0KCdzZXNzaW9uJykgIT0gc2Vzc2lvblN0b3JhZ2UuZ2V0SXRlbSgnc2Vzc2lvbicpKSkge1xyXG4gICAgICBzZXNzaW9uU3RvcmFnZS5zZXRJdGVtKCdzZXNzaW9uJywgdGhpcy5fbG9jYWxTdG9yYWdlU2VydmljZS5nZXQoJ3Nlc3Npb24nKSk7XHJcbiAgICB9XHJcblxyXG4gIH1cclxufVxyXG4iXX0=