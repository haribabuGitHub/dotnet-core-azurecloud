import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LobparametersetupService } from './../helper.service';
import { IRequest, EMethod, baseCodesPath, ELookupType, Mode, GridMode } from 'dxc-claims-lib';


const AutoAdjustTransTypeRequest: IRequest = {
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
  selector: 'app-auto-adjust-options-section',
  templateUrl: './auto-adjust-options-section.component.html',
  styleUrls: ['./auto-adjust-options-section.component.scss']
})
export class AutoAdjustOptionsSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() lobCode: string;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  autoAdjustTransTypeRequest = AutoAdjustTransTypeRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;

  constructor(private helper: LobparametersetupService) {

  }

  ngOnInit() {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    url = url + '?lob=' + this.lobCode + '&paycol=payment';
    this.autoAdjustTransTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;



    if (this.parentFormGroup.get('autoAdjustPerReserve').value > 0) {
      this.parentFormGroup.get('autoAdjustTransTypeCodeList').enable();
    }
    else {
      this.parentFormGroup.get('autoAdjustTransTypeCodeList').disable();
    }
  }

}
