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
  @Input() resources: any;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  constructor() { }

  ngOnInit() {
    if (this.parentFormGroup.get('odgrtwEnable').value) {
      this.parentFormGroup.get('odgrmturl').enable();
      this.parentFormGroup.get('odgmtUserName').enable();
      this.parentFormGroup.get('odgmtPwd').enable();
    } else {
      this.parentFormGroup.get('odgrmturl').disable();
      this.parentFormGroup.get('odgmtUserName').disable();
      this.parentFormGroup.get('odgmtPwd').disable();
    }

    if (this.parentFormGroup.get('odgrtwEnable').value || this.parentFormGroup.get('odgRiskScoreEnable').value) {
      this.parentFormGroup.get('odgrtwapiurl').enable();
      this.parentFormGroup.get('odgrtwAuthToken').enable();
    } else {
      this.parentFormGroup.get('odgrtwapiurl').disable();
      this.parentFormGroup.get('odgrtwAuthToken').disable();
    }

    if (this.parentFormGroup.get('odgrcenable').value) {
      this.parentFormGroup.get('odgrcapiurl').enable();
      this.parentFormGroup.get('odgrcauthtoken').enable();
    } else {
      this.parentFormGroup.get('odgrcapiurl').disable();
      this.parentFormGroup.get('odgrcauthtoken').disable();
    }



    this.parentFormGroup.get('odgRiskScoreEnable').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'odgRiskScoreEnable';
        this.label = this.resources.lblODGMTGuidelinesEnable.description;
        this.parentFormGroup.get('odgrtwapiurl').enable();
        this.parentFormGroup.get('odgrtwAuthToken').enable();
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        if (!this.parentFormGroup.get('odgrtwEnable').value) { }
        this.parentFormGroup.get('odgrtwapiurl').disable();
        this.parentFormGroup.get('odgrtwAuthToken').disable();
      }
    });

    this.parentFormGroup.get('odgrtwEnable').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'odgrtwEnable';
        this.label = this.resources.lblODGRTWEnable.description;
        this.parentFormGroup.get('odgrtwapiurl').enable();
        this.parentFormGroup.get('odgrtwAuthToken').enable();
        this.parentFormGroup.get('odgrmturl').enable();
        this.parentFormGroup.get('odgmtUserName').enable();
        this.parentFormGroup.get('odgmtPwd').enable();
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        if (!this.parentFormGroup.get('odgRiskScoreEnable').value) {
          this.parentFormGroup.get('odgrtwapiurl').disable();
          this.parentFormGroup.get('odgrtwAuthToken').disable();
        }
        this.parentFormGroup.get('odgrmturl').disable();
        this.parentFormGroup.get('odgmtUserName').disable();
        this.parentFormGroup.get('odgmtPwd').disable();
      }
    });
    this.parentFormGroup.get('odgrcenable').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'odgrcenable';
        this.label = this.resources.lblODGRCENABLE.description;
        this.parentFormGroup.get('odgrcapiurl').enable();
        this.parentFormGroup.get('odgrcauthtoken').enable();
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.parentFormGroup.get('odgrcapiurl').disable();
        this.parentFormGroup.get('odgrcauthtoken').disable();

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
