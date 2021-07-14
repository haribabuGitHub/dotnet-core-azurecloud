import { List } from 'immutable';
import { PipeTransform } from '@angular/core';
export declare class DxcSearchPipe implements PipeTransform {
    transform(items: List<any>, searchelement: string, term: string, searchelementstring?: string): any;
}
