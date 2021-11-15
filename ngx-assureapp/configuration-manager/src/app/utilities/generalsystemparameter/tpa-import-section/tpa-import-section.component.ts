import { GeneralsystemparameterService } from './../helper.service';
import {
  IRequest, EMethod, tpacodemappingURL, tpacodemappingdeleteURL, EFieldsType, IFieldsBaseProperties,
  ITextInputProperties, EAction, MessageService, ConfigurationsetupService, DefaultColumnSize, Button
} from '@dxc-technology/halstack-angular';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { List } from 'immutable';
import { Subscription } from 'rxjs'
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';
// <!-- Need Changes-->
const TPAReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const TPACreateReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

const TPADeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

interface tableData {
  id: number,
  TPASystemName: string
}

const CUSTOMER_DATA: tableData[] = [
  { id: 1, TPASystemName: 'Ratnesh' },
  { id: 2, TPASystemName: 'Zing' },
  { id: 3, TPASystemName: 'Greg' },
  { id: 4, TPASystemName: 'Sana' },
  { id: 5, TPASystemName: 'Neha' },
  { id: 6, TPASystemName: 'Kiran' },
  { id: 7, TPASystemName: 'John' },
  { id: 8, TPASystemName: 'Engliue' },
  { id: 9, TPASystemName: 'Marina' },
  { id: 10, TPASystemName: 'Vivek' },
];


