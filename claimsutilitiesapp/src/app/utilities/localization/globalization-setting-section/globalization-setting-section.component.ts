import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath } from 'dxc-claims-lib';
import { LocalizationService } from './../helper.service';

const lookupRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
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

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  baseCurrencyRequest = lookupRequest;
  gridStateRequest = GridStateRequest;
  resourceRequest = ResourceRequest;
  resourceInstance: any;

  constructor(private helper: LocalizationService) {
    let url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'basecurrencytype_codelookup'));
    this.baseCurrencyRequest.url = url;

    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;

    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '258'));
    this.resourceRequest.url = url;
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 4;
  }

  saveGlobalization() {
    if (this.helper.claimsForm.dirty) {
      const localizationInstance = this.helper.claimsForm.getRawValue();
      this.helper.saveLocalaizationSetting(localizationInstance);
    }
  }

}
