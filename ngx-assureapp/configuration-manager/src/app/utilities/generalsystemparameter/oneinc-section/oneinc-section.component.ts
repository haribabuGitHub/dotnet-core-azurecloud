import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { Subscription } from 'rxjs';
import { take } from 'rxjs/operators';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';

@Component({
  selector: 'app-oneinc-section',
  templateUrl: './oneinc-section.component.html',
  styleUrls: ['./oneinc-section.component.scss']
})
export class OneincSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  checkOneIncCriteriaSubscription: Subscription;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  constructor() { }
  ngOnDestroy(): void {
    if (this.checkOneIncCriteriaSubscription!=null)
      this.checkOneIncCriteriaSubscription.unsubscribe();
  }
  ngOnInit() {
    if (this.parentFormGroup.get('useOneInc').value) {

      this.moduleName = 'useOneInc';
      this.label = this.resources.lblUseOneInc.description;
      this.parentFormGroup.get('oneIncUrl').enable();
      this.parentFormGroup.get('oneIncUserId').enable();
      this.parentFormGroup.get('oneIncPwd').enable();
      this.parentFormGroup.get('oneIncClientId').enable();    
      this.parentFormGroup.get('oneIncMicroserviceUrl').enable();
      
       }
       else 
       {
     this.isVisible = false;
     this.activateValue = false;
     this.moduleName = '';
     this.parentFormGroup.get('oneIncUrl').disable();
     this.parentFormGroup.get('oneIncUrl').setValue('');
     this.parentFormGroup.get('oneIncUserId').disable();
     this.parentFormGroup.get('oneIncUserId').setValue('');
     this.parentFormGroup.get('oneIncPwd').disable();
     this.parentFormGroup.get('oneIncPwd').setValue('');
     this.parentFormGroup.get('oneIncClientId').disable();
     this.parentFormGroup.get('oneIncClientId').setValue('');
     this.parentFormGroup.get('oneIncMicroserviceUrl').disable();
     this.parentFormGroup.get('oneIncMicroserviceUrl').setValue('');       
  }


    this.checkOneIncCriteriaSubscription = this.parentFormGroup.get('useOneInc').valueChanges.pipe(take(1)).subscribe((val) => {
      if (val !== undefined && val) 
      { 
        
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useOneInc';
        this.label = this.resources.lblUseOneInc.description;
        this.parentFormGroup.get('oneIncUrl').enable();
        this.parentFormGroup.get('oneIncUserId').enable();
        this.parentFormGroup.get('oneIncPwd').enable();
        this.parentFormGroup.get('oneIncClientId').enable();
        this.parentFormGroup.get('oneIncMicroserviceUrl').enable();    
        
       } 
       else {
        
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';

        this.parentFormGroup.get('oneIncUrl').disable();
        this.parentFormGroup.get('oneIncUrl').setValue('');
        this.parentFormGroup.get('oneIncUserId').disable();
        this.parentFormGroup.get('oneIncUserId').setValue('');
        this.parentFormGroup.get('oneIncPwd').disable();
        this.parentFormGroup.get('oneIncPwd').setValue('');
        this.parentFormGroup.get('oneIncClientId').disable();
        this.parentFormGroup.get('oneIncClientId').setValue('');
        this.parentFormGroup.get('oneIncMicroserviceUrl').disable();
        this.parentFormGroup.get('oneIncMicroserviceUrl').setValue('');

       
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
