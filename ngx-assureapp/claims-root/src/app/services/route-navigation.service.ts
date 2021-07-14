import { Injectable } from '@angular/core';
import { Subject, Observable, BehaviorSubject } from 'rxjs';
import { FormGroup } from '@angular/forms';

export enum ClaimsModule {
  UTILITIES = 'UTILITIES',
  MAINTENANCE = 'MAINTENANCE',
  SECURITY = 'SECURITY',
  CLAIMS = 'CLAIMS',
  BASE = 'BASE'
}

export interface IRoute {
  screenId: string;
  title: string;
  url: string;
  dirty?: boolean;
  moduleName?: ClaimsModule;
}

// export interface IworkScreen {
//   screenId: string;
//   title: string;
//   href: string;
//   route: Array<IRoute>;
// }

@Injectable({
  providedIn: 'root'
})
export class RouteNavigationService {
  private routeDatasubject = null;
  private workScreenSubject = null;

  private formGroupCtrlSubject = null;
  private screenNavigation = null;
  private screenReloadNavigation = null;
  private screenCloseNavigation = null;
  private newScreenId = 0;
  private breadCrumbs = {};
  private workScreens = [];
  private selectedScreenId = '';

  constructor() {
    // this.routeDatasubject = new Subject<any>();
    this.formGroupCtrlSubject = new BehaviorSubject<any>({});
    this.workScreenSubject = new Subject();
    this.screenNavigation = new BehaviorSubject<IRoute>({ screenId: '', title: '', url: '' });
    this.screenReloadNavigation = new Subject<IRoute>();
    this.screenCloseNavigation = new Subject<IRoute>();
  }


  get screenId() {
    this.newScreenId -= this.newScreenId;
    return this.newScreenId;
  }

  get currentScreenId() {
    return this.selectedScreenId;
  }

  set currentScreenId(screenId) {
    this.selectedScreenId = screenId;
  }

  setscreenNavigate(route: IRoute) {
    this.screenNavigation.next(route);
  }

  getscreenNavigate(): Observable<IRoute> {
    return this.screenNavigation.asObservable();
  }

  setscreenReloadNavigate(route: IRoute) {
    this.screenReloadNavigation.next(route);
  }

  getscreenReloadNavigate(): Observable<IRoute> {
    return this.screenReloadNavigation.asObservable();
  }

  setscreenCloseNavigate(route: IRoute) {
    this.screenCloseNavigation.next(route);
  }

  getscreenCloseNavigate(): Observable<IRoute> {
    return this.screenCloseNavigation.asObservable();
  }

  setbreadCrumb(routeNav: IRoute) {
    if (this.breadCrumbs[routeNav.screenId] === null ||
      this.breadCrumbs[routeNav.screenId] === undefined) {
      this.breadCrumbs[routeNav.screenId] = [];
      this.breadCrumbs[routeNav.screenId].push(routeNav);
    } else {
      this.breadCrumbs[routeNav.screenId].push(routeNav);
    }
  }

  clearBreadCrumb(screenId) {
    this.breadCrumbs[screenId] = [];
  }

  getbreadCrumb(screenId) {
    return this.breadCrumbs[screenId];
  }

  // sendRouteData(message: any) {
  //   this.routeDatasubject.next(message);
  // }

  // getRouteData(): Observable<any> {
  //   return this.routeDatasubject.asObservable();
  // }

  setWorkScreen(workscreen: IRoute) {
    let isFound = false;
    for (let i = 0; i < this.workScreens.length; i++) {
      if (this.workScreens[i].screenId === workscreen.screenId) {
        isFound = true;
        break;
      }
    }
    if (!isFound) {
      this.workScreens.push(workscreen);
    }
    this.workScreenSubject.next(this.workScreens);
  }

  getWorkScreen(): Observable<any> {
    return this.workScreenSubject.asObservable();
  }

  getWorkScreenList() {
    return this.workScreens;
  }

  // removeWorkScreen(index: number) {
  //   this.workScreenSubject.next(index);
  // }



  setFormCtrl(message: FormGroup) {
    this.formGroupCtrlSubject.next(message);
  }

  getFormCtrl(): Observable<FormGroup> {
    return this.formGroupCtrlSubject.asObservable();
  }

}
