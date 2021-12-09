import { SharedService } from './../../services/shared.service';
import { HeaderService } from './header.service';
import { List } from 'immutable';
import { Component, OnInit, OnDestroy, Inject, Input, HostListener, ViewChild, ElementRef } from '@angular/core';
import { DxcConfirmationDialogService, MessageService, ConfigurationsetupService, LocalStorageService, ThemeService } from '@dxc-technology/halstack-angular';
import { Router } from '@angular/router';
import { CoreEvent } from '../../enums/core-event.enum';
import { lightTheme, darkTheme } from '../../../../assets/themesProperties';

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

  @Input('themeMode') themeMode: boolean = this._localStorageService.get('theme') as string == 'dark';
  @Input('transparencyMode') transparencyMode: boolean = true;

  colorShades = [0, 0.20, 0.30, 0.60, 0.80];
  themeColors: Array<any> = [
    {
      'color': '#a970e8',
      'active': true
    }
  ];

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
    private _localStorageService: LocalStorageService,
    private messageService: MessageService,
    private sharedServiceEvent: SharedService,
    @Inject("ThemeService") private themeService: ThemeService) {
    this.currentView = this._localStorageService.get('currentView');
    this.currentDSN = this._localStorageService.get('currentDSN');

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
  }

  ngOnInit() {
    let locatStore = this._localStorageService;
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
    this.useLoginName = this._localStorageService.get('setfullName');

    this.helper.getUserLogo().subscribe((response) => {
      if (response != null) {
        this.userPhoto = response;
      } else {
        this.showDefaultImage = true;
      }
    });
    this.bindThemeColor();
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
        let ssoLoggedOut = this._localStorageService.get("isSsOEnabled");
        let cognitoLoggedOut = this._localStorageService.get("isCognitoAuthentication");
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
            if (this._localStorageService.get('rma.csc.comssologgedout') === "true") {
              this._localStorageService.set('isAuthenticated', 'false');
              if (data != undefined && data.redirect != undefined) {
                this._localStorageService.set("ssologgedout", "true");
                this._localStorageService.set("ssologouturl", data.redirect);
                this.closeAllTab(this.appName);
              }
              else {
                this.helper.logout();
                this.closeAllTab(this.appName);
              }
            }
            else {
              if (this._localStorageService.get("ssologouterror") === "true") {
                alert(this.config.configservice.Resources.singlelogoutError?.description);
              }
              this.helper.logout();
              this.closeAllTab(this.appName);
            }
          }, function (error) {
            if (error.ssoLogOutError != undefined && error.ssoLogOutError == true) {
              alert(this.config.configservice.Resources.singlelogoutError?.description);
              this._localStorageService.set("ssologouterror", "true");
              this._localStorageService.set("ssologgedout", "false");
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
      let docwindowspopupList = this._localStorageService.get('' + appPrefix + '.windowspopup');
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
    let ssoEnabled = this._localStorageService.get('isSsOEnabled') as boolean;
    let ssologgedout = this._localStorageService.get('ssologgedout') as boolean;
    let isIncidentLoggedOutV = this._localStorageService.get('isincident') as boolean;
    let cognitoLoggedOut = this._localStorageService.get('isCognitoAuthentication') as boolean;
    let isFromCognito = this._localStorageService.get('isFromCognito') as boolean;
    let cbaseurl = this._localStorageService.get('CognitoURL') as string;
    let cognitoLoggedOuturl = '';
    if (cognitoLoggedOut && cbaseurl != null) {
      cognitoLoggedOuturl = cbaseurl.substring(0, cbaseurl.indexOf('/login') + 1)
        + 'logout?client_id=' + this._localStorageService.get('cognito-UserPoolClientId') +
        '&logout_uri=' + this._localStorageService.get('cognito-CallbackURL');
    }

    // let cognitoLoggedOuturl = this._localStorageService.get('CognitoURL') as string;
    let isLogoutOnCognito = this._localStorageService.get('isLogoutOnCognito') as boolean;
    let parentWindow = this._localStorageService.get('parentwindow') as string;
    let isIncidentLoggedOut = false;
    if (isIncidentLoggedOutV) {
      isIncidentLoggedOut = true;
    } else {
      isIncidentLoggedOut = false;
    }
    let cl = null;
    if (this._localStorageService.get('clientId') === '0' ||
      this._localStorageService.get('clientId') === 'null' ||
      this._localStorageService.get('clientId') === null) {
      cl = '0';
    } else {
      cl = this._localStorageService.get('clientId');
    }
    let claimWindowCountV = this._localStorageService.get('claimWindowCount') as number;

    let wndclaims = this._localStorageService.get('wndclaims');
    let wndutiv2 = this._localStorageService.get('wndutiv2');
    let wndmaint = this._localStorageService.get('wndmaint');
    let wnddash = this._localStorageService.get('wnddash');
    let wndsetting = this._localStorageService.get('wndsetting');
    let wnduti = this._localStorageService.get('wnduti');
    let wndsec = this._localStorageService.get('wndsec');
    let ssologouturl = this._localStorageService.get('ssologouturl') as string;
    // tslint:disable-next-line: radix
    let claimWindowCount = (claimWindowCountV);
    for (let i = 1; i <= claimWindowCount; i++) {
      let dashBoardClaimWindow = this._localStorageService.get('dashBoardClaimWindow' + i);
      if (dashBoardClaimWindow !== null && dashBoardClaimWindow !== '') {
        let dashBoardClaimWindow = window.open('', this._localStorageService.get('dashBoardClaimWindow' + i));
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
    let colorTheme = this._localStorageService.get('Theme');
    let sidebar = this._localStorageService.get('RightSidebar');
    let themeSkin = this._localStorageService.get('Skin');
    let isCustomLogin = this._localStorageService.get('isCustomLogin') as boolean;
    let docwindowspopupList = this._localStorageService.get('document.windowspopup');
    let maintwindowspopupList = this._localStorageService.get('maintenance.windowspopup');
    let themeMode = this._localStorageService.get('theme');
    let themeColor = this._localStorageService.get('themecolor');
    window.localStorage.clear();
    this._localStorageService.set('theme', themeMode);
    this._localStorageService.set('themecolor', themeColor);
    this._localStorageService.set('RightSidebar', sidebar);
    this._localStorageService.set('isCustomLogin', isCustomLogin);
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
          this._localStorageService.set('ssologgedout', 'true');
        else if (data.ssoLogOutError == true && data.ssologgedout == true) {
          //single logout is enabled but error occured while performing single logout at IDP
          this._localStorageService.set('ssologouterror', 'true');
          this._localStorageService.set('ssologgedout', 'false');
        }
      }
      if (this._localStorageService.get('ssologgedout') &&
        this._localStorageService.get('ssologgedout') === true) {
        this._localStorageService.set('isSsoAuthenticated', 'false');
        if (data != undefined && data.redirect != undefined) {
          this._localStorageService.set('ssologgedout', 'true');
          this._localStorageService.set('ssologouturl', data.redirect);
          this.closeAllTab(appName);
        } else {
          this.logout();
          this.closeAllTab(appName);
        }
      } else {
        if (this._localStorageService.get('ssologouterror') === true) {
          alert(this.config.configservice.Resources.singlelogoutError?.description);
        }
        this.logout();
        this.closeAllTab(appName);
      }
    }, function (error) {
      if (error.ssoLogOutError != undefined && error.ssoLogOutError == true) {
        alert(this.config.configservice.Resources.singlelogoutError?.description);
        this._localStorageService.set('ssologouterror', 'true');
        this._localStorageService.set('ssologgedout', 'false');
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
    if (this._localStorageService.get('theme'))
      this.themeMode = this._localStorageService.get('theme') as string == 'dark';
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

  bindThemeColor() {
    this.themeColors = this.config && this.config.configservice && this.config.configservice.ThemeColors ? Object.assign([], this.themeColors, this.config.configservice.ThemeColors) : this.themeColors;
    this.themeMode = (this.config && this.config.configservice && this.config.configservice.ThemeMode != null && this.config.configservice.ThemeMode.toLowerCase() == 'dark') ? true : false;
    let selectedThemeColor = this._localStorageService.get('themecolor') as string;

    if (selectedThemeColor && selectedThemeColor != '') {
      this.themeColors.map((color) => {
        if (color.color == selectedThemeColor) {
          color.active = true;
        } else {
          color.active = false;
        }
      });
    }

    let existingThemeMode = this._localStorageService.get('theme') as string;
    if (existingThemeMode != null && existingThemeMode != '' && (existingThemeMode.toLowerCase() == 'dark' || existingThemeMode.toLowerCase() == 'light')) {
      this.themeMode = existingThemeMode == 'dark';
    }
  }

  themeOpenChanged($event) {
    this.isThemeOpen = $event;
  }

  changeThemeColor = ($event) => {
    this.themeColors.forEach(colors => { $event.color == colors.color ? colors.active = true : colors.active = false });
    this._localStorageService.set('themecolor', $event.color);
    this.updatePropertyColor($event);
  }

  themeModeChange($event) {
    if ($event && $event.isDarkMode == true) {
      this.themeService.registerTheme(darkTheme);
    }
    else {
      this.themeService.registerTheme(lightTheme);
    }
    this.updatePropertyColor($event);
    this._localStorageService.set('theme', ($event && $event.isDarkMode == true) ? 'dark' : 'light');
  }


  private updatePropertyColor($event) {
    let themesProperties = $event.isDarkMode == true ? darkTheme : lightTheme;
    themesProperties.customs['--group-heading'] = $event.color?.primary;
    themesProperties.customs['--icon_color'] = $event.color?.primary;
    themesProperties.customs['--leftMenuItem-link-color'] = $event.color?.primary;
    themesProperties.customs['--icon_border_color'] = $event.shades[1]?.primary;
    themesProperties.customs['--mat-icon-color'] = $event.color?.primary;
    themesProperties.customs['--icon_color'] = $event.color?.primary;
    themesProperties.customs['--logout-brn-color'] = $event.color?.primary;
    themesProperties.customs['--landing-heading-color'] = $event.color?.primary;
    themesProperties.customs['--text-hover-color'] = $event.color?.primary;
    themesProperties.customs['--logout-brn-color'] = $event.color?.primary;
    themesProperties.customs['--tab-underline-color'] = $event.color?.primary;
    themesProperties.customs['--high-light-text-color'] = $event.color?.primary;
    themesProperties.customs['--breadcrumb-border-color'] = $event.color?.primary;
    themesProperties.customs['--grid-icon-color'] = $event.color?.primary;
    themesProperties.customs['--chip-border-color'] = $event.color?.primary;
    themesProperties.customs['--chip-icon-color'] = $event.color?.primary;
    themesProperties.customs['--source-icon'] = $event.color?.primary;
    themesProperties.customs['--date-pickerActualDate'] = $event.color?.primary;
    themesProperties.customs['--date-text-color'] = $event.color?.primary;
    themesProperties.customs['--button-secondaryOutlinedColor'] = $event.color?.primary;
    themesProperties.customs['--ag-checkbox-unchecked-color'] = $event.color?.primary;
    themesProperties.customs['--ag-header-background-color'] = $event.color?.primary;
    themesProperties.customs['--ag-balham-active-color'] = $event.color?.primary;
    themesProperties.customs['--button-disabledSecondaryOutlinedColor'] = $event.color?.primary;
    themesProperties.customs['--search-here-on-click'] = $event.color?.primary;
    themesProperties.customs['--accordion-focusOutline'] = $event.color?.primary;
    themesProperties.customs['--accordion-arrowColor'] = $event.color?.primary;
    themesProperties.customs['--accordion-arrowColor'] = $event.color?.primary;
    themesProperties.customs['--glassmorphism-gradient-2'] = $event.color?.effect; //pink
    themesProperties.customs['--circle-radial-gradient-1'] = $event.shades[3]?.effect; //pink 60%
    themesProperties.customs['--circle-radial-gradient-2'] = $event.color?.effect; //pink 100%
    themesProperties.customs['--box-radial-gradient-1'] = $event.shades[4]?.primary; // base color 80%
    themesProperties.customs['--box-radial-gradient-2'] = $event.shades[2]?.primary; // base color 30%
    themesProperties.customs['--circle-shadow-gradient-1'] = $event.shades[0]?.primary; // base color 0%
    themesProperties.customs['--circle-shadow-gradient-2'] = $event.color?.primary; // base color 100%
    themesProperties.customs['--circle-shadow-after-gradient-1'] = $event.color?.primary;  // base color 100%
    themesProperties.customs['--circle-shadow-after-gradient-2'] = $event.shades[1]?.primary; // base color 20%
    themesProperties.checkbox.baseColor = $event.color?.primary;
    themesProperties.switch.checkedBaseColor = $event.color?.primary;
    themesProperties.select.baseColor = $event.color?.primary;
    themesProperties.spinner.accentColor = $event.color?.primary;
    this.themeService.registerTheme(themesProperties);
  }
}

function closeWindowByName(winName) {
  let existingWindow = window.open('', winName);
  existingWindow.onbeforeunload = null;
  existingWindow.close();
}


