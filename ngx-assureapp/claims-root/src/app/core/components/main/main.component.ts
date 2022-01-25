import { RouteNavigationService } from '../../../services/route-navigation.service';
import { MainService } from './main.service';
import { CoreEvent } from './../../enums/core-event.enum';
import { SharedService } from './../../services/shared.service';
import { DxcResizeService, SCREEN_SIZE, ConfigurationsetupService, LocalStorageService, ThemeService, IThemeInfo } from '@dxc-technology/halstack-angular';
import { MatSidenav } from '@angular/material/sidenav';
import { Component, OnInit, HostBinding, ViewChild, Inject, ElementRef } from '@angular/core';
import { Router, ActivatedRoute, Event, NavigationEnd, NavigationStart } from '@angular/router';
import { delay } from 'rxjs/operators';
import { Subscription } from 'rxjs';
import * as Color from "color";
import rgbHex from "rgb-hex";

@Component({
  selector: 'app-main',
  templateUrl: './main.component.html',
  styleUrls: ['./main.component.scss']
})
export class MainComponent implements OnInit {
  @HostBinding('attr.ngNoHost') noHost = '';
  @ViewChild('sidenav', { static: false }) sidenav: MatSidenav;
  @ViewChild('navbar', { read: ElementRef, static: false }) navbar: ElementRef;

  size;
  routerIcon: any;
  previousState: string;
  error = false;
  mode = 'side';
  subscription: Subscription;
  bodyHeight: string = 'calc(100% - 5%)';
  themeInfo: IThemeInfo = null;
  isTransparent: boolean = false;
  selectedBackground: any = null;
  resourcesLastUpdatedValue: any;
  lastUpdated: boolean;

