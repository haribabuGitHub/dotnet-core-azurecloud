import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { PaymentParameterService } from '../helper.service';
import { IRequest, EMethod, baseCodesPath, baseResourcePath, baseGridStatePath,
  ELookupType, Mode, GridMode } from '@dxc-technology/halstack-angular';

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
  selector: 'app-check-setup-section',
  templateUrl: './check-setup-section.component.html',
  styleUrls: ['./check-setup-section.component.scss']
})
export class CheckSetupSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  gridCodeStateRequest = GridStateRequest;
  defaultDistributionTypeRequest = CodeGridRequest;
  dupCriteriaList:List<any>;
  orgLevelList:List<any>;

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

  ngOnInit() { }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.dupCriteriaList = this.helper.duplicateCriteriaOptions;
      this.orgLevelList = this.helper.orgLevelOptions;
    }
  }

  onNumberChange = (name, value) => {
    if (value !== '') {
      value = parseInt(value);
    }
  }

  onChange = () => { };

}
