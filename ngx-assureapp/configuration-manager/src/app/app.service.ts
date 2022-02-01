
import { IRequest, EMethod, ResourceRequestService, LocalStorageService } from '@dxc-technology/halstack-angular';
import { Injectable } from '@angular/core';
import { darkTheme, lightTheme } from '../assets/themesProperties';
import * as Color from "color";
import rgbHex from "rgb-hex";

@Injectable({
  providedIn: 'root'
})
export class AppService {

  constructor(private _reqResource: ResourceRequestService,
    private _localStorage: LocalStorageService ) { }
  getSettings() {
    const _request: IRequest = {
      url: 'resource/formats',
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }  

  getLastUpdate() {
    const _request: IRequest = {
      url: 'resources/lastupdated',
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }  
  
  getGlobalResource() {
    const _request: IRequest = {
      url: 'resources?format=all',
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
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
      themesProperties.customs['--grid-head-bg'] = this.setOpacity(color?.primary, 0.90);
      themesProperties.customs['--select-selectedOptionBackgroundColor'] = this.setOpacity(color?.primary, 0.20);
      themesProperties.customs['--sub_head_color'] = this.setOpacity(color?.primary, 0.30);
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
      themesProperties.customs['--date-pickerSelectedDateBackgroundColor'] = color?.primary;
      themesProperties.customs['--date-text-color'] = color?.primary;
      themesProperties.customs['--button-secondaryOutlinedColor'] = color?.primary;
      themesProperties.customs['--ag-checkbox-unchecked-color'] = color?.primary;
      themesProperties.customs['--ag-header-background-color'] = color?.primary;
      themesProperties.customs['--ag-balham-active-color'] = color?.primary;
      themesProperties.customs['--button-disabledSecondaryOutlinedColor'] = color?.primary;
      themesProperties.customs['--grid_link_color'] = color?.primary;
      themesProperties.customs['--search-here-on-click'] = color?.primary;
      themesProperties.customs['--accordion-focusOutline'] = color?.primary;
      themesProperties.customs['--accordion-arrowColor'] = color?.primary;
      themesProperties.customs['--inputText-focusColor'] = color?.primary;
      themesProperties.customs['--localization-submenu-icon'] = color?.primary;      
      themesProperties.customs['--glassmorphism-gradient-2'] = color?.effect; //pink
      themesProperties.checkbox.baseColor = color?.primary;
      themesProperties.switch.checkedBaseColor = color?.primary;
      themesProperties.select.baseColor = color?.primary;
      themesProperties.spinner.accentColor = color?.primary;
      themesProperties.customs['--breadcrumb-bg-color'] = this.setOpacity(themesProperties.customs['--breadcrumb-bg-color'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--menupanel-center-background_color'] = this.setOpacity(themesProperties.customs['--menupanel-center-background_color'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--menupanel-left-background_color'] = this.setOpacity(themesProperties.customs['--menupanel-left-background_color'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--background_color'] = this.setOpacity(themesProperties.customs['--background_color'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--header-background_color'] = this.setOpacity(themesProperties.customs['--header-background_color'], themeInfo.isTransparent == true ? '90%' : '100%');
      themesProperties.customs['--code-header-bg-color'] = this.setOpacity(themesProperties.customs['--code-header-bg-color'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--menu_background_color'] = this.setOpacity(themesProperties.customs['--menu_background_color'], themeInfo.isTransparent == true ? '0' : '100%');      
      themesProperties.customs['--grid-head-clr'] = this.setOpacity(themesProperties.customs['--grid-head-clr'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--card-bg-color'] = this.setOpacity(themesProperties.customs['--card-bg-color'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--breadcrumb-outline'] = this.setOpacity(themesProperties.customs['--breadcrumb-outline'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--search-bg-color'] = this.setOpacity(themesProperties.customs['--search-bg-color'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--text-muted-color'] = this.setOpacity(themesProperties.customs['--text-muted-color'], themeInfo.isTransparent == true ? '100%' : '100%');      
      themesProperties.customs['--logout-text-color'] = this.setOpacity(themesProperties.customs['--logout-text-color'], themeInfo.isTransparent == true ? '100%' : '100%');
      themesProperties.customs['--selected-icon-color'] = this.setOpacity(themesProperties.customs['--selected-icon-color'], themeInfo.isTransparent == true ? '100%' : '100%');
      themesProperties.customs['--froala-toolbar-bg-color'] = this.setOpacity(themesProperties.customs['--froala-toolbar-bg-color'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['-logout-bg-color'] = this.setOpacity(themesProperties.customs['-logout-bg-color'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--select-panel-bg-color'] = this.setOpacity(themesProperties.customs['--select-panel-bg-color'], themeInfo.isTransparent == true ? '80%' : '100%');
      themesProperties.customs['--grid-nth-child-color'] = this.setOpacity(themesProperties.customs['--grid-nth-child-color'], themeInfo.isTransparent == true ? '40%' : '30%');
      themesProperties.customs['--grid-bg'] = this.setOpacity(themesProperties.customs['--grid-bg'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--grid-head-clr-grad-mix'] = this.setOpacity(themesProperties.customs['--grid-head-clr-grad-mix'], themeInfo.isTransparent == true ? '40%' : '100%');
      themesProperties.customs['--grid-head-clr-grad'] = this.setOpacity(themesProperties.customs['--grid-head-clr-grad'], themeInfo.isTransparent == true ? '70%' : '100%');
      themesProperties.customs['-dialog-overlayColor'] = this.setOpacity(themesProperties.customs['-dialog-overlayColor'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--grid-table-head-clr-hover'] = this.setOpacity(themesProperties.customs['--grid-table-head-clr-hover'], themeInfo.isTransparent == true ? '20%' : '100%');
      themesProperties.customs['--box-backgroundColor'] = this.setOpacity(themesProperties.customs['--box-backgroundColor'], themeInfo.isTransparent == true ? '0%' : '100%');   
      themesProperties.customs['--editor-bg'] = this.setOpacity(themesProperties.customs['--editor-bg'], themeInfo.isTransparent == true ? '0' : '100%');
      themesProperties.customs['--CodeMirror-gutters'] = this.setOpacity(themesProperties.customs['--CodeMirror-gutters'], themeInfo.isTransparent == true ? '0' : '100%');   
      themesProperties.customs['--editor-mirror-bg'] = this.setOpacity(themesProperties.customs['--editor-mirror-bg'], themeInfo.isTransparent == true ? '60%' : '100%');
      themesProperties.customs['--accordion-backgroundColor'] = this.setOpacity(themesProperties.customs['--accordion-backgroundColor'], themeInfo.isTransparent == true ? '20%' : '100%');
      themesProperties.customs['--dashboard-dxc-chip-bg'] = color?.primary;
      themesProperties.toggle.unselectedHoverBaseColor = this.setOpacity(color?.primary, 0.20);
      themesProperties.toggle.selectedBaseColor = this.setOpacity(color?.primary, 0.60);
      themesProperties.toggle.selectedHoverBaseColor = this.setOpacity(color?.primary, 0.60); 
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
