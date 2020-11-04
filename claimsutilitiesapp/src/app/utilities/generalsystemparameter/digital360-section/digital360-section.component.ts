import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath } from 'dxc-claims-lib';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { GeneralsystemparameterService } from '../helper.service';
import { List } from 'immutable';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';
const EventTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};

const EventStatusRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};

const PolicylobGCRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};

const PolicylobVARequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};


const ClaimTypeGCRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};
const ClaimTypeVARequest: IRequest = {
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
  selector: 'app-digital360-section',
  templateUrl: './digital360-section.component.html',
  styleUrls: ['./digital360-section.component.scss']
})
export class Digital360SectionComponent implements OnInit {
  @ViewChild('lbl_useDigital360', {static: true}) useDigital360: LabelComponent;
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
    icon: 'material-icons mdi mdi-file-tree icontree',
    state: { opened: true, disabled: true }
  }];

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  eventTypeRequest = EventTypeRequest;
  eventStatusRequest = EventStatusRequest;
  policylobGCRequest = PolicylobGCRequest;
  policylobVARequest = PolicylobVARequest;
  claimTypeGCRequest = ClaimTypeGCRequest;
  claimTypeVARequest = ClaimTypeVARequest;
  claimStatusRequest = ClaimStatusRequest;

  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;

  treeSourceRequest = TreeSourceRequest;
  canvasDocumentModelRequest = CodeGridRequest
  orghresourceRequest = ResourceRequest;
  orghResource: IRequest;
  gridCodeStateRequest = GridStateRequest;
  gridOrghStateRequest = GridStateRequest;
  autoPopulateClaimDateRptOption: List<any>;
  assignAdjusterOption: any;
  orghLevel;
  constructor(private helper: GeneralsystemparameterService) {

    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'EVENT_TYPE'));
    this.eventTypeRequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'EVENT_STATUS'));
    this.eventStatusRequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'POLICY_CLAIM_LOB'));
    this.policylobGCRequest.url = url;
    let params = new HttpParams();
    params = params.append('lob', '241');
    this.policylobGCRequest.params = new HttpParams();
    this.policylobGCRequest.params = params;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'POLICY_CLAIM_LOB'));
    this.policylobVARequest.url = url;
    params = new HttpParams();
    params = params.append('lob', '242');
    this.policylobVARequest.params = new HttpParams();
    this.policylobVARequest.params = params;


    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CLAIM_TYPE')) + '?lob=241';
    this.claimTypeGCRequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CLAIM_TYPE')) + '?lob=242';
    this.claimTypeVARequest.url = url;

    url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CLAIM_STATUS'));
    this.claimStatusRequest.url = url;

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


    params = new HttpParams();
    params = params.append('format', 'ux');
    params = params.append('defaultlevel', 'DT');
    params = params.append('isfromlookup', 'true');
    this.treeSourceRequest.params = new HttpParams();
    this.treeSourceRequest.params = params;
  }

  ngOnInit() {



    if (this.parentFormGroup.get('useDigital360').value) {

      this.parentFormGroup.get('digital360Url').enable();
      this.parentFormGroup.get('digital360UserId').enable();
      this.parentFormGroup.get('digital360Password').enable();
      this.parentFormGroup.get('digital360OrganizationId').enable();
      this.parentFormGroup.get('digital360TemplateId').enable();
      this.parentFormGroup.get('eventTypeCode360').enable();
      this.parentFormGroup.get('eventStatusCode360').enable();
      this.parentFormGroup.get('departmentCode360').enable();
      this.parentFormGroup.get('policyLobCodeGC360').enable();
      this.parentFormGroup.get('claimTypeCodeGC360').enable();
      this.parentFormGroup.get('policyLobCodeVA360').enable();
      this.parentFormGroup.get('claimTypeCodeVA360').enable();
      this.parentFormGroup.get('claimStatusCode360').enable();

    }
    else {


      this.parentFormGroup.get('digital360Url').disable();
      this.parentFormGroup.get('digital360UserId').disable();
      this.parentFormGroup.get('digital360Password').disable();
      this.parentFormGroup.get('digital360OrganizationId').disable();
      this.parentFormGroup.get('digital360TemplateId').disable();
      this.parentFormGroup.get('eventTypeCode360').disable();
      this.parentFormGroup.get('eventStatusCode360').disable();
      this.parentFormGroup.get('departmentCode360').disable();
      this.parentFormGroup.get('policyLobCodeGC360').disable();
      this.parentFormGroup.get('claimTypeCodeGC360').disable();
      this.parentFormGroup.get('policyLobCodeVA360').disable();
      this.parentFormGroup.get('claimTypeCodeVA360').disable();
      this.parentFormGroup.get('claimStatusCode360').disable();

    }

    this.parentFormGroup.get('useDigital360').valueChanges.subscribe((val) => {
      if (val) {
        this.useDigital360.infoShow();
        this.parentFormGroup.get('digital360Url').enable();
        this.parentFormGroup.get('digital360UserId').enable();
        this.parentFormGroup.get('digital360Password').enable();
        this.parentFormGroup.get('digital360OrganizationId').enable();
        this.parentFormGroup.get('digital360TemplateId').enable();
        this.parentFormGroup.get('eventTypeCode360').enable();
        this.parentFormGroup.get('eventStatusCode360').enable();
        this.parentFormGroup.get('departmentCode360').enable();
        this.parentFormGroup.get('policyLobCodeGC360').enable();
        this.parentFormGroup.get('claimTypeCodeGC360').enable();
        this.parentFormGroup.get('policyLobCodeVA360').enable();
        this.parentFormGroup.get('claimTypeCodeVA360').enable();
        this.parentFormGroup.get('claimStatusCode360').enable();

      } else {
        this.useDigital360.infoHide();
        this.parentFormGroup.get('digital360Url').disable();
        this.parentFormGroup.get('digital360UserId').disable();
        this.parentFormGroup.get('digital360Password').disable();
        this.parentFormGroup.get('digital360OrganizationId').disable();
        this.parentFormGroup.get('digital360TemplateId').disable();
        this.parentFormGroup.get('eventTypeCode360').disable();
        this.parentFormGroup.get('eventStatusCode360').disable();
        this.parentFormGroup.get('departmentCode360').disable();
        this.parentFormGroup.get('policyLobCodeGC360').disable();
        this.parentFormGroup.get('claimTypeCodeGC360').disable();
        this.parentFormGroup.get('policyLobCodeVA360').disable();
        this.parentFormGroup.get('claimTypeCodeVA360').disable();
        this.parentFormGroup.get('claimStatusCode360').disable();

      }
    });
  }

}
