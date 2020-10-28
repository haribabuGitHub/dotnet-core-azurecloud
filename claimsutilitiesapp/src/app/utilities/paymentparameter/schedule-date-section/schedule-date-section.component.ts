import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { IRequest, EMethod, IDateProperties, ITextAreaInputProperties, IFieldsBaseProperties, EFieldsType, ConfigurationsetupService,
  scheduledateURL, scheduledatedeleteURL } from 'dxc-claims-lib';
import { PaymentParameterService } from './../helper.service';

const sdSourceReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const sdCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const sdDeleteReq: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};


@Component({
  selector: 'app-schedule-date-section',
  templateUrl: './schedule-date-section.component.html',
  styleUrls: ['./schedule-date-section.component.scss']
})
export class ScheduleDateSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  message:{ [key: string]: string };
  sdSourceRquest: IRequest = sdSourceReq;
  sdCreateRequest: IRequest = sdCreateReq;
  sdDeleteRequest: IRequest = sdDeleteReq;
  schedulecheckList:List<any>;

  constructor(private helper: PaymentParameterService, private config: ConfigurationsetupService ) {
    this.sdSourceRquest.url = this.helper.getUtilityPath(scheduledateURL);
    this.sdCreateRequest.url = this.helper.getUtilityPath(scheduledateURL);
    this.sdDeleteRequest.url = this.helper.getUtilityPath(scheduledatedeleteURL);
    this.upsertFields.filter(item => (item as IDateProperties).format).size > 0 ? (this.upsertFields.filter(item => (item as IDateProperties).format).get(0) as IDateProperties).format = this.config.configservice.Settings.userlocal["dateFormat"] : '';
    this.schedulecheckList = this.helper.scheduleCheckOptions;
  }

  ngOnInit() { 
    this.message = {
      deleteSuccess: this.resources.deleteSuccessMsg.description,
      saveSuccess: this.resources.saveSuccessMsg.description,
      date:this.resources.lblSchdleDate.description,
      description:this.resources.lblSchdleDescription.description,
      action: this.resources.ActionsHeaderTxt.description
    }
  }

  onChange = () => { };

  scheduleDateField: IDateProperties = {
    theme: 'light',
    valueProperty: 'date',
    disableRipple: false,
    margin: '',
    disabled: false,
    readonly: false,
    label: 'date',
    style: '',
    visible: true,
    required: true,
    name: 'date',
    fieldType: EFieldsType.dxcDate,
    invalid: false,
    format:'MM/dd/yyyy',
    iconSrc:'assets/calendar.svg'
  };

  descriptionField: ITextAreaInputProperties = {
    id: '',
    autosizeMaxRows: 5,
    autosizeMinRows: 2,
    textareaAutosize: true,
    value: '',
    valueProperty: 'description',
    disabled: false,
    readonly: false,
    label: 'description',
    style: '',
    visible: true,
    required: true,
    name: 'description',
    fieldType: EFieldsType.textArea,
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.scheduleDateField,
    this.descriptionField,
  ]);

}
