import { Component, OnInit, Input, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { LocalizationService } from './../helper.service';
import { IRequest, EMethod, ITextAreaInputProperties, IFieldsBaseProperties, EFieldsType } from 'dxc-claims-lib';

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

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  message: { [key: string]: string };
  resourceWidth: { [key: string]: string };
  resourceTypeList: List<any>;
  resourceEditRequest: IRequest = resEditReq;
  tempUrl: string;
  saveResource: string;
  resourceType: string;

  constructor(private helper: LocalizationService) {
  }

  ngOnInit() {
    this.helper.resourceItemOptions = 0;
    this.helper.resourceTypeOptions = this.parentFormGroup.get('selectedResourceType').value;
    this.tempUrl = "localization/" + this.helper.languageCodeOptions.toString() + "/resourceitem/0/resourcetype/" + this.helper.resourceTypeOptions;
    this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);

    this.message = {
      resourceValue: this.resources.msgGlobalHeader.description
    }

    this.resourceWidth = {
      resourceValue: "100%"
    }

    if (this.helper.resourceItemOptions == 0) {
      this.helper.claimsForm.controls.messageList.patchValue([]);
      this.helper.getGlobalResource(this.helper.languageCodeOptions.toString(), this.parentFormGroup.get('selectedResourceType').value).subscribe((response) => {
        this.helper.claimsForm.controls.messageList.patchValue(response);
      });
    }
  }

  loadGlobalTypeResources(selectedType) {
    this.helper.resourceTypeOptions = selectedType;
    this.helper.claimsForm.controls.messageList.patchValue([]);
    this.tempUrl = "localization/" + this.helper.languageCodeOptions  + "/resourceitem/0/resourcetype/" + selectedType.toString();
    this.resourceEditRequest.url = this.helper.getUtilityPath(this.tempUrl);
    this.helper.getGlobalResource(this.helper.languageCodeOptions .toString(),selectedType).subscribe((response) => {
      this.helper.claimsForm.controls.messageList.patchValue(response);
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.resourceTypeList = this.helper.resourceListOptions;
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
    maxLength:100
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.resourceValue
  ]);
}