@Component({
  selector: 'app-tpa-import-section',
  templateUrl: './tpa-import-section.component.html',
  styleUrls: ['./tpa-import-section.component.scss']
})
export class TpaImportSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  tpaReq: IRequest = TPAReq;
  tpaCreateReq: IRequest = TPACreateReq;
  tpadeleteRequest: IRequest = TPADeleteRequest;
  message: { [key: string]: string };
  isformValid = true;
  saveGeneralSystemDataSubscription: Subscription;
  isFromSaveTPAGrid = false;
  gridToolbarList: List<Button> = List<Button>();
  columns = ['tpaSystemName', 'tpaName'];

  private dataLoaded: boolean;
  private tableData: any;
  private yourMessage = [];

  constructor(private helper: GeneralsystemparameterService, private messageService: MessageService,
    private config: ConfigurationsetupService) {
    let url = '';
    //const tpaURL = this.tpaReq.url;
    this.tpaReq.url = this.helper.getUtilityPath(tpacodemappingURL);
    //const tpaCreateReq = this.tpaCreateReq.url;
    this.tpaCreateReq.url = this.helper.getUtilityPath(tpacodemappingURL);
    //const tpadeleteRequest = this.tpadeleteRequest.url;
    this.tpadeleteRequest.url = this.helper.getUtilityPath(tpacodemappingdeleteURL);
    this.setGridToolbar();
  }

  ngOnInit() {
    this.tableData = CUSTOMER_DATA;
    this.dataLoaded = true;
    this.message = {
      deleteSuccess: this.resources.deleteSuccessMsg.description,
      saveSuccess: this.resources.saveSuccessMsg.description,
      tpaSystemName: this.resources.tpaSystemName.description,
      tpaName: this.resources.tpaName.description,
      action: this.resources.action.description
    }
  }

  tpaSystemNameField: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'tpaSystemName',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'tpaSystemName',
    style: '',
    visible: true,
    required: true,
    name: 'tpaSystemName',
    fieldType: EFieldsType.textInput,
    invalid: false,
    multiline: false,
    columnSize: DefaultColumnSize
  };

  tpaNameField: ITextInputProperties = {
    theme: 'light',
    valueProperty: 'tpaName',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'tpaName',
    style: '',
    visible: true,
    required: true,
    name: 'tpaName',
    fieldType: EFieldsType.textInput,
    invalid: false,
    multiline: false,
    columnSize: DefaultColumnSize
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.tpaSystemNameField,
    this.tpaNameField,
  ]);

  private action(row: any) {
    if (row.operation === 'updated') {
      ///this.update(row); // This is your update call to API
      this.yourMessage.push('success', this.resources.saveSuccessMsg.description) // Show update success notification
      this.yourMessage = []; // make sure you empty it
    }

    if (row.operation === 'deleted') {
      ///this.delete(row.id); // This is your delete call to API
      this.yourMessage.push('success', this.resources.deleteSuccessMsg.description) // Show delete success notification
      this.yourMessage = []; // make sure you empty it
    }
  }

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        if (!this.isFromSaveTPAGrid) {
          this.submit();
        } else {
          this.parentFormGroup.markAsPristine();
          this.parentFormGroup.markAsUntouched();
          this.messageService.Success(this.resources.saveSuccessMsg.description);
          this.isFromSaveTPAGrid = false;
        }
        break;
      case EAction.DELETEANDSAVE:
        this.submit();
        break;
    }
  }

  submit = () => {
    if (this.parentFormGroup.dirty) {
      if (this.parentFormGroup.invalid) {
        Object.keys(this.parentFormGroup.controls).forEach((key) => {
          if (this.parentFormGroup.controls[key].status !== 'VALID' && this.parentFormGroup.controls[key].errors != null) {
            if (this.parentFormGroup.controls[key].errors.required) {
              this.isformValid = false;
            }
          }
        });

        if (!this.isformValid) {
          this.messageService.Error(this.config.configservice.Resources.mandatoryFieldValidationUX?.description);
          return false;
        }
      }

      const isValidForm = this.helper.validateform(this.parentFormGroup, this.resources);
      if (!isValidForm) {
        return false;
      }

      const setting = this.parentFormGroup.getRawValue();
      let saveIconInfo = this.parentFormGroup.get('_options').value.links.filter(({ rel }) => (rel && rel.toLowerCase() === 'save'));
      if (saveIconInfo.length > 0) {
        this.saveGeneralSystemDataSubscription = this.helper.save(setting, saveIconInfo[0]).subscribe((response) => {
          if (response !== undefined && response !== null &&
            response.errors !== undefined && (response.errors === null ||
              response.errors.length === 0)) {
            this.parentFormGroup.markAsPristine();
            this.parentFormGroup.markAsUntouched();
            this.messageService.Success(this.resources.saveSuccessMsg.description);
          }
        });
      } else {
        this.parentFormGroup.markAsPristine();
        this.parentFormGroup.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccessMsg.description);
      }
    }
  }

  saveTPAGrid() {
    if (Object.keys(this.crudGridComponent.claimsForm.controls).length && (this.crudGridComponent.claimsForm as FormGroup).dirty) {
      this.isFromSaveTPAGrid = true;
      this.crudGridComponent.rowsave({});
    }
  }

  private setGridToolbar() {
    if (this.helper.allowEdit) {
      this.gridToolbarList = List<Button>([
        {
          rel: 'add',
          title: this.config.configservice.Resources?.add?.description,
          iconName: 'add',
          label: this.config.configservice.Resources?.add?.description,
          request: this.tpaCreateReq,
          order: 1,
          accessKey: "c"
        }, {
          rel: 'delete',
          title: this.config.configservice.Resources?.gridRowDelete?.description,
          iconName: 'delete',
          label: this.config.configservice.Resources?.gridRowDelete?.description,
          request: this.tpadeleteRequest,
          order: 2,
          accessKey: "d"
        }, {
          rel: 'reload',
          title: this.config.configservice.Resources?.tltrefresh?.description,
          iconName: 'restore',
          label: this.config.configservice.Resources?.tltrefresh?.description,
          order: 3,
          accessKey: "r"
        }]);
    }
  }

  ngOnDestroy() {
    if (this.saveGeneralSystemDataSubscription) {
      this.saveGeneralSystemDataSubscription.unsubscribe();
    }
  }
}
