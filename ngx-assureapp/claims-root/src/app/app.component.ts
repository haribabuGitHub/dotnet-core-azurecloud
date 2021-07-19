import { Component, Inject } from '@angular/core';
import { darkTheme, lightTheme } from '../assets/themesProperties';
import { ThemeService, LocalStorageService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import * as Color from "color";
import rgbHex from "rgb-hex";


@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title = 'claims-core';
  isDarkThemeOn = false;
  selectedTheme = 'light';

  selectedThemeColor = '#a970e8';
  constructor(
    @Inject("ThemeService") private themeService: ThemeService,
    private localStorageService: LocalStorageService,
    private configService: ConfigurationsetupService) {
    let selectedTheme = this.localStorageService.get('theme') as string;
    let selectedThemeColor = this.localStorageService.get('themecolor') as string;
    if (selectedTheme == null || selectedTheme == '') {
      selectedTheme = this.selectedTheme;
      this.localStorageService.set('theme', selectedTheme);
    }
    else {
      this.selectedTheme = selectedTheme;
    }
    if (selectedThemeColor == null || selectedThemeColor == '') {
    if (this.configService && this.configService.configservice && this.configService.configservice.ThemeColors) {
        let selectedColor = this.configService.configservice.ThemeColors.filter(colors => { return colors.active == true });
        selectedColor.forEach(colors => { this.selectedThemeColor = colors.color })
      }
      selectedThemeColor = this.selectedThemeColor;
      this.localStorageService.set('themecolor', selectedThemeColor);
    }
    else {
      this.selectedThemeColor = selectedThemeColor;
    }
    this.isDarkThemeOn = selectedTheme == 'dark';
    if (this.configService && this.configService.configservice && this.configService.configservice.ThemeColors)
      this.configService.configservice.ThemeColors.forEach(colors => { selectedThemeColor == colors.color ? colors.active = true : colors.active = false });
    this.updatePropertyColor();
  }

  setOpacity(hexColor: String, newOpacity: number) {
    if (hexColor) {
      const color = Color(hexColor);
      console.log();
      return (
        "#" +
        rgbHex(color.color[0], color.color[1], color.color[2], newOpacity)
      );
    }
    return null;
  }

  private updatePropertyColor = () => {
    let themesProperties = this.isDarkThemeOn ? darkTheme : lightTheme;
    themesProperties.customs['--group-heading'] = this.selectedThemeColor;
    themesProperties.customs['--icon_color'] = this.selectedThemeColor;
    themesProperties.customs['--leftMenuItem-link-color'] = this.selectedThemeColor;
    themesProperties.customs['--icon_border_color'] = this.setOpacity(this.selectedThemeColor, 0.20);
    themesProperties.customs['--mat-icon-color'] = this.selectedThemeColor;
    themesProperties.customs['--icon_color'] = this.selectedThemeColor;
    themesProperties.customs['--logout-brn-color'] = this.selectedThemeColor;
    themesProperties.customs['--landing-heading-color'] = this.selectedThemeColor;
    themesProperties.customs['--text-hover-color'] = this.selectedThemeColor;
    themesProperties.customs['--logout-brn-color'] = this.selectedThemeColor;
    themesProperties.customs['--tab-underline-color'] = this.selectedThemeColor;
    themesProperties.customs['--high-light-text-color'] = this.selectedThemeColor;
    themesProperties.customs['--breadcrumb-border-color'] = this.selectedThemeColor;
    themesProperties.customs['--grid-icon-color'] = this.selectedThemeColor;
    themesProperties.customs['--chip-border-color'] = this.selectedThemeColor;
    themesProperties.customs['--chip-icon-color'] = this.selectedThemeColor;
    themesProperties.customs['--source-icon'] = this.selectedThemeColor;
    themesProperties.customs['--date-pickerActualDate'] = this.selectedThemeColor;
    themesProperties.customs['--date-text-color'] = this.selectedThemeColor;
    themesProperties.customs['--button-secondaryOutlinedColor'] = this.selectedThemeColor;
    themesProperties.customs['--ag-checkbox-unchecked-color'] = this.selectedThemeColor;
    themesProperties.customs['--ag-header-background-color'] = this.selectedThemeColor;
    themesProperties.customs['--ag-balham-active-color'] = this.selectedThemeColor;
    themesProperties.customs['--button-disabledSecondaryOutlinedColor'] = this.selectedThemeColor;
    themesProperties.customs['--search-here-on-click'] = this.selectedThemeColor;
    themesProperties.customs['--accordion-focusOutline'] = this.selectedThemeColor;
    themesProperties.customs['--accordion-arrowColor'] = this.selectedThemeColor;
    themesProperties.checkbox.baseColor = this.selectedThemeColor;
    themesProperties.switch.checkedBaseColor = this.selectedThemeColor;
    themesProperties.select.baseColor = this.selectedThemeColor;
    themesProperties.spinner.accentColor = this.selectedThemeColor;
    this.themeService.registerTheme(themesProperties);
  }

}
