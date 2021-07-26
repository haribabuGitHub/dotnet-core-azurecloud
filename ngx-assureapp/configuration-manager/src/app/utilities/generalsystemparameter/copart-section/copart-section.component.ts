import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { take } from 'rxjs/operators';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';



@Component({
  selector: 'app-copart-section',
  templateUrl: './copart-section.component.html',
  styleUrls: ['./copart-section.component.scss']
})
export class CopartSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  checkCopartCriteriaSubscription: Subscription;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
 
  constructor() { }
  ngOnDestroy(): void {
    if (this.checkCopartCriteriaSubscription != null) {
      this.checkCopartCriteriaSubscription.unsubscribe();
    }
  }


  ngOnInit() {
    if (this.parentFormGroup.get('useCopart').value) {

      this.moduleName = 'useCopart';
      this.label = this.resources.lblUseCopart.description;
      this.parentFormGroup.get('copartThirdPartyInterface').enable();
      this.parentFormGroup.get('copartCompanyCode').enable();
      this.parentFormGroup.get('copartSellerCodeAppraised').enable();
      this.parentFormGroup.get('copartVendorCode').enable();    
      this.parentFormGroup.get('copartSellerCodeSold').enable();
      this.parentFormGroup.get('copartUrl').enable();
      this.parentFormGroup.get('copartApsAuthUrl').enable();
      this.parentFormGroup.get('copartApsUrl').enable();
      this.parentFormGroup.get('copartApsUserName').enable();
      this.parentFormGroup.get('copartApsPwd').enable();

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
      this.parentFormGroup.get('copartUrl').disable();
      this.parentFormGroup.get('copartUrl').setValue('');
      this.parentFormGroup.get('copartUrl').setValue('');
      this.parentFormGroup.get('copartApsAuthUrl').disable();
      this.parentFormGroup.get('copartApsAuthUrl').setValue('');
      this.parentFormGroup.get('copartApsUrl').disable();
      this.parentFormGroup.get('copartApsUrl').setValue('');
      this.parentFormGroup.get('copartApsUserName').disable();
      this.parentFormGroup.get('copartApsUserName').setValue('');
      this.parentFormGroup.get('copartApsPwd').disable();
      this.parentFormGroup.get('copartApsPwd').setValue('');


    }


    this.checkCopartCriteriaSubscription = this.parentFormGroup.get('useCopart').valueChanges.pipe(take(1)).subscribe((val) => {
      if (val !== undefined && val) {

        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useCopart';
        this.label = this.resources.lblUseCopart.description;
        this.parentFormGroup.get('copartThirdPartyInterface').enable();
        this.parentFormGroup.get('copartCompanyCode').enable();
        this.parentFormGroup.get('copartSellerCodeAppraised').enable();
        this.parentFormGroup.get('copartVendorCode').enable();
        this.parentFormGroup.get('copartSellerCodeSold').enable();    
        this.parentFormGroup.get('copartUrl').enable();
        this.parentFormGroup.get('copartApsAuthUrl').enable();
        this.parentFormGroup.get('copartApsUrl').enable();
        this.parentFormGroup.get('copartApsUserName').enable();
        this.parentFormGroup.get('copartApsPwd').enable();  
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
        this.parentFormGroup.get('copartUrl').disable();
        this.parentFormGroup.get('copartUrl').setValue('');
        this.parentFormGroup.get('copartApsAuthUrl').disable();
        this.parentFormGroup.get('copartApsAuthUrl').setValue('');
        this.parentFormGroup.get('copartApsUrl').disable();
        this.parentFormGroup.get('copartApsUrl').setValue('');
        this.parentFormGroup.get('copartApsUserName').disable();
        this.parentFormGroup.get('copartApsUserName').setValue('');
        this.parentFormGroup.get('copartApsPwd').disable();
        this.parentFormGroup.get('copartApsPwd').setValue('');

       
      }
    });
  }
   closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + DxcActivationCode;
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
}
