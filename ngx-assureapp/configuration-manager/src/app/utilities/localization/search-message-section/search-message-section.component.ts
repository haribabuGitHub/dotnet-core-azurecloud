import { Component, OnInit, Input, SimpleChanges, ViewChild, OnChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { IRequest, EMethod, ITextInputProperties, IFieldsBaseProperties, EFieldsType, MessageService, DxcConfirmationDialogService, EAction, ConfigurationsetupService, Button } from '@dxc-technology/halstack-angular';
import { LocalizationService } from './../helper.service';
import { List } from 'immutable';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { MatTab, MatTabGroup, MatTabHeader } from '@angular/material/tabs';

const resEditReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

@Component({
  selector: 'app-search-message-section',
  templateUrl: './search-message-section.component.html',
  styleUrls: ['./search-message-section.component.scss']
})
export class SearchMessageSectionComponent implements OnInit, OnChanges {

  @ViewChild('tabs', { static: false }) tabs: MatTabGroup;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;

  getSearchTableSubscription: Subject<boolean> = new Subject();
  getAdminTableSubscription: Subject<boolean> = new Subject();
  getAdminTableSecondSubscription: Subject<boolean> = new Subject();
  getLocalResourceSecondSubscription: Subject<boolean> = new Subject();
  getLocalResourceSubscription: Subject<boolean> = new Subject();
  getLocalResourceThirdSubscription: Subject<boolean> = new Subject();
  getAdminTrackingResourceSubscription: Subject<boolean> = new Subject();
  getAdminTrackingResourceSecondSubscription: Subject<boolean> = new Subject();

  resourceEditRequest: IRequest = resEditReq;
  tempUrl: string;
  categoryMessage: { [key: string]: string };
  groupMessage: { [key: string]: string };
  fieldMessage: { [key: string]: string };
  adminTrackingMessage: { [key: string]: string };
  languageList: List<any>;
  showFieldCategory: boolean = false;
  showGroupCategory: boolean = false;
  showAdminTrackingPages: boolean = false;
  listObje: Array<any>;
  listAdmintrackObje: Array<any>;
  resourceInstance: any;
  hideSection = false;
  searchTable: any;
  searchTableAdminTrack: any;
  groupOptions: Array<any>;
  searchCat: number = 0;
  searchAdmCat: number = 0;
  searchGroupCat: number = 0;
  gridToolbarList: List<Button>;
  constructor(private helper: LocalizationService, private messageService: MessageService,
    private confirmationDialogService: DxcConfirmationDialogService,
    private config: ConfigurationsetupService) {
    this.helper.resourceTypeOptions = 8;
    this.tempUrl = "localization/" + this.helper.languageCodeOptions.toString() + "/resourceitem/3/resourcetype/" + this.helper.resourceTypeOptions.toString();
    this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
    if (this.updatePermission) {
      this.setGridToolbar();
    }
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 3;
    this.parentFormGroup.get('selectedSearchType').setValue(1);
    this.categoryMessage = {
      resourceValue: this.resources.msgCategoryHeader.description
    }
    this.parentFormGroup.get('selectedLanguage').enable();
    this.groupMessage = {
      resourceValue: this.resources.msgGroupHeader.description
    }

    this.fieldMessage = {
      resourceValue: this.resources.msgFieldHeader.description
    }

    this.adminTrackingMessage = {
      resourceValue: this.resources.msgAdminTableHeader.description
    }
    this.helper.claimsForm.controls.pageCategoryList.patchValue([]);
    this.helper.claimsForm.controls.searchGroupList.patchValue([]);
    this.helper.claimsForm.controls.messageList.patchValue([]);
    this.helper.getSearchTable(this.helper.languageCodeOptions.toString())
      .pipe(takeUntil(this.getSearchTableSubscription))
      .subscribe((response) => {
        this.searchTable = response;
        this.listObje = [];
        response.forEach(childObj => {
          this.listObje.push({ value: childObj.tableId, label: childObj.resourceValue, iconName: "category" });
        });
        let first = this.listObje[0].value;
        this.helper.claimsForm.get('selectedSearchType').setValue(first);
        var centers = response.filter(element => {
          return element.tableId == first;
        });
        this.searchCat = first;
        this.helper.claimsForm.controls.pageCategoryList.patchValue(centers);
        this.helper.claimsForm.get('searchCatName').setValue(centers[0].resourceValue);

        this.gridEventHandler(centers[0], true);
      })
  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
        if (this.showAdminTrackingPages) {
          this.loadAdminTrackSearchConfirm(this.searchAdmCat, true);
        }
        else {
          this.loadSearchResourceConfirm(this.searchCat, true);
        }
        break;
    }
  }

  GroupChange(selectedValue) {
    if (this.helper.claimsForm.dirty) {
      this.ConfirmDataChange(selectedValue, 'groupOptionsList', 3);
    }
    else {
      this.searchGroupCat = selectedValue;
      this.loadGroupConfirm(selectedValue, true);
    }
    this.parentFormGroup.get('groupOptionsList').setValue(selectedValue);
  }

  loadGroupConfirm(selectedValue, inFrom) {
    var groupValue = this.helper.claimsForm.controls.searchGroupList.value;
    var gridArg = groupValue.filter(element => {
      return element.resourceValue == selectedValue;
    })
    this.gridEventHandler(gridArg[0], inFrom);
  }

  loadSearchResources(selectedValue) {
    if (this.helper.claimsForm.dirty) {
      this.ConfirmDataChange(selectedValue, 'selectedSearchType', 1);
    }
    else {
      this.searchCat = selectedValue;
      this.loadSearchResourceConfirm(selectedValue, true);
    }
    this.parentFormGroup.get('selectedSearchType').setValue(selectedValue);
  }

  loadSearchResourceConfirm(selectedValue, inFrom) {
    this.groupOptions = Array<any>();
    if (selectedValue == 20) {
      this.showAdminTrackingPages = true;
      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      var centers = this.searchTable.filter(element => {
        return element.tableId == selectedValue;
      });
      this.helper.claimsForm.controls.pageCategoryList.patchValue(centers);
      this.helper.claimsForm.get('searchCatName').setValue(centers[0].resourceValue);
      this.helper.getAdminTrackingTable(this.helper.languageCodeOptions.toString())
        .pipe(takeUntil(this.getAdminTableSubscription))
        .subscribe((response) => {
          this.helper.claimsForm.controls.adminTrackingTableList.patchValue(response);
          this.listAdmintrackObje = [];
          response.forEach(childObj => {
            this.listAdmintrackObje.push({ value: childObj.tableId, label: childObj.tableName, iconName: "admin_panel_settings" });
          });
          this.searchTableAdminTrack = response;
          this.searchAdmCat = this.listAdmintrackObje[0].value;
          // bind drop down
          this.helper.claimsForm.get('selectedAdminTrackType').setValue(response[0].tableId);
          this.helper.claimsForm.get('searchAdmTrackField').setValue(this.searchTableAdminTrack[0].resourceValue);
          this.gridEventHandler(response[0], inFrom);

        });
    }
    else {
      this.showAdminTrackingPages = false;
      var centers = this.searchTable.filter(element => {
        return element.tableId == selectedValue;
      });
      if (centers[0].resourceValue == null || centers[0].resourceValue == '') {
        var older = this.listObje.filter(element => {
          return element.tableId == selectedValue;
        });
        centers[0].resourceValue = older[0].resourceValue;
      }
      this.helper.claimsForm.get('searchCatName').setValue(centers[0].resourceValue);
      this.helper.claimsForm.controls.pageCategoryList.patchValue(centers);
      this.helper.claimsForm.controls.adminTrackingTableList.patchValue([]);
      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.gridEventHandler(centers[0], inFrom);
    }
  }

  loadAdminTrackSearchResources(selectedValue) {
    if (this.helper.claimsForm.dirty) {
      this.ConfirmDataChange(selectedValue, 'selectedAdminTrackType', 2);
    }
    else {
      this.searchAdmCat = selectedValue;
      this.loadAdminTrackSearchConfirm(selectedValue, true);
    }
    this.parentFormGroup.get('selectedAdminTrackType').setValue(selectedValue);
  }

  loadAdminTrackSearchConfirm(selectedValue, inFrom) {
    var centers = this.searchTableAdminTrack.filter(element => {
      return element.tableId == selectedValue;
    });
    this.helper.claimsForm.get('searchAdmTrackField').setValue(centers[0].resourceValue);
    this.gridEventHandler(centers[0], inFrom);
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.languageList = this.helper.languageOptions;
    }
    if (changes.updatePermission && changes.updatePermission.currentValue !== changes.updatePermission.previousValue && changes.updatePermission.currentValue == true) {
      this.setGridToolbar();
    }
  }

  gridEventHandler(gridArg, infrom) {
    this.helper.claimsForm.get('groupOptionsList').setValue(gridArg.resourceValue);
    if (gridArg && gridArg.resourceKey && gridArg.resourceKey == 'srhAdministrativeTrackingSearch') {

      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getAdminTrackingTable(this.helper.languageCodeOptions.toString())
        .pipe(takeUntil(this.getAdminTableSecondSubscription))
        .subscribe((response) => {
          this.helper.claimsForm.controls.adminTrackingTableList.patchValue(response);
          if (infrom)
            this.markFormUnTouched();
        });
    }
    else if (gridArg && gridArg.resourceKey && gridArg.resourceKey != 'srhAdministrativeTrackingSearch' && gridArg.ResourceType == 7) {
      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getSearchResources(this.helper.languageCodeOptions.toString(), 6, gridArg.tableId, '')
        .pipe(takeUntil(this.getLocalResourceThirdSubscription))
        .subscribe((response) => { // 6 corresponds to group
          this.helper.claimsForm.controls.searchGroupList.patchValue(response);
          this.populateGroup(response);
          if (infrom)
            this.markFormUnTouched();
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
          this.populateGroup(response);
          if (infrom)
            this.markFormUnTouched();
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
          this.populateGroup(response);
          if (infrom)
            this.markFormUnTouched();
        });
      this.helper.claimsForm.get('groupOptionsList').setValue(gridArg.resourceValue);
    }

    if (this.helper.pageIdOptions > 0 && gridArg && gridArg.ResourceType && gridArg.ResourceType == 6 && !this.showAdminTrackingPages) // search category
    {
      this.helper.searchNodeOptions = gridArg.displayCategory;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getSearchResources(this.helper.languageCodeOptions.toString(), 5, this.helper.pageIdOptions, gridArg.displayCategory)
        .pipe(takeUntil(this.getLocalResourceSubscription))
        .subscribe((response) => { // 5 corresponds to field
          this.helper.claimsForm.controls.messageList.patchValue(response);
          if (infrom)
            this.markFormUnTouched();
        });
    }
    else if (this.helper.pageIdOptions > 0 && gridArg && gridArg.ResourceType && gridArg.ResourceType == 6 && this.showAdminTrackingPages) // admin track
    {
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getAdminResources(this.helper.languageCodeOptions.toString(), 5, gridArg.tableId)
        .pipe(takeUntil(this.getAdminTrackingResourceSecondSubscription))
        .subscribe((response) => { // 5 corresponds to field
          this.helper.claimsForm.controls.messageList.patchValue(response);
          if (infrom)
            this.markFormUnTouched();
        });
    }
  }

  populateGroup(response) {
    this.groupOptions = [];
    this.groupOptions.splice(0, this.groupOptions.length);
    response.forEach(childObj => {
      this.groupOptions.push({ value: childObj.resourceValue, label: childObj.resourceValue, iconName: "table_view", key: childObj.resourceKey });
    });
    this.helper.claimsForm.get('groupOptionsList').setValue(this.groupOptions[0].value);
    this.searchGroupCat = this.groupOptions[0].value;
    this.gridEventHandler(response[0], false);
  }

  saveSearchCatName(id) {
    var categoryId = "0";
    if (id == 1) {
      var centers = this.searchTable.filter(element => {
        return element.tableId == this.helper.claimsForm.get('selectedSearchType').value;
      });
      centers[0].resourceValue = this.helper.claimsForm.get('searchCatName').value;
      if (centers[0].resourceValue == null || centers[0].resourceValue == '') {
        this.messageService.Error(this.resources.errblanksearchcat.description);
        return;
      }
      categoryId = this.helper.claimsForm.get('selectedSearchType').value;
    }
    if (id == 2) {
      this.showAdminTrackingPages = true;
      var centers = this.searchTableAdminTrack.filter(element => {
        return element.tableId == this.helper.claimsForm.get('selectedAdminTrackType').value;
      });
      centers[0].resourceValue = this.helper.claimsForm.get('searchAdmTrackField').value;
      if (centers[0].resourceValue == null || centers[0].resourceValue == '') {
        this.messageService.Error(this.resources.errblankadtable.description);
        return;
      }
      categoryId = this.helper.claimsForm.get('selectedAdminTrackType').value;
    }
    this.helper.saveLocalaizationResource(this.helper.languageCodeOptions.toString(), 3, 8, centers[0])
      .subscribe((response) => {
        if (response != null) {
          this.helper.claimsForm.markAsPristine();
          this.helper.claimsForm.markAsUntouched();
          this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
          if (id == 1) {
            this.searchTable.find((item: { tableId: string; }) => item.tableId == categoryId).ResourceId = response.resourceId;
          }
          if (id == 2) {
            this.searchTableAdminTrack.find((item: { tableId: string; }) => item.tableId == categoryId).ResourceId = response.resourceId;
          }
        }
      });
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

  ngAfterViewInit() {
    if (this.tabs) {
      this.tabs._handleClick = this.interceptTabChange.bind(this);
    }
  }

  private interceptTabChange(tab: MatTab, tabHeader: MatTabHeader, idx: number) {
    MatTabGroup.prototype._handleClick.apply(this.tabs, arguments);
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }

  ConfirmDataChange = (selectedVal, CtrlName, onType) => {
    const options = {
      title: this.resources.hdrconfirm.description,
      message: this.resources.confirmtxt.description,
      cancelText: this.resources.btncancel.description,
      confirmText: this.resources.btnok.description,
    };
    this.confirmationDialogService.confirm(options);
    this.confirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed) {
        switch (onType) {
          case 1:
            this.searchCat = selectedVal;
            this.loadSearchResourceConfirm(selectedVal, true);
            break;
          case 2:
            this.searchAdmCat = selectedVal;
            this.loadAdminTrackSearchConfirm(selectedVal, true);
            break;
          case 3:
            this.searchGroupCat = selectedVal;
            this.loadGroupConfirm(selectedVal, true);
            break;
        }
      }
      else {
        switch (onType) {
          case 1:
            this.setPreviousValue(this.searchCat, CtrlName);
            break;
          case 2:
            this.setPreviousValue(this.searchAdmCat, CtrlName);
            break;
          case 3:
            this.setPreviousValue(this.searchGroupCat, CtrlName);
            break;
        }
      }
    });
  };

  setPreviousValue(selectedVal, CtrlName) {
    this.helper.claimsForm.get(CtrlName).setValue(selectedVal);
  }

  markFormUnTouched() {
    this.helper.claimsForm.markAsPristine();
    this.helper.claimsForm.markAsUntouched();
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'edit',
        title: this.config.configservice.Resources?.gridRowEdit?.description,
        iconName: 'mode_edit',
        label: this.config.configservice.Resources?.gridRowEdit?.description,
        request: this.resourceEditRequest,
        order: 1,
        accessKey: "e"
      }]);
  }
}