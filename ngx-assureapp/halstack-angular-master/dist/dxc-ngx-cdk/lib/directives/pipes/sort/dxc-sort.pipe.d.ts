import { List } from 'immutable';
import { PipeTransform } from '@angular/core';
export declare class DxcSortByPipe implements PipeTransform {
    transform(value: List<any>, order?: string, column?: string): List<any>;
}
