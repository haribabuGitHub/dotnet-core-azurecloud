import { Component, OnInit, Input, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { IRequest, EMethod, ITextInputProperties, IFieldsBaseProperties, EFieldsType } from 'dxc-claims-lib';
import { LocalizationService } from './../helper.service';

const pageSourceReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const resSourceReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const resEditReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

@Component({
  selector: 'app-local-message-section',
  templateUrl: './local-message-section.component.html',
  styleUrls: ['./local-message-section.component.scss']
})
export class LocalMessageSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  message: { [key: string]: string };
  resourceWidth: { [key: string]: string };
  pageListWidth: { [key: string]: string };
  localResourceTypeList: List<any>;
  pageCategoryList: List<any>;
  pageSourceRquest: IRequest = pageSourceReq;
  resourceSourceRquest: IRequest = resSourceReq;
  resourceEditRequest: IRequest = resEditReq;
  tempUrl: string;
  saveResource: string;
  showMenu: boolean = false;

  constructor(private helper: LocalizationService) {
   
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 1;
    this.helper.resourceTypeOptions = this.parentFormGroup.get('selectedResourceType').value;
    this.tempUrl = "localization/" + this.helper.languageCodeOptions.toString() + "/resourceitem/1/resourcetype/" + this.helper.resourceTypeOptions.toString();
    this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);

    this.message = {
      resourceValue: this.resources.msgLocalHeader.description,
      label: this.resources.msgPageHeader.description
    }

    this.resourceWidth = {
      resourceValue: "100%"
    }

    this.pageListWidth = {
      pageValue: "100%"
    }
    this.helper.resourceItemOptions = 1;
      this.helper.claimsForm.controls.pageCategoryList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getMLPages(this.helper.languageCodeOptions.toString()).subscribe((response) => {
        this.pageCategoryList = response;
         this.helper.claimsForm.controls.pageCategoryList.patchValue(response);
      this.parentFormGroup.get('selectedPageCategoryList').setValue(response[0].value);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getLocalResources(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions,response[0].value).subscribe((response) => {
        this.helper.claimsForm.controls.messageList.patchValue(response);
      });
      });
    //   if (this.helper.resourceTypeOptions == 12) {
    //   this.showMenu = true;
    //   this.helper.searchNodeOptions = "";
    //   this.helper.claimsForm.controls.pageCategoryList.patchValue([]);
    //   this.helper.claimsForm.controls.messageList.patchValue([]);
    //   this.helper.getUxMDIMenu(this.helper.languageCodeOptions.toString()).subscribe((response) => {
    //     this.helper.claimsForm.controls.pageCategoryList.patchValue(response);
    //   });
    // }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.localResourceTypeList = this.helper.localResourceListOptions;
    }
  }

  getLocalResources(selectedValue)
  {
    if (selectedValue && selectedValue > 0)
    {
      this.helper.pageIdOptions = selectedValue;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getLocalResources(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions,selectedValue).subscribe((response) => {
        this.helper.claimsForm.controls.messageList.patchValue(response);
      });
    }
  }

  loadLocalTypeResources(selectedType) {
    this.helper.resourceTypeOptions = selectedType;
    this.helper.claimsForm.controls.pageCategoryList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getMLPages(this.helper.languageCodeOptions.toString()).subscribe((response) => {
        this.pageCategoryList = response;
         this.helper.claimsForm.controls.pageCategoryList.patchValue(response);
      });
  }

  gridEventHandler(gridArg) {
    if (gridArg && gridArg.value && gridArg.value > 0) // Page specific Local Resource
    {
      this.helper.pageIdOptions = gridArg.value;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getLocalResources(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions, gridArg.value).subscribe((response) => {
        this.helper.claimsForm.controls.messageList.patchValue(response);
      });
    }
    else if (gridArg && gridArg.resourceType && gridArg.resourceType == 12) // UX MDI Menu Resource
    {
      this.helper.searchNodeOptions = gridArg.resourceKey;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getUXMdiChildResource(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions, gridArg.resourceKey).subscribe((response) => {
        this.helper.claimsForm.controls.messageList.patchValue(response);
      });
    }
  }

  // loadLangResource(selectedLanguage) {
  //   this.tempUrl = "localization/" + selectedLanguage + "/resourceitem/1/resourcetype/" + this.helper.resourceTypeOptions.toString();
  //   this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
  //   if (this.helper.resourceItemOptions == 1) {
  //     this.helper.languageCodeOptions = selectedLanguage;
  //     this.helper.claimsForm.controls.messageList.patchValue([]);
  //     this.helper.getLocalResources(selectedLanguage.toString(), this.helper.resourceTypeOptions, this.helper.pageIdOptions).subscribe((response) => {
  //       this.helper.claimsForm.controls.messageList.patchValue(response);
  //     });
  //   }
  //   else if (this.helper.resourceTypeOptions == 12) {
  //     this.helper.searchNodeOptions = "";
  //     this.helper.claimsForm.controls.messageList.patchValue([]);
  //     this.helper.claimsForm.controls.pageCategoryList.patchValue([]);
  //     this.helper.getUxMDIMenu(this.helper.languageCodeOptions.toString()).subscribe((response) => {
  //       this.helper.claimsForm.controls.pageCategoryList.patchValue(response);
  //     });
  //   }
  // }

  resourceValue: ITextInputProperties = {
    prefix: '',
    suffix: '',
    prefixIconSrc: '',
    suffixIconSrc: '',
    theme: 'light',
    multiline: false,
    invalid: false,
    assistiveText: '',
    margin: '',
    size: '',
    type: '',
    columnSize: 12,  //Default value is 3
    valueProperty: 'resourceId',
    disabled: false,
    readonly: false,
    label: 'resourceValue',
    style: '',
    visible: true,
    required: true,
    name: 'resourceValue',
    fieldType: EFieldsType.textInput,
  }

  pageValue: ITextInputProperties = {
    prefix: '',
    suffix: '',
    prefixIconSrc: '',
    suffixIconSrc: '',
    theme: 'light',
    multiline: false,
    invalid: false,
    assistiveText: '',
    margin: '',
    size: '',
    type: '',
    columnSize: 12,  //Default value is 3
    valueProperty: 'value',
    disabled: false,
    readonly: false,
    label: 'label',
    style: '',
    visible: true,
    required: true,
    name: 'label',
    fieldType: EFieldsType.textInput,
  }

  upsertMessageFields: List<IFieldsBaseProperties> = List([
    this.resourceValue
  ]);

  upsertPageFields: List<IFieldsBaseProperties> = List([
    this.pageValue
  ]);
}