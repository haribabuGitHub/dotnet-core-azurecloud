import { IConfig } from '../../models/startup/configuration.model';
export declare class ConfigurationsetupService {
    configservice: IConfig;
    constructor();
    config: (config?: IConfig) => IConfig;
}
