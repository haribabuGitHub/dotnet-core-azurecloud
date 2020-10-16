import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { PaymentParameterService } from '../helper.service';
import { IDropdownProperties, IFieldsBaseProperties, EFieldsType, EAction } from 'dxc-claims-lib';

@Component({
  selector: 'app-check-output-section',
  templateUrl: './check-output-section.component.html',
  styleUrls: ['./check-output-section.component.scss']
})
export class CheckOutputSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  printOptionsList: any;
  message: { [key: string]: string };

  constructor(private helper: PaymentParameterService) { }

  ngOnInit() {
    this.message = {
      deleteSuccess: this.resources.deleteSuccessMsg.description,
      saveSuccess: this.resources.saveSuccessMsg.description,
      distributionTypeName: this.resources.distributionTypeNameHeaderTxt.description,
      printOptionName: this.resources.printOptionNameHeaderTxt.description,
      option: this.resources.optionHeaderTxt.description,
      action: this.resources.ActionsHeaderTxt.description
    }
  }

  onChange = () => { };

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.distributionTypeField.options = [...this.parentFormGroup.value.distributionTypeList];
      this.printOptionField.options = [...this.parentFormGroup.value.printCheckToFileList];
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

  printDistributionField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'value',
    viewValue: 'option',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'option',
    style: '',
    visible: false,
    required: true,
    name: 'value',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.distributionTypeField,
    this.printOptionField,
    this.printDistributionField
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
      obj.columns.forEach((col) => {
        switch (col.name.toLowerCase()) {
          case 'distributiontype':
            if (action == EAction.ADD)
              col.options = col.options.filter(({ value }) => value !== rowData.distributionType);
            else if (action == EAction.DELETE)
              col.options.push({ value: rowData.distributionType, label: rowData.distributionTypeName });
            break;
        }
      });
    }
  }

}
