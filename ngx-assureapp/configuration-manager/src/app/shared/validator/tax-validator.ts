import { AbstractControl, ValidatorFn, NG_VALIDATORS, Validator, ValidationErrors } from '@angular/forms';
import { Directive } from '@angular/core';

@Directive({
    selector: '[taxvalidator]',
    providers: [{
        provide: NG_VALIDATORS,
        useExisting: taxValidatorDirective,
        multi: true
    }]
})
export class taxValidatorDirective implements Validator {
    validate(control: AbstractControl): ValidationErrors | null {
        return taxValidator({}, {})(control);
    }
}

export function taxValidator(messageService, config): ValidatorFn {
    return (control: AbstractControl): { [key: string]: any } | null => {
        let returnValue = null;
        let success = false;
        if (typeof control.value == null)
            return null;
        if (control.value.toString().length == 0)
            return null;
        if (control.value == "###-##-####" || control.value === 0 || control.value === '')
            return returnValue;
        let validValue = stripNonDigits(control.value.toString());
        if (validValue.length == 9 || validValue.length =='') {
            validValue = validValue.substr(0, 3) + "-" + validValue.substr(3, 2) + "-" + validValue.substr(5, 4);
                if (control.value.toString() != validValue) {
                    control.setValue(validValue);
                }
                success = false;
            
            return returnValue;
        }
        if (validValue.length == 11) {
            if (validValue.charAt(3) != "-" || (validValue.charAt(6) != "-" && validValue.charAt(7) != "-")){
                success = false;
            }
            return returnValue;
        }

        if (validValue.length == 10) {
            if (validValue.charAt(2) != "-") {
                success = false;
            }
            return returnValue;
        }
        if (success) {
            validValue = validValue.substr(0, 3) + "-" + validValue.substr(3, 2) + "-" + validValue.substr(5, 4);
            if (control.value.toString() != validValue) {
                control.setValue(validValue);
            }
        }
        else {
            validValue ='';
            if (control.value.toString() != validValue) {
                control.setValue(validValue);
            }
            messageService.Error(config.enterValidSSN);
        }
        return returnValue;
    }
}
function stripNonDigits(code) {
    return code.replace(/[^0-9]/g, "")
}