import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';
import { IRequest, EMethod, baseCodesPath, ELookupType, Mode,  GridMode } from 'dxc-claims-lib';

const ReserveTypeReserveBalanceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const gridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-reserve-balance-option-section',
  templateUrl: './reserve-balance-option-section.component.html',
  styleUrls: ['./reserve-balance-option-section.component.scss']
})
export class ReserveBalanceOptionSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  reserveTypeReserveBalanceRequest = ReserveTypeReserveBalanceRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;

  constructor(private helper: LobparametersetupService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.reserveTypeReserveBalanceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;
   }

  ngOnInit() {
    if (this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').value > 0) {
      this.parentFormGroup.get('perReserveTypesIncurred').enable();
      this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
    } else {
      this.parentFormGroup.get('perReserveTypesIncurred').disable();
    }

    if (this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').value > 0) {
      this.parentFormGroup.get('perReserveTypesBalance').enable();
      this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
    } else {
      this.parentFormGroup.get('perReserveTypesBalance').disable();
    }

    this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('perReserveTypesIncurred').enable();
        this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
        this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
      }
      else
      {
        this.parentFormGroup.get('perReserveTypesIncurred').disable();
      }
    });

    this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('perReserveTypesBalance').enable();
        this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
        this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
      }
      else
      {
        this.parentFormGroup.get('perReserveTypesBalance').disable();
      }
    });

    if (this.parentFormGroup.get('calculateCollectionInResBal').value > 0) {
      this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').setValue(false);
      this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').setValue(false);
    }

    this.parentFormGroup.get('calculateCollectionInResBal').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
      this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').setValue(false);
      this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').setValue(false);
      }
    });

    if (this.parentFormGroup.get('calculateCollectionInIncurredBal').value > 0) {
      this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').setValue(false);
      this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').setValue(false);
    }

    this.parentFormGroup.get('calculateCollectionInIncurredBal').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
      this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').setValue(false);
      this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').setValue(false);
      }
    });


  }

}
