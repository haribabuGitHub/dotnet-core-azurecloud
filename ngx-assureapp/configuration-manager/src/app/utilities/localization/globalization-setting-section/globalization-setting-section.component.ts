import { HttpParams } from '@angular/common/http';
import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath, MessageService, Button } from '@dxc-technology/halstack-angular';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { LocalizationService } from './../helper.service';
import { List} from 'immutable'; 

const lookupRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-globalization-setting-section',
  templateUrl: './globalization-setting-section.component.html',
  styleUrls: ['./globalization-setting-section.component.scss']
})
export class GlobalizationSettingSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;
  useMultipleCurrencySubscription: Subject<boolean> = new Subject();
  @ViewChild('lbl_useMultiCurrency', {static: true}) lbl_useMultiCurrency: DxcLabelComponent;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  baseCurrencyRequest = lookupRequest;
  gridStateRequest = GridStateRequest;
  resourceRequest = ResourceRequest;
  resourceInstance: any;
  toolbarList: List<Button>;

  constructor(private helper: LocalizationService,private messageService: MessageService,) {
    let url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CURRENCY_TYPE'));
    this.baseCurrencyRequest.url = url;

    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;

    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '258'));
    this.resourceRequest.url = url;
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 4;
    this.parentFormGroup.get('selectedLanguage').disable();
    if (this.parentFormGroup.get('useMultipleCurrency').value > 0) {
      this.parentFormGroup.get('baseCurrency').enable();
    }
    else {
      this.parentFormGroup.get('baseCurrency').disable();
    }
    this.toolbarList = List<Button>([{ rel: 'SAVE', title: this.resources.ttSave.description, iconName: 'save', order: 1 }]);
    this.parentFormGroup.get('useMultipleCurrency').valueChanges
    .pipe(takeUntil(this.useMultipleCurrencySubscription))
    .subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('baseCurrency').enable();
        this.lbl_useMultiCurrency.infoShow();
      }
      else {
        this.parentFormGroup.get('baseCurrency').disable();
        this.lbl_useMultiCurrency.infoHide();
      }
    });
  }

  saveGlobalization() {
    if (this.helper.claimsForm.dirty) {
      const localizationInstance = this.helper.claimsForm.getRawValue();
      this.helper.saveLocalaizationSetting(localizationInstance).subscribe((response) => {
        if(response !== undefined && response !== null &&
          response.errors !== undefined && (response.errors === null ||
            response.errors.length === 0)){
              this.helper.claimsForm.markAsPristine();
              this.helper.claimsForm.markAsUntouched();
              this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
        }
      });
    }
  }

  ngOnDestroy() {
    this.useMultipleCurrencySubscription.next(true);
    this.useMultipleCurrencySubscription.complete();
  }
}
