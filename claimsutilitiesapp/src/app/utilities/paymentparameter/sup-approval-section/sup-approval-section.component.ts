import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { Subscription} from 'rxjs'

import { PaymentParameterService } from '../helper.service';

@Component({
  selector: 'app-sup-approval-section',
  templateUrl: './sup-approval-section.component.html',
  styleUrls: ['./sup-approval-section.component.scss']
})
export class SupApprovalSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  timeFrameList: List<any>;
  useSupAppReservesSubscription:Subscription;

  constructor(private helper: PaymentParameterService) { }

  onChange = () => { };

  ngOnInit() {
    this.useSupAppReservesSubscription = this.parentFormGroup.get('useSupAppReserves').valueChanges.subscribe((val) => {
      if (val)
        this.parentFormGroup.controls["accessGrpApprove"].enable();
      else{
        this.parentFormGroup.controls["accessGrpApprove"].disable();
        this.parentFormGroup.controls["accessGrpApprove"].setValue(false);
      }
      this.parentFormGroup.controls["daysToApproveReserves"].setValue(0);
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.timeFrameList = this.helper.timeFrameOptions;
    }
  }

  onNumberChange = (name, value) => {
    if (value !== '') {
      value = parseInt(value);
    }

    if (name === 'daysToApproveReserves') {
      if (value == '' || value < 1) {
        this.parentFormGroup.get('daysToApproveReserves').setValue(1);
      }
      else if (value > 99999) {
        this.parentFormGroup.get('daysToApproveReserves').setValue(99999);
      }
      else {
        this.parentFormGroup.get('daysToApproveReserves').setValue(value);
      }
    }
  }

  ngOnDestroy() {
    this.useSupAppReservesSubscription.unsubscribe();
  }

}
