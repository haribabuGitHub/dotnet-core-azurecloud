import { Component, OnInit, Inject, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { ThemeService, LocalStorageService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import { lightTheme, darkTheme } from '../../../../assets/themesProperties';
@Component({
  selector: 'app-user-interface-section',
  templateUrl: './user-interface-section.component.html',
  styleUrls: ['./user-interface-section.component.scss']
})
export class UserInterfaceSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  themeMode = this.localStorageService.get('theme') as string == 'dark';
  selectedColor = this.localStorageService.get('themeColor') as string;
  colorShades = [0.20];
  themeColors: Array<any> = [
    {
      'color': '#a970e8',
      'active': true
    }
  ];

  constructor(@Inject("ThemeService") private themeService: ThemeService,
    private localStorageService: LocalStorageService,
    public config: ConfigurationsetupService) {
  }

  ngOnInit(): void {
    this.themeColors = this.config && this.config.configservice && this.config.configservice.ThemeColors ? Object.assign([], this.themeColors, this.config.configservice.ThemeColors) : this.themeColors;
    let activeThemeColor = this.parentFormGroup.get('themeColor').value;
    this.themeMode = this.parentFormGroup.get('useThemeDarkMode').value;
    this.themeColors.forEach((colors) => { colors.active = (colors.color == activeThemeColor)})
  }

  changeThemeColor = ($event) => {
    this.themeColors.forEach(colors => { $event.color == colors.color ? colors.active = true : colors.active = false });
    this.updateThemeProperty($event);
  }

  themeModeChange($event) {
    this.updateThemeProperty($event);
  }

  private updateThemeProperty($event) {
    this.parentFormGroup.get('useThemeDarkMode').setValue($event.isDarkMode);
    this.parentFormGroup.get('themeColor').setValue($event.color);
    this.parentFormGroup.markAsDirty();
  }
}
