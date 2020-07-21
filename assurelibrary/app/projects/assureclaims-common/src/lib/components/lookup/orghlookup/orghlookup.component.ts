import { EventType } from './../../../models/grid/grid.model';
import { ConfigurationsetupService } from './../../../services/startup/configurationsetup.service';
import { baseCodesPath, ServiceRequest } from './../../../service-resource.constant';
import { HttpParams } from '@angular/common/http';
import { ICodes } from './../../../models/lookup/lookup.model';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { BaseComponent } from './../../basecomponent';
import { IRequest, EAction, EMethod } from './../../../models/startup/configuration.model';
import { TreeNode } from './../../tree/tree.interface';
import { Component, OnInit, Input, forwardRef, Output, EventEmitter, ViewChild, AfterViewInit } from '@angular/core';
import { ELookupType, Mode, GridMode, EUserLookupOptions, Code } from '../../../models/lookup/lookup';
import { MatSidenav } from '@angular/material';

enum View {
  GRID,
  TREE
}

const orghLevel = [
  {
    shortCode: 'C',
    label: 'Client',
    value: 1005
  },
  {
    shortCode: 'CO',
    label: 'Company',
    value: 1006
  },
  {
    shortCode: 'O',
    label: 'Operation',
    value: 1007
  },
  {
    shortCode: 'R',
    label: 'Region',
    value: 1008
  },
  {
    shortCode: 'D',
    label: 'Division',
    value: 1009
  },
  {
    shortCode: 'L',
    label: 'Location',
    value: 1010
  },
  {
    shortCode: 'F',
    label: 'Facility',
    value: 1011
  },
  {
    shortCode: 'DT',
    label: 'Department',
    value: 1012
  }
];


@Component({
  selector: 'assureclaims-common-orghlookup',
  templateUrl: './orghlookup.component.html',
  styleUrls: ['./orghlookup.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => OrghlookupComponent),
    multi: true
  }]
})
export class OrghlookupComponent extends BaseComponent implements ControlValueAccessor {


  @Input('treerequest') treeRequest: IRequest;
  @Input('topnode') topNode = new Array<TreeNode>();
  @Input() label = 'Orgh Lookup Text';
  @Input('allowmultipleselection') allowMultipleSelection = false;
  @ViewChild('drawer', { static: false }) sidenav: MatSidenav;
  @Input('id') id: string;
  @Input('lookuptype') lookupType: ELookupType = ELookupType.SINGLE;
  @Input('mode') mode: Mode = Mode.GRID;
  @Input('gridmode') gridMode: GridMode = GridMode.MODAl;
  @Input('key') key: string;
  @Input('isrequired') required: boolean;
  @Input() gridStateRequest: IRequest;
  @Input('resourcerequest') resourceRequest: IRequest;
  @Output() action = new EventEmitter<EAction>();
  @Input('disabled') disabled: false;
  @Output()
  resultChange: EventEmitter<Code | Array<Code>> = new EventEmitter<Code | Array<Code>>();

  @Output()
  treeresultChange: EventEmitter<TreeNode | Array<TreeNode>> = new EventEmitter<TreeNode | Array<TreeNode>>();


  @Input()
  get treeresult() {
    return this.treeResultValue;
  }

  set treeresult(val: TreeNode) {
    this.treeResultValue = val;
    switch (this.lookupType) {
      case ELookupType.SINGLE:
        let targetValue: Code = { shortCode: '', desc: '', id: -1, table: '' };
        targetValue.id = val.id;
        targetValue.desc = val.lastName;
        targetValue.shortCode = val.code;
        this.result = targetValue;
        break;
      default:
        break;
    }
  }

  @Input()
  get result() {
    return this.resultValue;
  }

  set result(val) {
    console.log('call user lookup');
    this.resultValue = val;
    this.resultChange.emit(this.resultValue);
    // this.registerOnChangeFn(this.resultValue);
  }

  reloadTree = false;
  isPanelOpen = false;
  ViewType = View;
  currentView = View.TREE;
  resultValue;
  treeResultValue;
  selectedIndex: number = 0;
  gridRequest: IRequest;
  params = new HttpParams();
  orghLevel = orghLevel;
  gridId = '';
  defaultOrghLevel = 8;
  isfromlookup = true;
  searchSpecificBranch = false;
  effdatefilter = false;
  orghLevelSearch = 1;
  textSearch = '';
  orghCity = '';
  state: ICodes;
  orghZipCode = '';
  allowedlevel = 8;
  registerOnChangeFn = (value) => { this.result = value; };
  registerOnTouchFn = () => { };


  constructor() {
    super();

  }

