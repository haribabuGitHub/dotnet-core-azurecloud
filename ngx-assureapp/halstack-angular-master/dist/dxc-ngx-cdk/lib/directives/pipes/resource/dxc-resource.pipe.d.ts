import { PipeTransform } from '@angular/core';
export declare class DxcResourcePipe implements PipeTransform {
    transform(value: {
        [key: string]: {
            description: string;
            type: string;
        };
    }, ...key: string[]): any;
}
