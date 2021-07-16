import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

import { DxcConfirmationDialogService } from '@dxc-technology/halstack-angular';

@Component({
  selector: 'app-split-payment-section',
  templateUrl: './split-payment-section.component.html',
  styleUrls: ['./split-payment-section.component.scss']
})
export class SplitPaymentSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  constructor(private confirmationDialogService: DxcConfirmationDialogService) { }

  ngOnInit() {
  }

  onChange = () => { };
  
}
