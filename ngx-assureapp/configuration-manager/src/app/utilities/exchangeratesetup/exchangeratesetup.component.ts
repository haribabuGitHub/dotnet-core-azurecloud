import { Router, ActivatedRoute } from '@angular/router';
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
  ICodeLookupProperties,
  ELookupType,
  Mode,
  GridMode,  
  ConfigurationsetupService,
  baseCodesPath,
  Button,
  INumberProperties
} from '@dxc-technology/halstack-angular';
import {
  ExchangeRateSetupService
} from './helper.service';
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
import { HttpParams } from '@angular/common/http';

const ExchangeratesetupReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const ExchangeratesetupUpdateReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};


const ExchangeratesetupCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const ExchangeratesetupDeleteReq: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const DestinationRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

const SourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

@Component({
  selector: 'app-exchangeratesetup',
  templateUrl: './exchangeratesetup.component.html',
  styleUrls: ['./exchangeratesetup.component.scss']
})
export class ExchangeratesetupComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', {static: false}) crudGridComponent: DxcCrudTableComponent;
  exchangeRateSetupForm:FormGroup;
  exchangeRateSetupReq: IRequest = ExchangeratesetupReq;
  message:{ [key: string]: string };
  exchangeRateSetupCreateReq: IRequest = ExchangeratesetupCreateReq;
  exchangeRateSetupUpdateReq: IRequest = ExchangeratesetupUpdateReq;
  exchangeRateSetupDeleteReq: IRequest = ExchangeratesetupDeleteReq;
  resources:any;
  resourceWidth: { [key: string]: string };
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  allowUpdate: boolean = false;
  isFromexchangeRate = true;
  isformValid = true;
  sourceRequest:IRequest=SourceRequest;
  destinationRequest:IRequest=DestinationRequest;
  columns: Array<string>;     
  gridToolbarList: List<Button>;
  headerLabel: any;

  constructor(private helper: ExchangeRateSetupService, private messageService: MessageService,  private router: Router, private config: ConfigurationsetupService, private fb: FormBuilder) { 
    this.router.routeReuseStrategy.shouldReuseRoute = function () {
      return false;
    }
	this.exchangeRateSetupReq.url = this.helper.getUtilityPath("exchangeratesetup");
    this.exchangeRateSetupDeleteReq.url = this.helper.getUtilityPath("exchangeratesetup/{rowId}");
    this.exchangeRateSetupCreateReq.url = this.helper.getUtilityPath("exchangeratesetup");
    this.exchangeRateSetupUpdateReq.url = this.helper.getUtilityPath("exchangeratesetup/{rowId}");

    
    this.helper.getResource().subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
    });

    this.dataSubscription = this.helper.GetExchangeRate().subscribe((response: any) => {
      this.allowUpdate = false;
	  if (response._options && response._options.links) {
          response._options.links.forEach(element => {
              if (element && element.rel && element.rel.toLowerCase() === 'save'
                  && element.method == 'POST') {
                  this.allowUpdate = true;
				  this.setGridToolbar(); 
              }
          });
      }
  });

    let url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CURRENCY_TYPE'))
    this.sourceRequest.url = url;

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CURRENCY_TYPE'))
    this.destinationRequest.url = url;
}

  ngOnInit(): void {
      this.columns = ['sourceCurrency', 'destinationCurrency', 'exchangeRate'];
      this.exchangeRateSetupForm = this.fb.group({
      exchangeRateSetups:new FormControl('')
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.headerLabel = this.resources.lblheader.description;
      this.message = {     
        sourceCurrency: this.resources.lblsource.description,
        destinationCurrency: this.resources.lbldestination.description,
        exchangeRate: this.resources.lblexchangeRate.description,
        deleteSuccess: this.resources.lbldeleteSuccess.description,
        saveSuccess: this.resources.lblsaveSuccess.description,
		validateexchangeRate: this.resources.lblexchangeraterequired.description
      
      }
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription.unsubscribe();
    this.dataSubscription.unsubscribe();
  }

  sourceField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "sourceCurrencyId",
    codeRequest: this.sourceRequest,
    disabled: false,
    readonly: false,
    label: 'sourceCurrency',
    style: '',
    visible: true,
    required: true,
    name: 'sourceCurrencyId',
    valueProperty: 'sourceCurrencyId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  destinationField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "destinationCurrencyId",
    codeRequest: this.destinationRequest,
    disabled: false,
    readonly: false,
    label: 'destinationCurrency',
    style: '',
    visible: true,
    required: true,
    name: 'destinationCurrencyId',
    valueProperty: 'destinationCurrencyId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: false
  };
  

  exchangerate: INumberProperties = {
      disabled: false,
      readonly: false,
      label: 'exchangeRate',
      style: '',
      visible: true,
      required: true,
      name: 'exchangeRate',
      valueProperty: 'exchangeRate',
      fieldType: EFieldsType.number,
      decimalPlace: 5,
      allowDecimal: true,
      maxValue: -1,
      minValue: 1,
  };
  
  
  upsertFields: List<IFieldsBaseProperties> = List([
    this.sourceField,
    this.destinationField,
    this.exchangerate
  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:        
        this.exchangeRateSetupForm.markAsPristine();
        this.exchangeRateSetupForm.markAsUntouched();
		this.messageService.Success(this.resources.lblsaveSuccess.description); 
        this.isFromexchangeRate = false;              
        break;
      case EAction.ONLOAD:
	      form.get(this.exchangerate.name).setValue(1);
         
	     break;
      case EAction.BEFORESAVE:
        if (Object.keys(form.value[this.sourceField.name]).length == 0 ) {
          obj.error.isError = true;
          obj.error.msg = this.resources.lblsourcecurrencyrequired.description;
          return false;
        }
        else if(Object.keys(form.value[this.destinationField.name]).length == 0 ) {
          obj.error.isError = true;
          obj.error.msg = this.resources.lbldestinationcurrencyrequired.description;
          return false;
        }    
        else if(form.value.exchangeRate == 0) {
          obj.error.isError = true;
          obj.error.msg = this.resources.lblinvalidexchangerate.description;
          return false;
        } 
		else if(Number.isInteger(form.value.exchangeRate) && form.value.exchangeRate.toString().length > 5) {
          obj.error.isError = true;
          obj.error.msg = this.resources.lblvalidrate.description;
          return false;
        } 
	else if(form.value.sourceCurrencyId.id > 0 && form.value.destinationCurrencyId.id > 0)
		{
			if(form.value.sourceCurrencyId.id == form.value.destinationCurrencyId.id && form.value.exchangeRate > 1)
			{
				 obj.error.isError = true;
                 obj.error.msg = this.resources.lblSameCurrencyRate.description;
                 return false;
			}
			
		}		
        this.validate(form, obj.error);
        this.exchangeRateSetupUpdateReq.url = this.helper.getUtilityPath("exchangeratesetup/{rowId}").replace('{rowId}',form.value.rowId);
        break; 
	  case EAction.DELETEANDSAVE: 
	    this.router.navigateByUrl(this.router.url);
        break;
    }
  }

  validate(form: FormGroup, error: { isError: boolean, msg: string }) {
    
    if(!(isNaN)(form.value.sourceCurrency)){
      error.isError = true;
      error.msg = this.resources.validsourceCurrencyError.description;
    }

    if(!(isNaN)(form.value.destinationCurrency)){
      error.isError = true;
      error.msg = this.resources.validdestinationCurrencyError.description;
    }

    if(isNaN(form.value.exchangeRate)){
      error.isError = true;
      error.msg = this.resources.validdisplayexchangerateError.description;
    }
	
  }
  
    private setGridToolbar() {
    this.gridToolbarList = List<Button>([
      {   
      rel: 'add',
      title: this.config.configservice.Resources?.add?.description,
      iconName: 'add',
      label: this.config.configservice.Resources?.add?.description,
      request: this.exchangeRateSetupCreateReq,
      order: 0,
	  accessKey: "c"
    },
    {   
      rel: 'edit',
      title: this.config.configservice.Resources?.gridRowEdit?.description,
      iconName: 'mode_edit',
      label: this.config.configservice.Resources?.gridRowEdit?.description,
      request: this.exchangeRateSetupUpdateReq,
      order: 1,
	  accessKey: "e"
    },
    {   
      rel: 'delete',
      title: this.config.configservice.Resources?.gridRowDelete?.description,
      iconName: 'delete',
      label: this.config.configservice.Resources?.gridRowDelete?.description,
      request: this.exchangeRateSetupDeleteReq,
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
