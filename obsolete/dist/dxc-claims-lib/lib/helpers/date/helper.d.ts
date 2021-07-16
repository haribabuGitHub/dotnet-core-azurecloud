import { ConfigurationsetupService } from './../../services/startup/configurationsetup.service';
import { DatePipe } from '@angular/common';
import { MessageService } from './../../services/toaster/message.service';
import { LocalStorageService } from 'angular-2-local-storage';
export declare class Helper {
    private config;
    private messageService;
    private datePipe;
    private _localStorageService;
    constructor(config: ConfigurationsetupService, messageService: MessageService, datePipe: DatePipe, _localStorageService: LocalStorageService);
    convertDateToControlFormat(date: string, userFormat: string): string;
    convertDateToUserFormat(dateValue: Date): string;
    convertDateToUserFormatString(dateValue: string): string;
    dateLostFocus(dateValue: any, userFormat: string): string;
    private Get4DigitYear;
    getSystemOverrideDate(): Date;
}
