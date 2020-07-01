import { Component, ElementRef, ViewChild, SimpleChanges } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { FormControl } from '@angular/forms';
import { MatAutocompleteSelectedEvent, MatAutocomplete } from '@angular/material/autocomplete';
import { MatChipInputEvent } from '@angular/material/chips';
import { Observable } from 'rxjs';
import { map, startWith } from 'rxjs/operators';
export interface Fruit {
  name: string;
}

import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode }
  from 'assureclaims-common';

@Component({
  selector: 'app-example',
  templateUrl: './example.component.html',
  styleUrls: ['./example.component.scss']
})
export class ExampleComponent {
  title = 'angular-example';
  gridid = 'codelookuptext1';
  lookupType = ELookupType;
  lookupModeType = Mode;
  GridModeValues = GridMode;
  rowSelectionTypeValues = RowSelectionType;
  gridRequest: IRequest = {
    url: 'https://systemuserlist.getsandbox.com/codes?',
    methodtype: EMethod.GET,
    params: new HttpParams()
      .set('gridId', 'codelookuptext1')
      .set('start', '0')
      .set('view', 'user'),
    body: { "bIsMobileAdjuster": "false", "bIsMobilityAdjuster": "false",
    "ClaimantEid": "", "CoverageKey": "", "CovgSeqNum": "", "CovTypeCodeId": "",
    "DeptEId": 199, "EventDate": "NaNNaNNaN", "EventId": "", "FieldName":
    "claimTypeCode", "Filter": "", "FormName": "claimgc", "InsuredEid": "",
    "IsFFPmt": "", "Jurisdiction": 0, "LOB": "241", "LossTypeCodeId": "",
    "PageNumber": "", "ParentCodeID": "", "PolicyId": "", "PolicyLOB": 0,
    "PolUnitRowId": "", "RcRowId": "", "RecordCount": "", "RsvStatusParent": "",
    "SessionClaimId": "0", "SessionLOB": 241, "SortColumn": "", "SortOrder": "Asc",
    "sPayCol": "", "TableName": "CLAIM_TYPE", "TransId": "", "TransSeqNum": "",
    "TriggerDate": "", "TypeLimits": "", "ClaimType": 222581, "CountryID": "",
    "sFieldName": "claimTypeCode" }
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
  fruits: string[] = ['Lemon'];
  allFruits: string[] = ['Apple', 'Lemon', 'Lime', 'Orange', 'Strawberry'];

  @ViewChild('fruitInput', { static: false }) fruitInput: ElementRef<HTMLInputElement>;
  @ViewChild('auto', { static: false }) matAutocomplete: MatAutocomplete;

  constructor() {
    this.filteredFruits = this.fruitCtrl.valueChanges.pipe(
      startWith(null),
      map((fruit: string | null) => fruit ? this._filter(fruit) : this.allFruits.slice()));
  }


  ngOnChange(changes: SimpleChanges) {
    debugger
  }
  open() {
    debugger;
  }

  gridEventResponse = (event) =>{

  }

  private _filter(value: string): string[] {
    const filterValue = value.toLowerCase();

    return this.allFruits.filter(fruit => fruit.toLowerCase().indexOf(filterValue) === 0);
  }

}
