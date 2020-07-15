import { Injectable } from '@angular/core';
import { Subject, Observable, BehaviorSubject } from 'rxjs';
import { FormGroup } from '@angular/forms';

export interface IRoute {
  title: string;
  url: string;
}

export interface IworkScreen {
  name: string;
  title: string;
  href: string;
  route: Array<IRoute>;
}


@Injectable({
  providedIn: 'root'
})
export class RouteNavigationService {
  private routeDatasubject = null;
  private workScreenSubject = null;
  private formGroupCtrlSubject = null;

  constructor() {
    this.routeDatasubject = new Subject<any>();
    this.formGroupCtrlSubject = new BehaviorSubject<any>({});
    this.workScreenSubject = new Subject<Array<IworkScreen>>();
  }



  sendRouteData(message: any) {
    this.routeDatasubject.next(message);
  }

  clearRouteData() {
    this.routeDatasubject.next();
  }

  getRouteData(): Observable<any> {
    return this.routeDatasubject.asObservable();
  }

  setWorkScreen(message: IworkScreen) {
    this.workScreenSubject.next(message);
  }

  getWorkScreen(): Observable<IworkScreen> {
    return this.workScreenSubject.asObservable();
  }

  setFormCtrl(message: FormGroup) {
    this.formGroupCtrlSubject.next(message);
  }

  getFormCtrl(): Observable<FormGroup> {
    return this.formGroupCtrlSubject.asObservable();
  }

}
