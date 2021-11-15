import { Component, OnInit, Input, SimpleChanges, ViewEncapsulation } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LocalizationService } from './../helper.service';
import { List } from 'immutable';
import { Subject } from 'rxjs';
import { take, takeUntil } from 'rxjs/operators';
import { DxcConfirmationDialogService, EAction, EFieldsType, EMethod, IFieldsBaseProperties, IRequest, ITextInputProperties, MessageService, ConfigurationsetupService, Button } from '@dxc-technology/halstack-angular';

const resEditReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};


@Component({
  selector: 'app-menu-item-section',
  templateUrl: './menu-item-section.component.html',
  styleUrls: ['./menu-item-section.component.scss'],
  encapsulation: ViewEncapsulation.None
})
export class MenuItemSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;
  selectedMenuType = 11;
  getMenuSubscription: Subject<boolean> = new Subject();
  getMenuSubscriptionSecond: Subject<boolean> = new Subject();
  getMenuSubscriptionThird: Subject<boolean> = new Subject();
  resourceEditRequest: IRequest = resEditReq;
  tempUrl: string;
  mdiMenuSelctedRowValue: any;
  languageList: List<any>;
  menuResourceTypeList: List<any>;
  uxRootsHeader: { [key: string]: string };
  listOfMenu: { [key: string]: string };
  resourceInstance: any;
  toolbarList: List<Button>;
  gridToolbarList: List<Button>;
  formatColumns: {} = {};

  constructor(private helper: LocalizationService,
    private messageService: MessageService,
    private confirmationDialogService: DxcConfirmationDialogService,
    private config: ConfigurationsetupService,
  ) {
    this.helper.resourceTypeOptions = 12;
    this.tempUrl = "localization/" + this.helper.languageCodeOptions.toString() + "/resourceitem/2/resourcetype/" + this.helper.resourceTypeOptions.toString();
    this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
    this.formatColumns = {
      'resourceValue': {
        'type': 'link'
      }
    };
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 2;
    this.helper.resourceTypeOptions = 11;
    this.parentFormGroup.get('selectedLanguage').enable();
    this.uxRootsHeader = {
      resourceValue: this.resources.msgUxMdiRoots.description
    }
    this.toolbarList = List<Button>([{ rel: 'SAVE', title: this.resources.ttSave.description, iconName: 'save', order: 1 }]);
    this.listOfMenu = {
      resourceValue: this.resources.msgHeaderListMenu.description
    }

    this.helper.claimsForm.controls.uxMdiMenuList.patchValue([]);

    this.parentFormGroup.get('selectedMenuResourceType').setValue(11);
    this.helper.getMenuResource(this.helper.languageCodeOptions.toString(), 11)
      .pipe(takeUntil(this.getMenuSubscription))
      .subscribe((response) => {
        this.helper.claimsForm.controls.menuResource.patchValue(response);
      });
    if (this.updatePermission == true) {
      this.setGridToolbar();
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.languageList = this.helper.languageOptions;
      this.menuResourceTypeList = this.helper.menuTypeListOptions;
    }

    if (changes.updatePermission && changes.updatePermission.currentValue !== changes.updatePermission.previousValue && changes.updatePermission.currentValue == true) {
      this.setGridToolbar();
    }
  }

  loadLangResource(selectedLanguage) {
    this.helper.languageCodeOptions = selectedLanguage;
    this.helper.getMenuResource(selectedLanguage.toString(), this.helper.resourceTypeOptions)
      .pipe(takeUntil(this.getMenuSubscriptionSecond))
      .subscribe((response) => {
        this.helper.claimsForm.controls.menuResource.patchValue(response);
      });
  }

  loadMenuTypeResources(selectedValue) {
    if (this.helper.claimsForm.dirty)
      this.ConfirmDataChange(selectedValue);
    else {
      this.BindMenuTypeResources(selectedValue);
    }
    this.parentFormGroup.get('selectedMenuResourceType').setValue(selectedValue);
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
        this.BindMenuTypeResources(selectedType);
        this.selectedMenuType = selectedType;
      }
      else {
        this.parentFormGroup.get('selectedMenuResourceType').setValue(this.selectedMenuType);
      }
    });
  };

  BindMenuTypeResources(selectedValue) {
    this.helper.resourceTypeOptions = selectedValue;
    this.selectedMenuType = selectedValue;
    if (selectedValue == 11) {
      this.helper.getMenuResource(this.helper.languageCodeOptions.toString(), selectedValue)
        .pipe(takeUntil(this.getMenuSubscriptionThird))
        .subscribe((response) => {
          this.helper.claimsForm.controls.menuResource.patchValue(response);
          this.helper.claimsForm.markAsPristine();
          this.helper.claimsForm.markAsUntouched();
        });
    }
    else {
      this.helper.getUxMDIMenu(this.helper.languageCodeOptions.toString())
        .pipe(takeUntil(this.getMenuSubscriptionThird))
        .subscribe((response) => {
          this.mdiMenuSelctedRowValue = response[0];
          this.helper.claimsForm.controls.uxMdiMenuList.patchValue(response);
          this.helper.getUXMdiChildResource(this.helper.languageCodeOptions.toString(), 12, response[0].resourceKey)
            .pipe(take(1))
            .subscribe((response) => {
              this.helper.claimsForm.controls.uxMdiChildMenuList.patchValue(response);
            });
          this.helper.claimsForm.markAsPristine();
          this.helper.claimsForm.markAsUntouched();
        });


    }

  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.parentFormGroup.markAsPristine();
        this.parentFormGroup.markAsUntouched();
        this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
        if (this.helper.resourceTypeOptions == 11) {
          this.helper.getMenuResource(this.helper.languageCodeOptions.toString(), this.helper.resourceTypeOptions)
            .pipe(takeUntil(this.getMenuSubscriptionThird))
            .subscribe((response) => {
              this.helper.claimsForm.controls.menuResource.patchValue(response);
            });
        }
        else {
          this.helper.getUxMDIMenu(this.helper.languageCodeOptions.toString())
            .pipe(take(1))
            .subscribe((response) => {
              this.helper.claimsForm.controls.uxMdiMenuList.patchValue(response);
            });
          if (this.mdiMenuSelctedRowValue) {
            this.helper.getUXMdiChildResource(this.helper.languageCodeOptions.toString(), 12, this.mdiMenuSelctedRowValue.resourceKey)
              .pipe(take(1))
              .subscribe((response) => {
                this.helper.claimsForm.controls.uxMdiChildMenuList.patchValue(response);
              });
          }
        }
        break;
    }
  }

  saveMenuResource() {
    this.resourceInstance = {};
    this.resourceInstance.languageId = this.helper.languageCodeOptions;
    this.resourceInstance.resourceValue = this.helper.claimsForm.controls.menuResource.value;
    if (this.helper.claimsForm.dirty) {
      this.helper.saveLocalaizationResource(this.helper.languageCodeOptions.toString(), 2, this.helper.resourceTypeOptions, this.resourceInstance)
        .subscribe((response) => {
          if (response != null) {
            this.helper.claimsForm.markAsPristine();
            this.helper.claimsForm.markAsUntouched();
            this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
          }
        });
    }
  }

  gridEventHandler(gridArg) {
    if (gridArg && gridArg.resourceType && gridArg.resourceType == 12) {
      this.mdiMenuSelctedRowValue = gridArg;
      this.helper.getUXMdiChildResource(this.helper.languageCodeOptions.toString(), 12, gridArg.resourceKey)
        .pipe(takeUntil(this.getMenuSubscriptionThird))
        .subscribe((response) => {
          this.helper.claimsForm.controls.uxMdiChildMenuList.patchValue(response);
        });
    }
  }

  uxRootsMenu: ITextInputProperties = {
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

  uxListOfMenu: ITextInputProperties = {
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

  upsertRootsFields: List<IFieldsBaseProperties> = List([
    this.uxRootsMenu
  ]);

  upsertMenuFields: List<IFieldsBaseProperties> = List([
    this.uxListOfMenu
  ]);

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
    this.getMenuSubscription.next(true);
    this.getMenuSubscription.complete();
    this.getMenuSubscriptionSecond.next(true);
    this.getMenuSubscriptionSecond.complete();
    this.getMenuSubscriptionThird.next(true);
    this.getMenuSubscriptionThird.complete();
  }

}
