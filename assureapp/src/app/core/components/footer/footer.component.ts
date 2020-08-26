import { ConfigurationsetupService } from 'assureclaims-common';
import { LocalStorageService } from 'angular-2-local-storage';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-footer',
  templateUrl: './footer.component.html',
  styleUrls: ['./footer.component.scss']
})
export class FooterComponent implements OnInit {
  currentView = '';
  currentDSN = '';
  constructor(private _localStorageService: LocalStorageService,
    public config: ConfigurationsetupService) { }

  ngOnInit() {
    this.currentView = this._localStorageService.get('currentView');
    this.currentDSN = this._localStorageService.get('currentDSN');
  }

}