  ngOnInit() {
    this.currentView = this.treeRequest.params.get('format') !== null ?
      View[this.treeRequest.params.get('format')] : View.TREE;

    const defaultlevelCode = this.treeRequest.params.get('defaultlevel') !== null ?
      this.treeRequest.params.get('defaultlevel') : 'DT';

    // tslint:disable-next-line: prefer-for-of
    for (let i = 0; i < this.orghLevel.length; i++) {
      const l = this.orghLevel[i];
      if (defaultlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
        this.defaultOrghLevel = l.value;
      }
    }


    const allowedlevelCode = this.treeRequest.params.get('allowedlevel') !== null ?
      this.treeRequest.params.get('allowedlevel') : 'DT';

    // tslint:disable-next-line: prefer-for-of
    for (let i = 0; i < this.orghLevel.length; i++) {
      const l = this.orghLevel[i];
      if (allowedlevelCode.toLowerCase() === l.shortCode.toLowerCase()) {
        this.allowedlevel = l.value;
      }
    }

    this.isfromlookup = this.treeRequest.params.get('isfromlookup') !== null ?
      this.treeRequest.params.get('isfromlookup') as unknown as boolean : true;

    this.effdatefilter = this.treeRequest.params.get('effdatefilter') !== null ?
      this.treeRequest.params.get('effdatefilter') as unknown as boolean : false;

  }

  reset = () => {

  }

  lookupEvent = (value) => {
    console.log('lookup event');
    console.log(value);
    if (value === EAction.PANELOPEN) {
      this.isPanelOpen = true;
    }
  }

  openedChange = (event) => {
    debugger;

  }

  writeValue(val: any): void {
    if (val) {
      this.resultValue = val;
    } else {
      this.resultValue = this.lookupType === ELookupType.MULTI ? [] : {};
    }
  }

  registerOnChange(fn: any): void {
    this.registerOnChangeFn = fn;
  }

  registerOnTouched(fn: any): void {
    this.registerOnTouchFn = fn;
  }

  displayFn = (code: ICodes) => {
    if (code && (code.shortCode || code.desc)) {
      return code.shortCode + ' ' + code.desc;
    } else {
      return '';
    }
  }

  search = () => {
    if (this.sidenav.opened) {
      this.treeRequest.params.append('defaultlevel', this.searchSpecificBranch.toString());
      this.treeRequest.params.append('format', 'tree');
      this.treeRequest.params.append('effdatefilter', this.effdatefilter.toString());
      this.treeRequest.params.append('level', this.orghLevelSearch.toString());
      this.treeRequest.params.append('city', this.orghCity);
      this.treeRequest.params.append('zip', this.orghZipCode);
      this.treeRequest.params.append('searchlookup', this.textSearch);
      this.treeRequest.params.append('state', this.state.id.toString());
      this.reloadTree = true;
      console.log(this.searchSpecificBranch);
    } else {
      this.sidenav.open();
    }
  }

  actionChange = (event: EAction) => {
    switch (event) {
      case EAction.SELECT:
        if (this.result && this.result.id > 0) {
          this.isPanelOpen = false;
          this.registerOnChangeFn(this.result);
        }
        break;
      case EAction.REMOVE:
        this.registerOnChangeFn(this.result);
        break;
      default:
        break;
    }
    this.action.emit(event);
  }

  searchClickFn = (event) => {
    switch (event) {
      case 0:
        this.orghLevel.forEach((level) => {
          if (level.value === this.defaultOrghLevel) {
            this.treeRequest.params.append('defaultlevel', level.shortCode);
            this.reloadTree = true;
          }
        });
        break;

      default:
        break;
    }
  }

  treeView = () => {
    this.currentView = View.TREE;
    let params = new HttpParams();
    params = params.append('format', 'tree');
    params = params.append('defaultlevel', 'DT');

    // tslint:disable-next-line: prefer-for-of
    for (let i = 0; i < this.orghLevel.length; i++) {
      if (this.defaultOrghLevel === this.orghLevel[i].value) {
        params = params.set('defaultlevel', this.orghLevel[i].shortCode);
      }
    }

    params = params.append('allowedlevel', 'DT');
    // tslint:disable-next-line: prefer-for-of
    for (let i = 0; i < this.orghLevel.length; i++) {
      if (this.allowedlevel === this.orghLevel[i].value) {
        params = params.set('defaultlevel', this.orghLevel[i].shortCode);
      }
    }

    params = params.append('isfromlookup', this.isfromlookup.toString());
    params = params.append('effdatefilter', this.effdatefilter.toString());

    this.treeRequest.params = params;
  }

  gridView = () => {
    this.currentView = View.GRID;
    let params = new HttpParams();
    params = params.set('format', 'list');
    this.treeRequest.params = params;
  }

  gridEventResponse = (ev) => {
    switch (ev.eventtype) {
      case EventType.CLICK:
        // this.setResult(ev.data);
        break;
      default:
        break;
    }
  }
}
