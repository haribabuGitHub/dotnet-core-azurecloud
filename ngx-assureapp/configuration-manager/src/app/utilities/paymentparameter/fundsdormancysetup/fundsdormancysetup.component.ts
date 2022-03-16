import { HttpParams } from '@angular/common/http';
import { Component, Input, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormControl, FormGroup } from '@angular/forms';
import { baseCodesPath, Button, ConfigurationsetupService, DxcCrudTableComponent, EAction, EFieldsType, ELookupType, EMethod, GridMode, ICodeLookupProperties, IFieldsBaseProperties, INumberProperties, IRequest, MessageService, Mode } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { take } from 'rxjs/operators';
import { PaymentParameterService } from '../helper.service';

const FundsDormancyReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const FundsDormancyUpdateReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};


const FundsDormancyCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const FundsDormancyDeleteReq: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const ListStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

@Component({
  selector: 'app-fundsdormancysetup',
  templateUrl: './fundsdormancysetup.component.html',
  styleUrls: ['./fundsdormancysetup.component.scss']
})
export class FundsDormancySetupComponent implements OnInit, OnDestroy {

  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;
  @Input() fundsDormancyForm: FormGroup;
  @Input() resources: any;
  fundsDormancyReq: IRequest = FundsDormancyReq;
  message: { [key: string]: string };
  fundsDormancyCreateReq: IRequest = FundsDormancyCreateReq;
  fundsDormancyUpdateReq: IRequest = FundsDormancyUpdateReq;
  fundsDormancyDeleteReq: IRequest = FundsDormancyDeleteReq;
  resourceWidth: { [key: string]: string };
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  allowUpdate: boolean = false;
  isformValid = true;
  columns: Array<string>;
  gridToolbarList: List<Button>;
  headerLabel: any;
  listStateRequest: IRequest = ListStateRequest;
  formBuilder: any;

  constructor(private helper: PaymentParameterService, private messageService: MessageService, private config: ConfigurationsetupService, private fb: FormBuilder) {
    this.fundsDormancyReq.url = this.helper.getUtilityPath('fundsdormancy');
    this.fundsDormancyDeleteReq.url = this.helper.getUtilityPath('fundsdormancy/{dormancyRowId}');
    this.fundsDormancyCreateReq.url = this.helper.getUtilityPath('fundsdormancy');
    this.fundsDormancyUpdateReq.url = this.helper.getUtilityPath('fundsdormancy/{dormancyRowId}');

    let url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'STATES'))
    this.listStateRequest.url = url;

    this.dataSubscription = this.helper.getFundsDormancy().pipe(take(1)).subscribe((response: any) => {
      this.allowUpdate = false;
      if (response._options && response._options.links) {
        response._options.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save' &&
            element.method == 'POST') {
            this.setGridToolbar();
          }
        });
      }
    });
  }

  ngOnInit(): void {
    this.columns = ['jurisdiction', 'unclaimedDays', 'escheatDays'];
    this.fundsDormancyForm.addControl('fundsDormancy', new FormControl([[]]));

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.deleteSuccessMsg?.description,
        saveSuccess: this.resources.saveSuccessMsg?.description,
        jurisdiction: this.resources.lblJurisdiction?.description,
        unclaimedDays: this.resources.lblUnclaimedDays?.description,
        escheatDays: this.resources.lblEscheatDays?.description,
        validateunclaimedDays: this.resources.lblValidunclaimedDaysError?.description,
        validateescheatDays: this.resources.lblEscheatDaysRequired?.description,
      }
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription.unsubscribe();
    this.dataSubscription.unsubscribe();
  }


  jurisdictionField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "jurisdictionId",
    codeRequest: this.listStateRequest,
    disabled: false,
    readonly: false,
    label: 'jurisdiction',
    style: '',
    visible: true,
    required: true,
    name: 'jurisdictionId',
    valueProperty: 'jurisdictionId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: false
  }

  unclaimedDaysField: INumberProperties = {
    disabled: false,
    readonly: false,
    label: 'unclaimedDays',
    style: '',
    visible: true,
    required: true,
    name: 'unclaimedDays',
    valueProperty: 'unclaimedDays',
    fieldType: EFieldsType.number,
    allowDecimal: false,
    maxValue: 999999999,
    minValue: 1,
  };

  escheatDaysField: INumberProperties = {
    disabled: false,
    readonly: false,
    label: 'escheatDays',
    style: '',
    visible: true,
    required: true,
    name: 'escheatDays',
    valueProperty: 'escheatDays',
    fieldType: EFieldsType.number,
    allowDecimal: false,
    maxValue: 999999999,
    minValue: 1,
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.jurisdictionField,
    this.unclaimedDaysField,
    this.escheatDaysField
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;

    switch (action) {
      case EAction.ADD:
        this.fundsDormancyForm.markAsPristine();
        this.fundsDormancyForm.markAsUntouched();
        this.messageService.Success(this.resources.saveSuccessMsg.description);
        break;
      case EAction.ONLOAD:
        form.get(this.escheatDaysField.name).setValue(1);
        form.get(this.unclaimedDaysField.name).setValue(1);
        break;
      case EAction.BEFORESAVE:
        this.validate(form, obj.error);
        this.fundsDormancyUpdateReq.url = this.helper.getUtilityPath('fundsdormancy/{dormancyRowId}').replace('{dormancyRowId}', form.value.dormancyRowId);
        break;
    }
  }

  validate(form: FormGroup, error: { isError: boolean, msg: string }) {
    if (Object.keys(form.value[this.jurisdictionField.name]).length == 0) {
      error.isError = true;
      error.msg = this.resources.StateReqError.description;
    }


    if (form.value.escheatDays < form.value.unclaimedDays) {
      error.isError = true;
      error.msg = this.resources.lblInvalidescheatDaysError.description;
    }
  }

  private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        request: this.fundsDormancyCreateReq,
        order: 0,
        accessKey: "c"
      },
      {
        rel: 'edit',
        title: this.config.configservice.Resources?.gridRowEdit?.description,
        iconName: 'mode_edit',
        label: this.config.configservice.Resources?.gridRowEdit?.description,
        request: this.fundsDormancyUpdateReq,
        order: 1,
        accessKey: "e"
      },
      {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
        request: this.fundsDormancyDeleteReq,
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