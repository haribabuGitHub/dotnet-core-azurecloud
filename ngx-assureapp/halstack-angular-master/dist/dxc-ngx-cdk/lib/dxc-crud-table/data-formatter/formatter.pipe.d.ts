import { PipeTransform } from '@angular/core';
import { DateHelper } from '../../helpers/date/date-helper';
export declare class FormatterPipe implements PipeTransform {
    private dateHelper;
    constructor(dateHelper: DateHelper);
    transform(value: any, args: any): any;
    formatDate: (value: any, format: any) => string;
}
