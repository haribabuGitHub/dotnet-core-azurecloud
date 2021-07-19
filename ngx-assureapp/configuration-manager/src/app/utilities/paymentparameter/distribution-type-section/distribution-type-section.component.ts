import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

import { PaymentParameterService } from '../helper.service';
import {
  baseCodesPath, baseResourcePath, baseGridStatePath,
  IRequest, EMethod, ELookupType, Mode, GridMode
} from '@dxc-technology/halstack-angular';

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const CodeGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};


@Component({
  selector: 'app-distribution-type-section',
  templateUrl: './distribution-type-section.component.html',
  styleUrls: ['./distribution-type-section.component.scss']
})
export class DistributionTypeSectionComponent {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  gridCodeStateRequest = GridStateRequest;
  defaultDistributionTypeRequest = CodeGridRequest;

  constructor(private helper: PaymentParameterService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'DISTRIBUTION_TYPE'));
    this.defaultDistributionTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(baseResourcePath.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(baseGridStatePath.replace('{gridid}', 'codelookuptextnew'));
    this.gridCodeStateRequest.url = url;
  }
}
