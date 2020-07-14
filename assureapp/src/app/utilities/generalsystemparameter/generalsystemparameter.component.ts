import { MessageService } from 'assureclaims-common';
import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { List } from 'immutable';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { GeneralsystemparameterService } from './helper.service';
import { EventEmitter } from 'protractor';

enum Tab {
  system,
  employee,
  diarytext,
  claimmodule,
  thirdpartymodule
}

@Component({
  selector: 'app-generalsystemparameter',
  templateUrl: './generalsystemparameter.component.html',
  styleUrls: ['./generalsystemparameter.component.scss'],
  providers: [GeneralsystemparameterService]
})
export class GeneralsystemparameterComponent implements OnInit {
  resources: any;
  isFormDataLoaded = false;
  systemSectionList: List<any>;
  employeeSectionList: List<any>;
  diaryTextSectionList: List<any>;
  assureClaimModuleSectionList: List<any>;
  thirdPartySectionList: List<any>;
  xybionBankOptions: List<any>;
  bankOptions: List<any>;
  rateOrgLevel: List<any>;
  tabList = Tab;
  currentSelectionTab = '';
  currentSelectionSection;
  selectedSectionName = '';
  visible = false;

  @ViewChild('activationdialog', { read: ElementRef, static: false }) field: ElementRef;


  public generalsettingForm: FormGroup;


  constructor(private fb: FormBuilder, private helper: GeneralsystemparameterService,
    private messageService: MessageService) { }

  submit = () => {
    const setting = this.generalsettingForm.getRawValue();
    this.helper.save(setting).subscribe((response) => {

      if (response !== undefined &&
        response.errors !== undefined &&
        response.errors.length === 0) {
        this.generalsettingForm.markAsPristine();
        this.generalsettingForm.markAsUntouched();
        this.messageService.Success('Saved Successfully.');
      }
    });
  }

  ngOnInit() {
    this.bindControlOptions();
    this.generalsettingForm = this.helper.createFormBuilder();
    this.helper.getResource().subscribe((response) => {
      this.resources = response;
    });
    this.helper.getSettings().subscribe((response) => {
      this.helper.setFormBuilder(response);
      this.bindControl(response);
      this.isFormDataLoaded = true;
    });

    this.visible = true;
  }
  bindControl(response) {
    this.helper.AutoPopulateClaimDateRptOption = response.autoPopulateClaimDateRptList;
    this.helper.orghLevelOptions = response.orgLevelList;
    this.helper.licenceOptions = response.incidentCollectionList;
    this.helper.assignAdjusterOption = response.autoAssignAdjusterList;
    this.helper.policySearchOptions = response.searchExternalPolicyList;
    this.helper.taskEmailNotificationOption = response.taskManagerEmailList;
    this.helper.notesOptions = response.ehnNotesSortOrderList;
  }

  selectedSection = (item) => {
    this.selectedSectionName = item.name;
  }

  onChange = () => {

  }

  tabSelection = (currentTab) => {
    switch (currentTab.index) {
      case this.tabList.system:
        this.currentSelectionSection = this.systemSectionList.get(0);
        break;
      case this.tabList.employee:
        this.currentSelectionSection = this.employeeSectionList.get(0);
        break;
      case this.tabList.diarytext:
        this.currentSelectionSection = this.diaryTextSectionList.get(0);
        break;
      case this.tabList.claimmodule:
        this.currentSelectionSection = this.assureClaimModuleSectionList.get(0);
        break;
      case this.tabList.thirdpartymodule:
        this.currentSelectionSection = this.thirdPartySectionList.get(0);
        break;
      default:
        break;
    }
    this.selectedSectionName = this.currentSelectionSection.name;
  }

  bindControlOptions = () => {
    this.systemSectionList = this.helper.getsystemSectionList();
    this.employeeSectionList = this.helper.getemployeeSectionList();
    this.diaryTextSectionList = this.helper.getdDiaryTextSectionList();
    this.assureClaimModuleSectionList = this.helper.getclaimModuleSectionList();
    this.thirdPartySectionList = this.helper.getThidPartySectionList();

    this.currentSelectionSection = this.systemSectionList.get(0);
    this.selectedSectionName = this.currentSelectionSection.name;
  }
}
