import { CoreEvent } from './../enums/core-event.enum';
import { Subject, Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { darkTheme, lightTheme } from 'src/assets/themesProperties';
import * as Color from "color";
import rgbHex from 'rgb-hex';

@Injectable({
  providedIn: 'root'
})
export class SharedService {
  private sharedCoreEvent = null;

  constructor() {
    this.sharedCoreEvent = new Subject<any>();
  }
  sendEvent(coreEvent: CoreEvent) {
    this.sharedCoreEvent.next(coreEvent);
  }

  getEvent(): Observable<any> {
    return this.sharedCoreEvent.asObservable();
  }

  updateLocalStorage(themeInfo, localStorageService) {
    let selectedColorIndex = themeInfo.themeColors.findIndex(color => color.active == true);
    let selectedBackgroundIndex = themeInfo.backgrounds.findIndex(color => color.active == true);

    if (JSON.stringify(localStorageService.get('themecolor')) != JSON.stringify(themeInfo.themeColors[selectedColorIndex < 0 ? 0 : selectedColorIndex].color)) {
      localStorageService.set('themecolor', themeInfo.themeColors[selectedColorIndex < 0 ? 0 : selectedColorIndex].color);
    }

    if (localStorageService.get('themeBackground') != themeInfo.backgrounds[selectedBackgroundIndex < 0 ? 0 : selectedBackgroundIndex].id) {
      localStorageService.set('themeBackground', themeInfo.backgrounds[selectedBackgroundIndex < 0 ? 0 : selectedBackgroundIndex].id);
    }

    if (localStorageService.get('isDark') != themeInfo.isDarkMode.toString()) {
      localStorageService.set('isDark', themeInfo.isDarkMode);
    }

    if (localStorageService.get('isTransparent') != themeInfo.isTransparent.toString()) {
      localStorageService.set('isTransparent', themeInfo.isTransparent);
    }
  }

  updatePropertyColor(themeInfo, themeService) {
    let themesProperties = themeInfo.isDarkMode == true ? darkTheme : lightTheme;
    let selectedColor = themeInfo.themeColors.filter(color => color.active == true);
    let color = null;
    if (selectedColor.length > 0)
      color = selectedColor[0].color;
    themesProperties.customs['--group-heading'] = color?.primary;
    themesProperties.customs['--icon_color'] = color?.primary;
    themesProperties.customs['--leftMenuItem-link-color'] = color?.primary;
    themesProperties.customs['--icon_border_color'] = this.setOpacity(color?.primary, 0.20);
    themesProperties.customs['--mat-icon-color'] = color?.primary;
    themesProperties.customs['--icon_color'] = color?.primary;
    themesProperties.customs['--logout-brn-color'] = color?.primary;
    themesProperties.customs['--landing-heading-color'] = color?.primary;
    themesProperties.customs['--text-hover-color'] = color?.primary;
    themesProperties.customs['--logout-brn-color'] = color?.primary;
    themesProperties.customs['--tab-underline-color'] = color?.primary;
    themesProperties.customs['--high-light-text-color'] = color?.primary;
    themesProperties.customs['--breadcrumb-border-color'] = color?.primary;
    themesProperties.customs['--grid-icon-color'] = color?.primary;
    themesProperties.customs['--chip-border-color'] = color?.primary;
    themesProperties.customs['--chip-icon-color'] = color?.primary;
    themesProperties.customs['--source-icon'] = color?.primary;
    themesProperties.customs['--date-pickerActualDate'] = color?.primary;
    themesProperties.customs['--date-text-color'] = color?.primary;
    themesProperties.customs['--button-secondaryOutlinedColor'] = color?.primary;
    themesProperties.customs['--ag-checkbox-unchecked-color'] = color?.primary;
    themesProperties.customs['--ag-header-background-color'] = color?.primary;
    themesProperties.customs['--ag-balham-active-color'] = color?.primary;
    themesProperties.customs['--button-disabledSecondaryOutlinedColor'] = color?.primary;
    themesProperties.customs['--search-here-on-click'] = color?.primary;
    themesProperties.customs['--accordion-focusOutline'] = color?.primary;
    themesProperties.customs['--accordion-arrowColor'] = color?.primary;
    themesProperties.customs['--accordion-arrowColor'] = color?.primary;
    themesProperties.customs['--glassmorphism-gradient-2'] = color?.effect; //pink
    // themesProperties.customs['--circle-radial-gradient-1'] = this.setOpacity(color?.primary, 0.60);
    // themesProperties.customs['--circle-radial-gradient-2'] = color?.effect; //pink 100%
    // themesProperties.customs['--box-radial-gradient-1'] = this.setOpacity(color?.primary, 0.80);
    // themesProperties.customs['--box-radial-gradient-2'] = this.setOpacity(color?.primary, 0.30);
    // themesProperties.customs['--circle-shadow-gradient-1'] = this.setOpacity(color?.primary, 0);
    // themesProperties.customs['--circle-shadow-gradient-2'] = color?.primary; // base color 100%
    // themesProperties.customs['--circle-shadow-after-gradient-1'] = color?.primary;  // base color 100%
    // themesProperties.customs['--circle-shadow-after-gradient-2'] = this.setOpacity(color?.primary, 0.20);    
    themesProperties.customs['--text-muted-color'] = this.setOpacity(themesProperties.customs['--text-muted-color'], themeInfo.isTransparent == true ? '100%' : '100%');    
    themesProperties.customs['--logout-text-color'] = this.setOpacity(themesProperties.customs['--logout-text-color'], themeInfo.isTransparent == true ? '100%' : '100%');
    themesProperties.customs['--selected-icon-color'] = this.setOpacity(themesProperties.customs['--selected-icon-color'], themeInfo.isTransparent == true ? '100%' : '100%');
    themesProperties.customs['--text-shadow'] = this.setOpacity(themesProperties.customs['--text-shadow'], themeInfo.isTransparent == true ? '100%' : '0');
    themesProperties.checkbox.baseColor = color?.primary;
    themesProperties.switch.checkedBaseColor = color?.primary;
    themesProperties.select.baseColor = color?.primary;
    themesProperties.spinner.accentColor = color?.primary;
    themesProperties.customs['--breadcrumb-bg-color'] = this.setOpacity(themesProperties.customs['--breadcrumb-bg-color'], themeInfo.isTransparent == true ? '0' : '100%');
    themesProperties.customs['--menupanel-center-background_color'] = this.setOpacity(themesProperties.customs['--menupanel-center-background_color'], themeInfo.isTransparent == true ? '0' : '100%');
    themesProperties.customs['--menupanel-left-background_color'] = this.setOpacity(themesProperties.customs['--menupanel-left-background_color'], themeInfo.isTransparent == true ? '0' : '100%');    
    themesProperties.customs['--background_color'] = this.setOpacity(themesProperties.customs['--background_color'], themeInfo.isTransparent == true ? '0' : '100%');
    themesProperties.customs['--header-background_color'] = this.setOpacity(themesProperties.customs['--header-background_color'], themeInfo.isTransparent == true ? '0' : '100%');
    themesProperties.customs['--code-header-bg_color'] = this.setOpacity(themesProperties.customs['--code-header-bg_color'], themeInfo.isTransparent == true ? '0' : '100%');
    themesProperties.customs['--menu_background_color'] = this.setOpacity(themesProperties.customs['--menu_background_color'], themeInfo.isTransparent == true ? '0' : '100%');
    themeService.registerTheme(themesProperties);
  }

  setOpacity(hexColor: String, newOpacity: number | string) {
    if (hexColor) {
      const color = Color(hexColor);
      return (
        "#" +
        rgbHex(color.color[0], color.color[1], color.color[2], newOpacity)
      );
    }
    return null;
  }

}
