import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { Subscription} from 'rxjs'

import { PaymentParameterService } from '../helper.service';
import { IRequest, EMethod, ELookupType, Mode, GridMode, baseCodesPath, baseResourcePath, baseGridStatePath } from 'dxc-claims-lib';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const CodeGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-payment-sup-approval-section',
  templateUrl: './payment-sup-approval-section.component.html',
  styleUrls: ['./payment-sup-approval-section.component.scss']
})
export class PaymentSupApprovalSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('lbl_specTranTypeCodesChbk', {static: true}) lbl_specTranTypeCodesChbk: LabelComponent;
  @ViewChild('lbl_supervisoryApproval', {static: true}) lbl_supervisoryApproval: LabelComponent;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  gridCodeStateRequest = GridStateRequest;
  defaultDistributionTypeRequest = CodeGridRequest;
  timeFrameList: List<any>;
  supervisoryApprovalSubscription:Subscription;
  queuePaymentSubscription:Subscription;
  useCurrentAdjSupervisorChainSubscription:Subscription;
  specTranTypeCodesSubscription:Subscription;
  

  constructor(private helper: PaymentParameterService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'TRANS_TYPES'));
    this.defaultDistributionTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(baseResourcePath.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(baseGridStatePath.replace('{gridid}', 'codelookuptextnew'));
    this.gridCodeStateRequest.url = url;
  }

  onChange = () => { };

  ngOnInit() {
    this.queuePaymentSubscription = this.parentFormGroup.get('queuePayment').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.controls["supervisoryApproval"].setValue(true);
        this.parentFormGroup.controls["daysForApproval"].enable();
        this.parentFormGroup.controls["daysForApproval"].setValue(1);
      }
    });

    this.supervisoryApprovalSubscription = this.parentFormGroup.get('supervisoryApproval').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.controls["accessGrpApprove"].enable();
        this.lbl_supervisoryApproval.infoShow();
      }else{
        this.parentFormGroup.controls["accessGrpApprove"].disable();
        this.parentFormGroup.controls["accessGrpApprove"].setValue(false);
        this.lbl_supervisoryApproval.infoHide();
      }
    });

    this.useCurrentAdjSupervisorChainSubscription = this.parentFormGroup.get('useCurrentAdjSupervisorChain').valueChanges.subscribe((val) => {
      if (!val)
        this.parentFormGroup.controls["queuePayment"].setValue(false);
    });

    this.specTranTypeCodesSubscription = this.parentFormGroup.get('specTranTypeCodes').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.controls['transactionTypeCodesList'].enable();
        this.lbl_specTranTypeCodesChbk.infoShow();
      }
      else {
        this.parentFormGroup.controls["transactionTypeCodesList"].disable();
        this.lbl_specTranTypeCodesChbk.infoHide();
      }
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

    if (name === 'daysForApproval') {
      if (value == '' || value < 1) {
        this.parentFormGroup.get('daysForApproval').setValue(1);
      }
      else if (value > 99999) {
        this.parentFormGroup.get('daysForApproval').setValue(99999);
      }
      else {
        this.parentFormGroup.get('daysForApproval').setValue(value);
      }
    }
  }  

  ngOnDestroy() {
    this.queuePaymentSubscription.unsubscribe();
    this.supervisoryApprovalSubscription.unsubscribe();
    this.useCurrentAdjSupervisorChainSubscription.unsubscribe();
    this.specTranTypeCodesSubscription.unsubscribe();
  }

}
