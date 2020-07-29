import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'search-pipe'
})
export class SearchPipe implements PipeTransform {
  transform(items: any[], term: string): any {
    return items.filter(item => item.id.indexOf(term) !== -1);
  }

}
