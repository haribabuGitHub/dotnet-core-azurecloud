import { Component, ElementRef, ViewChild, SimpleChanges, OnInit } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { FormControl, FormGroup, FormBuilder } from '@angular/forms';
import { MatAutocompleteSelectedEvent, MatAutocomplete } from '@angular/material/autocomplete';
import { MatChipInputEvent } from '@angular/material/chips';
import { Observable } from 'rxjs';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { map, startWith } from 'rxjs/operators';

export interface Fruit {
  name: string;
}

import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode }
  from 'assureclaims-common';
import { List } from 'immutable';

const EventTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET

};

const gridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const TreeSourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

const GridOrgStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};


const ResourceOrgRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-example',
  templateUrl: './example.component.html',
  styleUrls: ['./example.component.scss']
})
export class ExampleComponent implements OnInit {
  eventTypeRequest = EventTypeRequest;
  gridStateRequest = gridStateRequest;
  resourceRequest = resourceRequest;
  title = 'angular-example';
  gridid = 'codelookuptext1';
  lookupType = ELookupType;
  lookupModeType = Mode;
  GridModeValues = GridMode;
  registerForm: FormGroup;
  rowSelectionTypeValues = RowSelectionType;
  gridRequest: IRequest = {
    url: 'https://systemuserlist.getsandbox.com/codes?',
    methodtype: EMethod.GET,
    params: new HttpParams()
      .set('gridId', 'codelookuptext1')
      .set('start', '0')
      .set('view', 'user'),
    body: {
      "bIsMobileAdjuster": "false", "bIsMobilityAdjuster": "false",
      "ClaimantEid": "", "CoverageKey": "", "CovgSeqNum": "", "CovTypeCodeId": "",
      "DeptEId": 199, "EventDate": "NaNNaNNaN", "EventId": "", "FieldName":
        "claimTypeCode", "Filter": "", "FormName": "claimgc", "InsuredEid": "",
      "IsFFPmt": "", "Jurisdiction": 0, "LOB": "241", "LossTypeCodeId": "",
      "PageNumber": "", "ParentCodeID": "", "PolicyId": "", "PolicyLOB": 0,
      "PolUnitRowId": "", "RcRowId": "", "RecordCount": "", "RsvStatusParent": "",
      "SessionClaimId": "0", "SessionLOB": 241, "SortColumn": "", "SortOrder": "Asc",
      "sPayCol": "", "TableName": "CLAIM_TYPE", "TransId": "", "TransSeqNum": "",
      "TriggerDate": "", "TypeLimits": "", "ClaimType": 222581, "CountryID": "",
      "sFieldName": "claimTypeCode"
    }
  };
  result = {
  };
  result1 = [{
    id: 22,
    shortCode: 'TE2',
    desc: 'Time Expense2'
  }, {
    id: 23,
    shortCode: 'TE3',
    desc: 'Time Expense3'
  },
  {
    id: 22,
    shortCode: 'TE2',
    desc: 'Time Expense2'
  }, {
    id: 23,
    shortCode: 'TE3',
    desc: 'Time Expense3'
  },
  {
    id: 22,
    shortCode: 'TE2',
    desc: 'Time Expense2'
  }, {
    id: 23,
    shortCode: 'TE3',
    desc: 'Time Expensedsdssssssssssssss3'
  },
  {
    id: 23,
    shortCode: 'TE3',
    desc: 'Time d'
  }];
  apiResource: IRequest = {
    url: 'https://systemuserlist.getsandbox.com/resource',
    methodtype: EMethod.GET
  };

  visible = true;
  selectable = true;
  removable = true;
  separatorKeysCodes: number[] = [ENTER, COMMA];
  fruitCtrl = new FormControl();
  filteredFruits: Observable<string[]>;
  xybionBankOptions: List<any>;
  orghResource: IRequest = {
    url: '',
    methodtype: EMethod.GET
  };
  resourceOrgRequest = ResourceOrgRequest;
  treeSourceRequest = TreeSourceRequest;
  gridOrghStateRequest = GridOrgStateRequest;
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

  fruits: string[] = ['Lemon'];
  allFruits: string[] = ['Apple', 'Lemon', 'Lime', 'Orange', 'Strawberry'];



  @ViewChild('fruitInput', { static: false }) fruitInput: ElementRef<HTMLInputElement>;
  @ViewChild('auto', { static: false }) matAutocomplete: MatAutocomplete;
  DropdownOptions: any;;
  //formBuilder: any;
  getxybionOptionList() {
    const xybionBankOptions = List<any>([{ label: 'None', value: 0 }, { label: 'ew', value: 5 }, { label: 'ICIC', value: 3 },
    { label: 'MKEFTBankAcc', value: 4 },
    { label: 'new bank Dec19', value: 7 },
    { label: 'yer', value: 6 }])
    return xybionBankOptions;
  }
  constructor(private fb: FormBuilder) {
    let url = '';
    this.filteredFruits = this.fruitCtrl.valueChanges.pipe(
      startWith(null),
      map((fruit: string | null) => fruit ? this._filter(fruit) : this.allFruits.slice()));

    this.eventTypeRequest.url = "http://localhost:6003/codestable/EVENT_TYPE/codes";
    this.resourceRequest.url = "http://localhost:6002/resource/pages/9112";
    this.gridStateRequest.url = "http://localhost:6002/resource/gridstate/codelookuptextnew";
    
    this.treeSourceRequest.url = 'http://localhost:62164/organisationhierarchy';
    //?format=tree&defaultlevel=CO&allowedlevel=L&isfromlookup=true&effdatefilter=false';

   
    this.gridOrghStateRequest.url = 'http://localhost:6002/resource/gridstate/orghierarchyGridNew';

    
    this.orghResource.url = 'http://localhost:6002/resource/pages/1018';
  }

  ngOnInit(): void {
    this.registerForm = this.fb.group({
      checkboxchecked: [true],
      dropdownOptions: [],
      selectedDropdown: [4],
      codeList: [10],
      Passwordvalue: ['hhhhhtestpass'],
      radiovalue: ['1'],
      textinputValue: ['test name text'],
      timepickervalue: ['8:00 AM'],
      autoFillDpteid: {},
      autoFillDpteid1: [{}]
    });

    this.DropdownOptions = this.getxybionOptionList();

    /* this.registerForm = this.fb.group({
    checkboxchecked:[false],
     dropdownOptions: [],
     selectedDropdown:[0],
     codeList:[0],
     Passwordvalue:[''],
     radiovalue: ['0'],
     textinputValue:[''],
     timepickervalue:['']
 
 });    */
  }



  ngOnChange(changes: SimpleChanges) {

    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.DropdownOptions = this.getxybionOptionList();
    }


  }
  open() {
    debugger;
  }

  gridEventResponse = (event) => {

  }

  private _filter(value: string): string[] {
    const filterValue = value.toLowerCase();

    return this.allFruits.filter(fruit => fruit.toLowerCase().indexOf(filterValue) === 0);
  }

}
