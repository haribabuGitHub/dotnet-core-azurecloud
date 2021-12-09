import { ConfigurationsetupService, LocalStorageService, ThemeService } from '@dxc-technology/halstack-angular';
import { AppService } from './app.service';
import { Component, OnInit, Inject } from '@angular/core';
import { darkTheme, lightTheme } from '../assets/themesProperties';
import * as Color from "color";
import rgbHex from "rgb-hex";

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  title = 'Configuration Manager';
  isDarkThemeOn = false;
  selectedTheme = 'light';
  selectedThemeColor: {'primary': string, 'effect': string} = { 
		"primary": "#a970e8",
		"effect": "#a970e840"
	  };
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
      
    this.mainService.getSettings().subscribe((response) => {
      this.config.configservice.Settings = response.settings;
      this.setThemeMode();
      this.setThemeColor();
      this.updatePropertyColor();
      this.startLocalstorageCheck();
    });
  }

  onChange(event: any) {
  };


  ngOnInit() {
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

  private updatePropertyColor = () => {
    let themesProperties = this.isDarkThemeOn ? darkTheme : lightTheme;
    themesProperties.customs['--group-heading'] = this.selectedThemeColor?.primary;
    // themesProperties.customs['--icon_color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--leftMenuItem-link-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--icon_border_color'] = this.setOpacity(this.selectedThemeColor?.primary, 0.20);
    themesProperties.customs['--select-selectedOptionBackgroundColor'] = this.setOpacity(this.selectedThemeColor?.primary, 0.20);
    themesProperties.customs['--sub_head_color'] = this.setOpacity(this.selectedThemeColor?.primary, 0.30);
    themesProperties.customs['--mat-icon-color'] = this.selectedThemeColor?.primary;    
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
    themesProperties.customs['--date-pickerSelectedDateBackgroundColor'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--date-text-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--button-secondaryOutlinedColor'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--ag-checkbox-unchecked-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--ag-balham-active-color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--button-disabledSecondaryOutlinedColor'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--grid_link_color'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--search-here-on-click'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--accordion-focusOutline'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--accordion-arrowColor'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--inputText-focusColor'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--localization-submenu-icon'] = this.selectedThemeColor?.primary;
    themesProperties.customs['--glassmorphism-gradient-2'] = this.selectedThemeColor?.effect; //pink
    themesProperties.customs['--circle-radial-gradient-1'] = this.setOpacity(this.selectedThemeColor?.effect, 0.60); //pink 60%
    themesProperties.customs['--circle-radial-gradient-2'] = this.selectedThemeColor?.effect; //pink 100%
    themesProperties.customs['--box-radial-gradient-1'] = this.setOpacity(this.selectedThemeColor?.primary, 0.80); // base color 80%
    themesProperties.customs['--box-radial-gradient-2'] = this.setOpacity(this.selectedThemeColor?.primary, 0.30); // base color 30%
    themesProperties.customs['--circle-shadow-gradient-1'] = this.setOpacity(this.selectedThemeColor?.primary, 0); // base color 0%
    themesProperties.customs['--circle-shadow-gradient-2'] = this.selectedThemeColor.primary; // base color 100%
    themesProperties.customs['--circle-shadow-after-gradient-1'] = this.selectedThemeColor?.primary;  // base color 100%
    themesProperties.customs['--circle-shadow-after-gradient-2'] = this.setOpacity(this.selectedThemeColor?.primary, 0.20); // base color 20%
    themesProperties.customs['--dialog-backgroundColor'] = this.setOpacity(this.selectedThemeColor?.primary, 0.30);
    themesProperties.customs['--grid-head-clr-grad-mix'] = this.setOpacity(this.selectedThemeColor?.primary, 0.30); // base color 80%
    themesProperties.customs['--grid-head-clr-grad'] = this.setOpacity(this.selectedThemeColor?.primary, 0.30); // base color 30%
    themesProperties.customs['--grid-head-clr'] = this.setOpacity(this.selectedThemeColor?.primary, 0.80); // base color 30%
    themesProperties.customs['--grid-nth-child-color'] = this.setOpacity(this.selectedThemeColor?.primary, 0.20); // base color 30%
    themesProperties.customs['--grid-bg'] = this.setOpacity(this.selectedThemeColor?.primary, 0); // base color 0%
    themesProperties.customs['--grid-table-head-clr-hover'] = this.setOpacity(this.selectedThemeColor?.primary, 0.20); // base color 0%
    themesProperties.customs['--code-header-bg_color'] = this.selectedThemeColor?.primary;  // base color 100%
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
    let selectedThemeColor = this.localStorageService.get('themecolor');
    if (selectedThemeColor?.primary == null || selectedThemeColor?.primary == '') {
      if (this.config.configservice && this.config.configservice.ThemeColors) {
        let selectedColor = this.config.configservice.ThemeColors.filter(colors => { return colors.active == true });
        selectedColor.forEach(colors => { this.selectedThemeColor = colors.color })
      }
      if (this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.themeColor != null && this.config.configservice.Settings.themeColor != '') {
        selectedThemeColor = this.config.configservice.Settings.themeColor;
      }
      this.localStorageService.set('themecolor', selectedThemeColor);
    }
    else {
      this.selectedThemeColor = selectedThemeColor;
    }
    if (this.config && this.config.configservice && this.config.configservice.ThemeColors)
      this.config.configservice.ThemeColors.forEach(colors => { this.selectedThemeColor?.primary == colors.color?.primary ? colors.active = true : colors.active = false });
  }

  private startLocalstorageCheck = () => {
    window.addEventListener("storage", this.storageEventListener.bind(this));
  }

  
  private inititalThemeSetup = () => {
    let updateTheme = false;
    let selectedTheme = this.localStorageService.get('theme') as string;
    let selectedThemeColor = this.localStorageService.get('themecolor');
    if (selectedThemeColor?.primary != null || selectedThemeColor?.primary != '') {
      this.selectedThemeColor = selectedThemeColor;
      updateTheme = true;
    }
    if (selectedTheme != null || selectedTheme != '' && updateTheme == true) {
      this.selectedTheme = selectedTheme;
      this.isDarkThemeOn = selectedTheme == 'dark';
      this.updatePropertyColor();
    }
  }

  private resorcesCheck = () => {
    if(self==top){ 
      this.mainService.getLastUpdate().subscribe((resource) => {
        if(resource.lastUpdatedDate != this.localStorageService.get('lastUpdate')){

        this.localStorageService.set('lastUpdate', resource.lastUpdatedDate);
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
    else
    {
      if(this.localStorageService.get('globalResources') != null )
        {this.config.configservice.Resources=this.localStorageService.get('globalResources')}
    }
  }

  private storageEventListener = (event: StorageEvent) => {
    const storageTheme: string = this.localStorageService.get('theme');
    const storageThemeColor = this.localStorageService.get('themecolor');
    if (storageTheme != null && storageTheme != '' && storageTheme != this.selectedTheme) {
      this.selectedTheme = storageTheme;
      this.isDarkThemeOn = storageTheme == 'dark';
    }
    if (storageThemeColor?.primary != null && storageThemeColor?.primary != '' && storageThemeColor?.primary != this.selectedThemeColor?.primary) {
      this.selectedThemeColor = storageThemeColor;
    }
    this.updatePropertyColor();
  }

}
