import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { Subscription} from 'rxjs'

import { PaymentParameterService } from '../helper.service';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';

@Component({
  selector: 'app-bank-account-section',
  templateUrl: './bank-account-section.component.html',
  styleUrls: ['./bank-account-section.component.scss']
})
export class BankAccountSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  @ViewChild('lbl_subBankAcc', {static: true}) lbl_subBankAcc: DxcLabelComponent;
  
  orderBankAccountList:List<any>;
  subBankAccSubscription:Subscription;

  constructor(private helper: PaymentParameterService) { }

  ngOnInit() {
    if(this.parentFormGroup.get('subBankAcc').value == true) 
    {
     this.parentFormGroup.get('useMasterBankAcc').disable();
     this.parentFormGroup.get('useMasterBankAcc').setValue(false);
     this.parentFormGroup.get('assignSubAcc').enable();
     this.parentFormGroup.get('accDepositBal').enable();
     this.parentFormGroup.get('accMasterDepositBal').disable();
     this.parentFormGroup.get('accMasterDepositBal').setValue(false);
     this.lbl_subBankAcc.infoShow();

     } else {
       this.parentFormGroup.get('assignSubAcc').setValue(false);
       this.parentFormGroup.get('assignSubAcc').disable();
       this.parentFormGroup.get('accDepositBal').setValue(false);
       this.parentFormGroup.get('accDepositBal').disable();
       this.parentFormGroup.get('accMasterDepositBal').enable();
       this.lbl_subBankAcc.infoHide();

     }

    this.subBankAccSubscription = this.parentFormGroup.get('subBankAcc').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('useMasterBankAcc').disable();
        this.parentFormGroup.get('useMasterBankAcc').setValue(false);
        this.parentFormGroup.get('assignSubAcc').enable();
        this.parentFormGroup.get('accDepositBal').enable();
        this.parentFormGroup.get('accMasterDepositBal').disable();
        this.parentFormGroup.get('accMasterDepositBal').setValue(false);
        this.lbl_subBankAcc.infoShow();
      } else {

        this.parentFormGroup.get('useMasterBankAcc').enable();
        this.parentFormGroup.get('assignSubAcc').setValue(false);
        this.parentFormGroup.get('assignSubAcc').disable();
        this.parentFormGroup.get('accDepositBal').setValue(false);
        this.parentFormGroup.get('accDepositBal').disable();
        this.parentFormGroup.get('accMasterDepositBal').enable();
        this.parentFormGroup.get('accMasterDepositBal').setValue(true);
        this.lbl_subBankAcc.infoHide();
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.orderBankAccountList = this.helper.orderBankAccountOptions;
    }
  }

  onChange = () => { };

  ngOnDestroy() {
    this.subBankAccSubscription.unsubscribe();
  }
}
