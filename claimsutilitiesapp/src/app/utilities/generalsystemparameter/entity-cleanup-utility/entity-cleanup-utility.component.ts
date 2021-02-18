import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

@Component({
  selector: 'app-entity-cleanup-utility',
  templateUrl: './entity-cleanup-utility.component.html',
  styleUrls: ['./entity-cleanup-utility.component.scss']
})
export class EntityCleanupUtilityComponent implements OnInit {
  @ViewChild('lbl_useEntityCleanUp', {static: true}) useEntityCleanUp: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  constructor() { }

  ngOnInit() {
    if (this.parentFormGroup.get('useEntityCleanUp').value &&
      this.parentFormGroup.get('useEntityCleanUp').value == true) {
      this.parentFormGroup.get('changePayeeName').enable();
    }
    else {
      this.parentFormGroup.get('changePayeeName').disable();
      this.parentFormGroup.get('changePayeeName').setValue(false);
    }

    this.parentFormGroup.get('useEntityCleanUp').valueChanges.subscribe((val) => {
      if (val) {
        this.useEntityCleanUp.infoShow();
        this.parentFormGroup.get('changePayeeName').enable();
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useEntityCleanUp';
        this.label = this.resources.lblUseEntityCleanupTool.description;
      } else {
        this.useEntityCleanUp.infoHide();
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.parentFormGroup.get('changePayeeName').disable();
        this.parentFormGroup.get('changePayeeName').setValue(false);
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
