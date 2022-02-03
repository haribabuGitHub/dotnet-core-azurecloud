import { SharedService } from './../../services/shared.service';
import { HeaderService } from './header.service';
import { List } from 'immutable';
import { Component, OnInit, OnDestroy, Inject, Input, HostListener, ViewChild, ElementRef } from '@angular/core';
import { DxcConfirmationDialogService, MessageService, ConfigurationsetupService, LocalStorageService, ThemeService, IThemeInfo } from '@dxc-technology/halstack-angular';
import { Router } from '@angular/router';
import { CoreEvent } from '../../enums/core-event.enum';
declare let $: any;

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent implements OnInit, OnDestroy {
  userZones: List<any>;
  useLoginName = '';
  isMenuOpen = true;
  isThemeOpen = false;
  showDefaultImage = false;
  userPhoto = '';
  selectedIndex = 1;
  appName = 'wndutiv2';
  currentView = '';
  currentDSN = '';
  arialLabelDSN = '';
  arialLabelView = '';
  arialLabelVer = '';

  themeInfo: IThemeInfo = null;

  colorShades = [0, 0.20, 0.30, 0.60, 0.80];

  @ViewChild('skipElm', { read: ElementRef, static: false }) skipElm: ElementRef;

  @HostListener('document:click', ['$event'])
  clickout($event) {
    if (!this.skipElm.nativeElement.contains($event.target)) {
      this.isThemeOpen = false;
      this.isMenuOpen = false;
    }
  }

  constructor(private helper: HeaderService, private router: Router,
    private DxcConfirmationDialogService: DxcConfirmationDialogService,
    public config: ConfigurationsetupService,
    private localStorageService: LocalStorageService,
    private messageService: MessageService,
    private sharedServiceEvent: SharedService,
    @Inject("ThemeService") private themeService: ThemeService) {
    this.currentView = this.localStorageService.get('currentView');
    this.currentDSN = this.localStorageService.get('currentDSN');

    if (this.config.configservice.Settings.viewname) {
      this.arialLabelView = this.config.configservice.Settings.viewname + '  ' + this.currentView;
    } else {
      this.arialLabelView = this.config.configservice.Resources.currentViewName?.description + '  ' + this.currentView;
    }

    if (this.config.configservice.Settings.viewname) {
      this.arialLabelDSN = this.config.configservice.Settings.dsn + '  ' + this.currentDSN;
    } else {
      this.arialLabelDSN = this.config.configservice.Resources.currentDsnName?.description + '  ' + this.currentDSN;
    }

    this.config.configservice.ThemeInfo.subscribe(themeInfo => {
      this.themeInfo = themeInfo;
    });
  }

  ngOnInit() {
    let locatStore = this.localStorageService;
    window.onbeforeunload = (event) => {
      event.preventDefault();
      event.returnValue = '';
      this.resetLocalStorageValues(window.name, locatStore);
    };

    window.onunload = (event) => {
      let claimWindowCount = locatStore.get('claimWindowCount') as number;
      if (claimWindowCount <= 1) {
        setTimeout(function () {
          this.logout();
        }, 2000);

      }
    };
    this.useLoginName = this.localStorageService.get('setfullName');

    this.helper.getUserLogo().subscribe((response) => {
      if (response != null) {
        this.userPhoto = response;
      } else {
        this.showDefaultImage = true;
      }
    });
  }

  openClose = () => {
    this.sharedServiceEvent.sendEvent(CoreEvent.SIDENAVEVENT);
  }

  ngOnDestroy() {
    ///this.router.uns
  }

  logout = () => {
    this.isMenuOpen = false;
    $(window).unbind();
    const options = {
      title: this.config.configservice.Resources.logoutTitle?.description,
      message: this.config.configservice.Resources.logoutconfirmation?.description,
      cancelText: this.config.configservice.Resources.cancelButtonText?.description,
      confirmText: this.config.configservice.Resources.confirmTitle?.description
    };
    this.DxcConfirmationDialogService.confirm(options);
    this.DxcConfirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed && this.checkWindPopDirty()) {
        let ssoLoggedOut = this.localStorageService.get("isSsOEnabled");
        let cognitoLoggedOut = this.localStorageService.get("isCognitoAuthentication");
        if (ssoLoggedOut === 'true') {
          this.helper.ssologout().subscribe((data) => {//rupal:sso work starts
            if (data !== undefined) {
              if (data.ssoLogOutError === false && data.ssologgedout === true)
                window.localStorage.set('ssologgedout', 'true');
              else if (data.ssoLogOutError === true && data.ssologgedout === true) {
                window.localStorage.set('ssologouterror', 'true');
                window.localStorage.set('ssologgedout', 'false');
              }
            }
            if (this.localStorageService.get('rma.csc.comssologgedout') === "true") {
              this.localStorageService.set('isAuthenticated', 'false');
              if (data != undefined && data.redirect != undefined) {
                this.localStorageService.set("ssologgedout", "true");
                this.localStorageService.set("ssologouturl", data.redirect);
                this.closeAllTab(this.appName);
              }
              else {
                this.helper.logout();
                this.closeAllTab(this.appName);
              }
            }
            else {
              if (this.localStorageService.get("ssologouterror") === "true") {
                alert(this.config.configservice.Resources.singlelogoutError?.description);
              }
              this.helper.logout();
              this.closeAllTab(this.appName);
            }
          }, function (error) {
            if (error.ssoLogOutError != undefined && error.ssoLogOutError == true) {
              alert(this.config.configservice.Resources.singlelogoutError?.description);
              this.localStorageService.set("ssologouterror", "true");
              this.localStorageService.set("ssologgedout", "false");
            }
            this.helper.logout();
            this.closeAllTab(this.appName);
          });
        } else if (cognitoLoggedOut === true) {
          this.helper.cognitologout();
          this.closeAllTab(this.appName);

        } else {
          this.helper.logout();
          this.closeAllTab(this.appName);
        }
      }
    });

  }

  checkWindPopDirty = (msg?, screenNameIdentity?, appPrefix?) => {
    try {
      let docwindowspopupList = this.localStorageService.get('' + appPrefix + '.windowspopup');
      if (docwindowspopupList) {
        let docwindowspopupList;
        docwindowspopupList = docwindowspopupList.split(',').map((item) => {
          let itemscreenname = item.split('|^|')[1];
          if ((itemscreenname && itemscreenname === screenNameIdentity) || screenNameIdentity === '') { return item }
        }).join(',');

        let retVal = this.checkWindowPopupDirty(docwindowspopupList);
        if (!retVal) {
          this.messageService.Error(msg);
          return retVal;
        }
      }
      // let maintwindowspopupList = commonServices.getLocalStorage(appPrefix+'.windowspopup');
      // if (maintwindowspopupList) {
      //     let retVal = commonServices.checkWindowPopupDirty(maintwindowspopupList);
      //     if (!retVal) {
      //         let log = logger.getLogFn('', '2');
      //         log(msg, '2', true);
      //         return retVal;
      //     }
      // }
      return true;
    }
    catch (exception) {
      return true;
    }
  }

  checkWindowPopupDirty = (windowpoplist) => {
    try {
      let windowpoplistArr = windowpoplist.split(',');
      for (let i = 0; i < windowpoplistArr.length; i++) {
        if (windowpoplistArr[i] && windowpoplistArr[i] !== '') {
          let winObj = window.open('', windowpoplistArr[i]);
          if (winObj) {
            let windScope = winObj && winObj['angular'].element(winObj.document['frmData']).scope();
            if (windScope && windScope.frmData && windScope.frmData.$dirty) {
              return false;
            } else {
              winObj.close();
            }
          }
        }
      }
      return true;
    } catch (exception) {
    }
  }

  closeAllTab = (appName, isDbChange?) => {
    let isExecuted = false;
    if (isDbChange)
      isExecuted = true;
    window.localStorage.removeItem('logoutfromui');
    let ssoEnabled = this.localStorageService.get('isSsOEnabled') as boolean;
    let ssologgedout = this.localStorageService.get('ssologgedout') as boolean;
    let isIncidentLoggedOutV = this.localStorageService.get('isincident') as boolean;
    let cognitoLoggedOut = this.localStorageService.get('isCognitoAuthentication') as boolean;
    let isFromCognito = this.localStorageService.get('isFromCognito') as boolean;
    let cbaseurl = this.localStorageService.get('CognitoURL') as string;
    let cognitoLoggedOuturl = '';
    if (cognitoLoggedOut && cbaseurl != null) {
      cognitoLoggedOuturl = cbaseurl.substring(0, cbaseurl.indexOf('/login') + 1)
        + 'logout?client_id=' + this.localStorageService.get('cognito-UserPoolClientId') +
        '&logout_uri=' + this.localStorageService.get('cognito-CallbackURL');
    }

    // let cognitoLoggedOuturl = this.localStorageService.get('CognitoURL') as string;
    let isLogoutOnCognito = this.localStorageService.get('isLogoutOnCognito') as boolean;
    let parentWindow = this.localStorageService.get('parentwindow') as string;
    let isIncidentLoggedOut = false;
    if (isIncidentLoggedOutV) {
      isIncidentLoggedOut = true;
    } else {
      isIncidentLoggedOut = false;
    }
    let cl = null;
    if (this.localStorageService.get('clientId') === '0' ||
      this.localStorageService.get('clientId') === 'null' ||
      this.localStorageService.get('clientId') === null) {
      cl = '0';
    } else {
      cl = this.localStorageService.get('clientId');
    }
    let claimWindowCountV = this.localStorageService.get('claimWindowCount') as number;

    let wndclaims = this.localStorageService.get('wndclaims');
    let wndutiv2 = this.localStorageService.get('wndutiv2');
    let wndmaint = this.localStorageService.get('wndmaint');
    let wnddash = this.localStorageService.get('wnddash');
    let wndsetting = this.localStorageService.get('wndsetting');
    let wnduti = this.localStorageService.get('wnduti');
    let wndsec = this.localStorageService.get('wndsec');
    let ssologouturl = this.localStorageService.get('ssologouturl') as string;
    // tslint:disable-next-line: radix
    let claimWindowCount = (claimWindowCountV);
    for (let i = 1; i <= claimWindowCount; i++) {
      let dashBoardClaimWindow = this.localStorageService.get('dashBoardClaimWindow' + i);
      if (dashBoardClaimWindow !== null && dashBoardClaimWindow !== '') {
        let dashBoardClaimWindow = window.open('', this.localStorageService.get('dashBoardClaimWindow' + i));
        dashBoardClaimWindow.onbeforeunload = null;
        dashBoardClaimWindow.close();
      }
    }
    if (!isDbChange)
      this.reset();

    if (wndclaims === 'wndclaims' && parentWindow !== 'wndclaims') {
      if (appName === 'document') {
        isExecuted = true;
        setTimeout(() => {
          closeWindowByName(wndclaims);
        }, 2000);
      } else {
        closeWindowByName(wndclaims);
      }
    }
    if (wndutiv2 === 'wndutiv2' && parentWindow !== 'wndutiv2') {
      if (appName === 'wndutiv2') {
        isExecuted = true;
        setTimeout(() => {
          closeWindowByName(wndutiv2);
        });
      } else {
        closeWindowByName(wndutiv2);
      }
    }

    if (wndmaint === 'wndmaint' && parentWindow !== 'wndmaint') {
      if (appName === 'maintenance') {
        isExecuted = true;
        setTimeout(function () {
          closeWindowByName(wndmaint);
        }, 2000);
      } else {
        closeWindowByName(wndmaint);
      }
    }
    if (wnddash === 'wnddash' && parentWindow !== 'wnddash') {
      if (appName === 'dashboard') {
        isExecuted = true;
        setTimeout(() => {
          isExecuted = true;
          closeWindowByName(wnddash);
        }, 2000);
      } else {
        closeWindowByName(wnddash);
      }
    }
    if (wnduti === 'wnduti' && parentWindow !== 'wnduti') {
      if (appName === 'utilities') {
        isExecuted = true;
        setTimeout(() => {
          closeWindowByName(wnduti);
        }, 2000);
      } else {
        closeWindowByName(wnduti);
      }
    }
    if (wndsec === 'wndsec' && parentWindow !== 'wndsec') {
      if (appName === 'security') {
        isExecuted = true;
        setTimeout(function () {
          closeWindowByName(wndsec);
        }, 2000);
      } else {
        closeWindowByName(wndsec);
      }
    }
    if (parentWindow == 'wndTemp') {
      if (appName === 'incidentconfig') {
        window.open('app/views/sessionexpired.html', 'wndTemp');
      } else {
        closeWindowByName('wndTemp');
      }
    }
    if (parentWindow == 'incidentsystem') {
      if (appName === 'incidentsystem') {
        window.open('app/views/sessionexpired.html', 'incidentsystem');
      } else {
        closeWindowByName('incidentsystem');
      }
    }
    if (parentWindow !== null && parentWindow !== '') {
      if (ssologgedout && ssologgedout === true) {
        let parentsWin = window.open('', parentWindow);
        parentsWin.onbeforeunload = null;
        parentsWin.open(ssologouturl, '_self');
      } else {
        if (isExecuted) {
          let parentsWin = window.open('', parentWindow);
          parentsWin.onbeforeunload = null;
          let url = '';
          cl = cl == '0' || cl == 0 ? 0 : cl;
          let ssoquerystring = 'ssologout=true';
          if (cl === null || cl === '0' || cl === 0) {
            url = '/riskmasterux/#/login';
            if (isDbChange)
              url = url + '?changedb=true';
            if (ssoEnabled && !isDbChange)
              url = url + '?' + ssoquerystring;
          } else {
            url = '/riskmasterux/#/login?clientId=' + cl;
            if (isDbChange)
              url = url + '&changedb=true';
            if (ssoEnabled && !isDbChange)
              url = url + '&' + ssoquerystring;
          }
          if (cognitoLoggedOut && cognitoLoggedOut === true) {
            this.helper.cognitologout().then((data) => {
              url = data;
            });
            url = cognitoLoggedOuturl;
            if (isLogoutOnCognito && isLogoutOnCognito === true)
              parentsWin.open(url, '_self');
            else
              parentsWin.close();
          } else
            parentsWin.open(url, '_self');
        } else {
          setTimeout(function () {
            let parentsWin = window.open('', parentWindow);
            parentsWin.onbeforeunload = null;
            var url = '';
            cl = cl == '0' || cl == 0 ? 0 : cl;
            let ssoquerystring = 'ssologout=true';
            if (cl === null || cl === '0' || cl === 0) {
              url = '/riskmasterux/#/login';
              if (isDbChange)
                url = url + '?changedb=true';
              if (ssoEnabled && !isDbChange)
                url = url + '?' + ssoquerystring;
            } else {
              url = '/riskmasterux/#/login?clientId=' + cl;
              if (isDbChange)
                url = url + '&changedb=true';
              if (ssoEnabled && !isDbChange)
                url = url + '&' + ssoquerystring;
            }
            if (cognitoLoggedOut && cognitoLoggedOut === true) {
              this.helper.cognitologout().then((data) => {
                url = data;
              });
              url = cognitoLoggedOuturl;
              if (isLogoutOnCognito && isLogoutOnCognito === true)
                parentsWin.open(url, '_self');
              else
                parentsWin.close();
            } else
              parentsWin.open(url, '_self');
          }, 2000);
        }
      }
    }

  }

  home = () => {
    this.router.navigateByUrl('../utilities');
  }

  reset = () => {
    let user = {
      UserName: '',
      Password: '',
      NewPassword: '',
      DsnName: '',
      Token: '',
      ClientId: 0,
      DsnId: 0,
      IsFromUX: false,
      ClientToken: ''
    };
    let userDSNs = '';
    let userViews = '';
    let sidebar = this.localStorageService.get('RightSidebar');
    let themeSkin = this.localStorageService.get('Skin');
    let isCustomLogin = this.localStorageService.get('isCustomLogin') as boolean;
    let docwindowspopupList = this.localStorageService.get('document.windowspopup');
    let maintwindowspopupList = this.localStorageService.get('maintenance.windowspopup');
    let themeColor = this.localStorageService.get('themecolor');
    let isTransparent = this.localStorageService.get('isTransparent');
    let isDark = this.localStorageService.get('isDark');
    let themeBackground = this.localStorageService.get('themeBackground');
    window.localStorage.clear();
    this.localStorageService.set('themecolor', themeColor);
    this.localStorageService.set('isTransparent', isTransparent);
    this.localStorageService.set('isDark', isDark);
    this.localStorageService.set('themeBackground', themeBackground);
    this.localStorageService.set('RightSidebar', sidebar);
    this.localStorageService.set('isCustomLogin', isCustomLogin);
    if (docwindowspopupList) {
      this.closeWindowPopup(docwindowspopupList);
    }
    if (maintwindowspopupList) {
      this.closeWindowPopup(maintwindowspopupList);
    }
  }

  closeWindowPopup = (windowpoplist) => {
    try {
      var windowpoplistArr = windowpoplist.split(',');
      for (var i = 0; i < windowpoplistArr.length; i++) {
        if (windowpoplistArr[i] && windowpoplistArr[i] != '') {
          var winObj = window.open('', windowpoplistArr[i]);
          if (winObj) {
            winObj.close();
          }
        }
      }
      return true;
    } catch (exception) {
    }
  }

  ssoCloseAllTab(appName) {
    this.helper.ssologout().subscribe((data) => {
      if (data !== undefined) {
        if (data.ssoLogOutError == false && data.ssologgedout == true)
          this.localStorageService.set('ssologgedout', 'true');
        else if (data.ssoLogOutError == true && data.ssologgedout == true) {
          //single logout is enabled but error occured while performing single logout at IDP
          this.localStorageService.set('ssologouterror', 'true');
          this.localStorageService.set('ssologgedout', 'false');
        }
      }
      if (this.localStorageService.get('ssologgedout') &&
        this.localStorageService.get('ssologgedout') === true) {
        this.localStorageService.set('isSsoAuthenticated', 'false');
        if (data != undefined && data.redirect != undefined) {
          this.localStorageService.set('ssologgedout', 'true');
          this.localStorageService.set('ssologouturl', data.redirect);
          this.closeAllTab(appName);
        } else {
          this.logout();
          this.closeAllTab(appName);
        }
      } else {
        if (this.localStorageService.get('ssologouterror') === true) {
          alert(this.config.configservice.Resources.singlelogoutError?.description);
        }
        this.logout();
        this.closeAllTab(appName);
      }
    }, function (error) {
      if (error.ssoLogOutError != undefined && error.ssoLogOutError == true) {
        alert(this.config.configservice.Resources.singlelogoutError?.description);
        this.localStorageService.set('ssologouterror', 'true');
        this.localStorageService.set('ssologgedout', 'false');
      }
      this.logout();
      this.closeAllTab(appName);
    });
  }

  helpZone = () => {
    window.open(this.config.configservice.HELPLINK);
  }

  resetLocalStorageValues(winName, localStorageService) {
    if (localStorageService.get(winName) != null) {
      localStorageService.remove(winName);
      var claimWindowCount = localStorageService.get('claimWindowCount');
      if (claimWindowCount > 0) {
        claimWindowCount--;
        localStorageService.set('claimWindowCount', claimWindowCount);
      }
    }
    if (winName === 'wndsetting') {
      this.windowCloseHandler(localStorageService);
    }
    //Remove session from localStorage only when below condition satisfies
    if (claimWindowCount === undefined || claimWindowCount == 0) {
      localStorageService.remove('session');
    }
  }

  open = () => {
    if (this.isThemeOpen)
      this.isThemeOpen = !this.isThemeOpen;
    this.isMenuOpen = !this.isMenuOpen;
  }

  openTheme = () => {
    if (this.isMenuOpen)
      this.isMenuOpen = !this.isMenuOpen;
    this.isThemeOpen = !this.isThemeOpen;
  }

  windowCloseHandler(storageService) {
    var isSsoAuthenticated = false;
    if (storageService.get('isAuthenticated') != null) {
      isSsoAuthenticated = storageService.get('isAuthenticated');
    }
    if (isSsoAuthenticated && isSsoAuthenticated === true) {
      //if sso is enabled, we need to redirect to check if single log out is enabled so redirect to logout function to check all the validations do the logout stuff
      if (localStorage.getItem('logoutfromui') == 'true') {
        this.ssoCloseAllTab('settings');
      }
    } else {
      if (localStorage.getItem('logoutfromui') == 'true') {
        this.closeAllTab('settings');
      }
    }
  }

  menuClick = (event) => {
    this.isMenuOpen = false;
  }

  themeOpenChanged($event) {
    this.isThemeOpen = $event;
  }

  themeModeChange($event) {
    this.config.configservice.ThemeInfo.next($event.themeInfo);
    this.sharedServiceEvent.updatePropertyColor($event.themeInfo, this.themeService);
    this.sharedServiceEvent.updateLocalStorage($event.themeInfo, this.localStorageService);
  }
}

function closeWindowByName(winName) {
  let existingWindow = window.open('', winName);
  existingWindow.onbeforeunload = null;
  existingWindow.close();
}


