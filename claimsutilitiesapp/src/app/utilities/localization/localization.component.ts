import { Component, OnInit, ViewChild } from '@angular/core';
import { ConfigurationsetupService, ConfirmationDialogService, EMethod, IRequest, MessageService, ResizeService } from 'dxc-claims-lib';
import { FormBuilder, FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { delay } from 'rxjs/operators';
import { LocalizationService } from './helper.service';
import { Subscription } from 'rxjs';

const resEditReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

@Component({
  selector: 'app-localization',
  templateUrl: './localization.component.html',
  styleUrls: ['./localization.component.scss'],
  providers: [LocalizationService]
})

export class LocalizationComponent implements OnInit {

  public claimsForm: FormGroup;
  resources: any;
  isUpdatePermission: boolean;
  localizationSetupList: List<any>;
  currentSelectionSection: any;
  selectedSectionName = '';
  isFormDataLoaded = false;
  toolbarList: Array<any>;
  hideSection = false;
  size;
  private options:any;
  searchTerm = '';
  searchConfig = { separateWordSearch: false };
  languageList: List<any>;
  resourceEditRequest: IRequest = resEditReq;
  tempUrl: string;
  confrimDialogOffsubscriber: Subscription;
  @ViewChild('sectionwithcrudgrid', {static: false}) sectionWithCrudGrid: any;
  selectedType: number = 0;
  constructor(private fb: FormBuilder, private helper: LocalizationService,
    private config: ConfigurationsetupService,
    private messageService: MessageService, private resizeSvc: ResizeService, private confirmationDialogService: ConfirmationDialogService) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.size = x;
        if (x >= 2) {
          this.hideSection = false;
        } else {
          this.hideSection = true;
        }
      });
    this.isUpdatePermission = false;
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }

  ngOnInit() {
    this.toolbarList = [];
    this.claimsForm = this.helper.createFormBuilder();
    this.helper.getResource().subscribe((response) => {
      this.resources = response._embedded.pageResources;
      this.bindControlOptions(this.resources);
    });

    this.helper.getLocalizationSettings().subscribe((response) => {
      this.helper.setFormBuilder(response);
      this.bindControl(response);
      this.isFormDataLoaded = true;
      if (response._options && response._options.links) {
        const filteredValue = response._options.links.filter((x) => (x.rel.toLowerCase() === "save"));
        if (filteredValue.length > 0) {
          this.isUpdatePermission = true;
        }
      }
      this.selectedType = response.selectedLanguage;
      this.options = {
        title: this.config.configservice.Resource.confirmation,
        message: this.config.configservice.Resource.crudGridReloadConfirmationMsg,
        cancelText: this.config.configservice.Resource.cancelButtonText,
        confirmText: this.config.configservice.Resource.okayButtonText.toUpperCase()
      };
    });
  }

  selectedSection = (item) => {
    if(!(this.sectionWithCrudGrid && this.sectionWithCrudGrid.crudGridComponent && this.sectionWithCrudGrid.crudGridComponent.claimsForm.dirty)
    && !this.claimsForm.dirty){
      this.selectedSectionName = item.name;
      this.currentSelectionSection = Object.assign({}, item);
    }else{
      this.confirmationDialogService.confirm(this.options);
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.currentSelectionSection = Object.assign({}, item);
          this.selectedSectionName = item.name;
          this.MakeFormDirtyFalse();
        }else{
          this.currentSelectionSection = Object.assign({},this.currentSelectionSection);
          this.selectedSectionName = this.currentSelectionSection.name;
        }
      });
    }
    if (this.size < 2) { this.hideSection = true; }
  }

  bindControlOptions = (resource: { [key: string]: string }) => {
    this.localizationSetupList = this.helper.getLocalizationSetupList(resource);
    this.currentSelectionSection = this.localizationSetupList.get(0);
    this.selectedSectionName = this.currentSelectionSection.name;
  }

  bindControl(response) {
    this.languageList = response.languageList;
    this.helper.pageCategoryOptions = response.pageCategoryList;
    this.helper.searchGroupOptions = response.searchGroupList;
    this.helper.messageOptions = response.messageList;
    this.helper.resourceListOptions = response.resourceTypeList.sort((a,b) => a.label.localeCompare(b.label));;
    this.helper.localResourceListOptions = response.localResourceTypeList.sort((a,b) => a.label.localeCompare(b.label));
    this.helper.menuTypeListOptions = response.menuResourceTypeList;
    this.helper.searchTypeOptions = response.searchTypeList;
    this.helper.adminTrackingTableOptions = response.adminTrackingTableList;
  }

  loadLangResource(selectedLanguage) {
    if (this.claimsForm.dirty)
      this.ConfirmDataChange(selectedLanguage);
    else
    {
    this.loadLangResourceContinue(selectedLanguage);
    }
  }

  loadLangResourceContinue(selectedLanguage) {
    this.helper.languageCodeOptions = selectedLanguage;
    if (this.helper.resourceItemOptions == 0) {
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.tempUrl = "localization/" + selectedLanguage + "/resourceitem/0/resourcetype/" + this.helper.resourceTypeOptions.toString();
      this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
      this.helper.getGlobalResource(selectedLanguage.toString(), this.helper.resourceTypeOptions).subscribe((response) => {
        this.helper.claimsForm.controls.messageList.patchValue(response);
        this.MakeFormDirtyFalse();
      });
    }
    else if (this.helper.resourceItemOptions == 1) {
      this.tempUrl = "localization/" + selectedLanguage + "/resourceitem/1/resourcetype/" + this.helper.resourceTypeOptions.toString();
      this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
      this.helper.languageCodeOptions = selectedLanguage;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getLocalResources(selectedLanguage.toString(), this.helper.resourceTypeOptions, this.helper.pageIdOptions).subscribe((response) => {
        this.helper.claimsForm.controls.messageList.patchValue(response);
        this.MakeFormDirtyFalse();
      });
    }
    else if (this.helper.resourceItemOptions == 2) {
      this.helper.getMenuResource(selectedLanguage.toString(), this.helper.resourceTypeOptions).subscribe((response) => {
        this.helper.claimsForm.controls.menuResource.patchValue(response);
        this.MakeFormDirtyFalse();
      });
    }
    else if (this.helper.resourceItemOptions == 3) {
      this.tempUrl = "localization/" + selectedLanguage + "/resourceitem/3/resourcetype/" + this.helper.resourceTypeOptions.toString();
      this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);

      if (this.helper.resourceTypeOptions == 8) { // search category
        this.helper.claimsForm.controls.searchGroupList.patchValue([]);
        this.helper.claimsForm.controls.messageList.patchValue([]);
        this.helper.getSearchTable(this.helper.languageCodeOptions.toString()).subscribe((response) => {
          this.helper.claimsForm.controls.pageCategoryList.patchValue(response);
          this.MakeFormDirtyFalse();
        });
      }
      else if (this.helper.resourceTypeOptions == 8) // Admin tracking
      {
        this.helper.claimsForm.controls.searchGroupList.patchValue([]);
        this.helper.claimsForm.controls.messageList.patchValue([]);
        this.helper.getAdminTrackingTable(this.helper.languageCodeOptions.toString()).subscribe((response) => {
          this.helper.claimsForm.controls.pageCategoryList.patchValue(response);
          this.MakeFormDirtyFalse();
        });
      }
    }
    setTimeout(() => {
      this.MakeFormDirtyFalse();
    }, 100);
  }

  MakeFormDirtyFalse()
  {
    this.claimsForm.markAsPristine();
    this.claimsForm.markAsUntouched();
  }

  ConfirmDataChange = (selectedLanguage) => {
    const options = {
      title: this.resources.hdrconfirm.description,
      message: this.resources.confirmtxt.description,
      cancelText: this.resources.btncancel.description,
      confirmText: this.resources.btnok.description,
    };
    this.confirmationDialogService.confirm(options);
    this.confirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed) {
        this.MakeFormDirtyFalse();
        this.loadLangResourceContinue(selectedLanguage);
        this.selectedType = selectedLanguage;
      }
      else {
        this.setPreviousValue(this.selectedType);
      }
    });
  };

  setPreviousValue(selectedLanguage) {
    this.claimsForm.get('selectedLanguage').setValue(selectedLanguage);
  }
}