import { AbstractControl, ValidatorFn, NG_VALIDATORS, Validator, ValidationErrors } from '@angular/forms';
import { Directive } from '@angular/core';
import { trim } from 'jquery';

@Directive({
    selector: '[emailvalidator]',
    providers: [{
        provide: NG_VALIDATORS,
        useExisting: emailValidatorDirective,
        multi: true
    }]
})
export class emailValidatorDirective implements Validator {
    validate(control: AbstractControl): ValidationErrors | null {
        return emailValidator({}, {})(control);
    }
}

export function emailValidator(messageService, config): ValidatorFn {
    return (control: AbstractControl): { [key: number]: any } | null => {
        let returnValue = null;
        let success = true;
        if (typeof control.value == null)
            return null;
        if (control.value.toString().length == 0)
            return null;
        if (control.value === 0 || control.value === '')
            return returnValue;
        let validValue = trim(control.value.toString());
        var validRegExp = /^[^@]+@[^@]+.[a-z]{2,}$/i;
        if (validValue.search(validRegExp) == -1) {
            success = false;
        }
        if (success) {
            if (control.value.toString() != validValue) {
                control.setValue(validValue);
            }
        }
        else {
            validValue ='';
            if (control.value.toString() != validValue) {
                control.setValue(validValue);
            }
            messageService.Error(config.enterValidEmail?.description);
        }
        return returnValue;
    }
}
