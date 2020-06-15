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
  selector: 'app-digital360-section',
  templateUrl: './digital360-section.component.html',
  styleUrls: ['./digital360-section.component.scss']
})
export class Digital360SectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = resourceRequest;
  eventTypeRequest = gridRequest;
  constructor() { }

  ngOnInit() {
  }

}
