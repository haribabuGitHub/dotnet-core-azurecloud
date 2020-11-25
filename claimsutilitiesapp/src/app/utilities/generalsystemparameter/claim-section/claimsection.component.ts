import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { IRequest, EMethod, ELookupType, Mode, GridMode } from 'dxc-claims-lib';
import { HttpParams } from '@angular/common/http';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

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
  @ViewChild('lbl_autoPopulateDpt', {static: true}) autoPopulateDpt: LabelComponent;
  @ViewChild('lbl_claimantProcFlag', {static: true}) claimantProcFlag: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: { description: string, type: string } };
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
    icon: 'material-icons orghtree-icon icontree',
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
    params = params.append('format', 'ux');
    params = params.append('defaultlevel', 'DT');
    params = params.append('isfromlookup', 'true');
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

   

    
    if (this.parentFormGroup.get('autoPopulateDpt').value) {
      this.parentFormGroup.get('autoFillDpteid').enable();
    }
    else {
      this.parentFormGroup.get('autoFillDpteid').disable();
    }

   
    if(this.onLoad == true){
      this.onDataLoad(this);
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.autoPopulateClaimDateRptOption = this.helper.AutoPopulateClaimDateRptOption;
      this.assignAdjusterOption = this.helper.assignAdjusterOption;
      this.orghLevel = this.helper.orghLevelOptions;
    }
    if(changes.onLoad && changes.onLoad.currentValue == true && changes.onLoad.previousValue == false ){
		  this.onDataLoad(this);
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
  private onDataLoad(compObj: this){
    compObj.parentFormGroup.get('claimantProcFlag').valueChanges.subscribe((val) => {
     if (val) {
       compObj.claimantProcFlag.infoShow();
       compObj.parentFormGroup.get('cpUrl').enable();
       compObj.parentFormGroup.get('cpUserID').enable();
       compObj.parentFormGroup.get('cpPass').enable();
     } else {
       compObj.claimantProcFlag.infoHide();
       compObj.parentFormGroup.get('cpUrl').disable();
       compObj.parentFormGroup.get('cpUserID').disable();
       compObj.parentFormGroup.get('cpPass').disable();
     }
   });
 
   compObj.parentFormGroup.get('autoPopulateDpt').valueChanges.subscribe((val) => {
     if (val) {
       compObj.autoPopulateDpt.infoShow();
       compObj.parentFormGroup.get('autoFillDpteid').enable();
     } else {
       compObj.autoPopulateDpt.infoHide();
       compObj.parentFormGroup.get('autoFillDpteid').disable();
     }
   });
 }
}
