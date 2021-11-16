import { CoreEvent } from './../../enums/core-event.enum';
import { SharedService } from './../../services/shared.service';
import { GlobalSearchService } from './../../services/global-search.service';
import { DxcConfirmationDialogService, ConfigurationsetupService, MessageService } from '@dxc-technology/halstack-angular';
import { Component, OnInit, SkipSelf, Input, OnDestroy, OnChanges, SimpleChanges, ChangeDetectorRef } from '@angular/core';
import { Location } from '@angular/common';

import { IRoute, RouteNavigationService } from '../../../services/route-navigation.service';
import { Subscription } from 'rxjs';
import { Router, NavigationStart, ActivatedRoute, NavigationEnd, Event, NavigationError, ActivatedRouteSnapshot } from '@angular/router';


@Component({
  selector: 'app-navigation-bar',
  templateUrl: './navigation-bar.component.html',
  styleUrls: ['./navigation-bar.component.scss']
})
export class NavigationBarComponent implements OnInit, OnDestroy {
  subscription: Subscription;
  dataPassed: any;
  currentRoute: Array<IRoute>;
  // workScreens = Array<IworkScreen>();
  currentWorkScreenIndex = -1;
  globalResource: any;
  @Input() name: string;

  constructor(private router: Router,
    private route: ActivatedRoute,
    private location: Location,
    private cd: ChangeDetectorRef,
    private routeNavigationService: RouteNavigationService,
    private dxcConfirmationDialogService: DxcConfirmationDialogService,
    private globalSearchService: GlobalSearchService,
    public config: ConfigurationsetupService,
    private toasterConfig: MessageService) {
    this.currentRoute = [];
  }

  ngOnInit() {
    this.router.events.subscribe((event: Event) => {
      if (event instanceof NavigationStart) {
      }
      if (event instanceof NavigationEnd) {
        if (event && event.url.indexOf('/forbidden') >= 0) {
          return false;
        }
      }
    });
    this.subscription = this.routeNavigationService.getWorkScreen().subscribe(x => {
      this.setCurrentworkScreen();
    });

    this.routeNavigationService.getscreenCloseNavigate().subscribe(closeScreen => {
       if (this.currentRoute && this.currentRoute.indexOf(closeScreen) != -1) {
          this.currentRoute.splice(this.currentRoute.indexOf(closeScreen), 1);
        }
    });

    this.router.routeReuseStrategy.shouldReuseRoute = () => { return false; }
  }

  public onInput(event: any) {
    this.globalSearchService.searchTerm.next(event.target.value);
  }

  refresh = () => {
    let isFormDirty = false;
    const screenId = this.routeNavigationService.currentScreenId;
    const ifr: any = document.getElementById(screenId);
    if (ifr === null) {
      return false;
    }
    const ifrDoc = ifr.contentDocument || ifr.contentWindow.document;
    if (ifrDoc === null) {
      return false;
    }
    const theForm = ifrDoc.getElementById('frmData');
    if (theForm === null) {
      return false;
    }
    isFormDirty = theForm.getAttribute('claimsFormDirty') === 'true' ? true : false;
    if (!isFormDirty) {
      this.routeNavigationService.setscreenReloadNavigate(this.currentRoute[this.currentRoute.length - 1]);
      this.toasterConfig.Clear();
    } else {
      const options = {
        title: this.config.configservice.Resources.confirmation?.description,
        message: this.config.configservice.Resources.cancelChanges?.description,
        cancelText: this.config.configservice.Resources.cancelButtonText?.description,
        confirmText: this.config.configservice.Resources.confirmTitle?.description
      };

      this.dxcConfirmationDialogService.confirm(options);
      this.dxcConfirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.routeNavigationService.setscreenReloadNavigate(this.currentRoute[this.currentRoute.length - 1]);
          this.toasterConfig.Clear();
        }
      });
    }
  }

  navigate = (url) => {
    let isFormDirty = false;
    const screenId = this.routeNavigationService.currentScreenId;
    const ifr: any = document.getElementById(screenId);
    if (ifr === null) {
      return false;
    }
    const ifrDoc = ifr.contentDocument || ifr.contentWindow.document;
    if (ifrDoc === null) {
      return false;
    }
    const theForm = ifrDoc.getElementById('frmData');
    if (theForm === null) {
      return false;
    }
    isFormDirty = theForm.getAttribute('claimsFormDirty') === 'true' ? true : false;
    if (!isFormDirty) {
      routeNavigationOnClose(this, url);
      this.routeNavigationService.setscreenCloseNavigate(this.currentRoute[this.currentRoute.length - 1]);
    } else {
      const options = {
        title: this.config.configservice.Resources.confirmation?.description,
        message: this.config.configservice.Resources.cancelChanges?.description,
        cancelText: this.config.configservice.Resources.cancelButtonText?.description,
        confirmText: this.config.configservice.Resources.confirmTitle?.description
      };

      this.dxcConfirmationDialogService.confirm(options);
      this.dxcConfirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.routeNavigationService.setscreenCloseNavigate(this.currentRoute[this.currentRoute.length - 1]);
        }
      });
    }
  }

  close = () => {
    let isFormDirty = false;
    const screenId = this.routeNavigationService.currentScreenId;
    const ifr: any = document.getElementById(screenId);
    if (ifr === null) {
      return false;
    }
    const ifrDoc = ifr.contentDocument || ifr.contentWindow.document;
    if (ifrDoc === null) {
      return false;
    }
    const theForm = ifrDoc.getElementById('frmData');
    if (theForm === null) {
      return false;
    }
    isFormDirty = theForm.getAttribute('claimsFormDirty') === 'true' ? true : false;
    if (!isFormDirty) {
      this.routeNavigationService.setscreenCloseNavigate(this.currentRoute[this.currentRoute.length - 1]);
      this.currentRoute = [];
    } else {
      const options = {
        title: this.config.configservice.Resources.confirmation?.description,
        message: this.config.configservice.Resources.cancelChanges?.description,
        cancelText: this.config.configservice.Resources.cancelButtonText?.description,
        confirmText: this.config.configservice.Resources.confirmTitle?.description
      };

      this.dxcConfirmationDialogService.confirm(options);
      this.dxcConfirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.routeNavigationService.setscreenCloseNavigate(this.currentRoute[this.currentRoute.length - 1]);
          this.currentRoute = [];
        }
      });
    }
  }

  ngOnDestroy() {
    this.subscription.unsubscribe();
  }

  private setCurrentworkScreen = () =>{
    const currentScreenId = this.routeNavigationService.currentScreenId;
    this.currentRoute = this.routeNavigationService.getbreadCrumb(currentScreenId);
    this.cd.detectChanges();
  }

}

function routeNavigationOnClose(vm, route = null) {
  vm.currentRoute = [];
  vm.workScreens.splice(vm.currentWorkScreenIndex, 1);
  vm.routeNavigationService.removeWorkScreen(vm.currentWorkScreenIndex);
  if (route === null) {
    vm.router.navigateByUrl('/');
  } else {
    vm.router.navigateByUrl(route);
  }
}
