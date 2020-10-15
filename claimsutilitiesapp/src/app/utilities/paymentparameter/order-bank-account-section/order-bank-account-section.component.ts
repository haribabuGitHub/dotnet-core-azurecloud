import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { PaymentParameterService } from '../helper.service';

@Component({
  selector: 'app-order-bank-account-section',
  templateUrl: './order-bank-account-section.component.html',
  styleUrls: ['./order-bank-account-section.component.scss']
})
export class OrderBankAcoountSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  orderBankAccountList:List<any>;

  constructor(private helper: PaymentParameterService) { }

  ngOnInit() { }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.orderBankAccountList = this.helper.orderBankAccountOptions;
    }
  }

}

