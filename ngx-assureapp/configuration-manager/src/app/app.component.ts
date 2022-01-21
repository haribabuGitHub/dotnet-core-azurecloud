import { ConfigurationsetupService, IThemeInfo, LocalStorageService, ThemeService } from '@dxc-technology/halstack-angular';
import { AppService } from './app.service';
import { Component, OnInit, Inject } from '@angular/core';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {

  title = 'Configuration Manager';
  isTransparent = false;
  themeInfo: IThemeInfo = null;
  lastUpdated: boolean;

  constructor(
    @Inject("ThemeService") private themeService: ThemeService,
    private mainService: AppService,
    private localStorageService: LocalStorageService,
    private config: ConfigurationsetupService
  ) {
    sessionStorage.setItem('session', this.localStorageService.get('session'));
    this.inititalThemeSetup();
    this.resorcesCheck();

    this.config.onConfigLoad.subscribe(next => {
      if (next == true) {
        this.inititalThemeSetup();
        this.config.configservice.ThemeInfo.subscribe(themeInfo => {
          this.themeInfo = themeInfo;
        });
      }
    })
    this.mainService.getSettings().subscribe((response) => {
      this.config.configservice.Settings = response.settings;
      this.inititalThemeSetup(this.config?.configservice?.Settings?.useThemeDarkMode,
        this.config?.configservice?.Settings?.ThemeColors,
        this.config?.configservice?.Settings?.isTransparent,
        this.config?.configservice?.Settings?.backgroundId);
      this.startLocalstorageCheck();
    });
  }

  onChange(event: any) {
  };


  ngOnInit() {
  }

  private startLocalstorageCheck = () => {
    window.addEventListener("storage", this.storageEventListener.bind(this));
  }

  private inititalThemeSetup = (isDarkMode = null, selectedColor = null, isTransparentEnabled = null, backgroundId = null) => {
    isDarkMode = isDarkMode != undefined ? JSON.parse(isDarkMode) : null;
    themesProperties.customs['--accordion-backgroundColor'] = this.setOpacity(this.selectedThemeColor, 0.20);
    themesProperties.customs['--dashboard-dxc-chip-bg'] = this.selectedThemeColor;
    //themesProperties.accordion.accentColor = this.selectedThemeColor;
    //themesProperties.accordion.baseColor = this.setOpacity(this.selectedThemeColor, 0.60);

    themesProperties.toggle.unselectedHoverBaseColor = this.setOpacity(this.selectedThemeColor, 0.20);
    themesProperties.toggle.selectedBaseColor = this.setOpacity(this.selectedThemeColor, 0.60);
    themesProperties.toggle.selectedHoverBaseColor = this.setOpacity(this.selectedThemeColor, 0.60);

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

    this.isTransparent = themeInfo.isTransparent
    this.mainService.updateLocalStorage(themeInfo, this.localStorageService);
    this.mainService.updatePropertyColor(themeInfo, this.themeService);
    this.config.configservice.ThemeInfo.next(themeInfo);
  }

  private resorcesCheck = () => {
    if (self == top) {
      this.mainService.getLastUpdate().subscribe((resource) => {
        if (resource.lastUpdatedDate != this.localStorageService.get('lastUpdate')) {

          this.localStorageService.set('lastUpdate', resource.lastUpdatedDate);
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
    else {
      if (this.localStorageService.get('globalResources') != null) { this.config.configservice.Resources = this.localStorageService.get('globalResources') }
    }
  }

  private storageEventListener = (event: StorageEvent) => {
    const isDark = this.localStorageService.get('isDark');
    const themeColor = this.localStorageService.get('themecolor');
    const isTransparent = this.localStorageService.get('isTransparent');
    const backgroundId = this.localStorageService.get('themeBackground');

    let selectedColorIndex = this.themeInfo.themeColors.findIndex(color => color.active == true);
    let selectedBackgroundIndex = this.themeInfo.backgrounds.findIndex(color => color.active == true);

    if (JSON.stringify(themeColor) != JSON.stringify(this.themeInfo.themeColors[selectedColorIndex < 0 ? 0 : selectedColorIndex].color)) {
      this.themeInfo.themeColors.forEach(color => {
        color.active = JSON.stringify(themeColor) == JSON.stringify(color.color)
      });
    }

    if (backgroundId != this.themeInfo.backgrounds[selectedBackgroundIndex < 0 ? 0 : selectedBackgroundIndex].id) {
      this.themeInfo.backgrounds.forEach(background => {
        background.active = backgroundId == background.id
      });
    }

    if (isDark != this.themeInfo.isDarkMode) {
      this.themeInfo.isDarkMode = isDark == true;
    }

    if (isTransparent != this.themeInfo.isTransparent) {
      this.themeInfo.isTransparent = isTransparent == true;
    }
    this.mainService.updatePropertyColor(this.themeInfo, this.themeService);
    this.config.configservice.ThemeInfo.next(this.themeInfo);
  }

}
