import { LookupType } from './../../../assureclaims-common/src/lib/models/lookup/lookup.model';
import { Mode, GridMode, ELookupType } from './../../../assureclaims-common/src/lib/models/lookup/lookup';
import { IRequest, EMethod } from './../../../assureclaims-common/src/lib/models/startup/configuration.model';
import { HttpParams } from '@angular/common/http';
import { TreeNode } from './../../../assureclaims-common/src/lib/components/tree/tree.interface';
import { AppService } from './app-service.service';
import { HttpcallService } from './../../../assureclaims-common/src/lib/services/httpconfiguration/httpcall.service';
import { Component, OnInit } from '@angular/core';
declare var $: any;

const TreeSourceRequest: IRequest = {
  url: 'http://localhost:62164/organisationhierarchy?format=tree&defaultlevel=F&allowedlevel=8&isfromlookup=true&effdatefilter=0',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent implements OnInit {
  title = 'assureclaims-common-cdk';
  treeSourceRequest = TreeSourceRequest;
  allowMultipleSelection = true;
  orgResult = {id: 0, shortCode: '', desc:''};

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  topNode: Array<TreeNode> = [{
    name: 'Organization Hierarchy',
    text: 'Organization Hierarchy',
    lastName: '3102016_PT21',
    ischild: '1',
    child_name: 'company',
    code: 'C',
    id: -20000,
    level: '1',
    children: [],
    icon: 'material-icons mdi mdi-file-tree icontree',
    state: { opened: true, disabled: true }
  }];

  constructor(private uxapicall: AppService) {
    let params = new HttpParams();
    params = params.append('format', 'tree');
    params = params.append('defaultlevel', 'DT');
    params = params.append('allowedlevel', '8');
    params = params.append('isfromlookup', 'true');
    params = params.append('effdatefilter', '0');

    // this.treeSourceRequest.params = params;
  }

  ngOnInit(): void {

  }



}
