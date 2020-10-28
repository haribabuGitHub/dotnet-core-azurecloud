import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { pairwise, startWith } from 'rxjs/operators';
import { Subscription } from 'rxjs';
import { LobparametersetupService } from './../helper.service';
import { ConfirmationDialogService, ConfigurationsetupService } from 'dxc-claims-lib';
import { IRequest, EMethod, baseCodesPath, ELookupType, Mode, GridMode } from 'dxc-claims-lib';


const AutoAdjustTransTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const MedicalReserveTypeRequest: IRequest = {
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
  selector: 'app-reserve-options-section',
  templateUrl: './reserve-options-section.component.html',
  styleUrls: ['./reserve-options-section.component.scss']
})
export class ReserveOptionsSectionComponent implements OnInit {
  isAutomaticVisible = false;
  ismedicalReserveTypesVisible = false;
  isClaimTypeVisible = false;
  autoAdjustReserveOptionsList: any;
  claimTypeList: any;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() lobCode : string;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  autoAdjustTransTypeRequest = AutoAdjustTransTypeRequest;
  medicalReserveTypeRequest = MedicalReserveTypeRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  allowAutoChecksSubscription: Subscription;
  specifyReserveSubscription: Subscription;


  constructor(private helper: LobparametersetupService, private config: ConfigurationsetupService,
    private confirmationDialogService: ConfirmationDialogService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.autoAdjustTransTypeRequest.url = url;

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    url = url + "?FieldName=lstMedicalReserveTypes_multicode";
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
    if ((this.parentFormGroup.get('autoAdjustReserves').value !== undefined &&
      this.parentFormGroup.get('autoAdjustReserves').value) || (this.parentFormGroup.get('autoAdjustPerReserve').value !== undefined &&
        this.parentFormGroup.get('autoAdjustPerReserve').value)) {
      this.isAutomaticVisible = true;
      this.parentFormGroup.get('checkInsufficientReserve').disable();
      this.parentFormGroup.get('checkInsufficientReserve').setValue(false);
    }
    else {
      this.isAutomaticVisible = false;
      this.parentFormGroup.get('checkInsufficientReserve').enable();
    }

    if (this.parentFormGroup.get('checkInsufficientReserve').value !== undefined &&
      this.parentFormGroup.get('checkInsufficientReserve').value) {
      this.parentFormGroup.get('checkInsufficientReserveAutoCheck').enable();
      this.parentFormGroup.get('noNegativeReserve').enable();
      if(this.parentFormGroup.get('checkInsufficientReserveAutoCheck').value > 0 && this.parentFormGroup.get('noNegativeReserve').value > 0)
      {
        this.parentFormGroup.get('enableDiaryForReserve').enable();
      }
      else
      {
        this.parentFormGroup.get('enableDiaryForReserve').disable();
        this.parentFormGroup.get('enableDiaryForReserve').setValue(false);
      }
    }
    else {
      this.parentFormGroup.get('checkInsufficientReserveAutoCheck').disable();
      this.parentFormGroup.get('noNegativeReserve').disable();
      this.parentFormGroup.get('checkInsufficientReserveAutoCheck').setValue(false);
      this.parentFormGroup.get('noNegativeReserve').setValue(false);
    }

    this.parentFormGroup.get('autoAdjustReserves').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isAutomaticVisible = true;
        this.parentFormGroup.get('autoAdjustPerReserve').setValue(false);
        this.parentFormGroup.get('checkInsufficientReserve').disable();
        this.parentFormGroup.get('checkInsufficientReserve').setValue(false);
      }
      else {
        if(this.parentFormGroup.get('autoAdjustPerReserve').value)
        {
        this.isAutomaticVisible = true;
        }
        else
        {
          this.isAutomaticVisible = false;
        }
        this.parentFormGroup.get('checkInsufficientReserve').enable();
      }
    });

    this.parentFormGroup.get('noNegativeReserve').valueChanges.subscribe((val) => {
      if (val !== undefined && val && this.parentFormGroup.get('checkInsufficientReserveAutoCheck').value > 0) {
       this.parentFormGroup.get('enableDiaryForReserve').enable();
      }
      else {
        this.parentFormGroup.get('enableDiaryForReserve').disable();
        this.parentFormGroup.get('enableDiaryForReserve').setValue(false);
      }
    });

    this.parentFormGroup.get('checkInsufficientReserveAutoCheck').valueChanges.subscribe((val) => {
      if (val !== undefined && val && this.parentFormGroup.get('noNegativeReserve').value > 0) {
       this.parentFormGroup.get('enableDiaryForReserve').enable();
      }
      else {
        this.parentFormGroup.get('enableDiaryForReserve').disable();
        this.parentFormGroup.get('enableDiaryForReserve').setValue(false);
      }
    });

    this.parentFormGroup.get('autoAdjustPerReserve').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isAutomaticVisible = true;
        this.parentFormGroup.get('autoAdjustReserves').setValue(false);
        this.parentFormGroup.get('checkInsufficientReserve').disable();
        this.parentFormGroup.get('checkInsufficientReserve').setValue(false);
      }
      else {
        if(this.parentFormGroup.get('autoAdjustReserves').value)
        {
        this.isAutomaticVisible = true;
        }
        else{
          this.isAutomaticVisible = false;
        }
        this.parentFormGroup.get('checkInsufficientReserve').enable();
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

    if (this.parentFormGroup.get('autoAdjustReserveOptions').value > 0) {
      this.parentFormGroup.get('autoAdjustReservePercent').enable();
    }
    else {
      this.parentFormGroup.get('autoAdjustReservePercent').disable();
    }


    this.parentFormGroup.get('checkInsufficientReserve').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('checkInsufficientReserveAutoCheck').enable();
        this.parentFormGroup.get('noNegativeReserve').enable();
      }
      else {
        this.parentFormGroup.get('checkInsufficientReserveAutoCheck').disable();
        this.parentFormGroup.get('noNegativeReserve').disable();
        this.parentFormGroup.get('checkInsufficientReserveAutoCheck').setValue(false);
        this.parentFormGroup.get('noNegativeReserve').setValue(false);
      }
    });

    this.parentFormGroup.get('autoAdjustReserveOptions').valueChanges.subscribe((val) => {
      if (val !== undefined && val == 1) {
       this.parentFormGroup.get('autoAdjustReservePercent').enable();
      }
      else {
        this.parentFormGroup.get('autoAdjustReservePercent').disable();
      }
    });

    this.allowAutoChecksSubscription = this.parentFormGroup.get('allocateAutoChecks')
      .valueChanges
      .pipe(startWith(null), pairwise())
      .subscribe(([prev, next]: [any, any]) => {
        if (!prev && next === true) {
          const options = {
            title: this.resources.lblallocatefundsauto.description,
            message: this.resources.lblallocatefundsautoMessage.description,
            cancelText: this.config.configservice.Resource.cancelButtonText,
            confirmText: this.config.configservice.Resource.okayButtonText
          };
          this.confirmationDialogService.confirm(options);
          this.confirmationDialogService.confirmed().subscribe(confirmed => {
            if (!confirmed) {
              this.parentFormGroup.get('allocateAutoChecks').setValue(false);
            }
          });
        }
      });

    this.specifyReserveSubscription = this.parentFormGroup.get('reservesByClaimType')
      .valueChanges
      .pipe(startWith(null), pairwise())
      .subscribe(([prev, next]: [any, any]) => {
        if (!prev && next === true) {
          const options = {
            title: this.resources.lblSpecifyResClaimType.description,
            message: this.resources.msgConfirmSpecifyResByClmTypeOn.description,
            cancelText: this.config.configservice.Resource.cancelButtonText,
            confirmText: this.config.configservice.Resource.okayButtonText
          };
          this.confirmationDialogService.confirm(options);
          this.confirmationDialogService.confirmed().subscribe(confirmed => {
            if (!confirmed) {
              this.parentFormGroup.get('reservesByClaimType').setValue(false);
              this.isClaimTypeVisible = false;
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
              cancelText: this.config.configservice.Resource.cancelButtonText,
              confirmText: this.config.configservice.Resource.okayButtonText
            };
            this.confirmationDialogService.confirm(options);
            this.confirmationDialogService.confirmed().subscribe(confirmed => {
              if (!confirmed) {
                this.parentFormGroup.get('reservesByClaimType').setValue(true);
                this.isClaimTypeVisible = true;
              }
              else {
                this.parentFormGroup.get('reservesByClaimType').setValue(false);
                this.isClaimTypeVisible = false;
              }
            });
          }
      });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.autoAdjustReserveOptionsList = this.helper.autoAdjustReserveOptionsList;
      this.claimTypeList = this.helper.lstClaimType;
    }
  }
}
