import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-billing-section',
  templateUrl: './billing-section.component.html',
  styleUrls: ['./billing-section.component.scss']
})
export class BillingSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };

  constructor() { }

  ngOnInit() {
    if(this.parentFormGroup.get('isEnhancedPolicy').value !== undefined && 
    this.parentFormGroup.get('isEnhancedPolicy').value == -1)
    {
      this.parentFormGroup.get('billingFlag').enable();
    }
    else
    {
      this.parentFormGroup.get('billingFlag').disable();
      this.parentFormGroup.get('billingFlag').setValue(false);

    }
  }
}
