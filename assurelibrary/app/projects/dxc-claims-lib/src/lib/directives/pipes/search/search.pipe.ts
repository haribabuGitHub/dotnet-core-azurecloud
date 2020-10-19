import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'searchBy'
})
export class SearchPipe implements PipeTransform {
  transform(items: any[], searchelement: string, term: string): any {
    return items.filter(item => item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1);
  }
}
