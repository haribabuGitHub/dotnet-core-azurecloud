import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { IRequest, EMethod, ITextInputProperties, IFieldsBaseProperties, EFieldsType, EAction, MessageService, DxcConfirmationDialogService, ConfigurationsetupService, Button } from '@dxc-technology/halstack-angular';
import { LocalizationService } from './../helper.service';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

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
export class LocalMessageSectionComponent implements OnInit, OnChanges {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;
  getMLPagesSubscription: Subject<boolean> = new Subject();
  getLocalResourceSubscription: Subject<boolean> = new Subject();
  getLocalResourceSubscriptionSecond: Subject<boolean> = new Subject();
  getMLPagesSubscriptionSecond: Subject<boolean> = new Subject();
  getPageSpecificSubscription: Subject<boolean> = new Subject();
  getUXMdiMenuSubscription: Subject<boolean> = new Subject();
  private options: any;

  gridToolbarList: List<Button>;
  previousSelectedPageValue: number;
  previousTypeValue: number = 1;
  message: { [key: string]: string };
  localResourceTypeList: List<any>;
  pageCategoryList: List<any>;
  pageSourceRquest: IRequest = pageSourceReq;
  resourceSourceRquest: IRequest = resSourceReq;
  resourceEditRequest: IRequest = resEditReq;
  tempUrl: string;
  saveResource: string;
  showMenu: boolean = false;

  constructor(private helper: LocalizationService,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private confirmationDialogService: DxcConfirmationDialogService) {
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 1;
    this.parentFormGroup.get('selectedLocalResourceTypeList').setValue(1);
    this.helper.resourceTypeOptions = this.parentFormGroup.get('selectedLocalResourceTypeList').value;
    this.tempUrl = "localization/" + this.helper.languageCodeOptions.toString() + "/resourceitem/1/resourcetype/" + this.helper.resourceTypeOptions.toString();
    this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
    this.parentFormGroup.get('selectedLanguage').enable();
    this.message = {
      resourceValue: this.resources.msgLocalHeader.description,
      label: this.resources.msgPageHeader.description
    }

    this.options = {
      title: this.resources.hdrconfirm.description,
      message: this.resources.confirmtxt.description,
      cancelText: this.resources.btncancel.description,
      confirmText: this.resources.btnok.description,
    };

    this.helper.resourceItemOptions = 1;
    this.helper.claimsForm.controls.pageCategoryList.patchValue([]);
    this.helper.claimsForm.controls.messageList.patchValue([]);
    this.helper.getMLPages(this.helper.languageCodeOptions.toString())
      .pipe(takeUntil(this.getMLPagesSubscription))
      .subscribe((response) => {
        this.pageCategoryList = response;
        this.helper.claimsForm.controls.pageCategoryList.patchValue(response);
        this.parentFormGroup.get('selectedPageCategoryList').setValue(response[0].value);
        this.previousSelectedPageValue = response[0].value;
        this.helper.claimsForm.controls.messageList.patchValue([]);
        this.helper.getLocalResources(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions, response[0].value)
          .pipe(takeUntil(this.getLocalResourceSubscriptionSecond))
          .subscribe((response) => {
            this.helper.claimsForm.controls.messageList.patchValue(response);
          });
      });
    if (this.updatePermission == true) {
      this.setGridToolbar();
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.localResourceTypeList = this.helper.localResourceListOptions;
    }
    if (changes.updatePermission && changes.updatePermission.currentValue !== changes.updatePermission.previousValue && changes.updatePermission.currentValue == true) {
      this.setGridToolbar();
    }
  }

  getLocalResources(selectedValue) {
    if (this.helper.claimsForm.dirty)
      this.ConfirmDataChange(selectedValue);
    else {
      this.previousSelectedPageValue = selectedValue;
      this.BindLocalResources(selectedValue);
    }
    this.parentFormGroup.get('selectedPageCategoryList').setValue(selectedValue);
  }

