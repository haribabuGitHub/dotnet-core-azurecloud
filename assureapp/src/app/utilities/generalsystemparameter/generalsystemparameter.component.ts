import { RouteNavigationService } from './../../core/services/route-navigation.service';
import { GlobalSearchService } from './../../core/services/global-search.service';
import { MessageService, ResizeService, ConfigurationsetupService } from 'assureclaims-common';
import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { List } from 'immutable';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { GeneralsystemparameterService } from './helper.service';
import { delay } from 'rxjs/operators';
import { initialiseAgGridWithAngular1 } from 'ag-grid-community';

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
  isDivVisible = false;
  toolbarList: Array<any>;
  isformValid = true;
  isFormDataLoaded = false;
  systemSectionList: List<any>;
  employeeSectionList: List<any>;
  diaryTextSectionList: List<any>;
  assureClaimModuleSectionList: List<any>;
  thirdPartySectionList: List<any>;
  xybionBankOptions: List<any>;

  tabList = Tab;
  currentSelectionTab = '';
  currentSelectionSection;
  selectedSectionName = '';
  visible = false;
  size;
  hideSection = false;
  searchTerm = '';
  searchConfig = { separateWordSearch: false };

  @ViewChild('activationdialog', { read: ElementRef, static: false }) field: ElementRef;


  public generalsettingForm: FormGroup;


  constructor(private fb: FormBuilder, private helper: GeneralsystemparameterService,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private routeNavigationService: RouteNavigationService,
    private resizeSvc: ResizeService, private globalSearchService: GlobalSearchService) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.size = x;
        if (x > 2) {
          this.hideSection = false;
        } else {
          this.hideSection = true;
        }
      });
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }
  submit = (action) => {
    if (this.generalsettingForm.dirty) {

      if (this.generalsettingForm.invalid) {
        Object.keys(this.generalsettingForm.controls).forEach((key) => {
          if (this.generalsettingForm.controls[key].status !== 'VALID' && this.generalsettingForm.controls[key].errors != null) {
            if (this.generalsettingForm.controls[key].errors.required) {
              this.isformValid = false;
            }
          }
        });

        if (!this.isformValid) {
          this.messageService.Error(this.config.configservice.Resource.mandatoryFieldValidationUX);
          return false;
        }
      }

      const isValidForm = this.helper.validateform(this.generalsettingForm, this.resources);
      if (!isValidForm) {
        return false;
      }
      const setting = this.generalsettingForm.getRawValue();
      this.helper.save(setting, action).subscribe((response) => {

        if (response !== undefined && response !== null &&
          response.errors !== undefined && (response.errors === null ||
            response.errors.length === 0)) {
          this.generalsettingForm.markAsPristine();
          this.generalsettingForm.markAsUntouched();
          this.routeNavigationService.setFormCtrl(this.generalsettingForm);
          this.messageService.Success('Saved Successfully.');
        }
      });

    }

  }

  ngOnInit() {
    this.toolbarList = [{ rel: 'SAVE', title: 'Save'}];
    this.helper.getClaimDeletionUsers().subscribe((response) => {
      this.helper.ClaimDeletionToolUsers = response.availableUserGroups;
    });
    this.globalSearchService.searchTerm.subscribe((newValue: string) => {
      this.searchTerm = newValue;
    });
    this.generalsettingForm = this.helper.createFormBuilder();
    this.helper.getResource().subscribe((response) => {
      this.resources = response._embedded.pageResources;
      this.bindControlOptions(this.resources);
    });
    this.helper.getSettings().subscribe((response) => {
      this.helper.setFormBuilder(response);
      if (response._options && response._options.links) {
        this.toolbarList = [];
        response._options.links.forEach(link => {
          this.toolbarList.push(link);
        });
      }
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
    this.helper.claimLobListOption = response.claimLobList;
    this.helper.fasSystemOption = response.fasSystemList;
    this.helper.bankAccountOption = response.bankAccountList;
    this.helper.fasFileLocationOption = response.fasFileLocationList;
    this.helper.jurisInPolicyTrackingOption = response.jurisInPolicyTrackingList;
    this.helper.policySearchOptions = response.searchExternalPolicyList;
    this.helper.taskEmailNotificationOption = response.taskManagerEmailList;
    this.helper.notesOptions = response.ehnNotesSortOrderList;
    this.helper.finHistoryEvalListOption = response.finHistoryEvalList;
  }

  selectedSection = (item) => {
    this.selectedSectionName = item.name;
    this.searchTerm = '';
    if (this.size < 2) { this.hideSection = true; }
    const value = this.globalSearchService.searchValue;
    setTimeout(() => {
      this.searchTerm = value;
    }, 0);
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

  bindControlOptions = (resource: { [key: string]: string }) => {
    this.systemSectionList = this.helper.getsystemSectionList(resource);
    this.employeeSectionList = this.helper.getemployeeSectionList(resource);
    this.diaryTextSectionList = this.helper.getdDiaryTextSectionList(resource);
    this.assureClaimModuleSectionList = this.helper.getclaimModuleSectionList(resource);
    this.thirdPartySectionList = this.helper.getThidPartySectionList(resource);
    this.currentSelectionSection = this.systemSectionList.get(0);
    this.selectedSectionName = this.currentSelectionSection.name;
  }
}
