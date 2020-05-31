import { Component, OnInit } from '@angular/core';
import { List } from 'immutable';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode } from 'assureclaims-common';
import { HttpParams } from '@angular/common/http';
import { GeneralsystemparameterService } from './helper.service';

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
  selector: 'app-generalsystemparameter',
  templateUrl: './generalsystemparameter.component.html',
  styleUrls: ['./generalsystemparameter.component.scss'],
  providers: [GeneralsystemparameterService]
})
export class GeneralsystemparameterComponent implements OnInit {
  systemSectionList: List<any>;
  employeeSectionList: List<any>;
  diaryTextSectionList: List<any>;
  assureClaimModuleSectionList: List<any>;
  thirdPartySectionList: List<any>;
  licenceOptions: List<any>;
  orghLevel: List<any>;
  noteSortOptions: List<any>;
  xybionBankOptions: List<any>;
  bankOptions: List<any>;
  rateOrgLevel: List<any>;
  selectedSectionName = 'claimsetting';

  constructor(private fb: FormBuilder, private helper: GeneralsystemparameterService) { }
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  canvasDocumentModelRequest = gridRequest;
  resourceRequest = resourceRequest;
  public generalsettingForm: FormGroup;

  submit = () => {

  }

  ngOnInit() {
    this.generalsettingForm = this.helper.createFormBuilder();
    this.helper.getSettings().subscribe((response) => {
      this.helper.setFormBuilder(response);
    });

    debugger;
    this.systemSectionList = this.helper.getOptions('systemSectionList');
    this.employeeSectionList = this.helper.getOptions('employeeSectionList');
    this.diaryTextSectionList = this.helper.getOptions('diaryTextSectionList');
    this.assureClaimModuleSectionList = this.helper.getOptions('assureClaimModuleSectionList');
    this.thirdPartySectionList = this.helper.getOptions('thirdPartySectionList');
    this.licenceOptions = this.helper.getOptions('licenceOptions');
    this.orghLevel = this.helper.getOptions('orghLevel');
    this.orghLevel = this.helper.getOptions('orghLevel');
    this.noteSortOptions = this.helper.getOptions('noteSortOptions');
  }

  selectedSection = (item) => {
    this.selectedSectionName = item.name;
  }

  onChange = () => {

  }
}
