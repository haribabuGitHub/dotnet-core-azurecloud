import { List } from 'immutable';
import { PipeTransform } from '@angular/core';
export declare class SearchPipe implements PipeTransform {
    transform(items: List<any>, searchelement: string, term: string, searchelementstring?: string): any;
}
