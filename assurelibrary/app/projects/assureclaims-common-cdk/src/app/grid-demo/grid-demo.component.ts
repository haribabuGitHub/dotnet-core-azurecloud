
import { Component, OnInit } from '@angular/core';
import { EventType } from '../../../../assureclaims-common/src/lib/models/grid/grid.model';
import { baseResourcePath, baseGridStatePath, baseCodesPath } from '../../../../assureclaims-common/src/lib/service-resource.constant';
import { LookupType } from '../../../../assureclaims-common/src/lib/models/lookup/lookup.model';
import { Mode, GridMode, ELookupType } from '../../../../assureclaims-common/src/lib/models/lookup/lookup';
import { IRequest, EMethod } from '../../../../assureclaims-common/src/lib/models/startup/configuration.model';
import { HttpParams } from '@angular/common/http';
import { TreeNode } from '../../../../assureclaims-common/src/lib/components/tree/tree.interface';

const TreeSourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

const CodeGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
    .set('gridId', 'codelookuptext1')
    .set('start', '0')
};

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};


@Component({
  selector: 'assureclaims-common-grid-demo',
  templateUrl: './grid-demo.component.html',
  styleUrls: ['./grid-demo.component.css']
})
export class GridDemoComponent implements OnInit {
  allowMultipleSelection = true;
  orgResult = { id: 0, shortCode: '', desc: '' };
  treeSourceRequest = TreeSourceRequest;
  canvasDocumentModelRequest = CodeGridRequest;
  resourceRequest = ResourceRequest;
  orghResource: IRequest;
  lookupTypeValues = ELookupType;
  gridCodeStateRequest = GridStateRequest;
  gridOrghStateRequest = GridStateRequest;
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;

  constructor() {
    let url = '';

    url = '';
    url = baseResourcePath.replace('{pageid}', '9112');
    this.resourceRequest.url = 'http://localhost/ClaimsAPI/' + url;

    url = '';
    url = baseCodesPath.replace('{codetable}', 'CLAIM_TYPE');
    this.canvasDocumentModelRequest.url = 'http://localhost/ClaimsAPI/' + url;


    url = '';
    url = baseGridStatePath.replace('{gridid}', 'codelookuptextnew');
    this.gridCodeStateRequest.url = 'http://localhost/ClaimsAPI/' + url;
  }

  ngOnInit() {
  }

  gridEventResponse = (ev) => {
    switch (ev.eventtype) {
      case EventType.CLICK:
        // // this.setResult(ev.data);
        // this.result = ev.data;
        // this.lookupEvent.emit(Action.ADD);
        // this.isPanelOpen = !this.isPanelOpen;
        break;

      default:
        break;
    }
  }
}
