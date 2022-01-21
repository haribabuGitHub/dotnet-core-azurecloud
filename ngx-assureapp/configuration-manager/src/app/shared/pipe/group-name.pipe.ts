import { Pipe, PipeTransform } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Pipe({
  name: 'groupName'
})
export class GroupNamePipe implements PipeTransform {

  // transform(value: number, ...field: any): unknown {
  //   let refs = field && field.length > 0 && field[0].ref ? field[0].ref.split('.') : [];
  //   return (refs.length > value ? refs[value] : null);
  // }

  transform(value: FormGroup, ...field: any): unknown {
    let refs = field && field.length > 0 && field[0].ref ? field[0].ref.split('.') : [];
    return (refs.length > 1 ? value.get(refs.join('.')) : value);
  }

}
