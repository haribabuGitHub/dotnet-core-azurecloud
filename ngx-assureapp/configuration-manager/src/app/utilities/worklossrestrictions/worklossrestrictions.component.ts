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
  INumberProperties,
  IDropdownProperties
} from '@dxc-technology/halstack-angular';
import {
  WorklossRestrictionsService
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
  Subscription, Subject
} from 'rxjs';
import { take, takeUntil } from 'rxjs/operators'; 
import { HttpParams } from '@angular/common/http'; 

const WorklossrestrictionsReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const WorklossrestrictionsCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const WorklossrestrictionsDeleteReq: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const SourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

@Component({
  selector: 'app-worklossrestrictions',
  templateUrl: './worklossrestrictions.component.html',
  styleUrls: ['./worklossrestrictions.component.scss']
})
export class WorklossrestrictionsComponent implements OnInit, OnDestroy {
  @ViewChild('crudgridcomponent', {static: false}) crudGridComponent: DxcCrudTableComponent;
  workLossForm:FormGroup;
  worklossSubscription: Subject<boolean> = new Subject();
  worklossRestrictionsReq: IRequest = WorklossrestrictionsReq;
  message:{ [key: string]: string };
  worklossRestrictionsCreateReq: IRequest = WorklossrestrictionsCreateReq;
  worklossRestrictionsDeleteReq: IRequest = WorklossrestrictionsDeleteReq;
  resources:any;
  resourceWidth: { [key: string]: string };
  resourceSubscription: Subscription;
  dataSubscription: Subscription;
  allowUpdate: boolean = false;
  isFromWorklossrestrictions = true;
  isformValid = true;
  sourceRequest:IRequest=SourceRequest;
  columns: Array<string>;     
  gridToolbarList: List<Button>;
  headerLabel: any;

  constructor(private helper: WorklossRestrictionsService, private messageService: MessageService,  private router: Router, private config: ConfigurationsetupService, private fb: FormBuilder) { 
    this.router.routeReuseStrategy.shouldReuseRoute = function () {
      return false;
    }
    this.worklossRestrictionsReq.url = this.helper.getUtilityPath("worklossrestrictions");
    this.worklossRestrictionsDeleteReq.url = this.helper.getUtilityPath("worklossrestrictions/{rowId}");
    this.worklossRestrictionsCreateReq.url = this.helper.getUtilityPath("worklossrestrictions");
    
    this.dataSubscription = this.helper.GetWorklossRestrictions().subscribe((response: any) => {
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
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'TRANS_TYPES'))
    this.sourceRequest.url = url;

}

  ngOnInit(): void {
      this.columns = ['lineofBusiness', 'recordType', 'transactionType'];
      this.workLossForm = this.fb.group({
        worklossRestrictionsMappings:new FormControl('')
    });

    this.resourceSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.headerLabel = this.resources.lblHeading?.description;
      this.message = {     
        lineofBusiness: this.resources.lblLobHeading?.description,
        recordType: this.resources.lblRecordHeading?.description,
        transactionType: this.resources.lblTransactionHeading?.description,
        deleteSuccess: this.resources.lbldeleteSuccess?.description,
        saveSuccess: this.resources.lblsaveSuccess?.description,
		
        
      }
    });
	
	    this.helper.GetWorklossRestrictionDetails().pipe(takeUntil(this.worklossSubscription)).subscribe((response) => {
			      this.lineofBusinessField.options = [...response.lineofBusinessList];
				  this.recordTypeField.options = [...response.recordTypeList];
      
    })
  }

  ngOnDestroy(): void {
    this.resourceSubscription.unsubscribe();
    this.dataSubscription.unsubscribe();
	this.worklossSubscription.next(true)
    this.worklossSubscription.complete()
  }

    lineofBusinessField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'lineofBusinessId',
    viewValue: 'lineofBusiness',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'lineofBusiness',
    style: '',
    visible: true,
    required: false,
    name: 'lineofBusinessId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };
  
    recordTypeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'recordType',
    viewValue: 'recordType',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'recordType',
    style: '',
    visible: true,
    required: false,
    name: 'recordType',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };
 
  transactionTypeField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "transactionTypeId",
    codeRequest: this.sourceRequest,
    disabled: false,
    readonly: false,
    label: 'transactionType',
    style: '',
    visible: true,
    required: true,
    name: 'transactionTypeId',
    valueProperty: 'transactionTypeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.lineofBusinessField,
	this.recordTypeField,
    this.transactionTypeField
  ]);

  
    customColumnRenderer = (data, scope) => {
    data.lineofBusinessId = parseInt(data.lineofBusinessId);
	data.recordType = data.recordType == '0' ? this.resources.recordtype_option1?.description : this.resources.recordtype_option2?.description;  

  }
  formControlUpdater = (obj) => {
    const action = obj.action;
    const editableColumns = obj.columns;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:        
        this.workLossForm.markAsPristine();
        this.workLossForm.markAsUntouched();
		this.messageService.Success(this.resources.lblsaveSuccess?.description); 
        this.isFromWorklossrestrictions = false;              
        break;
      case EAction.ONLOAD:
	      form.get(this.lineofBusinessField.name).setValue(243);
          form.get(this.recordTypeField.name).setValue(0);
		  
		  let lobfields = editableColumns.filter(({ name }) => name === 'lineofBusinessId').toArray()[0];
        if (lobfields.options.length == 0) {
          lobfields.options = this.lineofBusinessField.options;
        }
		
		let recordfields = editableColumns.filter(({ name }) => name === 'recordType').toArray()[0];
        if (recordfields.options.length == 0) {
          recordfields.options = this.recordTypeField.options;
        }
	     break;
      case EAction.BEFORESAVE:
        if (Object.keys(form.value[this.transactionTypeField.name]).length == 0 ) {
          obj.error.isError = true;
          obj.error.msg = this.resources.lbltransactionrequired.description;
          return false;
        }
		let recordTypeValue = form.value.recordType == '0' ? this.resources.recordtype_option1?.description : this.resources.recordtype_option2?.description;
		let duplicateRecord = obj.data.filter(item => item.lineofBusinessId == form.value.lineofBusinessId &&
		item.transactionTypeId == form.value.transactionTypeId.id && item.recordType == recordTypeValue);
          if(duplicateRecord.length > 0)
		  {
			   obj.error.isError = true;
          obj.error.msg = this.resources.lblRecordExist?.description;
          return false;
		  }
         		
        break; 
	  case EAction.DELETEANDSAVE: 
	    this.router.navigateByUrl(this.router.url);
        break;
    }
  }

    private setGridToolbar() {
	if (this.allowUpdate) {
    this.gridToolbarList = List<Button>([
      {   
      rel: 'add',
      title: this.config.configservice.Resource?.add,
      iconName: 'add',
      label: this.config.configservice.Resource?.add,
      request: this.worklossRestrictionsCreateReq,
      order: 0,
	  accessKey: "c"
    },
    {   
      rel: 'delete',
      title: this.config.configservice.Resource?.gridRowDelete,
      iconName: 'delete',
      label: this.config.configservice.Resource?.gridRowDelete,
      request: this.worklossRestrictionsDeleteReq,
      order: 3,
	  accessKey: "d"
    },
    {   
      rel: 'reload',
      title: this.config.configservice.Resource?.tltrefresh,
      iconName: 'restore',
      label: this.config.configservice.Resource?.tltrefresh,
      order: 4,
	  accessKey: "r"
    }]);
	}
	else
    {
      this.gridToolbarList = List();
    }
		
  }
}
