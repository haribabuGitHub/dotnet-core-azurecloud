import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { Subscription} from 'rxjs'

import { PaymentParameterService } from '../helper.service';

@Component({
  selector: 'app-duplicate-check-section',
  templateUrl: './duplicate-check-section.component.html',
  styleUrls: ['./duplicate-check-section.component.scss']
})
export class DuplicateCheckSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  dupCriteriaList:List<any>;
  dupPayCheckSubscription:Subscription;

  constructor(private helper: PaymentParameterService) {}

  onChange = () => { };
  
  ngOnInit() {
    this.dupPayCheckSubscription = this.parentFormGroup.get('dupPayCheck').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('dupCriteria').enable();
      } else {

        this.parentFormGroup.get('dupCriteria').disable();
        this.parentFormGroup.get('dupCriteria').setValue(0);
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.dupCriteriaList = this.helper.duplicateCriteriaOptions;
    }
  }

  ngOnDestroy() {
    this.dupPayCheckSubscription.unsubscribe();
  }
}
