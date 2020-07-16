import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode } from 'assureclaims-common';
import { HttpParams } from '@angular/common/http';
import { baseCodesPath, baseResourcePath, baseGridStatePath } from '../../../core/services/service-resource.constant';


const TreeSourceRequest: IRequest = {
  url: 'http://localhost:62164/organisationhierarchy',
  methodtype: EMethod.GET,
  params: new HttpParams()
};


const gridRequest: IRequest = {
  url: baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE'),
  methodtype: EMethod.GET,
  params: new HttpParams()
    .set('gridId', 'codelookuptext1')
    .set('start', '0')
};

const resourceRequest: IRequest = {
  url: baseResourcePath.replace('{pageid}', '9112'),
  methodtype: EMethod.GET
};

const gridStateRequest: IRequest = {
  url: baseGridStatePath.replace('{gridid}', 'codelookuptextnew'),
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-claimsection',
  templateUrl: './claimsection.component.html',
  styleUrls: ['./claimsection.component.scss']
})
export class ClaimsectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  treeSourceRequest = TreeSourceRequest;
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
  canvasDocumentModelRequest = gridRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  autoPopulateClaimDateRptOption: List<any>;
  assignAdjusterOption: any;
  orghLevel;




  constructor(private helper: GeneralsystemparameterService) {
    this.canvasDocumentModelRequest.url = this.helper.getCodesPath(this.canvasDocumentModelRequest.url);
    this.resourceRequest.url = this.helper.getResourcePath(this.resourceRequest.url);
    this.gridStateRequest.url = this.helper.getResourcePath(this.gridStateRequest.url);

    let params = new HttpParams();
    params = params.append('format', 'tree');
    params = params.append('defaultlevel', 'DT');
    params = params.append('allowedlevel', '8');
    params = params.append('isfromlookup', 'true');
    params = params.append('effdatefilter', '0');
    this.treeSourceRequest.params = new HttpParams();
    this.treeSourceRequest.params = params;
  }

  ngOnInit() {
  }


  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.autoPopulateClaimDateRptOption = this.helper.AutoPopulateClaimDateRptOption;
      this.assignAdjusterOption = this.helper.assignAdjusterOption;
      this.orghLevel = this.helper.orghLevelOptions;
    }
  }
  get fileSizeCtrl() {
    return this.parentFormGroup.get('fileSizeLimitForOutlook');
  }

  onChange = () => { };

  bindControl = () => {
    this.parentFormGroup.get('useGCLOB').valueChanges.subscribe((val) => {
      if (val) {
        // this.activationCodeDetails.label = 'Use General Claim';
        // this.activationCodeDetails.controlName = 'useGCLOB';
        // this.activationCodeDetails.activationCode = '';
        // this.openActionCode = true;
      }
    });
    this.parentFormGroup.get('useDILOB').valueChanges.subscribe((val) => {

    });
    this.parentFormGroup.get('usePCLOB').valueChanges.subscribe((val) => {

    });
    this.parentFormGroup.get('useVALOB').valueChanges.subscribe((val) => {

    });
    this.parentFormGroup.get('useWCLOB').valueChanges.subscribe((val) => {

    });

  }
}
