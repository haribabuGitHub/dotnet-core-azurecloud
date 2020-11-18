import { Component, OnInit, Input, OnChanges, SimpleChanges,ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LobparametersetupService } from './../helper.service';
import { IRequest, EMethod, baseCodesPath, ELookupType, Mode, GridMode } from 'dxc-claims-lib';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';
import { Subscription } from 'rxjs';
import { HttpParams } from '@angular/common/http';

const AutoAdjustTransTypeRequest: IRequest = {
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
  selector: 'app-auto-adjust-options-section',
  templateUrl: './auto-adjust-options-section.component.html',
  styleUrls: ['./auto-adjust-options-section.component.scss']
})
export class AutoAdjustOptionsSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() lobCodeValue: string;
  @ViewChild('lbl_autoAdjustReserves', {static: true}) lbl_autoAdjustReserves: LabelComponent;
  @ViewChild('lbl_autoAdjustPerReserves', {static: true}) lbl_autoAdjustPerReserves: LabelComponent;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  autoAdjustTransTypeRequest = AutoAdjustTransTypeRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  autoAdjustReserveOptionsList: any;
  autoAdjustReserveSubscription: Subscription;
  autoAdjustPerReserveSubscription: Subscription;
  autoAdjustOptionListSubscription: Subscription;

  constructor(private helper: LobparametersetupService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.autoAdjustTransTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
    this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;
  }

  ngOnInit() {
    this.autoAdjustTransTypeRequest.params = new HttpParams()
      .set('LOB', this.lobCodeValue)
      .set('sPayCol', 'payment')
      .set('FormName', 'lobparameters')
      .set('sFieldName', 'lstAutoAdj_multicode')
      .set('sessionLOB', '0')

    if (this.parentFormGroup.get('autoAdjustPerReserve').value > 0) {
      this.parentFormGroup.get('autoAdjustTransTypeCodeList').enable();
    }
    else {
      this.parentFormGroup.get('autoAdjustTransTypeCodeList').disable();
    }

    if ((this.parentFormGroup.get('autoAdjustReserves').value !== undefined &&
      this.parentFormGroup.get('autoAdjustReserves').value) || (this.parentFormGroup.get('autoAdjustPerReserve').value !== undefined &&
        this.parentFormGroup.get('autoAdjustPerReserve').value)) {
      this.parentFormGroup.get('autoAdjustReserveOptions').enable();
      if(this.parentFormGroup.get('autoAdjustReserveOptions').value > 0)
      {
      this.parentFormGroup.get('autoAdjustReservePercent').enable();
      }
      else 
      {
      this.parentFormGroup.get('autoAdjustReservePercent').disable();
      }
      this.parentFormGroup.get('checkInsufficientReserve').disable();
      this.parentFormGroup.get('checkInsufficientReserve').setValue(false);
    }
    else {
      this.parentFormGroup.get('autoAdjustReserveOptions').disable();
      this.parentFormGroup.get('autoAdjustReservePercent').disable();
      this.parentFormGroup.get('checkInsufficientReserve').enable();
    }

    this.autoAdjustReserveSubscription = this.parentFormGroup.get('autoAdjustReserves').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('autoAdjustReserveOptions').enable();
        if(this.parentFormGroup.get('autoAdjustReserveOptions').value > 0)
        {
        this.parentFormGroup.get('autoAdjustReservePercent').enable();
        }
        this.parentFormGroup.get('autoAdjustPerReserve').setValue(false);
        this.parentFormGroup.get('checkInsufficientReserve').disable();
        this.parentFormGroup.get('checkInsufficientReserve').setValue(false);
        this.lbl_autoAdjustReserves.infoShow();
      }
      else {
        if(this.parentFormGroup.get('autoAdjustPerReserve').value)
        {
          this.parentFormGroup.get('autoAdjustReserveOptions').enable();
          if(this.parentFormGroup.get('autoAdjustReserveOptions').value > 0)
        this.parentFormGroup.get('autoAdjustReservePercent').enable();
        }
        else
        {
          this.parentFormGroup.get('autoAdjustReserveOptions').disable();
          this.parentFormGroup.get('autoAdjustReservePercent').disable();
        }
        this.parentFormGroup.get('checkInsufficientReserve').enable();
        this.lbl_autoAdjustReserves.infoHide();
      }
    });

   this.autoAdjustPerReserveSubscription = this.parentFormGroup.get('autoAdjustPerReserve').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('autoAdjustReserveOptions').enable();
        if(this.parentFormGroup.get('autoAdjustReserveOptions').value > 0)
        this.parentFormGroup.get('autoAdjustReservePercent').enable();
        this.parentFormGroup.get('autoAdjustReserves').setValue(false);
        this.parentFormGroup.get('checkInsufficientReserve').disable();
        this.parentFormGroup.get('checkInsufficientReserve').setValue(false);
      this.parentFormGroup.get('autoAdjustTransTypeCodeList').enable();
      this.lbl_autoAdjustPerReserves.infoShow();
      }
      else {
        this.parentFormGroup.get('autoAdjustTransTypeCodeList').disable();
        if(this.parentFormGroup.get('autoAdjustReserves').value)
        {
          this.parentFormGroup.get('autoAdjustReserveOptions').enable();
          if(this.parentFormGroup.get('autoAdjustReserveOptions').value > 0)
          this.parentFormGroup.get('autoAdjustReservePercent').enable();
        }
        else{
          this.parentFormGroup.get('autoAdjustReserveOptions').disable();
          this.parentFormGroup.get('autoAdjustReservePercent').disable();
        }
        this.parentFormGroup.get('checkInsufficientReserve').enable();
        this.lbl_autoAdjustPerReserves.infoHide();
      }
    });

    if (this.parentFormGroup.get('autoAdjustReserveOptions').value > 0) {
      this.parentFormGroup.get('autoAdjustReservePercent').enable();
    }
    else {
      this.parentFormGroup.get('autoAdjustReservePercent').disable();
    }


  }

  OnPercentDropdownChange()
  {
    this.autoAdjustOptionListSubscription = this.parentFormGroup.get('autoAdjustReserveOptions').valueChanges.subscribe((val) => {
      if (val !== undefined && val == 1) {
       this.parentFormGroup.get('autoAdjustReservePercent').enable();
      }
      else {
        this.parentFormGroup.get('autoAdjustReservePercent').disable();
      }
    });
  }
  
  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.autoAdjustReserveOptionsList = this.helper.autoAdjustReserveOptionsList;
    }
  }

  ngOnDestroy(){
    this.autoAdjustPerReserveSubscription.unsubscribe();
    this.autoAdjustReserveSubscription.unsubscribe();
    this.autoAdjustOptionListSubscription.unsubscribe();
  }

}
