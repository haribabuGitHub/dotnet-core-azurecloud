import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-odg-section',
  templateUrl: './odg-section.component.html',
  styleUrls: ['./odg-section.component.scss']
})
export class OdgSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  constructor() { }

  ngOnInit() {
    this.parentFormGroup.get('odgmtGuidelinesEnable').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'odgmtGuidelinesEnable';
        this.label = this.resources.lblODGMTGuidelinesEnable;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('odgrtwEnable').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'odgrtwEnable';
        this.label = this.resources.lblODGRTWEnable;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('odgrcenable').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'odgrcenable';
        this.label = this.resources.lblODGRTWEnable;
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
