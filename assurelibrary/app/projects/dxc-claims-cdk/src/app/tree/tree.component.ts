import { FormGroup, FormBuilder } from '@angular/forms';
import { HttpcallService } from './../../../../dxc-claims-lib/src/lib/services/httpconfiguration/httpcall.service';
import { ServiceRequest } from './../../../../dxc-claims-lib/src/lib/service-resource.constant';
import { ELookupType } from './../../../../dxc-claims-lib/src/lib/models/lookup/lookup';
import { HttpParams } from '@angular/common/http';
import { IRequest, EMethod } from './../../../../dxc-claims-lib/src/lib/models/startup/configuration.model';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'dxc-claims-tree',
  templateUrl: './tree.component.html',
  styleUrls: ['./tree.component.scss']
})
export class TreeComponent1 implements OnInit {
  public claimsForm: FormGroup;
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
  constructor(private fb: FormBuilder, private service: HttpcallService) {
    let url = '';
    url = '';
    this.treeSourceRequest.url = '/organisationhierarchy';

    let params = new HttpParams();
    params = params.append('format', 'ux');
    params = params.append('defaultlevel', 'C');
    params = params.append('allowedlevel', 'C');
    params = params.append('isfromlookup', 'true');
    this.treeSourceRequest.params = new HttpParams();
    this.treeSourceRequest.params = params;


    url = '';
    this.gridOrghStateRequest.url = '/grids/orghierarchyGridNew/state';

    url = '';
    this.orghResource.url = '/pages/1018/resources?format=all';

  }

  ngOnInit() {
    this.claimsForm = this.fb.group({ autoFillDpteid: { id: 0, shortCode: '' } })
  }

}
