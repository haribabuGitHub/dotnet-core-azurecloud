import { ConfigurationsetupService, MessageService } from '@dxc-technology/halstack-angular';
import { Subscription } from 'rxjs';
import { Router, ActivatedRoute, Event, NavigationEnd } from '@angular/router';
import { RouteNavigationService, ClaimsModule } from '../../../services/route-navigation.service';
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';

@Component({
  selector: 'app-iframer',
  templateUrl: './iframer.component.html',
  styleUrls: ['./iframer.component.scss']
})
export class IframerComponent implements OnInit {
  subscription: Subscription;
  reloadSubscription: Subscription;
  closeSubscription: Subscription;
  workScreenSubscribe: Subscription;
  workScreenList = [];
  currentSelectedScreen = '';
  navService = null;
  hideLoader = true;

  constructor(private router: Router,
    private route: ActivatedRoute,
    private cd: ChangeDetectorRef,
    private config: ConfigurationsetupService,
    private routeNavigationService:
      RouteNavigationService, private messageService: MessageService) {
    this.navService = routeNavigationService;
    this.workScreenSubscribe = this.routeNavigationService.getWorkScreen().subscribe(x => {
      this.workScreenList = x;
      //this.hideLoader = this.workScreenList == null || this.workScreenList.length <= 0 ? true : false;
    });

    this.subscription = this.routeNavigationService.getscreenNavigate().subscribe((
      response) => {
      setTimeout(() => {
        if (response.url === '') {
          return false;
        }
        const urlList = response.url.split('/');
        response.screenId = urlList[urlList.length - 1];
        const screenSelected = getCurrentScreenFromPool(response.screenId);
        if (screenSelected !== undefined && screenSelected !== null) {
          hideAll();
          screenSelected.style.display = 'block';
          this.routeNavigationService.currentScreenId = response.screenId;
          this.routeNavigationService.setWorkScreen(response);

        } else {
          hideAll();
          const blankScreen = getBlankScreenFromPool();
          if (blankScreen != null) {
            blankScreen.setAttribute('id', urlList[urlList.length - 1]);
            response.screenId = urlList[urlList.length - 1];
            blankScreen.style.display = 'block';
            this.hideLoader = false;
            switch (response.moduleName) {
              case ClaimsModule.UTILITIES:
                blankScreen.src =
                  this.config.configservice.SERVER.UXSERVERUTILITYCONFIGPATH +
                  response.url;
                break;
              case ClaimsModule.BASE:
                blankScreen.src =
                  this.config.configservice.SERVER.UXSERVERBASECONFIGPATH +
                  response.url;
                break;
            }
            this.routeNavigationService.currentScreenId = response.screenId;
            this.routeNavigationService.setbreadCrumb(response);
            this.routeNavigationService.setWorkScreen(response);

          }
        }
        this.currentSelectedScreen = response.screenId;
        this.cd.detectChanges();
      });
    });

    this.reloadSubscription = this.routeNavigationService.getscreenReloadNavigate().subscribe((response) => {
      const screenSelected = getCurrentScreenFromPool(response.screenId);
      if (screenSelected !== undefined && screenSelected !== null) {
        const tempId = screenSelected.id;
        const breadCrumbs = this.routeNavigationService.getbreadCrumb(response.screenId);
        const currScreenId = breadCrumbs[breadCrumbs.length - 1].screenId;

        const tempSrc = breadCrumbs[breadCrumbs.length - 1].url;
        const bread = breadCrumbs[breadCrumbs.length - 2];
        if (bread !== undefined) {
          let currentBreadCrumbs = breadCrumbs;
          if (currentBreadCrumbs !== undefined && currentBreadCrumbs !== null && (bread.screenId === response.screenId)) {
            if ((currentBreadCrumbs.length > 2)) {
              currentBreadCrumbs.splice(currentBreadCrumbs.length - 1);
            } else if (currentBreadCrumbs.length = 2) {
              currentBreadCrumbs = [];
            }
          }
        }

        const newScreen = getBlankScreenFromPool();
        if (newScreen !== undefined && newScreen !== null) {
          hideAll();
          newScreen.setAttribute('id', tempId);
          newScreen.style.display = 'block';
          switch (response.moduleName) {
            case ClaimsModule.UTILITIES:
              newScreen.src =
                this.config.configservice.SERVER.UXSERVERUTILITYCONFIGPATH +
                tempSrc;
              break;
            case ClaimsModule.BASE:
              newScreen.src =
                this.config.configservice.SERVER.UXSERVERBASECONFIGPATH +
                tempSrc;
              break;
          }


          this.routeNavigationService.currentScreenId = tempId;
          screenSelected.setAttribute('id', 'blank');
          screenSelected.style.display = 'none';
          screenSelected.src = 'about:blank';
          this.hideLoader = false;
        }
      }
    });

    this.closeSubscription = this.routeNavigationService.getscreenCloseNavigate().subscribe((response) => {
      const screenSelected = getCurrentScreenFromPool(response.screenId);
      if (screenSelected !== undefined && screenSelected !== null) {
        screenSelected.setAttribute('id', 'blank');
        screenSelected.style.display = 'none';
        screenSelected.src = 'about:blank';
        const workScreens = this.routeNavigationService.getWorkScreenList();
        for (let i = 0; i < workScreens.length; i++) {
          if (workScreens[i].screenId === response.screenId) {
            workScreens.splice(i, 1);
            break;
          }
        }
        this.routeNavigationService.clearBreadCrumb(response.screenId);
        this.routeNavigationService.currentScreenId = '';
        this.currentSelectedScreen = '';
      }
    });

    this.router.events.subscribe((event: Event) => {
      if (event instanceof NavigationEnd) {
      }
    });

  }

  uploadDone = ($event) => {
    if ($event?.target?.id != 'blank'){
     setTimeout(()=> this.hideLoader = true, 100);
    }
  }

  ngOnInit() {

  }

  ngOnDestroy() {
    this.subscription.unsubscribe();
    this.reloadSubscription.unsubscribe();
    this.closeSubscription.unsubscribe();
    this.workScreenSubscribe.unsubscribe();
  }

}
function getBlankScreenFromPool() {
  var blankScreen = null;
  var d = document.getElementById('scrollingFrame');
  if (d == null) return blankScreen;
  for (var i = 0; i < d.childNodes.length; i++) {
    var child = d.childNodes[i];
    if (child.nodeType === 1 && child['id'] == "blank") {
      blankScreen = child;
      break;
    }
  }
  if (blankScreen != null) {
    blankScreen.src = 'about:blank';
    //blankScreen.name = $rootScope.getTimeStamp();
  }
  return (blankScreen);
};


function hideAll() {
  const d = document.getElementById('scrollingFrame');
  for (let i = 0; i < d.childNodes.length; i++) {
    const child: any = d.childNodes[i];
    if (child.nodeType === 1) {
      child.style.display = 'none';
    }
  }
}

function getCurrentScreenFromPool(selectedId) {
  let currentScreen = null;
  const d = document.getElementById('scrollingFrame');
  if (d == null) {
    return currentScreen;
  }

  for (let i = 0; i < d.childNodes.length; i++) {
    const child: any = d.childNodes[i];
    if (child.nodeType === 1 && child.id == selectedId) {
      currentScreen = child;
      break;
    }
  }
  return (currentScreen);
}
