import {
  MessageService,
  IRequest,
  EMethod,
  IFieldsBaseProperties,
  EFieldsType,
  EAction,
  DxcCrudTableComponent,
  ITextInputProperties,
  DefaultColumnSize,
  flmaxrateURL,
  flmaxrateUpdateandDeleteURL,
  ConfigurationsetupService,
  Button,
  INumberProperties
} from '@dxc-technology/halstack-angular';
import {
  FLMaxRateService
} from './helper.service'
import {
  FormGroup,
  FormBuilder,
  FormControl
} from '@angular/forms';
import {
  Component,
  OnDestroy,
  OnInit,
  ViewChild
} from '@angular/core';
import {
  List
} from 'immutable';
import {
  Subscription
} from 'rxjs';
import { take } from 'rxjs/operators';

const FLMaxRateReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const FLMaxRateUpdateReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};


const FLMaxRateCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const FLMaxRateDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

@Component({
  selector: 'app-flmaxrate',
  templateUrl: './flmaxrate.component.html',
  styleUrls: ['./flmaxrate.component.scss']
})
export class FlmaxrateComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  flMaxRateForm: FormGroup;
  flMaxRateReq: IRequest = FLMaxRateReq;
  message: { [key: string]: string };
  flMaxRateCreateReq: IRequest = FLMaxRateCreateReq;
  flMaxRateUpdateReq: IRequest = FLMaxRateUpdateReq;
  flMaxRateDeleteRequest: IRequest = FLMaxRateDeleteRequest;
  resources: any;
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  allowUpdate: boolean = false;
  columns: Array<string>;
  gridToolbarList: List<Button>;

  constructor(private helper: FLMaxRateService, private messageService: MessageService, private config: ConfigurationsetupService, private fb: FormBuilder) {
    this.flMaxRateReq.url = this.helper.getUtilityPath(flmaxrateURL)
    this.flMaxRateDeleteRequest.url = this.helper.getUtilityPath(flmaxrateUpdateandDeleteURL);
    this.flMaxRateCreateReq.url = this.helper.getUtilityPath(flmaxrateURL);
    this.flMaxRateUpdateReq.url = this.helper.getUtilityPath(flmaxrateUpdateandDeleteURL);

    this.dataSubscription = this.helper.GetFLMaxRates().pipe(take(1)).subscribe((response: any) => {
      this.allowUpdate = false;
      if (response._options && response._options.links) {
        response._options.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save' &&
            element.method == 'POST') {
            this.allowUpdate = true;
            this.setGridToolbar();
          }
        });
      }
    });
  }

  ngOnInit(): void {
    this.columns = ['year', 'maxRateText'];
    this.flMaxRateForm = this.fb.group({
      flMaxRates: new FormControl('')
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.deleteSuccess.description,
        saveSuccess: this.resources.saveSuccess.description,
        year: this.resources.lblYear.description,
        maxRateText: this.resources.lblMaxRate.description,
        validateyear: this.resources.yearReq.description,
        validatemaxRateText: this.resources.rateReq.description,
      }
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription.unsubscribe();
    this.dataSubscription.unsubscribe();
  }

  yearField: INumberProperties = {
    disabled: false,
    readonly: false,
    label: 'year',
    style: '',
    visible: true,
    required: true,
    name: 'year',
    valueProperty: 'year',
    fieldType: EFieldsType.number,
    allowDecimal: false,
    maxValue: 9999,
    minValue: 1000,
  };

  maxRateField: INumberProperties = {
      disabled: false,
      readonly: false,
      label: 'maxRateText',
      style: '',
      visible: true,
      required: true,
      name: 'maxRateText',
      valueProperty: 'maxRateText',
      fieldType: EFieldsType.number,
      decimalPlace: 4,
      allowDecimal: true,
      maxValue: -1,
      minValue: 0,
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.yearField,
    this.maxRateField,
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.flMaxRateForm.markAsPristine();
        this.flMaxRateForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccess.description);
        break;
      case EAction.BEFORESAVE:
        this.validate(form, obj.error);
        this.flMaxRateUpdateReq.url = this.helper.getUtilityPath(flmaxrateUpdateandDeleteURL).replace('{id}', form.value.id);
        break;
    }
  }

  validate(form: FormGroup, error: { isError: boolean, msg: string }) {
    if (!(/^\d{4}$/.test(form.value.year))) {
      error.isError = true;
      error.msg = this.resources.validYearError.description;
    }
    if (isNaN(form.value.maxRateText)) {
      error.isError = true;
      error.msg = this.resources.validRateError.description;
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {   
      rel: 'add',
      title: this.config.configservice.Resources?.add?.description,
      iconName: 'add',
      label: this.config.configservice.Resources?.add?.description,
      request: this.flMaxRateCreateReq,
      order: 0,
      accessKey: "c"
    },
    {   
      rel: 'edit',
      title: this.config.configservice.Resources?.gridRowEdit?.description,
      iconName: 'mode_edit',
      label: this.config.configservice.Resources?.gridRowEdit?.description,
      request: this.flMaxRateUpdateReq,
      order: 1, 
      accessKey: "e"
    },
    {   
      rel: 'delete',
      title: this.config.configservice.Resources?.gridRowDelete?.description,
      iconName: 'delete',
      label: this.config.configservice.Resources?.gridRowDelete?.description,
      request: this.flMaxRateDeleteRequest,
      order: 3,
      accessKey: "d"
    },
    {   
      rel: 'reload',
      title: this.config.configservice.Resources?.tltrefresh?.description,
      iconName: 'restore',
      label: this.config.configservice.Resources?.tltrefresh?.description,
      order: 4,
      accessKey: "r"
    }]);
  }
}

