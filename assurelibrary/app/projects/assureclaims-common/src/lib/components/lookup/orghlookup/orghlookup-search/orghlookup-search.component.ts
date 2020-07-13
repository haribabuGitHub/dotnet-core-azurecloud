import { ELookupType, Mode, GridMode, Code } from './../../../../models/lookup/lookup';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'assureclaims-common-orghlookup-search',
  templateUrl: './orghlookup-search.component.html',
  styleUrls: ['./orghlookup-search.component.scss']
})
export class OrghlookupSearchComponent implements OnInit {
  @Input() searchSpecificBranch = false;
  @Input() sChkFilter = false;
  @Input() orghLevelSearch;
  @Input() textSearch = '';
  @Input() orghCity;
  @Input() state: Code;
  @Input() gridRequest;
  @Input() apiResource;
  @Input() allowClone = false;
  @Input() orghZipCode = '';
  @Input() orghLevel: any;
  @Input() clonedNext;
  @Input() clonedThrough;
  @Input() cloneLevel;
  @Input() defaultOrghLevel = 7;

  lookupType = ELookupType;
  lookupModeType = Mode;
  GridModeValues = GridMode;
  clonedNextDisabled = true;
  clonedThroughDisabled = true;
  disableCloneThrough = true;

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
  constructor() { }

  ngOnInit() {
  }

  clonetoNext = () => {

  }

  cloneThroughLevel = () => {

  }

}
