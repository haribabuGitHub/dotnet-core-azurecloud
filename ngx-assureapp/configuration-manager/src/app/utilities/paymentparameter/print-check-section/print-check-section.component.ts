import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { PaymentParameterService } from '../helper.service';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode,
  baseCodesPath, baseResourcePath, baseGridStatePath } from '@dxc-technology/halstack-angular';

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
  selector: 'app-print-check-section',
  templateUrl: './print-check-section.component.html',
  styleUrls: ['./print-check-section.component.scss']
})
export class PrintCheckSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  gridCodeStateRequest = GridStateRequest;
  defaultDistributionTypeRequest = CodeGridRequest;
  dupCriteriaList: List<any>;
  orgLevelList: List<any>;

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

    if (name.toLowerCase() === 'maxautochecksbatch') {
      if (value == '' || value < 1) {
        this.parentFormGroup.get('maxAutoChecksBatch').setValue(1);
      }
      else if (value > 99999) {
        this.parentFormGroup.get('maxAutoChecksBatch').setValue(99999);
      }
      else {
        this.parentFormGroup.get('maxAutoChecksBatch').setValue(value);
      }
    }
  }

  onChange = () => { };

}

