import { Injectable } from '@angular/core';
import { IConfig } from '../../models/startup/configuration.model';

@Injectable({
  providedIn: 'root'
})
export class ConfigurationsetupService {
  configservice: IConfig;
  constructor() { }

  config = (config?: IConfig): IConfig => {
    this.configservice = config;
    return this.configservice;
  }
}
