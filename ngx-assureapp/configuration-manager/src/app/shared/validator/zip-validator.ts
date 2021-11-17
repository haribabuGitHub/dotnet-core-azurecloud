import { AbstractControl, ValidatorFn, NG_VALIDATORS, Validator, ValidationErrors } from '@angular/forms';
import { Directive } from '@angular/core';

@Directive({
    selector: '[zipvalidator]',
    providers: [{
        provide: NG_VALIDATORS,
        useExisting: zipValidatorDirective,
        multi: true
    }]
})
export class zipValidatorDirective implements Validator {
    validate(control: AbstractControl): ValidationErrors | null {
        return zipValidator({}, {})(control);
    }
}

export function zipValidator(messageService, config): ValidatorFn {
    return (control: AbstractControl): { [key: string]: any } | null => {
        let returnValue = null;
        if (typeof control.value == null)
            return null;
        if (control.value.length == 0)
            return null;
        var ZipLetter = "";
        if (control.value.substr(0, 1) < '0' || control.value.substr(0, 1) > '9')
            ZipLetter = control.value.substr(0, 1);
        let validValue = stripNonDigits(control.value);
        if (((validValue.length == 5 || validValue.length == 9) && ZipLetter == "")) {
            if (validValue.length > 5) {
                if (ZipLetter == "")
                    validValue = validValue.substr(0, 5) + "-" + validValue.substr(5);
            } else {
                if (ZipLetter != "")
                    validValue = ZipLetter + validValue;
            }
            returnValue = null;
        } else {
            validValue = MaskZipCode(control.value, null);
            if (validValue == false) {
                var sDefaultmsg = "#########";
                var mask = "#####";
                validValue = '';
                returnValue = { error: '' };
                messageService.Error(config.validZipCodeCheck?.description +' ' + config.example?.description + mask + " or " + sDefaultmsg);
            }
        } 
        
        if (control.value != validValue) {
            control.setValue(validValue);
        }
        return returnValue;
    }
}

function MaskZipCode(ZipCode, zipCodeFormat) {
    var mask = "#####";
    var str = ZipCode;
    if (zipCodeFormat != null) {

        mask = zipCodeFormat;
    }
    var vmask = mask.replace("(", "").replace(")", "").replace("-", "").replace(" ", "");
    str = str.replace("(", "").replace(")", "").replace("-", "").replace(" ", "");
    if (!((vmask.length == str.length) || (str.length == "9"))) {
        return false;
    }
    var mask1 = (str.length == "9") ? "#########" : mask;
    var validNumbers = "1234567890";
    var maskEmptyChr = " ";
    var output = "";
    for (var i = 0, u = 0, len = mask1.length; i < len; i++) {
        switch (mask1.charAt(i)) {
            case '#':
                if (validNumbers.indexOf(str.charAt(u).toLowerCase()) >= 0) {
                    if (str.charAt(u) == "") { output += maskEmptyChr; }
                    else { output += str.charAt(u++); }
                }
                else if (isNaN(str.charAt(u))) { return false; }
                else {
                    output += maskEmptyChr;
                }
                break;
            case 'X':
                if (isNaN(str.charAt(u))) {
                    output += str.charAt(u++);
                }
                else {
                    return false;
                }
                break;
            default:
                output += mask1.charAt(i);
                break
        }
    }
    return output;
}

function stripNonDigits(code) {
    return code.replace(/[^0-9]/g, "")
}