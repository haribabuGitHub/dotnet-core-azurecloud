import { IRequest, EMethod } from 'dxc-claims-lib';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import { GeneralsystemparameterService } from './../helper.service';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';
import { Subscription } from 'rxjs';


const resourceRequest: IRequest = {
  url: '/RiskmasterAPI/resources/pages/9122',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-copart-section',
  templateUrl: './copart-section.component.html',
  styleUrls: ['./copart-section.component.scss']
})
export class CopartSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  checkCopartCriteriaSubscription: Subscription;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
 

 constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    if (this.parentFormGroup.get('useCopart').value) {

      this.moduleName = 'useCopart';
      this.label = this.resources.lblUseCopart.description;
      this.parentFormGroup.get('copartThirdPartyInterface').enable();
      this.parentFormGroup.get('copartCompanyCode').enable();
      this.parentFormGroup.get('copartSellerCodeAppraised').enable();
      this.parentFormGroup.get('copartVendorCode').enable();    
      this.parentFormGroup.get('copartSellerCodeSold').enable();
      
       }
       else 
       {
     this.isVisible = false;
     this.activateValue = false;
     this.moduleName = '';
     this.parentFormGroup.get('copartThirdPartyInterface').disable();
     this.parentFormGroup.get('copartThirdPartyInterface').setValue('');
     this.parentFormGroup.get('copartCompanyCode').disable();
     this.parentFormGroup.get('copartCompanyCode').setValue('');
     this.parentFormGroup.get('copartSellerCodeAppraised').disable();
     this.parentFormGroup.get('copartSellerCodeAppraised').setValue('');
     this.parentFormGroup.get('copartVendorCode').disable();
     this.parentFormGroup.get('copartVendorCode').setValue('');
     this.parentFormGroup.get('copartSellerCodeSold').disable();
     this.parentFormGroup.get('copartSellerCodeSold').setValue('');
     
       
  }


    this.checkCopartCriteriaSubscription = this.parentFormGroup.get('useCopart').valueChanges.subscribe((val) => {
      if (val !== undefined && val) 
      { 
        this.isVisible = true;
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useCopart';
        this.label = this.resources.lblUseCopart.description;
        this.parentFormGroup.get('copartThirdPartyInterface').enable();
        this.parentFormGroup.get('copartCompanyCode').enable();
        this.parentFormGroup.get('copartSellerCodeAppraised').enable();
        this.parentFormGroup.get('copartVendorCode').enable();
        this.parentFormGroup.get('copartSellerCodeSold').enable();    
     
       } 
       else {
        
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';

        this.parentFormGroup.get('copartThirdPartyInterface').disable();
        this.parentFormGroup.get('copartThirdPartyInterface').setValue('');
        this.parentFormGroup.get('copartCompanyCode').disable();
        this.parentFormGroup.get('copartCompanyCode').setValue('');
        this.parentFormGroup.get('copartSellerCodeAppraised').disable();
        this.parentFormGroup.get('copartSellerCodeAppraised').setValue('');
        this.parentFormGroup.get('copartVendorCode').disable();
        this.parentFormGroup.get('copartVendorCode').setValue('');
        this.parentFormGroup.get('copartSellerCodeSold').disable();
        this.parentFormGroup.get('copartSellerCodeSold').setValue('');
        
       
      }
    });
  }
   closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + ActiveCode.ActivationCode;
    if (val.isValidCode) {
      this.parentFormGroup.get(this.moduleName).setValue(true);
      this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(false);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
  }

  ngOnDestroy(){
    this.checkCopartCriteriaSubscription.unsubscribe();
  }
}
