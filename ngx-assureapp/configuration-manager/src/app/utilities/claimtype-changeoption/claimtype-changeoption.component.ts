import {
  HttpParams
} from '@angular/common/http';
import {
  Component,
  OnDestroy,
  OnInit,
  ViewChild
} from '@angular/core';
import {
  FormBuilder,
  FormControl,
  FormGroup
} from '@angular/forms';
import {
  ActivatedRoute,
  Router
} from '@angular/router';
import {
  EFieldsType,
  EMethod,
  GridMode,
  baseCodesPath,
  MessageService,
  IRequest,
  IFieldsBaseProperties,
  ICodeLookupProperties,
  ELookupType,
  Mode,
  EAction,
  ConfigurationsetupService,
  Button
} from '@dxc-technology/halstack-angular';
import {
  DxcCrudTableComponent
} from '@dxc-technology/halstack-angular';
import {
  List
} from 'immutable';
import {
  Subject, Subscription
} from 'rxjs';
import {
  take,
  takeUntil
} from 'rxjs/operators';
import {
  ClaimTypeChangeOptionDataService
} from './helper.service';

const InterfaceCodeReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const InterfaceCodeCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST,
  body: []
};

const InterfaceCodeEditReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT,
  body: []
};

const InterfaceCodeDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const LineOfBusinessRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

const CurrentClaimTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

const NewClaimTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

const TrigTransTypeRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

const IncludeAutochecksRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
}

@Component({
  selector: 'app-claimtype-changeoption',
  templateUrl: './claimtype-changeoption.component.html',
  styleUrls: ['./claimtype-changeoption.component.scss'],
  providers: [ClaimTypeChangeOptionDataService]
})
export class ClaimtypeChangeoptionComponent implements OnInit, OnDestroy {
  public claimsForm: FormGroup;
  toolbarList: Array<any>;
  gridToolbarList: List<Button>;
  resourceRequest = ResourceRequest;
  GridModeValues = GridMode;
  resources: any;
  lblClaimTypeHeader: string = '';
  claimTypeDeleteRequest: IRequest = InterfaceCodeDeleteRequest;
  claimTypeCreateReq: IRequest = InterfaceCodeCreateReq;
  claimtypeeditReq: IRequest = InterfaceCodeEditReq;
  claimtypegetReq: IRequest = InterfaceCodeReq;
  lblTransReserveInterfaceNamedr: string = '';
  lblTrmHeader: string = '';
  transactionReserveMapping: string = '';
  resourceWidth: {
    [key: string]: string
  };
  message: {
    [key: string]: string
  };
  columns: Array<string>;
  allowUpdate: boolean = false;
  dataSubscription: Subscription;
  resourceSubscription: Subscription;

  @ViewChild('crudgridcomponent', {
    static: false
  }) crudGridComponent: DxcCrudTableComponent;
  lineOfBusinessRequest = LineOfBusinessRequest;
  currentClaimTypeRequest = CurrentClaimTypeRequest;
  newClaimTypeRequest = NewClaimTypeRequest;
  trigTransTypeRequest = TrigTransTypeRequest;
  includeAutochecksRequest = IncludeAutochecksRequest;
  parentFormGroup: any;

