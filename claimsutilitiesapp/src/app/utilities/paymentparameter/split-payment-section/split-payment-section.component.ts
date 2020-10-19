import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

import { ConfirmationDialogService } from 'dxc-claims-lib';

@Component({
  selector: 'app-split-payment-section',
  templateUrl: './split-payment-section.component.html',
  styleUrls: ['./split-payment-section.component.scss']
})
export class SplitPaymentSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  constructor(private confirmationDialogService: ConfirmationDialogService) { }

  ngOnInit() {
    this.parentFormGroup.get('allowMultiSplitReserve').valueChanges.subscribe((val) => {
      if (!val) {
        const options = {
          title: this.resources.confirmHeaderText,
          message: this.resources.allowMultiSplitReserveConfirmMsg,
          cancelText: this.resources.cancelText,
          confirmText: this.resources.confirmText
        };
        this.confirmationDialogService.confirm(options);
        this.confirmationDialogService.confirmed().subscribe(confirmed => {
          if (confirmed) {
            this.parentFormGroup.get('allowMultiSplitReserve').setValue(false, {onlySelf: true, emitEvent: false});
          }else{
            this.parentFormGroup.get('allowMultiSplitReserve').setValue(true);
          }
        });
      }
    });
  }

  onChange = () => { };
  
}
