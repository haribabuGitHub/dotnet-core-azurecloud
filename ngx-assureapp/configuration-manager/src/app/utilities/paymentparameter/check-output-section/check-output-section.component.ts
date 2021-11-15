import { Component, OnInit, Input, OnChanges, SimpleChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { PaymentParameterService } from '../helper.service';
import {
  IDropdownProperties, IFieldsBaseProperties, EFieldsType, EAction,
  IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode,
  baseCodesPath, baseResourcePath, baseGridStatePath, ConfigurationsetupService, Button
} from '@dxc-technology/halstack-angular';
import { Subscription } from 'rxjs'

import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const CodeGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-check-output-section',
  templateUrl: './check-output-section.component.html',
  styleUrls: ['./check-output-section.component.scss']
})
export class CheckOutputSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  printOptionsList: any;
  message: { [key: string]: string };
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  gridCodeStateRequest = GridStateRequest;
  defaultDistributionTypeRequest = CodeGridRequest;
  dupCriteriaList: List<any>;
  orgLevelList: List<any>;
  eftCheckDateList: List<any>;
  printAdjusterOnStubSubscription: Subscription;
  gridToolbarList: List<Button>;
  columns: string[] = ['distributionTypeName', 'printOptionName'];
  constructor(private helper: PaymentParameterService, private config: ConfigurationsetupService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'DISTRIBUTION_TYPE'));
    this.defaultDistributionTypeRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(baseResourcePath.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(baseGridStatePath.replace('{gridid}', 'codelookuptextnew'));
    this.gridCodeStateRequest.url = url;
    this.setGridToolbar();
  }

  ngOnInit() {
    this.message = {
      deleteSuccess: this.resources.deleteSuccessMsg.description,
      saveSuccess: this.resources.saveSuccessMsg.description,
      distributionTypeName: this.resources.distributionTypeNameHeaderTxt.description,
      printOptionName: this.resources.printOptionNameHeaderTxt.description,
      option: this.resources.optionHeaderTxt.description,
      action: this.resources.ActionsHeaderTxt.description
    }

    this.printAdjusterOnStubSubscription = this.parentFormGroup.get('printAdjusterOnStub').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('rollUpChecks').disable();
        this.parentFormGroup.get('useStopPayRollupChecks').disable();
      } else {
        this.parentFormGroup.get('rollUpChecks').enable();
        this.parentFormGroup.get('useStopPayRollupChecks').enable();
      }
    });

  }

  onChange = () => { };

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && changes.onLoad.currentValue && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.distributionTypeField.options = [...this.parentFormGroup.value.distributionTypeList];
      this.printOptionField.options = [...this.parentFormGroup.value.printCheckToFileList];
      this.dupCriteriaList = this.helper.duplicateCriteriaOptions;
      this.orgLevelList = this.helper.orgLevelOptions;
      this.eftCheckDateList = this.helper.eftLevelOptions;
    }
  }

  distributionTypeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'distributionType',
    viewValue: 'distributionTypeName',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'distributionTypeName',
    style: '',
    visible: true,
    required: true,
    name: 'distributionType',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  printOptionField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'printOption',
    viewValue: 'printOptionName',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'printOptionName',
    style: '',
    visible: true,
    required: true,
    name: 'printOption',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.distributionTypeField,
    this.printOptionField,
  ]);

  customColumnRenderer(data) {
    data.option = data.distributionTypeName + "|" + data.printOptionName;
    data.value = data.distributionType + "|" + data.printOption;
  }

  formControlUpdater = (obj) => {
    const rowData = obj.data;
    const action = obj.action;

    if (action == EAction.FORMDIRTY) {
      this.parentFormGroup.markAsDirty();
    } else {
      if (obj.columns) {
        obj.columns.forEach((col) => {
          switch (col.name.toLowerCase()) {
            case 'distributiontype':
              if (action == EAction.ADD)
                col.options = col.options.filter(({ value }) => value !== rowData.distributionType);
              else if (action == EAction.DELETE) {
                let options = [...col.options];
                options.push({ value: parseInt(rowData.distributionType), label: rowData.distributionTypeName });
                col.options = options;
              }
              break;
          }
        });
      }
    }
  }

  onNumberChange = (name, value) => {
    if (value !== '') {
      value = parseInt(value);
    }

    if (name.toLowerCase() === 'maxautochecksbatch') {
      if (value == '' || value < 1) {
        this.parentFormGroup.get('maxAutoChecksBatch').setValue(1);
      }
      else if (value > 99999) {
        this.parentFormGroup.get('maxAutoChecksBatch').setValue(99999);
      }
      else {
        this.parentFormGroup.get('maxAutoChecksBatch').setValue(value);
      }
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        order: 1,
        accessKey: "c"
      }, {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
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

  ngOnDestroy() {
    this.printAdjusterOnStubSubscription.unsubscribe();
  }

}
