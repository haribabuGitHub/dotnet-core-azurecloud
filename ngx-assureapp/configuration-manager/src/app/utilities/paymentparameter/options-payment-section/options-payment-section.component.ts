import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Subscription} from 'rxjs'

import {
  baseCodesPath, baseResourcePath, baseGridStatePath,
  IRequest, EMethod, ELookupType, Mode, GridMode, DxcConfirmationDialogService
} from '@dxc-technology/halstack-angular';
import { PaymentParameterService } from '../helper.service';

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
  selector: 'app-options-payment-section',
  templateUrl: './options-payment-section.component.html',
  styleUrls: ['./options-payment-section.component.scss']
})
export class OptionsPaymentSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  gridCodeStateRequest = GridStateRequest;
  defaultDistributionTypeRequest = CodeGridRequest;
  allowMultiSplitReserveSubscription:Subscription;
  
  constructor(private helper: PaymentParameterService, private confirmationDialogService: DxcConfirmationDialogService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'DISTRIBUTION_TYPE'));
    this.defaultDistributionTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(baseResourcePath.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(baseGridStatePath.replace('{gridid}', 'codelookuptextnew'));
    this.gridCodeStateRequest.url = url;
   }

  ngOnInit() {
    this.allowMultiSplitReserveSubscription = this.parentFormGroup.get('allowMultiSplitReserve').valueChanges.subscribe((val) => {
      if (!val) {
        const options = {
          title: this.resources.confirmHeaderText.description,
          message: this.resources.allowMultiSplitReserveConfirmMsg.description,
          cancelText: this.resources.cancelText.description,
          confirmText: this.resources.confirmText.description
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

  ngOnDestroy() {
    this.allowMultiSplitReserveSubscription.unsubscribe();
  }

}
