import { ConfigurationsetupService } from './../../../../services/startup/configurationsetup.service';
import { HttpParams } from '@angular/common/http';
import { baseCodesPath, ServiceRequest } from './../../../../service-resource.constant';
import { IRequest, EMethod } from './../../../../models/startup/configuration.model';
import { ELookupType, Mode, GridMode, Code } from './../../../../models/lookup/lookup';
import { Component, OnInit, Input, Output, EventEmitter } from '@angular/core';


const GridStateRequest: IRequest = {
  url: baseCodesPath.replace('{codetable}', 'DOCUMENT_TYPE'),
  methodtype: EMethod.GET,
  params: new HttpParams()
    .set('gridId', 'codelookuptext1')
    .set('start', '0')
};



@Component({
  selector: 'assureclaims-common-orghlookup-search',
  templateUrl: './orghlookup-search.component.html',
  styleUrls: ['./orghlookup-search.component.scss']
})
export class OrghlookupSearchComponent implements OnInit {
  textSearchValue = '';
  searchSpecificBranchValue = false;
  sChkFilterValue = false;
  orghLevelSearchValue = 0;
  orghCityValue = '';
  stateValue: Code = { id: 0, desc: '', shortCode: '', table: '' };
  orghZipCodeValue = '';
  defaultOrghLevelValue = 7;

  @Output() searchClick = new EventEmitter<any>();

  @Input() orghLevel;

  @Output() searchSpecificBranchChange = new EventEmitter<boolean>();
  @Input()
  get searchSpecificBranch() {
    return this.searchSpecificBranchValue;
  }
  set searchSpecificBranch(value) {
    this.searchSpecificBranchValue = value;
    this.searchSpecificBranchChange.emit(value);
  }


  @Output() sChkFilterChange = new EventEmitter<boolean>();
  @Input()
  get sChkFilter() {
    return this.sChkFilterValue;
  }
  set sChkFilter(value) {
    this.sChkFilterValue = value;
    this.sChkFilterChange.emit(value);
  }

  @Output() orghLevelSearchChange = new EventEmitter<number | string>();
  @Input()
  get orghLevelSearch() {
    return this.orghLevelSearchValue;
  }
  set orghLevelSearch(value) {
    this.orghLevelSearchValue = value;
    this.orghLevelSearchChange.emit(value);
  }

  @Output() textSearchChange = new EventEmitter<string>();
  @Input()
  get textSearch() {
    return this.textSearchValue;
  }
  set textSearch(value) {
    this.textSearchValue = value;
    this.textSearchChange.emit(value);
  }

  @Output() orghCityChange = new EventEmitter<string>();
  @Input()
  get orghCity() {
    return this.orghCityValue;
  }
  set orghCity(value) {
    this.orghCityValue = value;
    this.orghCityChange.emit(value);
  }

  @Output() stateChange = new EventEmitter<Code>();
  @Input()
  get state() {
    return this.stateValue;
  }
  set state(value) {
    this.stateValue = value;
    this.stateChange.emit(value);
  }

  @Output() orghZipCodeChange = new EventEmitter<string>();
  @Input()
  get orghZipCode() {
    return this.orghZipCodeValue;
  }
  set orghZipCode(value) {
    this.orghZipCodeValue = value;
    this.orghZipCodeChange.emit(value);
  }


  @Output() defaultOrghLevelChange = new EventEmitter<number | string>();
  @Input()
  get defaultOrghLevel() {
    return this.defaultOrghLevelValue;
  }
  set defaultOrghLevel(value) {
    this.defaultOrghLevelValue = value;
    this.defaultOrghLevelChange.emit(value);
  }


  @Input() apiResource;



  lookupType = ELookupType;
  lookupModeType = Mode;
  GridModeValues = GridMode;
  clonedNextDisabled = true;
  clonedThroughDisabled = true;
  disableCloneThrough = true;
  gridStateRequest: IRequest;

  resource = {
    branchselection: 'Please select a Branch.',
    clonelevelselection: 'Please select a level for which cloning has to be performed.',
    clonesuccess: 'Cloning Done Successfully.',
    incorrectchildadd: 'No Child node can be added to the Department level.',
    incorrectnodeselect: `Proper Level need to be selected in Org Hierarchy
      tree view for Cloning.`,
    lblCity: 'City', lblCloneNxtLevel: 'Clone To Next Level',
    lblCloneThroughLevel: 'Clone Through Level',
    lblDefaultExpansion: 'Default Expansion Level for List',
    lblFilterEffectiveDate: 'Filter by Effective Date',
    lblfilterOrgHierarchy: 'Tree View filter',
    lblLoadlevel: 'Load To Level',
    lblorganizationhierarchy: 'Org Hierarchy Options',
    lblOrgHierarchyCloning: 'Cloning', lblSearchOrgHierarchy: 'Search',
    lblSearchSelectedBranch: 'Search Within Selected Branch',
    lblSearchSpecific: 'Search Specific Level',
    lblSearchString: 'String to Search', lblState: 'State',
    lblStatebtn: 'State', lblZipCode: 'Zip Code',
    nonodeselect: 'No Node Selected',
    selectnodeedit: 'Please select a node to edit.',
    ttadvancesearch: 'Advance Search', ttclone: 'Clone',
    ttcomplete: 'Complete', ttedit: 'Edit', ttgridview: 'Gridview',
    ttnew: 'New', ttprint: 'Print', ttreset: 'Reset', ttsearch: 'Search',
    tttreeview: 'Treeview'
  };
  constructor(private config: ConfigurationsetupService) {
    const urlI = this.config.configservice.SERVER[ServiceRequest.RESOURCESERVER] + GridStateRequest.url;

    this.gridStateRequest = {
      url: urlI,
      methodtype: GridStateRequest.methodtype,
      params: GridStateRequest.params
    };
  }

  ngOnInit() {
  }

  clonetoNext = () => {

  }

  defaultOrghLevelChangeFn = (value) => {
    this.searchClick.emit(0);
    this.defaultOrghLevel = value;
  }

  orghLevelSearchFn = (value) => {
    this.orghLevelSearch = value;
  }

  cloneThroughLevel = () => {

  }

}
