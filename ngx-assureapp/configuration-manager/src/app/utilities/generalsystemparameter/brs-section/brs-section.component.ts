import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-brs-section',
  templateUrl: './brs-section.component.html',
  styleUrls: ['./brs-section.component.scss']
})
export class BrsSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  isVisible = false;
  getBrs: Subject<boolean> = new Subject();
  label = '';
  activateValue = false;
  moduleName = '';
  constructor() { }

  ngOnInit() {
    if((this.parentFormGroup.get('xybionMBREnable').value !== undefined &&
    this.parentFormGroup.get('xybionMBREnable').value == true) || (this.parentFormGroup.get('isMulticurrency').value !== undefined &&
    this.parentFormGroup.get('isMulticurrency').value == -1))
    {
      this.parentFormGroup.get('useBRS').disable();
      this.parentFormGroup.get('useBRS').setValue(false);
    }
    else
    {
      this.parentFormGroup.get('useBRS').enable();
    }

    this.parentFormGroup.get('useBRS').valueChanges.pipe(takeUntil(this.getBrs)).subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useBRS';
        this.label = this.resources.lblUseBRS.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }
   
  ngOnDestroy(): void {
    this.getBrs.next(); 
    this.getBrs.complete();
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
