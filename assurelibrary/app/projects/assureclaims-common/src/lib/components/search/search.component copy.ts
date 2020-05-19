import { Component, ElementRef, ViewChild, OnInit, AfterViewInit, Input, Output, OnChanges, SimpleChanges } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { COMMA, ENTER } from '@angular/cdk/keycodes';
import { FormControl } from '@angular/forms';
import { MatAutocompleteSelectedEvent, MatAutocomplete } from '@angular/material/autocomplete';
import { MatChipInputEvent } from '@angular/material/chips';
import { Observable } from 'rxjs';
import { map, startWith } from 'rxjs/operators';
import { IAfterGuiAttachedParams } from 'ag-grid-community';
export interface IFilter {
  field: string;
  display: string;
  value?: string;
}

@Component({
  selector: 'assureclaims-common-search',
  templateUrl: './search.component.html',
  styleUrls: ['./search.component.scss']
})
export class SearchComponent implements OnInit, OnChanges, AfterViewInit {
  @Input() filterList: Array<any> = new Array<any>();
  @Input() opertaor = ':';
  @Output() resultSet: Array<any> = new Array<any>();


  visible = true;
  selectable = true;
  removable = true;
  separatorKeysCodes: number[] = [ENTER, COMMA];
  searchCtrl = new FormControl();
  filteredCriteriaList: Observable<Array<IFilter>>;
  resultDisplay: string[] = [];
  result: Array<IFilter> = new Array<IFilter>();
  allCriteriaList: Array<IFilter> = [{ field: 'shortcode', display: 'Short Code' },
  { field: 'description', display: 'Description' }, { field: 'parentCode', display: 'Parent Code' }];

  @ViewChild('filterInput', { static: false }) filterInput: ElementRef<HTMLInputElement>;
  @ViewChild('field', { read: ElementRef, static: false }) field: ElementRef;

  @ViewChild('auto', { static: false }) matAutocomplete: MatAutocomplete;

  constructor() {
    // // this.filteredCriteriaList = this.searchCtrl.valueChanges.pipe(
    // //   startWith(null),
    // //   map((filterCriteriaCol: IFilter | null) => filterCriteriaCol ?
    // //     this._filter(filterCriteriaCol) : this.allCriteriaList.slice()));

    this.filteredCriteriaList = this.searchCtrl.valueChanges
      .pipe(
        startWith(''),
        map(value => typeof value === 'string' ? value : value.name),
        map(name => name ? this._filter(name) : this.allCriteriaList.slice())
      );
  }


  ngAfterViewInit(): void {
    setTimeout(() => {
      let el = this.field.nativeElement.querySelector('.mat-form-field-infix');
      el.style.width = 'auto';
      el = this.field.nativeElement.querySelector('input.mat-chip-input');
      el.style.width = '1100px';
    });
  }
  ngOnInit() {


  }

  ngOnChanges(changes: SimpleChanges) {

  }

  add(event: MatChipInputEvent): void {
    const input = event.input;
    const value = event.value;

    if ((value || '').trim()) {
      const searchCriteria = value.split(':');
      if (searchCriteria.length === 2) {
        const valueFilter: Array<IFilter> = this.allCriteriaList.filter(option => option.display.toLowerCase()
          .indexOf(value[0].toLowerCase().trim()) === 0);
        if (valueFilter && valueFilter.length === 1) {
          const resultSet: IFilter = {
            field: valueFilter[0].field,
            display: valueFilter[0].display,
            value: searchCriteria[1].trim()
          };
          this.result.push(resultSet);
          this.resultDisplay.push(value.trim());
        }
      }
    }

    if (input) {
      input.value = '';
    }

    this.searchCtrl.setValue(null);
  }

  remove(filterCriteriaCol: string): void {
    const index = this.resultDisplay.indexOf(filterCriteriaCol);

    if (index >= 0) {
      this.resultDisplay.splice(index, 1);
    }
  }

  selected(event: MatAutocompleteSelectedEvent): void {
    //// this.resultDisplay.push(event.option.viewValue);
    this.filterInput.nativeElement.value = event.option.viewValue;
    this.searchCtrl.setValue(null);
  }

  displayFn(user: IFilter): string {
    return user && user.display ? user.display : '';
  }


  private _filter(name: string): IFilter[] {
    const filterValue = name.toLowerCase();

    return this.allCriteriaList.filter(option => option.display.toLowerCase().indexOf(filterValue) === 0);
  }
}
