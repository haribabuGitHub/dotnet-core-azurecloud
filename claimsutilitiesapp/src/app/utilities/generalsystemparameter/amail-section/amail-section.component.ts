import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath } from 'dxc-claims-lib';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { GeneralsystemparameterService } from '../helper.service';
import { List } from 'immutable';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';
const ReseveTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};

const ReserveSubTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};

const TransTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-amail-section',
  templateUrl: './amail-section.component.html',
  styleUrls: ['./amail-section.component.scss']
})
export class AmailSectionComponent implements OnInit, OnChanges {
  @ViewChild('lbl_amaliEnable', {static: true}) amaliEnable: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  reserveTypeRequest = ReseveTypeRequest;
  reserveSubTypeRequest = ReserveSubTypeRequest;
  transTypeRequest = TransTypeRequest;
  resourceRequest = ResourceRequest;
  gridStateRequest = GridStateRequest;

  amaliBankOption: List<any>;
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    let url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.reserveTypeRequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}',
      'RESERVE_SUB_TYPE'));
    this.reserveSubTypeRequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}',
      'TRANS_TYPES'));
    this.transTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;

    if (this.parentFormGroup.get('amaliEnable').value) {
      this.parentFormGroup.get('amaliClaimUrl').enable();
      this.parentFormGroup.get('amaliTokenUrl').enable();
      this.parentFormGroup.get('amaliUserName').enable();
      this.parentFormGroup.get('amaliPassword').enable();
      this.parentFormGroup.get('amaliBankAcc').enable();
      this.parentFormGroup.get('amaliReserveType').enable();
      this.parentFormGroup.get('amaliTransType').enable();
      this.parentFormGroup.get('amaliReserveSubType').enable();
    } else {
      this.parentFormGroup.get('amaliClaimUrl').disable();
      this.parentFormGroup.get('amaliTokenUrl').disable();
      this.parentFormGroup.get('amaliUserName').disable();
      this.parentFormGroup.get('amaliPassword').disable();
      this.parentFormGroup.get('amaliBankAcc').disable();
      this.parentFormGroup.get('eventTypeCode360').disable();
      this.parentFormGroup.get('amaliReserveType').disable();
      this.parentFormGroup.get('amaliTransType').disable();
      this.parentFormGroup.get('amaliReserveSubType').disable();
    }

    this.parentFormGroup.get('amaliEnable').valueChanges.subscribe((val) => {
      if (val) {
        this.amaliEnable.infoShow();
        this.parentFormGroup.get('amaliClaimUrl').enable();
        this.parentFormGroup.get('amaliTokenUrl').enable();
        this.parentFormGroup.get('amaliUserName').enable();
        this.parentFormGroup.get('amaliPassword').enable();
        this.parentFormGroup.get('amaliBankAcc').enable();
        this.parentFormGroup.get('amaliReserveType').enable();
        this.parentFormGroup.get('amaliTransType').enable();
        this.parentFormGroup.get('amaliReserveSubType').enable();
      } else {
        this.amaliEnable.infoHide();
        this.parentFormGroup.get('amaliClaimUrl').disable();
        this.parentFormGroup.get('amaliTokenUrl').disable();
        this.parentFormGroup.get('amaliUserName').disable();
        this.parentFormGroup.get('amaliPassword').disable();
        this.parentFormGroup.get('amaliBankAcc').disable();
        this.parentFormGroup.get('eventTypeCode360').disable();
        this.parentFormGroup.get('amaliReserveType').disable();
        this.parentFormGroup.get('amaliTransType').disable();
        this.parentFormGroup.get('amaliReserveSubType').disable();
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.amaliBankOption = this.helper.bankAccountOption;
    }
  }

}
