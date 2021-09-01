import { MessageService } from './../../../message.service';
import { Component, OnInit, Input, OnChanges, SimpleChanges,ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LobparametersetupService } from './../helper.service';
import { IRequest, EMethod, baseCodesPath, ELookupType, Mode, GridMode, EAction } from '@dxc-technology/halstack-angular';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { Subscription } from 'rxjs';
import { HttpParams } from '@angular/common/http';

const ReserveCollectionRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};


const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const gridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const ReserveTypeReserveBalanceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

const ReserveIncurredBalanceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

@Component({
  selector: 'app-reserve-collection-section',
  templateUrl: './reserve-collection-section.component.html',
  styleUrls: ['./reserve-collection-section.component.scss']
})


export class ReserveCollectionSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() lobCodeValue: string;

  @ViewChild('lbl_preventCollectionsForPerReserve', {static: true}) lbl_preventCollectionsForPerReserve: DxcLabelComponent;
  @ViewChild('lbl_preventCollectionsForReserve', {static: true}) lbl_preventCollectionsForReserve: DxcLabelComponent;
  @ViewChild('lbl_calculateCollectionInResBal', {static: true}) lbl_calculateCollectionInResBal: DxcLabelComponent;
  @ViewChild('lbl_calculateCollectionReserveBalancePerRes', {static: true}) lbl_calculateCollectionReserveBalancePerRes: DxcLabelComponent;
  @ViewChild('lbl_calculateCollectionInIncurredBal', {static: true}) lbl_calculateCollectionInIncurredBal: DxcLabelComponent;
  @ViewChild('lbl_calculateCollectionIncurredBalancePerRes', {static: true}) lbl_calculateCollectionIncurredBalancePerRes: DxcLabelComponent;
  @ViewChild('perReserveTypesBalance', { static: true }) perReserveTypesBalanceRef;
  @ViewChild('perReserveTypesIncurred', { static: true }) perReserveTypesIncurredRef;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  reserveCollectionRequest = ReserveCollectionRequest;
  reserveTypeReserveBalanceRequest = ReserveTypeReserveBalanceRequest;
  reserveIncurredBalanceRequest = ReserveIncurredBalanceRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  preventCollectionsForPerReserveSubscription : Subscription;
  calCollectionIncBalancePerResSubscription: Subscription;
  calCollectionResBalancePerResSubscription: Subscription;
  calculateCollectionInResBalSubscription: Subscription;
  calculateCollectionInIncurredBalSubscription: Subscription;
  preventCollectionsForReserveSubscription: Subscription;

  constructor(private helper: LobparametersetupService, private messageService: MessageService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.reserveCollectionRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.reserveTypeReserveBalanceRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.reserveIncurredBalanceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;
  }

  ngOnInit() {
    if (this.lobCodeValue == '844') {
      this.resources.helpLblReserveCollection.description = this.resources.helpLblReserveCollection2.description;
    }
    
    this.reserveCollectionRequest.params = new HttpParams()
    .set('LOB', this.lobCodeValue)
    .set('SkipLobCheck', "true")
    .set('ExcludeRecoveryReserves',"true")

    this.reserveTypeReserveBalanceRequest.params = new HttpParams()
    .set('LOB', this.lobCodeValue)
    .set('SkipLobCheck', "true")
    .set('ExcludeRecoveryReserves',"true")
    
    this.reserveIncurredBalanceRequest.params = new HttpParams()
    .set('LOB', this.lobCodeValue)
    .set('SkipLobCheck', "true")
    .set('ExcludeRecoveryReserves',"true")

    if (this.parentFormGroup.get('preventCollectionsForPerReserve').value > 0) {
      this.parentFormGroup.get('rsvCollRsvTypeCodeList').enable();
      this.parentFormGroup.get('allowCollectionsForAssociateReserve').enable();
    }
    else {
      this.parentFormGroup.get('rsvCollRsvTypeCodeList').disable();
    }

    this.preventCollectionsForPerReserveSubscription = this.parentFormGroup.get('preventCollectionsForPerReserve').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('rsvCollRsvTypeCodeList').enable();
        this.parentFormGroup.get('preventCollectionsForReserve').setValue(false);
        this.parentFormGroup.get('allowCollectionsForAssociateReserve').enable();
        this.lbl_preventCollectionsForPerReserve.infoShow();
      }
      else {
        this.parentFormGroup.get('rsvCollRsvTypeCodeList').disable();
        this.parentFormGroup.get('allowCollectionsForAssociateReserve').disable();
        this.lbl_preventCollectionsForPerReserve.infoHide();
      }
    });

    this.preventCollectionsForReserveSubscription = this.parentFormGroup.get('preventCollectionsForReserve').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('preventCollectionsForPerReserve').setValue(false);
        this.parentFormGroup.get('allowCollectionsForAssociateReserve').enable();
        this.lbl_preventCollectionsForReserve.infoShow();
      
      }
      else {
        
        this.parentFormGroup.get('allowCollectionsForAssociateReserve').disable();
        this.lbl_preventCollectionsForReserve.infoHide();
      }
    });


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

   this.calCollectionIncBalancePerResSubscription = this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('perReserveTypesIncurred').enable();
        this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
        this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
        this.lbl_calculateCollectionIncurredBalancePerRes.infoShow();
      }
      else {
        this.parentFormGroup.get('perReserveTypesIncurred').disable();
        this.lbl_calculateCollectionIncurredBalancePerRes.infoHide();
      }
    });

    this.calCollectionResBalancePerResSubscription = this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('perReserveTypesBalance').enable();
        this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
        this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
        this.lbl_calculateCollectionReserveBalancePerRes.infoShow();
      }
      else {
        this.parentFormGroup.get('perReserveTypesBalance').disable();
        this.lbl_calculateCollectionReserveBalancePerRes.infoHide();
      }
    });

    if (this.parentFormGroup.get('calculateCollectionInResBal').value > 0) {
      this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').setValue(false);
      this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').setValue(false);
    }

    this.calculateCollectionInResBalSubscription = this.parentFormGroup.get('calculateCollectionInResBal').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
      this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').setValue(false);
      this.parentFormGroup.get('calculateCollectionInIncurredBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').setValue(false);
      this.lbl_calculateCollectionInResBal.infoShow();
      }
      else {
        this.lbl_calculateCollectionInResBal.infoHide();
      }
    });

    if (this.parentFormGroup.get('calculateCollectionInIncurredBal').value > 0) {
      this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').setValue(false);
      this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').setValue(false);
    }

    this.calculateCollectionInIncurredBalSubscription = this.parentFormGroup.get('calculateCollectionInIncurredBal').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
      this.parentFormGroup.get('calculateCollectionReserveBalancePerRes').setValue(false);
      this.parentFormGroup.get('calculateCollectionInResBal').setValue(false);
      this.parentFormGroup.get('calculateCollectionIncurredBalancePerRes').setValue(false);
      this.lbl_calculateCollectionInIncurredBal.infoShow();
      }
      else {
        this.lbl_calculateCollectionInIncurredBal.infoHide();
      }
    });
  }

  lookupResultChange = (eAction: EAction, destination: string, source: string) => {
    if (eAction === EAction.ADD) {
      let codesToBeRemoved = [];
      const currentSelectedValue = [...this.parentFormGroup.get(destination).value];
      const ReserveTypesBalValue = [... this.parentFormGroup.get(source).value];
      let counter = 0;
      if (currentSelectedValue != null && currentSelectedValue.length > 0
        && ReserveTypesBalValue != null) {
        const reserveTypeBalanceCode = [...ReserveTypesBalValue];
        var addedIncurredTypeCode = [...currentSelectedValue];
        for (let i = 0; i < reserveTypeBalanceCode.length; i++) {
          let isFound = false;
          let newlyadded;
          for (let k = 0; k < addedIncurredTypeCode.length; k++) {
            newlyadded = addedIncurredTypeCode[k];
            if (addedIncurredTypeCode[k].id == reserveTypeBalanceCode[i].id) {
              isFound = true;
              counter++;
              break;
            }
          }
          if (isFound) {
            if (source == 'perReserveTypesBalance') {
              this.messageService.Error(reserveTypeBalanceCode[i].shortCode + ' ' +
                reserveTypeBalanceCode[i].desc + ' ' +
                this.resources.msgResaddReserveBalance.description);
              codesToBeRemoved.push(newlyadded);
            }
            else {
              this.messageService.Error(reserveTypeBalanceCode[i].shortCode + ' ' +
                reserveTypeBalanceCode[i].desc + ' ' +
                this.resources.msgResaddIncurredBalance.description);
              codesToBeRemoved.push(newlyadded);
            }
          }
        }
        if (counter > 0) {
          codesToBeRemoved.forEach(element => {
            addedIncurredTypeCode = addedIncurredTypeCode.filter(((item) => (element.id != item.id)))
          });
          if (destination.toLowerCase() === 'perreservetypesincurred') {
            this.perReserveTypesIncurredRef.clearLookup();
          } else if (destination.toLowerCase() === 'perreservetypesbalance') {
            this.perReserveTypesBalanceRef.clearLookup();
          }
          this.parentFormGroup.get(destination).setValue(addedIncurredTypeCode);
        }
      }
    }
  }

  ngOnDestroy(){
  this.preventCollectionsForPerReserveSubscription.unsubscribe();
  this.calCollectionIncBalancePerResSubscription.unsubscribe();
  this.calCollectionResBalancePerResSubscription.unsubscribe();
  this.calculateCollectionInResBalSubscription.unsubscribe();
  this.calculateCollectionInIncurredBalSubscription.unsubscribe();
  this.preventCollectionsForReserveSubscription.unsubscribe();
  }
}
