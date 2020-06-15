import { IRequest, EMethod, Mode, GridMode, ELookupType } from 'assureclaims-common';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import { HttpParams } from '@angular/common/http';
const gridRequest: IRequest = {
  url: '/RiskmasterAPI/codes/list',
  methodtype: EMethod.POST,
  params: new HttpParams()
    .set('gridId', 'codelookuptext1')
    .set('start', '0')
    .set('view', 'user'),
};

const resourceRequest: IRequest = {
  url: '/RiskmasterAPI/resources/pages/9122',
  methodtype: EMethod.GET
};


@Component({
  selector: 'app-scope-section',
  templateUrl: './scope-section.component.html',
  styleUrls: ['./scope-section.component.scss']
})
export class ScopeSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  canvasDocumentModelRequest = gridRequest;
  resourceRequest = resourceRequest;
  constructor() { }

  ngOnInit() {
  }

}
