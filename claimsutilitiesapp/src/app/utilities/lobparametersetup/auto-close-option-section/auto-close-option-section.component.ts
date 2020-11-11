import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LobparametersetupService } from './../helper.service';
import {
  baseCodesPath, IRequest,
  EMethod, ELookupType, Mode, GridMode
} from 'dxc-claims-lib';
import { HttpParams } from '@angular/common/http';

const AutoCloseTransTypeRequest: IRequest = {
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
  selector: 'app-auto-close-option-section',
  templateUrl: './auto-close-option-section.component.html',
  styleUrls: ['./auto-close-option-section.component.scss']
})
export class AutoCloseOptionSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() lobCodeValue: string;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  autoCloseTransTypeRequest = AutoCloseTransTypeRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;


  constructor(private helper: LobparametersetupService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'TRANS_TYPES'));
    this.autoCloseTransTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;

  }

  ngOnInit() {
    this.autoCloseTransTypeRequest.params = new HttpParams()
    .set('LOB', this.lobCodeValue)
    .set('sPayCol', 'payment')
    .set('FormName', 'lobparameters')
    .set('sFieldName', 'lstAutoClose_multicode')
    .set('sessionLOB', '0')
  }

}
