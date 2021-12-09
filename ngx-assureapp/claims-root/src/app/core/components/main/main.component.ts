import { RouteNavigationService } from '../../../services/route-navigation.service';
import { MainService } from './main.service';
import { CoreEvent } from './../../enums/core-event.enum';
import { SharedService } from './../../services/shared.service';
import { DxcResizeService, SCREEN_SIZE, ConfigurationsetupService, LocalStorageService, ThemeService } from '@dxc-technology/halstack-angular';
import { MatSidenav } from '@angular/material/sidenav';
import { Component, OnInit, HostBinding, ViewChild, Inject, ElementRef } from '@angular/core';
import { Router, ActivatedRoute, Event, NavigationEnd, NavigationStart } from '@angular/router';
import { delay } from 'rxjs/operators';
import { Subscription } from 'rxjs';
import { darkTheme, lightTheme } from '../../../../assets/themesProperties';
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

  isDarkThemeOn = false;
  selectedTheme = 'light';

  selectedThemeColor = {"primary":"#a970e8","effect":"#e6cfff"};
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
        if (this.navbar && this.navbar.nativeElement) {
          let contentPanelHeight = this.navbar.nativeElement.offsetHeight;
          contentPanelHeight = contentPanelHeight + (this.mode == 'over' ? 32 : 0);
          if (contentPanelHeight > 0) {
            this.bodyHeight = `calc(100% - ${contentPanelHeight}px)`;
          }
        }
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
    this.inititalThemeSetup();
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
      this.setThemeMode();
      this.setThemeColor();
      this.updatePropertyColor();
    });    

    this.mainService.getLastUpdate().subscribe((resource) => {
      this.resourcesLastUpdatedValue = resource.lastUpdateDate;
      if(this.resourcesLastUpdatedValue != this.localStorageService.get('lastUpdate')){

      this.localStorageService.set('lastUpdate', resource.lastUpdateDate);
      this.lastUpdated = true;
      }

      if(this.localStorageService.get('globalResources') == null || this.lastUpdated){    
        this.mainService.getGlobalResource().subscribe((resource) => {
          this.localStorageService.set('globalResources', resource._embedded.globalResources);
          this.config.configservice.Resources = resource._embedded.globalResources;
        })} 
        
        if(this.localStorageService.get('globalResources') != null )
        {this.config.configservice.Resources=this.localStorageService.get('globalResources')}
    }) 
  }

  setOpacity(hexColor: String, newOpacity: number) {
    if (hexColor) {
      const color = Color(hexColor);
      return (
        "#" +
        rgbHex(color.color[0], color.color[1], color.color[2], newOpacity)
      );
    }
    return null;
  }

  private updatePropertyColor() {
    let themesProperties = this.isDarkThemeOn ? darkTheme : lightTheme;
    themesProperties.customs['--group-heading'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--icon_color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--leftMenuItem-link-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--icon_border_color'] = this.setOpacity(this.selectedThemeColor?.primary, 0.20);     
    themesProperties.customs['--mat-icon-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--icon_color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--logout-brn-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--landing-heading-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--text-hover-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--logout-brn-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--tab-underline-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--high-light-text-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--breadcrumb-border-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--grid-icon-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--chip-border-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--chip-icon-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--source-icon'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--date-pickerActualDate'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--date-text-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--button-secondaryOutlinedColor'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--ag-checkbox-unchecked-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--ag-header-background-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--ag-balham-active-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--button-disabledSecondaryOutlinedColor'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--search-here-on-click'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--accordion-focusOutline'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--accordion-arrowColor'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--accordion-arrowColor'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--glassmorphism-gradient-2'] = this.selectedThemeColor?.effect; //pink
    themesProperties.customs['--circle-radial-gradient-1'] = this.setOpacity(this.selectedThemeColor?.primary, 0.60);
    themesProperties.customs['--circle-radial-gradient-2'] = this.selectedThemeColor?.effect; //pink 100%
    themesProperties.customs['--box-radial-gradient-1'] = this.setOpacity(this.selectedThemeColor?.primary, 0.80); 
    themesProperties.customs['--box-radial-gradient-2'] = this.setOpacity(this.selectedThemeColor?.primary, 0.30); 
    themesProperties.customs['--circle-shadow-gradient-1'] = this.setOpacity(this.selectedThemeColor?.primary, 0); 
    themesProperties.customs['--circle-shadow-gradient-2'] = this.selectedThemeColor?.primary; // base color 100%
    themesProperties.customs['--circle-shadow-after-gradient-1'] = this.selectedThemeColor?.primary;  // base color 100%
    themesProperties.customs['--circle-shadow-after-gradient-2'] = this.setOpacity(this.selectedThemeColor?.primary, 0.20);
    themesProperties.checkbox.baseColor = this.selectedThemeColor?.primary;
    themesProperties.switch.checkedBaseColor = this.selectedThemeColor?.primary;
    themesProperties.select.baseColor = this.selectedThemeColor?.primary;
    themesProperties.spinner.accentColor = this.selectedThemeColor?.primary;
    this.themeService.registerTheme(themesProperties);
  }

  private setThemeMode() {
    let selectedTheme = this.localStorageService.get('theme') as string;
    if (selectedTheme == null || selectedTheme == '') {
      if (this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.useThemeDarkMode != null) {
        this.selectedTheme = JSON.parse(this.config.configservice.Settings.useThemeDarkMode) == true ? 'dark' : 'light';
      }
      selectedTheme = this.selectedTheme;
      this.localStorageService.set('theme', selectedTheme);
    }
    else {
      this.selectedTheme = selectedTheme;
    }
    this.isDarkThemeOn = selectedTheme == 'dark';
  }

  private setThemeColor() {
    let selectedThemeColor = this.localStorageService.get('themecolor') as string;
    if (selectedThemeColor == null || selectedThemeColor == '') {
      //selectedThemeColor = JSON.parse(selectedThemeColor);
      if (this.config.configservice && this.config.configservice.ThemeColors) {
        let selectedColor = this.config.configservice.ThemeColors.filter(colors => { return colors.active == true });
        selectedColor.forEach(colors => { this.selectedThemeColor = colors.color })
      }
      if (this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.themeColor != null && this.config.configservice.Settings.themeColor != '') {
        this.selectedThemeColor = this.config.configservice.Settings.themeColor;
      }
      this.localStorageService.set('themecolor', this.selectedThemeColor);
    }
    else {
      this.selectedThemeColor = selectedThemeColor as any; 
    }
    if (this.config && this.config.configservice && this.config.configservice.ThemeColors)
      this.config.configservice.ThemeColors.forEach(colors => { this.selectedThemeColor == colors.color ? colors.active = true : colors.active = false });
  }

  private inititalThemeSetup = () => {
    let updateTheme = false;
    let selectedTheme = this.localStorageService.get('theme') as string;
    let selectedThemeColor = this.localStorageService.get('themecolor') as string;
    if (selectedThemeColor != null || selectedThemeColor != '') {
      //selectedThemeColor = JSON.parse(selectedThemeColor);
      this.selectedThemeColor = selectedThemeColor as any;
      updateTheme = true;
    }
    if (selectedTheme != null || selectedTheme != '' && updateTheme == true) {
      this.selectedTheme = selectedTheme;
      this.isDarkThemeOn = selectedTheme == 'dark';
      this.updatePropertyColor();
    }
  }
}