  constructor(private helper: ClaimTypeChangeOptionDataService,
    public fb: FormBuilder,
    private router: Router,
    private route: ActivatedRoute,
    private config: ConfigurationsetupService,
    private messageService: MessageService) {
    let url = '';
    //const claimtypedeleteRequest = InterfaceCodeDeleteRequest.url;
    this.claimTypeDeleteRequest.url = this.helper.getUtilityPath('claimtypechangeoptions/{rowId}');

    //const claimtypegetReq = InterfaceCodeReq.url;
    this.claimtypegetReq.url = this.helper.getUtilityPath('claimtypechangeoptions');

    //const claimTypeCreateReq = InterfaceCodeCreateReq.url;
    this.claimTypeCreateReq.url = this.helper.getUtilityPath('claimtypechangeoptions');

    //const claimtypeeditReq = InterfaceCodeEditReq.url;
    this.claimtypeeditReq.url = this.helper.getUtilityPath('claimtypechangeoptions');


    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'LINE_OF_BUSINESS'))
    this.lineOfBusinessRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CLAIM_TYPE'))
    this.currentClaimTypeRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'CLAIM_TYPE'))
    this.newClaimTypeRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'TRANS_TYPES'))
    this.trigTransTypeRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'PSO_YES_NO'))
    this.includeAutochecksRequest.url = url;

    this.dataSubscription = this.helper.ClaimTypeChangeOption().pipe(take(1)).subscribe((response: any) => {
      this.allowUpdate = false;
      if (response._options && response._options.links) {
        response._options.links.forEach(element => {
          if (element && element.rel && element.rel.toLowerCase() === 'save' &&
            element.method == 'PUT') {
            this.allowUpdate = true;
            this.setGridToolbar();
          }
        });
      }
    });
  }

  ngOnDestroy(): void {
    this.resourceSubscription.unsubscribe();
    this.dataSubscription.unsubscribe();
  }

  ngOnInit(): void {
    this.columns = ['lob', 'curClaimType', 'newClaimType', 'trigType', 'incSchChecks'];
    this.claimsForm = this.fb.group({
      claimTypeChangeOption: new FormControl('')
    });

    this.resourceSubscription = this.helper.getResource().subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.message = {
        deleteSuccess: this.resources.lblDeleted.description,
        saveSuccess: this.resources.lblSavesuccess.description,
        lob: this.resources.lblLobdr.description,
        curClaimType: this.resources.lblCurrentClaimtypedr.description,
        newClaimType: this.resources.lblNewClaimtypedr.description,
        trigType: this.resources.lblTrigTranstypedr.description,
        incSchChecks: this.resources.lblIncludeAutoChecksdr.description,
      }
    });

    this.trigTransTypeRequest.params = new HttpParams()
      .set('SkipLobCheck', "true");
  }

  lineOfBusinessField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "lobId",
    codeRequest: this.lineOfBusinessRequest,
    disabled: false,
    readonly: false,
    label: 'lob',
    style: '',
    visible: true,
    required: true,
    name: 'lobId',
    valueProperty: 'lobId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  curClaimTypeField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "curClaimTypeId",
    codeRequest: this.currentClaimTypeRequest,
    disabled: false,
    readonly: false,
    label: 'curClaimType',
    style: '',
    visible: true,
    required: true,
    name: 'curClaimTypeId',
    valueProperty: 'curClaimTypeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  newClaimTypeField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "newClaimTypeId",
    codeRequest: this.newClaimTypeRequest,
    disabled: false,
    readonly: false,
    label: 'newClaimType',
    style: '',
    visible: true,
    required: true,
    name: 'newClaimTypeId',
    valueProperty: 'newClaimTypeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  trigTypeField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "trigTypeId",
    codeRequest: this.trigTransTypeRequest,
    disabled: false,
    readonly: false,
    label: 'trigType',
    style: '',
    visible: true,
    required: true,
    name: 'trigTypeId',
    valueProperty: 'trigTypeId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  incSchChecksField: ICodeLookupProperties = {
    lookupType: ELookupType.SINGLE,
    mode: Mode.GRID,
    gridMode: GridMode.MODAl,
    key: "incSchChecksId",
    codeRequest: this.includeAutochecksRequest,
    disabled: false,
    readonly: false,
    label: 'incSchChecks',
    style: '',
    visible: true,
    required: false,
    name: 'incSchChecksId',
    valueProperty: 'incSchChecksId',
    fieldType: EFieldsType.codeLookup,
    isApplyChangeEvent: true
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.lineOfBusinessField,
    this.curClaimTypeField,
    this.newClaimTypeField,
    this.trigTypeField,
    this.incSchChecksField,

  ]);

  formControlUpdater = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ADD:
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
        this.messageService.Success(this.resources.lblSavesuccess.description);
        break;
      case EAction.BEFORESAVE:
        this.validate(form, obj.error);
        break;
    }
  }

  validate(form: FormGroup, error: {
    isError: boolean,
    msg: string
  }) {
    if (form.controls.lobId.value?.id == null) {
      error.isError = true;
      error.msg = this.resources.lblLobrq.description;
    } else if (form.controls.curClaimTypeId.value?.id == null) {
      error.isError = true;
      error.msg = this.resources.lblCurrentClaimtyperq.description;
    } else if (form.controls.newClaimTypeId.value?.id == null) {
      error.isError = true;
      error.msg = this.resources.lblNewClaimtyperq.description;
    } else if (form.controls.trigTypeId.value?.id == null) {
      error.isError = true;
      error.msg = this.resources.lblTrigTranstyperq.description;
    }
  }

  private setGridToolbar() {
    if (this.allowUpdate) {
      this.gridToolbarList = List<Button>([
        {
          rel: 'add',
          title: this.config.configservice.Resources?.add?.description,
          iconName: 'add',
          label: this.config.configservice.Resources?.add?.description,
          request: this.claimTypeCreateReq,
          order: 1,
          accessKey: "c"
        },
        {
          rel: 'edit',
          title: this.config.configservice.Resources?.gridRowEdit?.description,
          iconName: 'mode_edit',
          label: this.config.configservice.Resources?.gridRowEdit?.description,
          request: this.claimtypeeditReq,
          order: 2,
          accessKey: "e"
        },
        {
          rel: 'delete',
          title: this.config.configservice.Resources?.gridRowDelete?.description,
          iconName: 'delete',
          label: this.config.configservice.Resources?.gridRowDelete?.description,
          request: this.claimTypeDeleteRequest,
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
    else
    {
      this.gridToolbarList = List();
    }
  }
}
