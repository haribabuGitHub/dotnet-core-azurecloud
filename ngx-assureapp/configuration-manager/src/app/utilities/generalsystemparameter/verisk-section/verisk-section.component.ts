import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { Subject, Subscription } from 'rxjs';
import { take, takeUntil } from 'rxjs/operators';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';


@Component({
  selector: 'app-verisk-section',
  templateUrl: './verisk-section.component.html',
  styleUrls: ['./verisk-section.component.scss']
})
export class VeriskSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  checkVeriskCriteriaSubscription: Subject<boolean> = new Subject();
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  constructor() { }
  
   ngOnDestroy(): void {
    this.checkVeriskCriteriaSubscription.next(true);
    this.checkVeriskCriteriaSubscription.complete();
  }

  ngOnInit() {
    if (this.parentFormGroup.get('useVerisk').value) {

      this.moduleName = 'useVerisk';
      this.label = this.resources.lblUseVeisk.description;
      this.parentFormGroup.get('veriskAuthToken').enable();
      this.parentFormGroup.get('hailService').enable();
      this.parentFormGroup.get('hailHistoryService').enable();
      this.parentFormGroup.get('windService').enable();    
      this.parentFormGroup.get('windHistoryService').enable();
      this.parentFormGroup.get('lightningService').enable();
      this.parentFormGroup.get('lightningHistoryService').enable();    
      this.parentFormGroup.get('veriskMicroserviceUrl').enable();
      
       }
       else 
       {
     this.isVisible = false;
     this.activateValue = false;
     this.moduleName = '';
     this.parentFormGroup.get('veriskAuthToken').disable();
     this.parentFormGroup.get('veriskAuthToken').setValue('');
     this.parentFormGroup.get('hailService').disable();
     this.parentFormGroup.get('hailService').setValue('');
     this.parentFormGroup.get('hailHistoryService').disable();
     this.parentFormGroup.get('hailHistoryService').setValue('');
     this.parentFormGroup.get('windService').disable();
     this.parentFormGroup.get('windService').setValue('');
     this.parentFormGroup.get('windHistoryService').disable();
     this.parentFormGroup.get('windHistoryService').setValue('');  
     this.parentFormGroup.get('lightningService').disable();
     this.parentFormGroup.get('lightningService').setValue(''); 
     this.parentFormGroup.get('lightningHistoryService').disable();
     this.parentFormGroup.get('lightningHistoryService').setValue(''); 
     this.parentFormGroup.get('veriskMicroserviceUrl').disable();
     this.parentFormGroup.get('veriskMicroserviceUrl').setValue('');   
  }


    this.parentFormGroup.get('useVerisk').valueChanges.pipe(takeUntil(this.checkVeriskCriteriaSubscription)).subscribe((val) => {
      if (val !== undefined && val) 
      { 
        
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useVerisk';
        this.label = this.resources.lblUseVeisk.description;
        this.parentFormGroup.get('veriskAuthToken').enable();
      this.parentFormGroup.get('hailService').enable();
      this.parentFormGroup.get('hailHistoryService').enable();
      this.parentFormGroup.get('windService').enable();    
      this.parentFormGroup.get('windHistoryService').enable();
      this.parentFormGroup.get('lightningService').enable();
      this.parentFormGroup.get('lightningHistoryService').enable();    
      this.parentFormGroup.get('veriskMicroserviceUrl').enable();    
        
       } 
       else {
        
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';

     this.parentFormGroup.get('veriskAuthToken').disable();
     this.parentFormGroup.get('veriskAuthToken').setValue('');
     this.parentFormGroup.get('hailService').disable();
     this.parentFormGroup.get('hailService').setValue('');
     this.parentFormGroup.get('hailHistoryService').disable();
     this.parentFormGroup.get('hailHistoryService').setValue('');
     this.parentFormGroup.get('windService').disable();
     this.parentFormGroup.get('windService').setValue('');
     this.parentFormGroup.get('windHistoryService').disable();
     this.parentFormGroup.get('windHistoryService').setValue('');  
     this.parentFormGroup.get('lightningService').disable();
     this.parentFormGroup.get('lightningService').setValue(''); 
     this.parentFormGroup.get('lightningHistoryService').disable();
     this.parentFormGroup.get('lightningHistoryService').setValue(''); 
     this.parentFormGroup.get('veriskMicroserviceUrl').disable();
     this.parentFormGroup.get('veriskMicroserviceUrl').setValue('');
       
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
