import { Component, OnInit, Input, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { IRequest, EMethod, ITextInputProperties, IFieldsBaseProperties, EFieldsType } from 'dxc-claims-lib';
import { LocalizationService } from './../helper.service';
import { List } from 'immutable';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

const resEditReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

@Component({
  selector: 'app-search-message-section',
  templateUrl: './search-message-section.component.html',
  styleUrls: ['./search-message-section.component.scss']
})
export class SearchMessageSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;

  getSearchTableSubscription: Subject<boolean> = new Subject();
  getAdminTableSubscription:Subject<boolean> = new Subject();
  getAdminTableSecondSubscription:Subject<boolean> = new Subject();
  getLocalResourceSecondSubscription: Subject<boolean> = new Subject();
  getLocalResourceSubscription: Subject<boolean> = new Subject();
  getLocalResourceThirdSubscription: Subject<boolean> = new Subject();
  getAdminTrackingResourceSubscription :Subject<boolean> = new Subject();
  getAdminTrackingResourceSecondSubscription :Subject<boolean> = new Subject();

  resourceEditRequest: IRequest = resEditReq;
  tempUrl: string;
  categoryMessage: { [key: string]: string };
  groupMessage: { [key: string]: string };
  fieldMessage: { [key: string]: string };
  categoryWidth: { [key: string]: string };
  adminTrackingMessage: {[key:string]:string};
  adminTrackingWidth:{[key:string]:string};
  groupWidth: { [key: string]: string };
  fieldWidth: { [key: string]: string };
  languageList: List<any>;
  searchTypeList: List<any>;
  showFieldCategory: boolean = false;
  showGroupCategory: boolean = false;
  showAdminTrackingPages: boolean = false;

  constructor(private helper: LocalizationService) {
    this.helper.resourceTypeOptions = 8;
    this.tempUrl = "localization/" + this.helper.languageCodeOptions.toString() + "/resourceitem/3/resourcetype/" + this.helper.resourceTypeOptions.toString();
    this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 3;
    this.parentFormGroup.get('selectedSearchType').setValue(1);
    this.categoryMessage = {
      resourceValue: this.resources.msgCategoryHeader.description
    }

    this.categoryWidth = {
      categoryResourceValue: "100%"
    }

    this.groupMessage = {
      resourceValue: this.resources.msgGroupHeader.description
    }

    this.groupWidth = {
      groupResourceValue: "100%"
    }

    this.fieldMessage = {
      resourceValue: this.resources.msgFieldHeader.description
    }

    this.adminTrackingMessage = {
      resourceValue: this.resources.msgAdminTableHeader.description
    }

    this.adminTrackingWidth = {
      adminTrackingResourceValue: "100%"
    }

    this.fieldWidth = {
      fieldResourceValue: "100%"
    }
    this.helper.claimsForm.controls.pageCategoryList.patchValue([]);
    this.helper.claimsForm.controls.searchGroupList.patchValue([]);
    this.helper.claimsForm.controls.messageList.patchValue([]);
    this.helper.getSearchTable(this.helper.languageCodeOptions.toString())
    .pipe(takeUntil(this.getSearchTableSubscription))
    .subscribe((response) => {
      this.helper.claimsForm.controls.pageCategoryList.patchValue(response);
    });
  }

  loadSearchResources(selectedValue) {
    if (selectedValue == 1) {
      this.showFieldCategory = false;
      this.showGroupCategory = false;
    }
    else if (selectedValue == 2) {
      this.showGroupCategory = true;
      this.showFieldCategory = false;
    }
    else if (selectedValue == 3) {
      this.showFieldCategory = true;
      this.showGroupCategory = true;
    }
    else if (selectedValue == 4) {
      this.showFieldCategory = false;
      this.showGroupCategory = false;
      this.showAdminTrackingPages = true;
      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getAdminTrackingTable(this.helper.languageCodeOptions.toString())
      .pipe(takeUntil(this.getAdminTableSubscription))
      .subscribe((response) => {
        this.helper.claimsForm.controls.adminTrackingTableList.patchValue(response);
      });
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.languageList = this.helper.languageOptions;
      this.searchTypeList = this.helper.searchTypeOptions;
    }
  }

  gridEventHandler(gridArg) {
    if(gridArg && gridArg.resourceKey && gridArg.resourceKey == 'srhAdministrativeTrackingSearch')
    {
      switch(this.parentFormGroup.get('selectedSearchType').value){
        case 1:
          this.showAdminTrackingPages = false;
          this.showFieldCategory= false;
          this.showGroupCategory = false;
          break;
        case 2:
          this.showAdminTrackingPages = true;
          this.showFieldCategory= false;
          this.showGroupCategory = true;
          break;
        case 3:
            this.showAdminTrackingPages = true;
            this.showFieldCategory= true;
            this.showGroupCategory = true;
            break;
      }
      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getAdminTrackingTable(this.helper.languageCodeOptions.toString())
      .pipe(takeUntil(this.getAdminTableSecondSubscription))
      .subscribe((response) => {
        this.helper.claimsForm.controls.adminTrackingTableList.patchValue(response);
      });
    }
    else if(gridArg && gridArg.resourceKey && gridArg.resourceKey != 'srhAdministrativeTrackingSearch' && gridArg.ResourceType == 7)
    {
      switch(this.parentFormGroup.get('selectedSearchType').value){
        case 1:
          this.showAdminTrackingPages = false;
          this.showFieldCategory= false;
          this.showGroupCategory = false;
          break;
        case 2:
          this.showAdminTrackingPages = false;
          this.showFieldCategory= false;
          this.showGroupCategory = true;
          break;
        case 3:
            this.showAdminTrackingPages = false;
            this.showFieldCategory= true;
            this.showGroupCategory = true;
            break;
      }
      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getSearchResources(this.helper.languageCodeOptions.toString(), 6, gridArg.tableId, '')
      .pipe(takeUntil(this.getLocalResourceThirdSubscription))
      .subscribe((response) => { // 6 corresponds to group
        this.helper.claimsForm.controls.searchGroupList.patchValue(response);
      });
    }
    if (gridArg && gridArg.ResourceType && gridArg.ResourceType == 7) // search category
    {
      this.helper.pageIdOptions = gridArg.tableId;
      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getSearchResources(this.helper.languageCodeOptions.toString(), 6, gridArg.tableId, '')
      .pipe(takeUntil(this.getLocalResourceSecondSubscription))
      .subscribe((response) => { // 6 corresponds to group
        this.helper.claimsForm.controls.searchGroupList.patchValue(response);
      });
    }
    else if (gridArg && gridArg.ResourceType && gridArg.ResourceType == 8) // admin track
    {
      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getAdminResources(this.helper.languageCodeOptions.toString(), 6, gridArg.tableId)
      .pipe(takeUntil(this.getAdminTrackingResourceSubscription))
      .subscribe((response) => { // 6 corresponds to group
        this.helper.claimsForm.controls.searchGroupList.patchValue(response);
      });
    }

    if (this.helper.claimsForm.controls.selectedSearchType.value == 3 && this.helper.pageIdOptions > 0 && gridArg && gridArg.ResourceType && gridArg.ResourceType == 6 && !this.showAdminTrackingPages) // search category
    {
      this.helper.searchNodeOptions = gridArg.displayCategory;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getSearchResources(this.helper.languageCodeOptions.toString(), 5, this.helper.pageIdOptions, gridArg.displayCategory)
      .pipe(takeUntil(this.getLocalResourceSubscription))
      .subscribe((response) => { // 5 corresponds to field
        this.helper.claimsForm.controls.messageList.patchValue(response);
      });
    }
    else if (this.helper.claimsForm.controls.selectedSearchType.value == 3 && this.helper.pageIdOptions > 0 && gridArg && gridArg.ResourceType && gridArg.ResourceType == 6 && this.showAdminTrackingPages) // admin track
    {
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getAdminResources(this.helper.languageCodeOptions.toString(), 5, gridArg.tableId)
      .pipe(takeUntil(this.getAdminTrackingResourceSecondSubscription))
      .subscribe((response) => { // 5 corresponds to field
        this.helper.claimsForm.controls.messageList.patchValue(response);
      });
    }
  }

  categoryResourceValue: ITextInputProperties = {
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
    valueProperty: 'tableId',
    disabled: false,
    readonly: false,
    label: 'resourceValue',
    style: '',
    visible: true,
    required: true,
    name: 'resourceValue',
    fieldType: EFieldsType.textInput,
  }

  groupResourceValue: ITextInputProperties = {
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
    valueProperty: 'ResourceId',
    disabled: false,
    readonly: false,
    label: 'resourceValue',
    style: '',
    visible: true,
    required: true,
    name: 'resourceValue',
    fieldType: EFieldsType.textInput,
  }

  fieldResourceValue: ITextInputProperties = {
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
    valueProperty: 'ResourceId',
    disabled: false,
    readonly: false,
    label: 'resourceValue',
    style: '',
    visible: true,
    required: true,
    name: 'resourceValue',
    fieldType: EFieldsType.textInput,
  }

  adminTrackingResourceValue: ITextInputProperties = {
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
    valueProperty: 'ResourceId',
    disabled: false,
    readonly: false,
    label: 'resourceValue',
    style: '',
    visible: true,
    required: true,
    name: 'resourceValue',
    fieldType: EFieldsType.textInput,
  }

  upsertCategoryFields: List<IFieldsBaseProperties> = List([
    this.categoryResourceValue
  ]);

  upsertGroupFields: List<IFieldsBaseProperties> = List([
    this.groupResourceValue
  ]);

  upsertMessageFields: List<IFieldsBaseProperties> = List([
    this.fieldResourceValue
  ]);

  upsertAdminTrackingFields: List<IFieldsBaseProperties> = List([
    this.fieldResourceValue
  ]);

  ngOnDestroy() {
    this.getAdminTableSubscription.next(true);
    this.getAdminTableSubscription.complete();
    this.getAdminTableSecondSubscription.next(true);
    this.getAdminTableSecondSubscription.complete();
    this.getSearchTableSubscription.next(true);
    this.getSearchTableSubscription.complete();
    this.getLocalResourceSubscription.next(true);
    this.getLocalResourceSubscription.complete();
    this.getLocalResourceSecondSubscription.next(true);
    this.getLocalResourceSecondSubscription.complete();
    this.getLocalResourceThirdSubscription.next(true);
    this.getLocalResourceThirdSubscription.complete();
    this.getAdminTrackingResourceSubscription.next(true);
    this.getAdminTrackingResourceSubscription.complete();
    this.getAdminTrackingResourceSecondSubscription.next(true);
    this.getAdminTrackingResourceSecondSubscription.complete();
  }
}