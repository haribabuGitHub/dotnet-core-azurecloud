import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { HttpParams } from '@angular/common/http';

import { IRequest, EMethod, ELookupType } from 'dxc-claims-lib';
import { PaymentParameterService } from '../helper.service';

@Component({
  selector: 'app-bill-review-section',
  templateUrl: './bill-review-section.component.html',
  styleUrls: ['./bill-review-section.component.scss']
})
export class BillReviewSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  orgBillReviewFeeList:List<any>;
  treeSourceRequest: IRequest = {
    url: '',
    methodtype: EMethod.GET
  };
  orghResource: IRequest = {
    url: '',
    methodtype: EMethod.GET
  };
  gridOrghStateRequest: IRequest = {
    url: '',
    methodtype: EMethod.GET
  };
  lookupType = ELookupType;
  topNode = [{
    name: 'Organization Hierarchy',
    text: 'Organization Hierarchy',
    lastname: '3102016_PT21',
    ischild: '1',
    child_name: 'company',
    code: 'C',
    id: -20000,
    level: '1',
    children: [],
    icon: 'material-icons orghtree-icon icontree',
    state: { opened: true, disabled: true }
  }];

  constructor(private helper: PaymentParameterService) { 
    let url = '';
    url = '';
    this.treeSourceRequest.url = this.helper.getUtilityPath('organisationhierarchy');

    let params = new HttpParams();
    params = params.append('format', 'ux');
    params = params.append('defaultlevel', 'C');
    params = params.append('allowedlevel', 'C');
    params = params.append('isfromlookup', 'true');
    this.treeSourceRequest.params = new HttpParams();
    this.treeSourceRequest.params = params;


    url = '';
    this.gridOrghStateRequest.url = this.helper.getUtilityPath('grids/orghierarchyGridNew/state');

    url = '';
    this.orghResource.url = this.helper.getUtilityPath('pages/1018/resources?format=all');
  }

  ngOnInit() {  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.orgBillReviewFeeList = this.helper.orgBillReviewFeeOptions;
      let OrgHierarchy = [1005, 1006, 1007, 1008, 1009, 1010, 1011, 1012];
      if(OrgHierarchy.indexOf(this.parentFormGroup.controls["orgBillRevFee"].value) < 0){
        this.parentFormGroup.controls["orgBillRevFee"].setValue(1005);
      }
    }
  }

  onChange = () => { };

}
