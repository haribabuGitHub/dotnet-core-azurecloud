import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath, EAction } from '@dxc-technology/halstack-angular';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild, OnDestroy } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { GeneralsystemparameterService } from '../helper.service';
import { List } from 'immutable';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { take, takeUntil } from 'rxjs/operators';
import { Subject, Subscription } from 'rxjs';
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
export class AmailSectionComponent implements OnInit, OnChanges, OnDestroy {
  @ViewChild('lbl_amaliEnable', { static: true }) amaliEnable: DxcLabelComponent;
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
  selectedReserveTypeCode: any;
  getAmaliSubscription:Subject<boolean> = new Subject();

  amaliBankOption: List<any>;
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    let url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.reserveTypeRequest.params = new HttpParams()
      .set('SkipLobCheck', "true")
      .set('OnlyRecoveryReserves', "true")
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
      if (this.parentFormGroup.get('amaliReserveType').value != null && this.parentFormGroup.get('amaliReserveType').value.id > 0) {
        this.parentFormGroup.get('amaliTransType').enable();
        this.parentFormGroup.get('amaliReserveSubType').enable();
      }
    } else {
      this.parentFormGroup.get('amaliClaimUrl').disable();
      this.parentFormGroup.get('amaliTokenUrl').disable();
      this.parentFormGroup.get('amaliUserName').disable();
      this.parentFormGroup.get('amaliPassword').disable();
      this.parentFormGroup.get('amaliBankAcc').disable();
      this.parentFormGroup.get('amaliReserveType').disable();
      this.parentFormGroup.get('amaliTransType').disable();
      this.parentFormGroup.get('amaliReserveSubType').disable();
    }

     this.parentFormGroup.get('amaliEnable').valueChanges.pipe(takeUntil(this.getAmaliSubscription)).subscribe((val) => {
       if (val) {
        this.amaliEnable.infoShow();
        this.parentFormGroup.get('amaliClaimUrl').enable();
        this.parentFormGroup.get('amaliTokenUrl').enable();
        this.parentFormGroup.get('amaliUserName').enable();
        this.parentFormGroup.get('amaliPassword').enable();
        this.parentFormGroup.get('amaliBankAcc').enable();
        this.parentFormGroup.get('amaliReserveType').enable();
        if (this.parentFormGroup.get('amaliReserveType').value != null && this.parentFormGroup.get('amaliReserveType').value.id > 0) {
          this.parentFormGroup.get('amaliTransType').enable();
          this.parentFormGroup.get('amaliReserveSubType').enable();
        }
      } else {
        this.amaliEnable.infoHide();
        this.parentFormGroup.get('amaliClaimUrl').disable();
        this.parentFormGroup.get('amaliTokenUrl').disable();
        this.parentFormGroup.get('amaliUserName').disable();
        this.parentFormGroup.get('amaliPassword').disable();
        this.parentFormGroup.get('amaliBankAcc').disable();
        this.parentFormGroup.get('amaliReserveType').disable();
        this.parentFormGroup.get('amaliTransType').disable();
        this.parentFormGroup.get('amaliReserveSubType').disable();
      }
    });


  }
  
ngOnDestroy(): void {
  this.getAmaliSubscription.next(); 
  this.getAmaliSubscription.complete();
  }
  


  lookupResultChange = (eAction: EAction) => {
    if (eAction == EAction.ADD) {
      this.selectedReserveTypeCode = this.parentFormGroup.get('amaliReserveType').value;
      if (this.selectedReserveTypeCode.id > 0) {
        this.parentFormGroup.get('amaliTransType').enable();
        this.parentFormGroup.get('amaliReserveSubType').enable();
      }
      else {
        this.parentFormGroup.get('amaliTransType').disable();
        this.parentFormGroup.get('amaliReserveSubType').disable();
      }
      this.transTypeRequest.params = new HttpParams()
        .set('RelatedCodeId', this.selectedReserveTypeCode.id)
        .set('SkipLobCheck', "true")

      this.reserveSubTypeRequest.params = new HttpParams()
        .set('RelatedCodeId', this.selectedReserveTypeCode.id)
        .set('SkipLobCheck', "true")
    }
    if(eAction == EAction.REMOVE){
      this.parentFormGroup.get('amaliTransType').setValue([]);
      this.parentFormGroup.get('amaliReserveSubType').setValue([]);
      this.parentFormGroup.get('amaliTransType').disable();
      this.parentFormGroup.get('amaliReserveSubType').disable();
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.amaliBankOption = this.helper.bankAccountOption;
    }
  }

}
