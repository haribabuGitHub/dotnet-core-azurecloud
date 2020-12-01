import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-duplicate-claim-criteria',
  templateUrl: './duplicate-claim-criteria.component.html',
  styleUrls: ['./duplicate-claim-criteria.component.scss']
})
export class DuplicateClaimCriteriaComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  checkDuplicateCriteriaSubscription: Subscription;
  
  @ViewChild('lbl_checkDuplicateClaim', {static: true}) lbl_checkDuplicateClaim: LabelComponent;
  duplicateClaimCriteriaList: any;

  constructor(private helper: LobparametersetupService) { }

  ngOnInit() {
    if (this.parentFormGroup.get('checkDuplicateClaim').value) {
      this.parentFormGroup.get('duplicateClaimCriteria').enable();
      this.parentFormGroup.get('duplicateNoOfDays').enable();
    }
    else {
      this.parentFormGroup.get('duplicateClaimCriteria').disable();
      this.parentFormGroup.get('duplicateNoOfDays').disable();
      this.parentFormGroup.get('duplicateClaimCriteria').setValue(-1);
      this.parentFormGroup.get('duplicateNoOfDays').setValue(0);
    }

    this.checkDuplicateCriteriaSubscription = this.parentFormGroup.get('checkDuplicateClaim').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('duplicateClaimCriteria').enable();
        this.parentFormGroup.get('duplicateClaimCriteria').setValue(0);
        this.parentFormGroup.get('duplicateNoOfDays').enable();
        this.lbl_checkDuplicateClaim.infoShow();
      }
      else {
        this.parentFormGroup.get('duplicateClaimCriteria').disable();
        this.parentFormGroup.get('duplicateNoOfDays').disable();
        this.parentFormGroup.get('duplicateClaimCriteria').setValue(-1);
        this.parentFormGroup.get('duplicateNoOfDays').setValue(0);
        this.lbl_checkDuplicateClaim.infoHide();
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.duplicateClaimCriteriaList = this.helper.duplicateClaimCriteriaList;
    }
  }

  oninputBlur = (name) => {
    var value = this.parentFormGroup.get('duplicateNoOfDays').value;
    if (name.toLowerCase() == 'duplicatenoofdays') {
      if (value !== '') {
          value =  parseInt(value);
          this.parentFormGroup.get(name).setValue(value);
      }
    }
  }

  ngOnDestroy(){
    this.checkDuplicateCriteriaSubscription.unsubscribe();
  }

}
