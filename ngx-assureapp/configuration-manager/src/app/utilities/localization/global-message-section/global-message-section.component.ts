import { Component, OnInit, Input, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { LocalizationService } from './../helper.service';
import { IRequest, EMethod, ITextAreaInputProperties, IFieldsBaseProperties, EFieldsType, EAction, MessageService, DxcConfirmationDialogService, ConfigurationsetupService, Button } from '@dxc-technology/halstack-angular';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

const resEditReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

@Component({
  selector: 'app-global-message-section',
  templateUrl: './global-message-section.component.html',
  styleUrls: ['./global-message-section.component.scss']
})
export class GlobalMessageSectionComponent implements OnInit {
  globalResourceSubscription: Subject<boolean> = new Subject();
  globalTypeSubscription: Subject<boolean> = new Subject();

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;

  message: { [key: string]: string };
  previosuSelectedType: number = 1;
  resourceTypeList: List<any>;
  resourceEditRequest: IRequest = resEditReq;
  tempUrl: string;
  saveResource: string;
  resourceType: string;
  gridToolbarList: List<Button>;
  constructor(private helper: LocalizationService,
    private messageService: MessageService,
    private confirmationDialogService: DxcConfirmationDialogService,
    private config: ConfigurationsetupService) {
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 0;
    this.parentFormGroup.get('selectedResourceType').setValue(1);
    this.helper.resourceTypeOptions = this.parentFormGroup.get('selectedResourceType').value;
    this.tempUrl = "localization/" + this.helper.languageCodeOptions.toString() + "/resourceitem/0/resourcetype/" + this.helper.resourceTypeOptions;
    this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
    this.parentFormGroup.get('selectedLanguage').enable();
    this.message = {
      resourceValue: this.resources.msgGlobalHeader.description
    }

    if (this.helper.resourceItemOptions == 0) {
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getGlobalResource(this.helper.languageCodeOptions.toString(), this.parentFormGroup.get('selectedResourceType').value)
        .pipe(takeUntil(this.globalResourceSubscription))
        .subscribe((response) => {
          this.helper.claimsForm.controls.messageList.patchValue(response);
        });
    }

    if (this.updatePermission == true) {
      this.setGridToolbar();
    }
  }

  loadGlobalTypeResources(selectedType) {
    if (this.helper.claimsForm.dirty)
      this.ConfirmDataChange(selectedType);
    else {
      this.previosuSelectedType = selectedType;
      this.BindGlobalTypeResources(selectedType);
    }
    this.parentFormGroup.get('selectedResourceType').setValue(selectedType);
  }

  ConfirmDataChange = (selectedType) => {
    const options = {
      title: this.resources.hdrconfirm.description,
      message: this.resources.confirmtxt.description,
      cancelText: this.resources.btncancel.description,
      confirmText: this.resources.btnok.description,
    };
    this.confirmationDialogService.confirm(options);
    this.confirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed) {
        this.helper.claimsForm.markAsPristine();
        this.helper.claimsForm.markAsUntouched();
        this.BindGlobalTypeResources(selectedType);
        this.previosuSelectedType = selectedType;
      }
      else {
        this.parentFormGroup.get('selectedResourceType').setValue(this.previosuSelectedType);
      }
    });
  };

  BindGlobalTypeResources(selectedType) {
    this.helper.resourceTypeOptions = selectedType;
    this.helper.claimsForm.controls.messageList.patchValue([]);
    this.tempUrl = "localization/" + this.helper.languageCodeOptions + "/resourceitem/0/resourcetype/" + selectedType.toString();
    this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
    this.helper.getGlobalResource(this.helper.languageCodeOptions.toString(), selectedType)
      .pipe(takeUntil(this.globalTypeSubscription))
      .subscribe((response) => {
        this.helper.claimsForm.controls.messageList.patchValue(response);
        this.helper.claimsForm.markAsPristine();
        this.helper.claimsForm.markAsUntouched();
      });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.resourceTypeList = this.helper.resourceListOptions;
    }
    if (changes.updatePermission && changes.updatePermission.currentValue !== changes.updatePermission.previousValue && changes.updatePermission.currentValue == true) {
      this.setGridToolbar();
    }
  }

  resourceValue: ITextAreaInputProperties = {
    id: '',
    columnSize: 12,  //Default value is 3
    autosizeMaxRows: 5,
    autosizeMinRows: 2,
    textareaAutosize: true,
    value: '',
    valueProperty: 'resourceId',
    disabled: false,
    readonly: false,
    label: 'resourceValue',
    style: '',
    visible: true,
    required: true,
    name: 'resourceValue',
    fieldType: EFieldsType.textArea,
    maxLength: 100,
    size: 'fillParent'
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.resourceValue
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
        this.tempUrl = "localization/" + this.helper.languageCodeOptions + "/resourceitem/0/resourcetype/" + this.helper.resourceTypeOptions.toString();
        this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
        this.helper.getGlobalResource(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions)
          .pipe(takeUntil(this.globalTypeSubscription))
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
    this.globalResourceSubscription.next(true)
    this.globalResourceSubscription.complete()
    this.globalTypeSubscription.next(true)
    this.globalTypeSubscription.complete()
  }
}