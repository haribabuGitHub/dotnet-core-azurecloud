import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { IRequest, EMethod, ELookupType, Mode, GridMode } from '@dxc-technology/halstack-angular';
import { HttpParams } from '@angular/common/http';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { Subscription } from 'rxjs';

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
  @ViewChild('lbl_autoPopulateDpt', { static: true }) autoPopulateDpt: DxcLabelComponent;
  @ViewChild('lbl_claimantProcFlag', { static: true }) claimantProcFlag: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: { description: string, type: string } };
  rbAutoAssignAdjSubscription: Subscription;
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
    if (this.parentFormGroup.get('rbAutoAssignAdj').value == 0) {
      this.parentFormGroup.get('prioritizeAdj').disable();

    } else {
      this.parentFormGroup.get('prioritizeAdj').enable();
    }

    this.rbAutoAssignAdjSubscription = this.parentFormGroup.get('rbAutoAssignAdj').valueChanges.subscribe((val) => {
      if (val == 0) {
        this.parentFormGroup.get('prioritizeAdj').disable();
        this.parentFormGroup.get('prioritizeAdj').setValue(false);
      } else {
        this.parentFormGroup.get('prioritizeAdj').enable();
      }
    });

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

    this.parentFormGroup.get('autoPopulateDpt').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('autoFillDpteid').enable();
      } else {
        this.parentFormGroup.get('autoFillDpteid').disable();
      }
    });
  }

  ngOnDestroy() {
    this.rbAutoAssignAdjSubscription.unsubscribe();
  }

  onChange = (controlValue: boolean, control: string) => {
    switch (control.toLowerCase()) {
      case 'autopopulatedpt':
        if (this.parentFormGroup.get('autoPopulateDpt').value) {
          this.autoPopulateDpt.infoShow();
        }
        else {
          this.autoPopulateDpt.infoHide();
        }
        break;
      case 'claimantprocflag':
        if (this.parentFormGroup.get('claimantProcFlag').value) {
          this.claimantProcFlag.infoShow();
        } else {
          this.claimantProcFlag.infoHide();
        }
        break;
      default:
        break;
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.autoPopulateClaimDateRptOption = this.helper.AutoPopulateClaimDateRptOption;
      this.assignAdjusterOption = this.helper.assignAdjusterOption;
      this.orghLevel = this.helper.orghLevelOptions;
    }
    if (changes.onLoad && changes.onLoad.currentValue == true && changes.onLoad.previousValue == false) {
      this.onDataLoad();
    }
  }

  get fileSizeCtrl() {
    return this.parentFormGroup.get('fileSizeLimitForOutlook');
  }

  private onDataLoad() {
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
  }
}
