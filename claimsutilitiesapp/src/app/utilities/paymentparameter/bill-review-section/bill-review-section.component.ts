import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';

import { PaymentParameterService } from '../helper.service';

@Component({
  selector: 'app-bill-review-section',
  templateUrl: './bill-review-section.component.html',
  styleUrls: ['./bill-review-section.component.scss']
})
export class BillReviewSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  orgLevelList:List<any>;

  constructor(private helper: PaymentParameterService) {  }

  ngOnInit() {  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.orgLevelList = this.helper.orgLevelOptions;
    }
  }

  onChange = () => { };

}
