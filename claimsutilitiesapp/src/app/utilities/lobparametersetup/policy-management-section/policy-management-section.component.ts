import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-policy-management-section',
  templateUrl: './policy-management-section.component.html',
  styleUrls: ['./policy-management-section.component.scss']
})
export class PolicyManagementSectionComponent implements OnInit {
  policyDuplicateCriteriaList: any;

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  constructor(private helper: LobparametersetupService) { }

  ngOnInit() {
    this.parentFormGroup.get('useEnhPol').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useEnhPol';
        this.label = this.resources.lblUseEnhPol.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });

    if(this.parentFormGroup.get('policyClaimDuplicate').value){
      this.parentFormGroup.get('policyDuplicateCriteria').enable();
      this.parentFormGroup.get('polClaimDupNoOfDays').enable();
    }
    else
    {
      this.parentFormGroup.get('policyDuplicateCriteria').disable();
      this.parentFormGroup.get('polClaimDupNoOfDays').disable();
    }

    this.parentFormGroup.get('policyClaimDuplicate').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('policyDuplicateCriteria').enable();
        this.parentFormGroup.get('polClaimDupNoOfDays').enable();
      }
      else
      {
        this.parentFormGroup.get('policyDuplicateCriteria').disable();
        this.parentFormGroup.get('polClaimDupNoOfDays').disable(); 
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.policyDuplicateCriteriaList = this.helper.policyDuplicateCriteriaList;
    }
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
