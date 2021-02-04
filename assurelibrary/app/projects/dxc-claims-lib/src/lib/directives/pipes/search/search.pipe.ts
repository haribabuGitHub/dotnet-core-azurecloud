import { List } from 'immutable';
import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'searchBy'
})
export class SearchPipe implements PipeTransform {
  transform(items: List<any>, searchelement: string, term: string, searchelementstring?: string): any {
    if(searchelementstring != undefined && searchelementstring != '')
    {
      return items.filter(item => (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1) || (item[searchelementstring].toLowerCase().indexOf(term.toLowerCase()) !== -1));
  
    }
    else
    {
      return items.filter(item => (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1) );
  
    }
   
  }
}
