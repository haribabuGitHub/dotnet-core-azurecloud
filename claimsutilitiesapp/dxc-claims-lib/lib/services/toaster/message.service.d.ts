import { ConfigurationsetupService } from './../startup/configurationsetup.service';
import { ToastrService } from 'ngx-toastr';
export declare class MessageService {
    private toastr;
    private config;
    toasterTime: number;
    constructor(toastr: ToastrService, config: ConfigurationsetupService);
    Success(message: string, header?: string): void;
    Error(message: string, header?: string, source?: string): void;
    Warning(message: string, header?: string): void;
    Info(message: string, header?: string): void;
    Clear(toastId?: number): void;
    private Custom;
}
