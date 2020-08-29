import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';
@Component({
  selector: 'app-brs-section',
  templateUrl: './brs-section.component.html',
  styleUrls: ['./brs-section.component.scss']
})
export class BrsSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  isVisible = false;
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

    this.parentFormGroup.get('useBRS').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useBRS';
        this.label = this.resources.lblUseBRS;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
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

}
