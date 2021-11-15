import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { pairwise, startWith } from 'rxjs/operators';
import { Subscription } from 'rxjs';
import { LobparametersetupService } from './../helper.service';
import { DxcConfirmationDialogService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import { IRequest, EMethod, baseCodesPath, ELookupType, Mode, GridMode } from '@dxc-technology/halstack-angular';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { HttpParams } from '@angular/common/http';

const MedicalReserveTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

const ReserveTypeRequest: IRequest = {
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

@Component({
  selector: 'app-reserve-options-section',
  templateUrl: './reserve-options-section.component.html',
  styleUrls: ['./reserve-options-section.component.scss']
})
export class ReserveOptionsSectionComponent implements OnInit {
  ismedicalReserveTypesVisible = false;
  isClaimTypeVisible = false;
  claimTypeList: any;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() lobCodeValue: string;

  @ViewChild('lbl_checkInsufficientReserve', { static: true }) lbl_checkInsufficientReserve: DxcLabelComponent;
  @ViewChild('lbl_noNegativeReserve', {static : true}) lbl_noNegativeReserve: DxcLabelComponent;
  @ViewChild('lbl_checkInsufficientReserveAutoCheck', {static: true}) lbl_checkInsufficientReserveAutoCheck: DxcLabelComponent;
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  medicalReserveTypeRequest = MedicalReserveTypeRequest;
  reserveTypeRequest = ReserveTypeRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  allowAutoChecksSubscription: Subscription;
  specifyReserveSubscription: Subscription;
  noNegativeReserveSubscription: Subscription;
  checkInsufficientReserveAutoCheckSubscription: Subscription;
  checkInsufficientReserveSubscription: Subscription;
  confrimDialogOffsubscriber: Subscription;
  confirmationDialoServiceSubscriber: Subscription;
  doNotAllowNegativeResSubscription: Subscription;
  allowCheckconfrimDialogOffsubscriber: Subscription;
  allowCheckconfrimDialogOnsubscriber: Subscription;
  claimTypeSubscription: Subscription;
  list: any;

  constructor(private helper: LobparametersetupService, private config: ConfigurationsetupService,
    private confirmationDialogService: DxcConfirmationDialogService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.reserveTypeRequest.url = url;

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.medicalReserveTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;
  }

  ngOnInit() {
    this.reserveTypeRequest.params = new HttpParams()
      .set('LOB', this.lobCodeValue)
      .set('SkipLobCheck', "true")

    this.medicalReserveTypeRequest.params = new HttpParams()
      .set('LOB', this.lobCodeValue)
      .set('sPayCol', 'payment')
      .set('FormName', 'lobparameters')
      .set('sFieldName', 'lstMedicalReserveTypes_multicode')

    if (this.parentFormGroup.get('checkInsufficientReserve').value !== undefined &&
      this.parentFormGroup.get('checkInsufficientReserve').value) {
      this.parentFormGroup.get('checkInsufficientReserveAutoCheck').enable();
      this.parentFormGroup.get('noNegativeReserve').enable();
      if ( this.parentFormGroup.get('noNegativeReserve').value > 0) {
        this.parentFormGroup.get('enableDiaryForReserve').enable();
        if(this.parentFormGroup.get('checkInsufficientReserveAutoCheck').value)
        {
        this.parentFormGroup.get('enableDiaryForAutoChecks').enable();
        }
      }
      else {
        this.parentFormGroup.get('enableDiaryForReserve').disable();
        this.parentFormGroup.get('enableDiaryForReserve').setValue(false);
        this.parentFormGroup.get('enableDiaryForAutoChecks').disable();
        this.parentFormGroup.get('enableDiaryForAutoChecks').setValue(false);
      }
    }
    else {
      this.parentFormGroup.get('checkInsufficientReserveAutoCheck').disable();
      this.parentFormGroup.get('noNegativeReserve').disable();
      this.parentFormGroup.get('checkInsufficientReserveAutoCheck').setValue(false);
      this.parentFormGroup.get('noNegativeReserve').setValue(false);
      this.parentFormGroup.get('enableDiaryForReserve').disable();
      this.parentFormGroup.get('enableDiaryForReserve').setValue(false);
      this.parentFormGroup.get('enableDiaryForAutoChecks').disable();
      this.parentFormGroup.get('enableDiaryForAutoChecks').setValue(false);
    }

    this.noNegativeReserveSubscription = this.parentFormGroup.get('noNegativeReserve').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('enableDiaryForReserve').enable();
        if(this.parentFormGroup.get('checkInsufficientReserveAutoCheck').value)
        {
        this.parentFormGroup.get('enableDiaryForAutoChecks').enable();
        }
        else
        {
          this.parentFormGroup.get('enableDiaryForAutoChecks').disable();
          this.parentFormGroup.get('enableDiaryForAutoChecks').setValue(false);
        }
        this.lbl_noNegativeReserve.infoShow();
      }
      else {
        this.parentFormGroup.get('enableDiaryForReserve').disable();
        this.parentFormGroup.get('enableDiaryForReserve').setValue(false);
        this.parentFormGroup.get('enableDiaryForAutoChecks').disable();
        this.parentFormGroup.get('enableDiaryForAutoChecks').setValue(false);
        this.lbl_noNegativeReserve.infoHide();
      }
    });

    this.checkInsufficientReserveAutoCheckSubscription = this.parentFormGroup.get('checkInsufficientReserveAutoCheck').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        if(this.parentFormGroup.get('noNegativeReserve').value)
        {
        this.parentFormGroup.get('enableDiaryForAutoChecks').enable();
        }
        else
        {
          this.parentFormGroup.get('enableDiaryForAutoChecks').disable();
          this.parentFormGroup.get('enableDiaryForAutoChecks').setValue(false);
        }
        this.lbl_checkInsufficientReserveAutoCheck.infoShow();
      }
      else {
        this.parentFormGroup.get('enableDiaryForAutoChecks').disable();
        this.parentFormGroup.get('enableDiaryForAutoChecks').setValue(false);
        this.lbl_checkInsufficientReserveAutoCheck.infoHide();
      }
    });

    if (this.parentFormGroup.get('useReserveAnalytics').value > 0) {
      this.ismedicalReserveTypesVisible = true;
    }
    else {
      this.ismedicalReserveTypesVisible = false;
    }

    if (this.parentFormGroup.get('reservesByClaimType').value > 0) {
      this.isClaimTypeVisible = true;
    }
    else {
      this.isClaimTypeVisible = false;
    }

    this.checkInsufficientReserveSubscription = this.parentFormGroup.get('checkInsufficientReserve').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('checkInsufficientReserveAutoCheck').enable();
        this.parentFormGroup.get('noNegativeReserve').enable();
        this.lbl_checkInsufficientReserve.infoShow();
      }
      else {
        this.parentFormGroup.get('checkInsufficientReserveAutoCheck').disable();
        this.parentFormGroup.get('noNegativeReserve').disable();
        this.parentFormGroup.get('checkInsufficientReserveAutoCheck').setValue(false);
        this.parentFormGroup.get('noNegativeReserve').setValue(false);
        this.lbl_checkInsufficientReserve.infoHide();
      }
    });

    this.subscribeAllowChecks();
    this.subscribeReservesByClaimType();
  }

  getReserveTypes(val)
  {
    let claimType = this.parentFormGroup.get('claimType').value; 
    let specifyResByClaimType =  this.parentFormGroup.get('reservesByClaimType').value;
    let lobCode = Number(this.lobCodeValue);
    this.claimTypeSubscription = this.helper.getReserveTypes(lobCode,val,specifyResByClaimType).subscribe((response) => {
        if(response)
        {
          this.parentFormGroup.get('reserveTypeCodeList').setValue(response);
        }
      });
  }

  ngOnDestroy() {
    this.unsubscribe(this.specifyReserveSubscription);
    this.unsubscribe(this.allowAutoChecksSubscription);
    this.unsubscribe(this.checkInsufficientReserveAutoCheckSubscription);
    this.unsubscribe(this.checkInsufficientReserveSubscription);
    this.unsubscribe(this.noNegativeReserveSubscription);
    this.unsubscribe(this.claimTypeSubscription);
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.claimTypeList = this.helper.lstClaimType;
    }
  }

  private unsubscribe(subscriber: Subscription) {
    if (subscriber != null) {
      subscriber.unsubscribe();
    }
  }

  private subscribeAllowChecks()
  {
    this.allowAutoChecksSubscription = this.parentFormGroup.get('allocateAutoChecks')
      .valueChanges
      .pipe(startWith(null), pairwise())
      .subscribe(([prev, next]: [any, any]) => {
        if (!prev && next === true) {
          const options = {
            title: this.resources.lblallocatefundsauto.description,
            message: this.resources.lblallocatefundsautoMessage.description,
            cancelText: this.config.configservice.Resources.cancelButtonText?.description,
            confirmText: this.config.configservice.Resources.okayButtonText?.description,
            dialogwidth: '60vw'
          };
          this.confirmationDialogService.confirm(options);
          this.allowCheckconfrimDialogOnsubscriber = this.confirmationDialogService.confirmed().subscribe(confirmed => {
            this.unsubscribe(this.allowCheckconfrimDialogOnsubscriber);
            this.unsubscribe(this.allowCheckconfrimDialogOffsubscriber);
            if (!confirmed) {
              this.unsubscribe(this.allowAutoChecksSubscription);
              this.parentFormGroup.get('allocateAutoChecks').setValue(false);
              this.subscribeAllowChecks();
            }
          });
        }
        else {
        const options = {
            title: this.resources.lblallocatefundsauto.description,
            message: this.resources.lblallocatefundsautoMessage.description,
            cancelText: this.config.configservice.Resources.cancelButtonText?.description,
            confirmText: this.config.configservice.Resources.okayButtonText?.description,
            dialogwidth: '60vw'
          };
          this.confirmationDialogService.confirm(options);
          this.allowCheckconfrimDialogOffsubscriber = this.confirmationDialogService.confirmed().subscribe(confirmed => {
            this.unsubscribe(this.allowCheckconfrimDialogOnsubscriber);
            this.unsubscribe(this.allowCheckconfrimDialogOffsubscriber);
            if (!confirmed) {
              this.unsubscribe(this.allowAutoChecksSubscription);
              this.parentFormGroup.get('allocateAutoChecks').setValue(true);
              this.subscribeAllowChecks();
            }
          });
        }
      });
  }

  private subscribeReservesByClaimType()
  {
    this.specifyReserveSubscription = this.parentFormGroup.get('reservesByClaimType')
    .valueChanges
    .pipe(startWith(null), pairwise())
    .subscribe(([prev, next]: [any, any]) => {
      if (!prev && next === true) {
        const options = {
          title: this.resources.lblSpecifyResClaimType.description,
          message: this.resources.msgConfirmSpecifyResByClmTypeOn.description,
          cancelText: this.config.configservice.Resources.cancelButtonText?.description,
          confirmText: this.config.configservice.Resources.okayButtonText?.description,
          dialogwidth: '60vw'
        };
        this.confirmationDialogService.confirm(options);
        this.confirmationDialoServiceSubscriber = this.confirmationDialogService.confirmed().subscribe(confirmed => {
          this.unsubscribe(this.confirmationDialoServiceSubscriber);
          this.unsubscribe(this.confrimDialogOffsubscriber);
          if (!confirmed) {
            this.unsubscribe(this.specifyReserveSubscription);
            this.parentFormGroup.get('reservesByClaimType').setValue(false);
            this.subscribeReservesByClaimType();
          }
          else {
            this.isClaimTypeVisible = true;
          }
        });
      }
      else {
        const options = {
          title: this.resources.lblSpecifyResClaimType.description,
          message: this.resources.msgConfirmSpecifyResByClmTypeOff.description,
          cancelText: this.config.configservice.Resources.cancelButtonText?.description,
          confirmText: this.config.configservice.Resources.okayButtonText?.description,
          dialogwidth: '60vw'
        };
        this.confirmationDialogService.confirm(options);
        this.confrimDialogOffsubscriber = this.confirmationDialogService.confirmed().subscribe(confirmed => {
          this.unsubscribe(this.confirmationDialoServiceSubscriber);
          this.unsubscribe(this.confrimDialogOffsubscriber);
          if (!confirmed) {
            this.unsubscribe(this.specifyReserveSubscription);
            this.parentFormGroup.get('reservesByClaimType').setValue(true);
            this.isClaimTypeVisible = true;
            this.subscribeReservesByClaimType();
          }
          else {
            this.isClaimTypeVisible = false;
          }
        });
      }
    });
  }
}
