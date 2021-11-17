import { Injectable } from '@angular/core';
import { IRequest, EMethod, baseResourcePath, ResourceRequestService } from '@dxc-technology/halstack-angular';
import { Observable } from 'rxjs';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';

@Injectable({
    providedIn: 'root'
  })
export class FroiJurisPreparerInfoService {
    private claimsForm: FormGroup;

    constructor(private _reqResource: ResourceRequestService,
        private fb: FormBuilder) { }

    createFormBuilder() {
        this.claimsForm = this.fb.group({
            name: [''],
            title: [''],
            phone: ['', [Validators.pattern(/^\(\d{3}\)\s\d{3}-\d{4}$/)]],
            remember: [false],
            _options: [],
        });
        return this.claimsForm;
    }

    setFormBuilder(value) {
        value.remember = JSON.parse(value.remember.toLowerCase());;
        this.claimsForm.setValue(value);
    }

    getSettings(routeName): Observable<any> {
        const _request: IRequest = {
            url: routeName + '/',
            methodtype: EMethod.GET
        };
        return this._reqResource.utilityResource(_request);
    }

    getResource(jurisFroiResourcePageId): Observable<any> {
        const _request: IRequest = {
          url: baseResourcePath.replace('{pageid}', jurisFroiResourcePageId.toString()),
          methodtype: EMethod.GET
        };
        return this._reqResource.multiLingualResource(_request);
    }

    save(setting, routeName): Observable<any> {
        const _request: IRequest = {
          url: routeName + '/',
          methodtype: EMethod.PUT,
          body: setting
        };
        return this._reqResource.utilityResource(_request);
    }

    MaskPhone = (formControl, regionalFormats) => { 
        var mask = "(###) ###-####";
        var dictionaryValue = null;
        var sValueLocal = formControl.value.replace(/[^0-9]/g, "");
        var strphn = sValueLocal;
        var cValue = 0;
        if (regionalFormats != null)
            dictionaryValue = regionalFormats[cValue];
        if (dictionaryValue != null && dictionaryValue != undefined) {
            var res = dictionaryValue.split(";");
            if (res[1] != "") {
                mask = res[1];
            }
        }
        
        var validNumbers = "1234567890";
        var vmask = mask.replace("(", "").replace(")", "").replace("-", "").replace(" ", "");
        if (vmask.length != strphn.length && strphn.length < 10) {
            return false;
        }
        var mask1 = strphn.length < 10 ? "(###) ###-####" : mask;
        var maskEmptyChr = " ";
        var output = "";
        for (var i = 0, u = 0, len = mask1.length; i < len; i++) {
            switch (mask1.charAt(i)) {
                case '#':
                    if (validNumbers.indexOf(strphn.charAt(u).toLowerCase()) >= 0) {
                        if (strphn.charAt(u) == "") { output += maskEmptyChr; }
                        else { output += strphn.charAt(u++); }
                    } else {
                        output += maskEmptyChr;
                    }
                    break;
                default:
                    output += mask1.charAt(i);
                    break
            }
        }
    
        if (strphn.length > 10) {
            var sExt = strphn.substr(10);
            var sExtNew = "";
            for (let i = 0, len = sExt.length; i < len; i++) {
                if (!isNaN(Number(sExt.charAt(i)))) {
                    sExtNew += sExt.charAt(i);
                }
            }
            if (sExtNew != "" && sExtNew.indexOf(":") <= -1) {
                sExtNew = " Ext:" + sExtNew;
            }
            else {
                sExtNew = " " + sExtNew;
            }
            output = output + sExtNew;
        }
        return output;
      } 
    
       PhoneInValidFormat = (formControl, regionalFormats, messageService, config) => {
        formControl.setValue('');
        var mask = "(###) ###-####";
        var extn = "####";
        var dictionaryValue = null;
        var C_id_Value = 0;
        dictionaryValue = regionalFormats[C_id_Value];
        if (dictionaryValue != null && regionalFormats[C_id_Value] != undefined) {
            var res = dictionaryValue.split(";");
            if (res[1] != "") {
                mask = res[1];
            }
        }
        messageService.Error(config.configservice.Resource.validPhoneNoCheck?.description + " " + config.configservice.Resource.example?.description + mask + " " + config.configservice.Resource.phoneExtension?.description + " " + extn);    
      }
}
