import { ServiceRequest } from './../../service-resource.constant';
import { IConfig } from '../../models/startup/configuration.model';
export declare class ConfigurationsetupService {
    configservice: IConfig;
    constructor();
    config: (config?: IConfig) => IConfig;
    getServer(serviceRequest: ServiceRequest, config: IConfig): string;
}