  ConfirmDataChange = (selectedValue) => {
    this.confirmationDialogService.confirm(this.options);
    this.confirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed) {
        this.helper.claimsForm.markAsPristine();
        this.helper.claimsForm.markAsUntouched();
        this.BindLocalResources(selectedValue);
        this.previousSelectedPageValue = selectedValue;
      }
      else {
        this.parentFormGroup.get('selectedPageCategoryList').setValue(this.previousSelectedPageValue);
      }
    });
  };

  BindLocalResources(selectedValue) {
    if (selectedValue && selectedValue > 0) {
      this.helper.pageIdOptions = selectedValue;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getLocalResources(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions, selectedValue)
        .pipe(takeUntil(this.getLocalResourceSubscription))
        .subscribe((response) => {
          this.helper.claimsForm.controls.messageList.patchValue(response);
          this.helper.claimsForm.markAsPristine();
          this.helper.claimsForm.markAsUntouched();
        });
    }
  }

  loadLocalTypeResources(selectedType) {
    if (this.helper.claimsForm.dirty) {
      this.confirmationDialogService.confirm(this.options);
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.helper.claimsForm.markAsPristine();
          this.helper.claimsForm.markAsUntouched();
          this.BindLocalTypeResources(selectedType);
          this.previousTypeValue = selectedType;
        }
        else {
          this.parentFormGroup.get('selectedLocalResourceTypeList').setValue(this.previousTypeValue);
        }
      });
    }
    else {
      this.previousTypeValue = selectedType;
      this.BindLocalTypeResources(selectedType);
    }
    this.parentFormGroup.get('selectedLocalResourceTypeList').setValue(selectedType);
  }

  BindLocalTypeResources(selectedType) {
    this.helper.resourceTypeOptions = selectedType;
    this.helper.claimsForm.controls.messageList.patchValue([]);
    this.helper.getLocalResources(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions, this.parentFormGroup.get('selectedPageCategoryList').value)
      .pipe(takeUntil(this.getMLPagesSubscriptionSecond))
      .subscribe((response) => {
        this.helper.claimsForm.controls.messageList.patchValue(response);
        this.helper.claimsForm.markAsPristine();
        this.helper.claimsForm.markAsUntouched();
      });
  }

  gridEventHandler(gridArg) {
    if (gridArg && gridArg.value && gridArg.value > 0) // Page specific Local Resource
    {
      this.helper.pageIdOptions = gridArg.value;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getLocalResources(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions, gridArg.value)
        .pipe(takeUntil(this.getPageSpecificSubscription))
        .subscribe((response) => {
          this.helper.claimsForm.controls.messageList.patchValue(response);
        });
    }
    else if (gridArg && gridArg.resourceType && gridArg.resourceType == 12) // UX MDI Menu Resource
    {
      this.helper.searchNodeOptions = gridArg.resourceKey;
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getUXMdiChildResource(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions, gridArg.resourceKey)
        .pipe(takeUntil(this.getUXMdiMenuSubscription))
        .subscribe((response) => {
          this.helper.claimsForm.controls.messageList.patchValue(response);
        });
    }
  }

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
    columnSize: 12,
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

  formControlUpdater = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.parentFormGroup.markAsPristine();
        this.parentFormGroup.markAsUntouched();
        this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
        this.helper.claimsForm.controls.messageList.patchValue([]);
        this.helper.getLocalResources(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions, this.parentFormGroup.get('selectedPageCategoryList').value)
          .pipe(takeUntil(this.getMLPagesSubscriptionSecond))
          .subscribe((response) => {
            this.helper.claimsForm.controls.messageList.patchValue(response);
          });
        break;
    }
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

  ngOnDestroy() {
    this.getMLPagesSubscription.next(true);
    this.getMLPagesSubscription.complete();
    this.getLocalResourceSubscription.next(true);
    this.getLocalResourceSubscription.complete();
    this.getLocalResourceSubscriptionSecond.next(true);
    this.getLocalResourceSubscriptionSecond.complete();
    this.getMLPagesSubscriptionSecond.next(true);
    this.getMLPagesSubscriptionSecond.complete();
    this.getPageSpecificSubscription.next(true);
    this.getPageSpecificSubscription.complete();
    this.getUXMdiMenuSubscription.next(true);
    this.getUXMdiMenuSubscription.complete();
  }

}