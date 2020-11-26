import { GeneralsystemparameterService } from './../helper.service';
import { IRequest, EMethod, tpacodemappingURL, tpacodemappingdeleteURL, EFieldsType, IFieldsBaseProperties,
  ITextInputProperties } from 'dxc-claims-lib';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import { List } from 'immutable';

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

  tpaReq: IRequest = TPAReq;
  tpaCreateReq: IRequest = TPACreateReq;
  tpadeleteRequest: IRequest = TPADeleteRequest;
  message:{ [key: string]: string };

  private dataLoaded: boolean;
  private tableData: any;
  private yourMessage = [];

  constructor(private helper: GeneralsystemparameterService) {

    let url = '';

    const tpaURL = this.tpaReq.url;
    this.tpaReq.url = this.helper.getUtilityPath(tpacodemappingURL);
    const tpaCreateReq = this.tpaCreateReq.url;
    this.tpaCreateReq.url = this.helper.getUtilityPath(tpacodemappingURL);
    const tpadeleteRequest = this.tpadeleteRequest.url;
    this.tpadeleteRequest.url = this.helper.getUtilityPath(tpacodemappingdeleteURL);
  }

  ngOnInit() {
    this.tableData = CUSTOMER_DATA;
    this.dataLoaded = true;
    this.message = {
      deleteSuccess: this.resources.deleteSuccessMsg.description,
      saveSuccess: this.resources.saveSuccessMsg.description,
      tpaSystemName:this.resources.tpaSystemName.description,
      tpaName:this.resources.tpaName.description,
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
    multiline:false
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
    multiline:false
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.tpaSystemNameField,
    this.tpaNameField,
  ]);

  private action(row: any) {
    if (row.operation === 'updated') {
      ///this.update(row); // This is your update call to API
      this.yourMessage.push('success', 'updated successfully') // Show update success notification
      this.yourMessage = []; // make sure you empty it
    }

    if (row.operation === 'deleted') {
      ///this.delete(row.id); // This is your delete call to API
      this.yourMessage.push('success', 'deleted successfully') // Show delete success notification
      this.yourMessage = []; // make sure you empty it
    }
  }

}
