import { Component, OnInit, Inject, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { ThemeService, LocalStorageService, ConfigurationsetupService, IThemeInfo } from '@dxc-technology/halstack-angular';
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

  themeInfo: IThemeInfo = null;
  colorShades = [0.20];

  constructor(@Inject("ThemeService") private themeService: ThemeService,
    private localStorageService: LocalStorageService,
    public config: ConfigurationsetupService) {
  }

  ngOnInit(): void {
    if(this.config?.configservice?.ThemeInfo != null) {
      this.themeInfo = JSON.parse(JSON.stringify(this.config?.configservice?.ThemeInfo.getValue()));
      let activeThemeColor = this.parentFormGroup.get('themeColor').value;
      let activeBackground = this.parentFormGroup.get('backgroundId').value;
      let isDarkMode = this.parentFormGroup.get('isDarkMode').value;
      let isTransparent = this.parentFormGroup.get('isTransparent').value;

      this.themeInfo.isDarkMode = isDarkMode;
      this.themeInfo.isTransparent = isTransparent;
      this.themeInfo.themeColors.forEach((colors) => { colors.active = (JSON.stringify(colors.color) == JSON.stringify(activeThemeColor)) });
      this.themeInfo.backgrounds.forEach((background) => { background.active = (background.id == activeBackground) });

    }
  }

  // changeThemeColor = ($event) => {
  //   this.themeColors.forEach(colors => { $event.color == colors.color ? colors.active = true : colors.active = false });
  //   this.updateThemeProperty($event);
  // }

  themeModeChange($event) {
    this.updateThemeProperty($event.themeInfo);
  }

  private updateThemeProperty($event) {
    this.parentFormGroup.get('isDarkMode').setValue($event.isDarkMode);
    this.parentFormGroup.get('isTransparent').setValue($event.isTransparent);
    let selectedColorIndex = $event.themeColors.findIndex(color => color.active == true);
    let selectedBackgroundIndex = $event.backgrounds.findIndex(color => color.active == true);

    this.parentFormGroup.get('themeColor').setValue($event.themeColors[selectedColorIndex < 0 ? 0 : selectedColorIndex].color);
    this.parentFormGroup.get('backgroundId').setValue($event.backgrounds[selectedBackgroundIndex < 0 ? 0 : selectedBackgroundIndex].id);
    this.parentFormGroup.markAsDirty();
  }
}
