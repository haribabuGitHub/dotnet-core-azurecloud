import { ConfigurationsetupService, LocalStorageService } from '@dxc-technology/halstack-angular';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-footer',
  templateUrl: './footer.component.html',
  styleUrls: ['./footer.component.scss']
})
export class FooterComponent implements OnInit {
  currentView = '';
  currentDSN = '';
  arialLabelDSN = '';
  arialLabelView = '';
  arialLabelVer = '';
  constructor(private _localStorageService: LocalStorageService,
    public config: ConfigurationsetupService) { }

  ngOnInit() {
    this.currentView = this._localStorageService.get('currentView');
    this.currentDSN = this._localStorageService.get('currentDSN');

    if (this.config.configservice.Settings.viewname) {
      this.arialLabelView = this.config.configservice.Settings.viewname + '  ' + this.currentView;
    } else {
      this.arialLabelView = this.config.configservice.Resources.currentViewName?.description + '  ' + this.currentView;
    }

    if (this.config.configservice.Settings.viewname) {
      this.arialLabelDSN = this.config.configservice.Settings.dsn + '  ' + this.currentDSN;
    } else {
      this.arialLabelDSN = this.config.configservice.Resources.currentDsnName?.description + '  ' + this.currentDSN;
    }
  }
  helpZone = () => {
    window.open(this.config.configservice.HELPLINK);
  }
}
