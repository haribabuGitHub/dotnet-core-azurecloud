import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { FormGroup, Validators, AbstractControl } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode } from 'assureclaims-common';
import { HttpParams } from '@angular/common/http';
import { baseCodesPath, baseResourcePath, baseGridStatePath } from '../../../core/services/service-resource.constant';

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
  selector: 'app-claimsection',
  templateUrl: './claimsection.component.html',
  styleUrls: ['./claimsection.component.scss']
})
export class ClaimsectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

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
  treeSourceRequest = TreeSourceRequest;
  canvasDocumentModelRequest = CodeGridRequest;
  resourceRequest = ResourceRequest;
  orghResource: IRequest;
  gridCodeStateRequest = GridStateRequest;
  gridOrghStateRequest = GridStateRequest;
  autoPopulateClaimDateRptOption: List<any>;
  assignAdjusterOption: any;
  orghLevel;

  constructor(private helper: GeneralsystemparameterService) {
    let url = '';

    url = this.helper.getCodesPath(this.helper.CodeGridRequestURL);
    this.canvasDocumentModelRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL);
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(
      this.helper.CodeGridRequestURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridCodeStateRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'orghierarchyGridNew'));
    this.gridOrghStateRequest.url = url;

    this.orghResource = this.resourceRequest;
    this.orghResource.url = this.orghResource.url.replace('{pageid}', '1018');

    url = '';
    url = this.helper.getEntityPath(
      this.helper.TreeRequestURL);
    this.treeSourceRequest.url = url;


    let params = new HttpParams();
    params = params.append('format', 'tree');
    params = params.append('defaultlevel', 'DT');
    params = params.append('isfromlookup', 'true');
    params = params.append('effdatefilter', '0');
    this.treeSourceRequest.params = new HttpParams();
    this.treeSourceRequest.params = params;
  }

  ngOnInit() {
  if (this.parentFormGroup.get('claimantProcFlag').value) {
      this.parentFormGroup.get('cpUrl').enable();
      this.parentFormGroup.get('cpUserID').enable();
      this.parentFormGroup.get('cpPass').enable();
    } else {
      this.parentFormGroup.get('cpUrl').disable();
      this.parentFormGroup.get('cpUserID').disable();
      this.parentFormGroup.get('cpPass').disable();
    }

    this.parentFormGroup.get('claimantProcFlag').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('cpUrl').enable();
        this.parentFormGroup.get('cpUserID').enable();
        this.parentFormGroup.get('cpPass').enable();
      } else {
        this.parentFormGroup.get('cpUrl').disable();
        this.parentFormGroup.get('cpUserID').disable();
        this.parentFormGroup.get('cpPass').disable();
      }
    });

//check for autopopulate  dept
    if(this.parentFormGroup.get('autoPopulateDpt').value)
    {
      this.parentFormGroup.get('autoFillDpteid').enable();
    }
    else
    {
      this.parentFormGroup.get('autoFillDpteid').disable();
    }

    this.parentFormGroup.get('autoPopulateDpt').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('autoFillDpteid').enable();
      }
      else{
        this.parentFormGroup.get('autoFillDpteid').disable();
      }
    })

    //check for fnol reserve

    if(this.parentFormGroup.get('usePolicyInterface').value)
    {
      this.parentFormGroup.get('fnolReserve').enable();
    }
    else
    {
      this.parentFormGroup.get('fnolReserve').disable();
    }

    this.parentFormGroup.get('usePolicyInterface').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('fnolReserve').enable();
      }
      else{
        this.parentFormGroup.get('fnolReserve').disable();
      }
    })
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
