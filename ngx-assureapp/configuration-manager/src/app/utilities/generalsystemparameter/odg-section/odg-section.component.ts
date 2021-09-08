import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-odg-section',
  templateUrl: './odg-section.component.html',
  styleUrls: ['./odg-section.component.scss']
})
export class OdgSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  isVisible = false;
  label = '';
  getOdgRiskScore: Subject<boolean> = new Subject();
  getOdgTwEnable: Subject<boolean> = new Subject();
  getOdgRcenable: Subject<boolean> = new Subject();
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



    this.parentFormGroup.get('odgRiskScoreEnable').valueChanges.pipe(takeUntil(this.getOdgRiskScore)).subscribe((val) => {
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

    this.parentFormGroup.get('odgrtwEnable').valueChanges.pipe(takeUntil(this.getOdgTwEnable)).subscribe((val) => {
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
    this.parentFormGroup.get('odgrcenable').valueChanges.pipe(takeUntil(this.getOdgRcenable)).subscribe((val) => {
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
ngOnDestroy(): void{
  this.getOdgRiskScore.next();
  this.getOdgRiskScore.complete();
  this.getOdgTwEnable.next();
  this.getOdgTwEnable.complete();
  this.getOdgRcenable.next();
  this.getOdgRcenable.complete();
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
