import { ConfigurationsetupService } from 'dxc-claims-lib';
import { AppService } from './app.service';
import { FormBuilder } from '@angular/forms';
import { FormGroup } from '@angular/forms';
import { LocalStorageService } from 'angular-2-local-storage';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  title = 'claimsutilitiesapp';

  constructor(private mainService: AppService,
    private _localStorageService: LocalStorageService,
    private config: ConfigurationsetupService
  ) {
    sessionStorage.setItem('session', this._localStorageService.get('session'));
    this.mainService.getGlobalResource().subscribe((resource)=>{
      this.config.configservice.GlobalResource = resource._embedded.globalResources;
    })
    this.mainService.getSettings().subscribe((response) => {
      this.config.configservice.Settings = response.settings;
      this.config.configservice.Resource = response.commonValidations;
    });
  }

  onChange(event: any) {
  };


  ngOnInit() {
    let locatStore = this._localStorageService;
  }
}
