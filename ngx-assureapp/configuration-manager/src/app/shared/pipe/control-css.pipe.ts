import { Pipe, PipeTransform } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Pipe({
  name: 'controlCss'
})
export class ControlCssPipe implements PipeTransform {

   transform(value: FormGroup, ...field: any): string {
    let className = "valid-control";
    let refs = field && field.length > 0 && field[0].ref ? field[0].ref.split('.') : [];
    let control = value.get((refs.length > 0 ? refs.join('.') + "." : "") + (field && field.length > 0 && field[0].name ? field[0].name : ""));
    if (control && control.errors?.required) {
      className = 'invalid-control';
    }
    return className;
  }

}
