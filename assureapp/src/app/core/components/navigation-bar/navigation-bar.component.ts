import { CoreEvent } from './../../enums/core-event.enum';
import { SharedService } from './../../services/shared.service';
import { GlobalSearchService } from './../../services/global-search.service';
import { ConfirmationDialogService, ConfigurationsetupService, MessageService } from 'dxc-claims-lib';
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
    // private sharedService: SharedService,
    private cd: ChangeDetectorRef,
    private routeNavigationService: RouteNavigationService,
    private confirmationDialogService: ConfirmationDialogService,
    private globalSearchService: GlobalSearchService,
    public config: ConfigurationsetupService,
    private toasterConfig: MessageService) {
    this.currentRoute = [];
  }

  ngOnInit() {

    this.router.events.subscribe((event: Event) => {
      if (event instanceof NavigationStart) {
        // Show loading indicator
      }

      if (event instanceof NavigationEnd) {
        // Hide loading indicator
        // const url = event.url.split('/');
        if (event && event.url.indexOf('/forbidden') >= 0) {
          return false;
        }
        // this.currentRoute = [];
        // let screenIdentifier = '';
        // let title = '';
        // for (let i = 0; i < url.length; i++) {
        //   const name = url[i];
        //   if (name !== '') {
        //     let href = (i === 0) ? '' : '';

        //     href = href + '/' + name;
        //     const routeO: IRoute = {
        //       url: href,
        //       title: (this.dataPassed !== undefined && this.dataPassed.title[name]) ? this.dataPassed.title[name] : name
        //     };
        //     screenIdentifier = name;
        //     title = (this.dataPassed !== undefined && this.dataPassed.title[name]) ? this.dataPassed.title[name] : name;
        //     this.currentRoute.push(routeO);
        //   }
        // }

        // let isExist = false;
        // for (let i = 0; i < this.workScreens.length; i++) {
        //   if (this.workScreens[i].name.toLowerCase() === screenIdentifier.toLowerCase()) {
        //     isExist = true;
        //     this.currentWorkScreenIndex = i;
        //     // this.routeNavigationService.removeWorkScreen(i);
        //     this.routeNavigationService.setWorkScreen(this.workScreens[i]);
        //     break;
        //   }
        // }

        // if (!isExist) {
        //   const workScreen: IworkScreen = {
        //     name: screenIdentifier,
        //     title: title,
        //     href: '/' + event.url,
        //     route: this.currentRoute
        //   };
        //   this.workScreens.push(workScreen);
        //   this.currentWorkScreenIndex = this.workScreens.length - 1;
        //   this.routeNavigationService.setWorkScreen(workScreen);
        // }
      }

      if (event instanceof NavigationError) {
        // Hide loading indicator

        // Present error to user
        console.log(event.error);
      }
    });
    // this.subscription = this.routeNavigationService.getWorkScreen().subscribe(x => {
    //   this.dataPassed = x;
    // });

    this.subscription = this.routeNavigationService.getWorkScreen().subscribe(x => {
      const currentScreenId = this.routeNavigationService.currentScreenId;
      this.currentRoute = this.routeNavigationService.getbreadCrumb(currentScreenId);
      this.cd.detectChanges();
    });

    this.router.routeReuseStrategy.shouldReuseRoute = () => { return false; }
    // this.sharedService.getEvent().subscribe((response) => {
    //   switch (response) {
    //     case CoreEvent.SETTINGLOAD:
    //       this.globalResource = this.config.configservice.Resource;
    //       break;
    //     default:
    //       break;
    //   }
    // });
  }

  public onInput(event: any) {
    // window.find('fdsgdgfd');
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
    isFormDirty = theForm.getAttribute('claimsFormDirty');
    // this.routeNavigationService.getFormCtrl().subscribe((x) => { isFormDirty = x.dirty; });
    if (!isFormDirty) {
      this.routeNavigationService.setscreenReloadNavigate(this.currentRoute[this.currentRoute.length - 1]);
      this.toasterConfig.Clear();
    } else {
      const options = {
        title: this.config.configservice.Resource.confirmation,
        message: this.config.configservice.Resource.cancelChanges,
        cancelText: 'Cancel',
        confirmText: this.config.configservice.Resource.confirmTitle
      };

      this.confirmationDialogService.confirm(options);
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.routeNavigationService.setscreenReloadNavigate(this.currentRoute[this.currentRoute.length - 1]);
          this.toasterConfig.Clear();
        }
      });
    }
    // this.router.navigateByUrl('/utilities/systemparameter', { skipLocationChange: true }).then(() => {
    //   this.router.navigate(['/utilities/systemparameter']);
    // });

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
    isFormDirty = theForm.getAttribute('claimsFormDirty');
    if (!isFormDirty) {
      routeNavigationOnClose(this, url);
      this.routeNavigationService.setscreenCloseNavigate(this.currentRoute[this.currentRoute.length - 1]);
    } else {
      const options = {
        title: this.config.configservice.Resource.confirmation,
        message: this.config.configservice.Resource.cancelChanges,
        cancelText: 'Cancel',
        confirmText: this.config.configservice.Resource.confirmTitle
      };

      this.confirmationDialogService.confirm(options);
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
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
    isFormDirty = theForm.getAttribute('claimsFormDirty');
    if (!isFormDirty) {
      this.routeNavigationService.setscreenCloseNavigate(this.currentRoute[this.currentRoute.length - 1]);
    } else {
      const options = {
        title: this.config.configservice.Resource.confirmation,
        message: this.config.configservice.Resource.cancelChanges,
        cancelText: 'Cancel',
        confirmText: this.config.configservice.Resource.confirmTitle
      };

      this.confirmationDialogService.confirm(options);
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.routeNavigationService.setscreenCloseNavigate(this.currentRoute[this.currentRoute.length - 1]);
        }
      });
    }

    this.currentRoute = [];

  }

  ngOnDestroy() {
    this.subscription.unsubscribe();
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
