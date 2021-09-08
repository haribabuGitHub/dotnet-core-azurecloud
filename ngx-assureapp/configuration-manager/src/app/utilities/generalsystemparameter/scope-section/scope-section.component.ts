import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath } from '@dxc-technology/halstack-angular';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, ViewChild, OnDestroy } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { GeneralsystemparameterService } from '../helper.service';
import { List } from 'immutable';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

const EventTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};

const EventStatusRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};
const PolicyLobRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};
const ClaimTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};
const ClaimStatusRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};


const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const gridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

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
  selector: 'app-scope-section',
  templateUrl: './scope-section.component.html',
  styleUrls: ['./scope-section.component.scss']
})
export class ScopeSectionComponent implements OnInit, OnDestroy {
  @ViewChild('lbl_useScope', {static: true}) useScope: DxcLabelComponent;
  @ViewChild('lbl_createClaim', {static: true}) createClaim: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  allowMultipleSelection = true;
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

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  eventTypeCodeRequest = EventTypeRequest;
  eventStatusCodeRequest = EventStatusRequest;
  policyLobCodeRequest = PolicyLobRequest;
  claimTypeCodeRequest = ClaimTypeRequest;

  claimStatusCodeRequest = ClaimStatusRequest;

  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  claimLobListOption: any;
  treeSourceRequest = TreeSourceRequest;
  canvasDocumentModelRequest = CodeGridRequest;

  orghresourceRequest = ResourceRequest;
  orghResource: IRequest;
  gridCodeStateRequest = GridStateRequest;
  gridOrghStateRequest = GridStateRequest;
  autoPopulateClaimDateRptOption: List<any>;
  assignAdjusterOption: any;
  orghLevel;
  getCreateClaim: Subject<boolean> = new Subject();
  getUseScope: Subject<boolean> = new Subject();
  constructor(private helper: GeneralsystemparameterService) {

    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'EVENT_TYPE'));
    this.eventTypeCodeRequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'EVENT_STATUS'));
    this.eventStatusCodeRequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'POLICY_CLAIM_LOB'));
    this.policyLobCodeRequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CLAIM_TYPE'));
    this.claimTypeCodeRequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CLAIM_STATUS'));
    this.claimStatusCodeRequest.url = url;


    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;


    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL);
    this.orghresourceRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(
      this.helper.CodeGridRequestURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridCodeStateRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'orghierarchyGridNew'));
    this.gridOrghStateRequest.url = url;

    this.orghResource = this.orghresourceRequest;
    this.orghResource.url = this.orghResource.url.replace('{pageid}', '1018');

    url = '';
    url = this.helper.getEntityPath(
      this.helper.TreeRequestURL);
    this.treeSourceRequest.url = url;

    let params = new HttpParams();
    params = params.append('format', 'ux');
    params = params.append('defaultlevel', 'DT');
    params = params.append('isfromlookup', 'true');
    this.treeSourceRequest.params = new HttpParams();
    this.treeSourceRequest.params = params;

  }

  ngOnInit() {



    if (this.parentFormGroup.get('useScope').value) {

      // this.parentFormGroup.get('enableSingleuser').enable();
      this.parentFormGroup.get('scopeUrl').enable();
      this.parentFormGroup.get('eventTypeCode').enable();
      this.parentFormGroup.get('eventStatusCode').enable();
      this.parentFormGroup.get('departmentCode').enable();
      this.parentFormGroup.get('createClaim').enable();


    }

    else {
      this.parentFormGroup.get('scopeUrl').disable();
      this.parentFormGroup.get('eventTypeCode').disable();
      this.parentFormGroup.get('eventStatusCode').disable();
      this.parentFormGroup.get('departmentCode').disable();
      this.parentFormGroup.get('createClaim').disable();
      this.parentFormGroup.get('claimLob').disable();
      this.parentFormGroup.get('policyLobCode').disable();
      this.parentFormGroup.get('claimTypeCode').disable();
      this.parentFormGroup.get('claimStatusCode').disable();



    }

    this.parentFormGroup.get('useScope').valueChanges.pipe(takeUntil(this.getUseScope)).subscribe((val) => {
      if (val) {
        this.useScope.infoShow();
        //this.parentFormGroup.get('stratawareUserName').enable();
        this.parentFormGroup.get('scopeUrl').enable();
        this.parentFormGroup.get('eventTypeCode').enable();
        this.parentFormGroup.get('eventStatusCode').enable();
        this.parentFormGroup.get('departmentCode').enable();
        this.parentFormGroup.get('createClaim').enable();
      }
      else {
        this.useScope.infoHide();
        this.parentFormGroup.get('scopeUrl').disable();
        this.parentFormGroup.get('eventTypeCode').disable();
        this.parentFormGroup.get('eventStatusCode').disable();
        this.parentFormGroup.get('departmentCode').disable();
        this.parentFormGroup.get('createClaim').setValue(false);
        this.parentFormGroup.get('createClaim').disable();
        this.parentFormGroup.get('claimLob').disable();
        this.parentFormGroup.get('policyLobCode').disable();
        this.parentFormGroup.get('claimTypeCode').disable();
        this.parentFormGroup.get('claimStatusCode').disable();
        //this.parentFormGroup.get('stratawareUserName').disable();
      }
    });


    if (this.parentFormGroup.get('createClaim').value) {
      this.parentFormGroup.get('claimLob').enable();
      this.parentFormGroup.get('policyLobCode').enable();
      this.parentFormGroup.get('claimTypeCode').enable();
      this.parentFormGroup.get('claimStatusCode').enable();
    }

    else {

      this.parentFormGroup.get('claimLob').disable();
      this.parentFormGroup.get('policyLobCode').disable();
      this.parentFormGroup.get('claimTypeCode').disable();
      this.parentFormGroup.get('claimStatusCode').disable();
    }
    this.parentFormGroup.get('createClaim').valueChanges.pipe(takeUntil(this.getCreateClaim)).subscribe((val) => {
      if (val) {
        this.createClaim.infoShow();
        //this.parentFormGroup.get('enableSingleuser').enable();
        this.parentFormGroup.get('claimLob').enable();
      if(this.parentFormGroup.get('claimLob').value){
        this.parentFormGroup.get('policyLobCode').enable();
      }
        this.parentFormGroup.get('claimTypeCode').enable();
        this.parentFormGroup.get('claimStatusCode').enable();
      }
      else {
        this.createClaim.infoHide();
        this.parentFormGroup.get('claimLob').disable();
        this.parentFormGroup.get('policyLobCode').disable();
        this.parentFormGroup.get('claimTypeCode').disable();
        this.parentFormGroup.get('claimStatusCode').disable();


      }
    });
  }

  ngOnDestroy(): void{
    this.getCreateClaim.next();
    this.getCreateClaim.complete();
  }
  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.claimLobListOption = this.helper.claimLobListOption;
      this.orghLevel = this.helper.orghLevelOptions;
    }
    else {
      this.claimLobListOption = this.helper.claimLobListOption;
    }
  }
  onClaimsLobChange = (id) =>{
    if(id  > 0){
      this.parentFormGroup.get('policyLobCode').enable();
      this.policyLobCodeRequest.url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'POLICY_CLAIM_LOB'))+'?LOB='+id;
    }
    else{
      this.parentFormGroup.get('policyLobCode').disable();
      this.policyLobCodeRequest.url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'POLICY_CLAIM_LOB'));
    }
  }

}
