import { AbstractControl, ValidatorFn, NG_VALIDATORS, Validator, ValidationErrors } from '@angular/forms';
import { Directive } from '@angular/core';

@Directive({
    selector: '[phonevalidator]',
    providers: [{
        provide: NG_VALIDATORS,
        useExisting: phoneValidatorDirective,
        multi: true
    }]
})
export class phoneValidatorDirective implements Validator {
    validate(control: AbstractControl): ValidationErrors | null {
        return phoneValidator({}, {})(control);
    }
}

export function phoneValidator(messageService, config) : ValidatorFn {
    return (control: AbstractControl): { [key: string]: any } | null => {
        let returnValue = null;
        if (typeof control.value == null)
            return null;
        if (control.value.length == 0)
            return null;

        let phoneFormat = null;
        let validValue = stripNonDigits(control.value);
        validValue = MaskPhone(control.value, phoneFormat);
        if (validValue == false) {
            var mask = "(###) ###-####";
            var extn = "####";
            if (phoneFormat != null && phoneFormat != undefined) {
                if (phoneFormat != "0") {
                    mask = phoneFormat;
                }
            }
            validValue = '';
            returnValue = { error: 'Invalid number.' };
            messageService.Error(config.validPhoneNoCheck?.description + " " + config.example?.description + mask + " " + config.phoneExtension?.description + " " + extn);
        }

        if (control.value != validValue) {
            control.setValue(validValue);
        }
        return returnValue;
    }

    function MaskPhone(phoneNumber, phoneFormat) {
        var mask = '(###) ###-####';
        var sValueLocal = new String(phoneNumber);
        sValueLocal = stripNonDigits(sValueLocal);
        var strphn = sValueLocal;
        var cValue = 0;
        var C_id = null;

        if (cValue == 0) {
            cValue = -1;
        }
        if (phoneFormat != null && phoneFormat != undefined) {
            if (phoneFormat != "0") {
                mask = phoneFormat;
            }
        }

        var validNumbers = "1234567890";
        var vmask = mask.replace('(', '').replace(')', '').replace('-', '').replace(/ /g, '');
        if (vmask.length != strphn.length && strphn.length < vmask.length) {
            return false;
        }

        var mask1 = strphn.length < vmask.length ? "(###) ###-####" : mask;
        var maskEmptyChr = " ";
        var output = "";
        for (var i = 0, u = 0, len = mask1.length; i < len; i++) {
            switch (mask1.charAt(i)) {
                case '#':
                    if (validNumbers.indexOf(strphn.charAt(u).toLowerCase()) >= 0) {
                        if (strphn.charAt(u) == "") {
                            output += maskEmptyChr;
                        } else {
                            output += strphn.charAt(u++);
                        }
                    } else {
                        output += maskEmptyChr;
                    }
                    break;
                default:
                    output += mask1.charAt(i);
                    break
            }
        }
        if (strphn.length > vmask.length) {
            var sExt = strphn.substr(vmask.length);
            var sExtNew = "";
            for (var i = 0, len = sExt.length; i < len; i++) {
                sExtNew += sExt.charAt(i);
            }
            if (sExtNew != "" && sExtNew.indexOf(":") <= -1) {
                sExtNew = " Ext:" + sExtNew;
            } else {
                sExtNew = " " + sExtNew;
            }
            output = output + sExtNew;
        }
        return output;
    }
    function stripNonDigits(ZipCode) {
        return ZipCode.replace(/[^0-9]/g, "")
    }
}
