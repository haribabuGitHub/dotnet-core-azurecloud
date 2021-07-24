import { ActivatedRoute } from '@angular/router';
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

import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode, ConfigurationsetupService }
  from '@dxc-technology/halstack-angular';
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
  selector: 'app-error',
  templateUrl: './error.component.html',
  styleUrls: ['./error.component.scss']
})
export class ErrorComponent implements OnInit {
  forbiddenError = '';
  errorMessage = '';
  constructor(private activatedRoute: ActivatedRoute, public config: ConfigurationsetupService) { }

  ngOnInit() {
    this.activatedRoute.queryParams.subscribe(params => {
      const userId = params['staus'];
      this.errorMessage = params['message'];
    });

  }
}
