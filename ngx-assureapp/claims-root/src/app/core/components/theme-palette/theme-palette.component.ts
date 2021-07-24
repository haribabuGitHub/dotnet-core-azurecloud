import { Component, Inject, OnInit, Output, EventEmitter, Input, ViewChild, ElementRef, AfterViewInit, HostListener } from '@angular/core';
import { ThemeService, LocalStorageService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import { lightTheme, darkTheme } from '../../../../assets/themesProperties';
import * as Color from "color";
import rgbHex from "rgb-hex";

@Component({
  selector: 'app-theme-palette',
  templateUrl: './theme-palette.component.html',
  styleUrls: ['./theme-palette.component.scss']
})
export class ThemePaletteComponent implements OnInit, AfterViewInit {
  @ViewChild('dialogstart', { read: ElementRef, static: false }) dialogstart: ElementRef;
  @ViewChild('returntoend', { read: ElementRef, static: false }) returntoend: ElementRef;
  @ViewChild('dialogend', { read: ElementRef, static: false }) dialogend: ElementRef;

  selectedTheme = this.localStorageService.get('theme') as string;
  selectedThemeColor = this.localStorageService.get('themecolor') as string;
  isDarkThemeOn = this.selectedTheme == 'dark';

  @Input() isThemeOpen: boolean = false;

  @Output() themeOpenChange: EventEmitter<boolean> = new EventEmitter<boolean>();

  @HostListener('keydown.escape')
  escape() {
    this.closeTheme();
  }

  themeColors: Array<any> = [
    {
      'color': '#a970e8',
      'active': true
    }
  ];

  constructor(@Inject("ThemeService") private themeService: ThemeService,
    private localStorageService: LocalStorageService,
    private configService: ConfigurationsetupService) {
    this.themeColors = this.configService && this.configService.configservice && this.configService.configservice.ThemeColors ? Object.assign([], this.themeColors, this.configService.configservice.ThemeColors) : this.themeColors;
  }

  ngAfterViewInit(): void {
    setTimeout(() => {
      this.dialogstart.nativeElement.focus();
    }, 1);
  }

  ngOnInit() {
  }

  changeThemeColor = (color) => {
    this.themeColors.forEach(colors => { color == colors.color ? colors.active = true : colors.active = false });
    this.selectedThemeColor = color;
    this.localStorageService.set('themecolor', color);
    this.updatePropertyColor();
  }

  closeTheme() {
    this.themeOpenChange.emit(!this.isThemeOpen);
  }

  themeChange(event) {
    if (event) {
      this.selectedTheme = 'dark';
      this.themeService.registerTheme(darkTheme);
    }
    else {
      this.selectedTheme = 'light';
      this.themeService.registerTheme(lightTheme);
    }
    this.isDarkThemeOn = event;
    this.updatePropertyColor();
    this.localStorageService.set('theme', this.selectedTheme);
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

  startKeyPress($event: any) {
    if ($event.shiftKey && $event.keyCode == 9 && $event.srcElement == this.dialogstart.nativeElement) {
      if (this.returntoend.nativeElement.focus) {
        this.returntoend.nativeElement.tabindex = "0";
        this.returntoend.nativeElement.focus();
      }
    }
  }

  endFocus($event: any) {
    if (this.dialogstart.nativeElement.focus)
      this.dialogstart.nativeElement.focus();
  }

  returnFocusOut($event: any) {
    this.returntoend.nativeElement.tabindex = "-1";
  }

  private updatePropertyColor() {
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
