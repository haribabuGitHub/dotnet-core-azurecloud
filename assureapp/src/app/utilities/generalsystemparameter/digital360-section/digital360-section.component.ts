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

   

    if(this.parentFormGroup.get('useDigital360').value)
    {
      this.isDisabledControl = false;
      this.parentFormGroup.get('digital360Url').enable();
      this.parentFormGroup.get('digital360UserId').enable();
      this.parentFormGroup.get('digital360Password').enable();
      this.parentFormGroup.get('digital360OrganizationId').enable();
      this.parentFormGroup.get('digital360TemplateId').enable();
      this.parentFormGroup.get('eventTypeCode360').enable();
      this.parentFormGroup.get('eventStatusCode360').enable();
      this.parentFormGroup.get('departmentCode360').enable();
      this.parentFormGroup.get('policyLobCodeGC360').enable();
      this.parentFormGroup.get('claimTypeCodeGC360').enable();
      this.parentFormGroup.get('policyLobCodeVA360').enable();
      this.parentFormGroup.get('claimTypeCodeVA360').enable();
      this.parentFormGroup.get('claimStatusCode360').enable();

    }
    else{

      this.isDisabledControl = true;
      this.parentFormGroup.get('digital360Url').disable();
      this.parentFormGroup.get('digital360UserId').disable();
      this.parentFormGroup.get('digital360Password').disable();
      this.parentFormGroup.get('digital360OrganizationId').disable();
      this.parentFormGroup.get('digital360TemplateId').disable();
      this.parentFormGroup.get('eventTypeCode360').disable();
      this.parentFormGroup.get('eventStatusCode360').disable();
      this.parentFormGroup.get('departmentCode360').disable();
      this.parentFormGroup.get('policyLobCodeGC360').disable();
      this.parentFormGroup.get('claimTypeCodeGC360').disable();
      this.parentFormGroup.get('policyLobCodeVA360').disable();
      this.parentFormGroup.get('claimTypeCodeVA360').disable();
      this.parentFormGroup.get('claimStatusCode360').disable();
      
    }

    this.parentFormGroup.get('useDigital360').valueChanges.subscribe((val) => {
      if (val) {
        this.isDisabledControl = false;
      this.parentFormGroup.get('digital360Url').enable();
      this.parentFormGroup.get('digital360UserId').enable();
      this.parentFormGroup.get('digital360Password').enable();
      this.parentFormGroup.get('digital360OrganizationId').enable();
      this.parentFormGroup.get('digital360TemplateId').enable();
      this.parentFormGroup.get('eventTypeCode360').enable();
      this.parentFormGroup.get('eventStatusCode360').enable();
      this.parentFormGroup.get('departmentCode360').enable();
      this.parentFormGroup.get('policyLobCodeGC360').enable();
      this.parentFormGroup.get('claimTypeCodeGC360').enable();
      this.parentFormGroup.get('policyLobCodeVA360').enable();
      this.parentFormGroup.get('claimTypeCodeVA360').enable();
      this.parentFormGroup.get('claimStatusCode360').enable();
        
      } else {
       this.isDisabledControl = true;
       this.parentFormGroup.get('digital360Url').disable();
       this.parentFormGroup.get('digital360UserId').disable();
       this.parentFormGroup.get('digital360Password').disable();
       this.parentFormGroup.get('digital360OrganizationId').disable();
       this.parentFormGroup.get('digital360TemplateId').disable();
       this.parentFormGroup.get('eventTypeCode360').disable();
       this.parentFormGroup.get('eventStatusCode360').disable();
       this.parentFormGroup.get('departmentCode360').disable();
       this.parentFormGroup.get('policyLobCodeGC360').disable();
       this.parentFormGroup.get('claimTypeCodeGC360').disable();
       this.parentFormGroup.get('policyLobCodeVA360').disable();
       this.parentFormGroup.get('claimTypeCodeVA360').disable();
       this.parentFormGroup.get('claimStatusCode360').disable();

      }
    });
  }

}
