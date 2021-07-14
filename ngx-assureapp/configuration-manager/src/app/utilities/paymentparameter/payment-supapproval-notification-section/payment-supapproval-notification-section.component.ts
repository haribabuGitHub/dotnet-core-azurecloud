import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-payment-supapproval-notification-section',
  templateUrl: './payment-supapproval-notification-section.component.html',
  styleUrls: ['./payment-supapproval-notification-section.component.scss']
})
export class PaymentSupapprovalNotificationSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  constructor() { }

  ngOnInit() {
    this.parentFormGroup.get('diaryToManager').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.controls["disableDiaryNotifyForUnapprovedEntity"].disable();
      }else{
        this.parentFormGroup.controls["disableDiaryNotifyForUnapprovedEntity"].enable();
      }
    });
  }

}
