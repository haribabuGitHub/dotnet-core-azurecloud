import { Directive } from '@angular/core';
import { Validator, AbstractControl, NG_VALIDATORS } from '@angular/forms';

// export function hasValidator(control: AbstractControl): boolean {
//   return control.validator !== null ? control.validator({} as AbstractControl).required : false;
// }

export function ValidatePhone(control: AbstractControl): { [key: string]: any } | null {
  //control.value = parseInt(control.value);
  const valid = /^\d+$/.test(control.value);
  return valid
    ? null
    : { invalidNumber: { valid: false, value: control.value } };
}

@Directive({
  selector: '[number]',
  providers: [{
    provide: NG_VALIDATORS,
    useExisting: AppNumberValidateDirective,
    multi: true
  }]
})
export class AppNumberValidateDirective implements Validator {
  validate(control: AbstractControl): { [key: string]: any } | null {
    return ValidatePhone(control);
  }
}


// import { Pipe, PipeTransform } from '@angular/core';

// @Pipe({ name: 'isRequired' })
// export class IsRequired implements PipeTransform {
//   transform(control: AbstractControl) {
//     return control.validator !== null ? control.validator({} as AbstractControl).required : false;
//   }
// }
