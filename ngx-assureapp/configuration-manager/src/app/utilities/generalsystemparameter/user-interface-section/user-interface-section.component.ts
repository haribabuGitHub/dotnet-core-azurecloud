import { Component, OnInit, Inject, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { ThemeService, LocalStorageService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
@Component({
  selector: 'app-user-interface-section',
  templateUrl: './user-interface-section.component.html',
  styleUrls: ['./user-interface-section.component.scss']
})
export class UserInterfaceSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  themeColors: Array<any> = [
    {
      'color': '#a970e8',
      'active': true
    }
  ];
  isDarkThemeOn = false;
  constructor(@Inject("ThemeService") private themeService: ThemeService,
  private localStorageService: LocalStorageService,
  private configService: ConfigurationsetupService) { }

  ngOnInit(): void {
    this.themeColors = this.configService && this.configService.configservice && this.configService.configservice.ThemeColors ? Object.assign([], this.themeColors, this.configService.configservice.ThemeColors) : this.themeColors;
  }

  changeThemeColor(color): void {
  }

  themeChange(isDarkMode): void {
  }

}
