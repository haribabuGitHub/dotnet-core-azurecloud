import { PipeTransform } from '@angular/core';
export declare class SearchPipe implements PipeTransform {
    transform(items: any[], searchelement: string, term: string): any;
}
