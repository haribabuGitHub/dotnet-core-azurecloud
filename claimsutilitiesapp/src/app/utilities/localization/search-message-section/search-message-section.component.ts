import { Component, OnInit, Input, SimpleChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { IRequest, EMethod, ITextInputProperties, IFieldsBaseProperties, EFieldsType, MessageService } from 'dxc-claims-lib';
import { LocalizationService } from './../helper.service';
import { List } from 'immutable';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { MatTab, MatTabGroup, MatTabHeader } from '@angular/material';
import { AssureCrudTableComponent } from 'dxc-claims-lib/lib/components/crud-table/crud-table.component';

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

  @ViewChild('tabs', { static: false }) tabs: MatTabGroup;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: AssureCrudTableComponent;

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
  searchTypeList: List<any>;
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
  constructor(private helper: LocalizationService, private messageService: MessageService,) {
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

        this.helper.claimsForm.controls.pageCategoryList.patchValue(centers);
        this.helper.claimsForm.get('searchCatName').setValue(centers[0].resourceValue);

        this.gridEventHandler(centers[0]);
      })
  }
  GroupChange(selectedValue) {
    var groupValue = this.helper.claimsForm.controls.searchGroupList.value;
    var gridArg = groupValue.filter(element => {
      return element.resourceValue == selectedValue;
    })
    this.gridEventHandler(gridArg[0]);
  }
  loadSearchResources(selectedValue) {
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
          // bind drop down
          this.helper.claimsForm.get('selectedAdminTrackType').setValue(response[0].tableId);
          this.helper.claimsForm.get('searchAdmTrackField').setValue(this.searchTableAdminTrack[0].resourceValue);
          this.gridEventHandler(response[0]);

        });
    }
    else {
      this.showAdminTrackingPages = false;
      var centers = this.searchTable.filter(element => {
        return element.tableId == selectedValue;
      });
      if(centers[0].resourceValue == null || centers[0].resourceValue == ''){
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
      this.gridEventHandler(centers[0]);
    }
  }
  loadAdminTrackSearchResources(selectedValue) {
    var centers = this.searchTableAdminTrack.filter(element => {
      return element.tableId == selectedValue;
    });
    this.helper.claimsForm.get('searchAdmTrackField').setValue(centers[0].resourceValue);
    this.gridEventHandler(centers[0]);
  }
  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.languageList = this.helper.languageOptions;
      this.searchTypeList = this.helper.searchTypeOptions;
    }
  }

  gridEventHandler(gridArg) {
    this.helper.claimsForm.get('groupOptionsList').setValue(gridArg.resourceValue);
    if (gridArg && gridArg.resourceKey && gridArg.resourceKey == 'srhAdministrativeTrackingSearch') {

      this.helper.claimsForm.controls.searchGroupList.patchValue([]);
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getAdminTrackingTable(this.helper.languageCodeOptions.toString())
        .pipe(takeUntil(this.getAdminTableSecondSubscription))
        .subscribe((response) => {
          this.helper.claimsForm.controls.adminTrackingTableList.patchValue(response);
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
        });
    }
    else if (this.helper.pageIdOptions > 0 && gridArg && gridArg.ResourceType && gridArg.ResourceType == 6 && this.showAdminTrackingPages) // admin track
    {
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getAdminResources(this.helper.languageCodeOptions.toString(), 5, gridArg.tableId)
        .pipe(takeUntil(this.getAdminTrackingResourceSecondSubscription))
        .subscribe((response) => { // 5 corresponds to field
          this.helper.claimsForm.controls.messageList.patchValue(response);
        });
    }
  }
  populateGroup(response) {
    this.groupOptions = [];
    this.groupOptions.splice(0, this.groupOptions.length);
    response.forEach(childObj => {
      this.groupOptions.push({ value: childObj.resourceValue, label: childObj.resourceValue, iconName: "table_view", key : childObj.resourceKey });
    });
    this.helper.claimsForm.get('groupOptionsList').setValue(this.groupOptions[0].value);
    this.gridEventHandler(response[0]);
  }
  saveSearchCatName(id) {
    if (id == 1) {
      var centers = this.searchTable.filter(element => {
        return element.tableId == this.helper.claimsForm.get('selectedSearchType').value;
      });
      centers[0].resourceValue = this.helper.claimsForm.get('searchCatName').value;
      if (centers[0].resourceValue == null || centers[0].resourceValue == '') {
        this.messageService.Error(this.resources.errblanksearchcat.description);
        return;
      }
    }
    if (id == 2) {
      var centers = this.searchTableAdminTrack.filter(element => {
        return element.tableId == this.helper.claimsForm.get('selectedAdminTrackType').value;
      });
      centers[0].resourceValue = this.helper.claimsForm.get('searchAdmTrackField').value;
      if (centers[0].resourceValue == null || centers[0].resourceValue == '') {
        this.messageService.Error(this.resources.errblankadtable.description);
        return;
      }
    }
    this.helper.saveLocalaizationResource(this.helper.languageCodeOptions.toString(), 3, 8, centers[0])
      .subscribe((response) => {
        if (response != null) {
          this.helper.claimsForm.markAsPristine();
          this.helper.claimsForm.markAsUntouched();
          this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
          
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

}