  constructor(private router: Router,
    private activatedRoute: ActivatedRoute,
    private sharedServiceEvent: SharedService,
    private resizeSvc: DxcResizeService,
    private routeNavigationService: RouteNavigationService,
    private config: ConfigurationsetupService,
    private localStorageService: LocalStorageService,
    private mainService: MainService,
    @Inject("ThemeService") private themeService: ThemeService,) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        if (x > 2) {
          if (this.sidenav) {
            this.sidenav.open();
          }
          this.mode = 'side';
        } else {
          this.mode = 'over';
          if (this.sidenav) {
            this.sidenav.close();
          }
        }
        setTimeout(() => { this.calcHeight() }, 200);
      });

    this.sharedServiceEvent.getEvent().subscribe((coreEvent: CoreEvent) => {
      if (this.sidenav.opened) {
        this.sidenav.close();
      } else {
        if (this.sidenav) {
          this.sidenav.open();
        }
      }
    });
    this.config.onConfigLoad.subscribe(next => {
      if (next == true) {
        this.inititalThemeSetup();
        this.config.configservice.ThemeInfo.subscribe(themeInfo => {
          this.themeInfo = themeInfo
          let bg = themeInfo.backgrounds.filter(background => background.active == true);
          this.selectedBackground = bg.length > 0 ? bg[0] : null;
          setTimeout(() => { this.calcHeight() }, 200);
        });
      }
    })
  }

  ngOnInit() {
    this.router.events.subscribe((event: Event) => {
      if (event instanceof NavigationStart) {
        if (event && event.url.indexOf('/logout') >= 0) {
          this.error = true;
        }
      }
    });

    this.mainService.getSettings().subscribe((response) => {
      this.config.configservice.Settings = response.settings;
      this.inititalThemeSetup(this.config?.configservice?.Settings?.useThemeDarkMode,
        this.config?.configservice?.Settings?.ThemeColors,
        this.config?.configservice?.Settings?.isTransparent,
        this.config?.configservice?.Settings?.backgroundId);
    });

    this.mainService.getLastUpdate().subscribe((resource) => {
      this.resourcesLastUpdatedValue = resource.lastUpdateDate;
      if (this.resourcesLastUpdatedValue != this.localStorageService.get('lastUpdate')) {

        this.localStorageService.set('lastUpdate', resource.lastUpdateDate);
        this.lastUpdated = true;
      }

      if (this.localStorageService.get('globalResources') == null || this.lastUpdated) {
        this.mainService.getGlobalResource().subscribe((resource) => {
          this.localStorageService.set('globalResources', resource._embedded.globalResources);
          this.config.configservice.Resources = resource._embedded.globalResources;
        })
      }

      if (this.localStorageService.get('globalResources') != null) { this.config.configservice.Resources = this.localStorageService.get('globalResources') }
    })
  }

  private calcHeight() {
    if (this.navbar && this.navbar.nativeElement) {
      let contentPanelHeight = this.navbar.nativeElement.offsetHeight;
      contentPanelHeight = contentPanelHeight + (this.mode == 'over' ? 32 : 0);
      if (contentPanelHeight > 0) {
        this.bodyHeight = `calc(100% - ${contentPanelHeight}px)`;
      }
    }
  }

  private inititalThemeSetup = (isDarkMode = null, selectedColor = null, isTransparentEnabled = null, backgroundId = null) => {
    isDarkMode = isDarkMode != undefined ? JSON.parse(isDarkMode) : null;

    let selectedThemeColor = this.localStorageService.get('themecolor');
    selectedThemeColor = selectedThemeColor == null || selectedThemeColor === '' ? selectedColor : selectedThemeColor;

    let themeBackgroundId = this.localStorageService.get('themeBackground') as string;
    themeBackgroundId = themeBackgroundId == null || themeBackgroundId === '' ? backgroundId : themeBackgroundId;

    let isDark = this.localStorageService.get('isDark');
    isDark = isDark == null || isDark === '' ? isDarkMode : isDark;

    let isTransparent = this.localStorageService.get('isTransparent');
    isTransparent = isTransparent == null || isTransparent === '' ? isTransparentEnabled : isTransparent;

    let themeInfo = this.config.configservice.ThemeInfo.getValue();

    themeInfo.isDarkMode = isDark == true || isDark == 'true';
    themeInfo.isTransparent = isTransparent == true || isTransparent == 'true';
    let selectedColorIndex = themeInfo.themeColors.findIndex(color => JSON.stringify(color.color) == JSON.stringify(selectedThemeColor));
    themeInfo.themeColors[selectedColorIndex < 0 ? 0 : selectedColorIndex].active = true;
    let selectedBackgroundIndex = themeInfo.backgrounds.findIndex(background => background.id == themeBackgroundId);
    themeInfo.backgrounds[selectedBackgroundIndex < 0 ? 0 : selectedBackgroundIndex].active = true;

    // this.isDarkThemeOn = themeInfo.isDarkMode;
    this.isTransparent = themeInfo.isTransparent
    // this.selectedThemeColor = themeInfo.themeColors[selectedColorIndex < 0 ? 0 : selectedColorIndex].color;
    // this.selectedThemeBackgroundId = themeInfo.backgrounds[selectedBackgroundIndex < 0 ? 0 : selectedBackgroundIndex].id;
    this.sharedServiceEvent.updateLocalStorage(themeInfo, this.localStorageService);
    // if (JSON.stringify(this.localStorageService.get('themecolor')) != JSON.stringify(themeInfo.themeColors[selectedColorIndex < 0 ? 0 : selectedColorIndex].color)) {
    //   this.localStorageService.set('themecolor', themeInfo.themeColors[selectedColorIndex < 0 ? 0 : selectedColorIndex].color);
    // }

    // if (this.localStorageService.get('themeBackground') != themeInfo.backgrounds[selectedBackgroundIndex < 0 ? 0 : selectedBackgroundIndex].id) {
    //   this.localStorageService.set('themeBackground', themeInfo.backgrounds[selectedBackgroundIndex < 0 ? 0 : selectedBackgroundIndex].id);
    // }

    // if (this.localStorageService.get('isDark') != themeInfo.isDarkMode.toString()) {
    //   this.localStorageService.set('isDark', themeInfo.isDarkMode);
    // }

    // if (this.localStorageService.get('isTransparent') != themeInfo.isTransparent.toString()) {
    //   this.localStorageService.set('isTransparent', themeInfo.isTransparent);
    // }
    this.config.configservice.ThemeInfo.next(themeInfo);
    this.sharedServiceEvent.updatePropertyColor(themeInfo, this.themeService);
  }
}