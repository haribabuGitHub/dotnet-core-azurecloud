import { IRequest, EMethod, Mode, GridMode, ELookupType } from 'assureclaims-common';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { GeneralsystemparameterService } from '../helper.service';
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
  claimLobListOption: any;
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {

   

    if(this.parentFormGroup.get('useScope').value)
    {
      
     // this.parentFormGroup.get('enableSingleuser').enable();
     this.parentFormGroup.get('scopeUrl').enable();
     this.parentFormGroup.get('eventTypeCode').enable();
     this.parentFormGroup.get('eventStatusCode').enable();
     this.parentFormGroup.get('departmentCode').enable();
     this.parentFormGroup.get('createClaim').enable();


    }

    else 
    {
      this.parentFormGroup.get('scopeUrl').disable();
      this.parentFormGroup.get('eventTypeCode').disable();
      this.parentFormGroup.get('eventStatusCode').disable();
      this.parentFormGroup.get('departmentCode').disable();
      this.parentFormGroup.get('createClaim').disable();
      this.parentFormGroup.get('claimLob').disable();
      this.parentFormGroup.get('policyLobCode').disable();
      this.parentFormGroup.get('claimTypeCode').disable();
      this.parentFormGroup.get('claimStatusCode').disable();
      


    }

    this.parentFormGroup.get('useScope').valueChanges.subscribe((val) => {
      if (val) {
        //this.parentFormGroup.get('stratawareUserName').enable();
        this.parentFormGroup.get('scopeUrl').enable();
     this.parentFormGroup.get('eventTypeCode').enable();
     this.parentFormGroup.get('eventStatusCode').enable();
     this.parentFormGroup.get('departmentCode').enable();
     this.parentFormGroup.get('createClaim').enable();
      }
      else{
        this.parentFormGroup.get('scopeUrl').disable();
      this.parentFormGroup.get('eventTypeCode').disable();
      this.parentFormGroup.get('eventStatusCode').disable();
      this.parentFormGroup.get('departmentCode').disable();
      this.parentFormGroup.get('createClaim').setValue(false);
      this.parentFormGroup.get('createClaim').disable();
      this.parentFormGroup.get('claimLob').disable();
      this.parentFormGroup.get('policyLobCode').disable();
      this.parentFormGroup.get('claimTypeCode').disable();
      this.parentFormGroup.get('claimStatusCode').disable();
        //this.parentFormGroup.get('stratawareUserName').disable();
      }
    });


    if(this.parentFormGroup.get('createClaim').value)
    {
      this.parentFormGroup.get('claimLob').enable();
        this.parentFormGroup.get('policyLobCode').enable();
        this.parentFormGroup.get('claimTypeCode').enable();
        this.parentFormGroup.get('claimStatusCode').enable();
    }

    else 
    {

      this.parentFormGroup.get('claimLob').disable();
      this.parentFormGroup.get('policyLobCode').disable();
      this.parentFormGroup.get('claimTypeCode').disable();
      this.parentFormGroup.get('claimStatusCode').disable();
    }
    this.parentFormGroup.get('createClaim').valueChanges.subscribe((val) => {
      if (val) {
        //this.parentFormGroup.get('enableSingleuser').enable();
        this.parentFormGroup.get('claimLob').enable();
        this.parentFormGroup.get('policyLobCode').enable();
        this.parentFormGroup.get('claimTypeCode').enable();
        this.parentFormGroup.get('claimStatusCode').enable();
      }
      else{
        this.parentFormGroup.get('claimLob').disable();
      this.parentFormGroup.get('policyLobCode').disable();
      this.parentFormGroup.get('claimTypeCode').disable();
      this.parentFormGroup.get('claimStatusCode').disable();


      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.claimLobListOption = this.helper.claimLobListOption;
      
    }
    else
    {
      this.claimLobListOption = this.helper.claimLobListOption;
      

    }
  }
 
}
