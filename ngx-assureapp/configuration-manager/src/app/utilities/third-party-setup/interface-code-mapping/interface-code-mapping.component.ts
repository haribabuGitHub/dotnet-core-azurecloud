import { Component, OnInit, SimpleChanges, ViewChild } from '@angular/core';
import { ThirdPartySetupDataService } from '../helper.service'
import {
  IDropdownProperties, IFieldsBaseProperties, EFieldsType, EAction,
  IRequest, EMethod, ELookupType, Mode, GridMode,
  DxcConfirmationDialogService, MessageService, ConfigurationsetupService, Button
} from '@dxc-technology/halstack-angular';
import { FormBuilder, FormGroup, Validators, FormControl } from "@angular/forms";
import { List } from 'immutable';
import { ActivatedRoute, Router } from '@angular/router'
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';
import { Subscription } from 'rxjs';


const InterfaceCodeReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const InterfaceCodeCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST,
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

@Component({
  selector: 'app-interface-code-mapping',
  templateUrl: './interface-code-mapping.component.html',
  styleUrls: ['./interface-code-mapping.component.scss'],
  providers: [ThirdPartySetupDataService]
})

export class InterfaceCodeMappingComponent implements OnInit {
  toolbarList: Array<any>;
  printOptionsList: any;
  message: { [key: string]: string };
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  tpaCodeMappings: any;
  availableProcessTables: List<any>;
  tpaImportTables: List<any>;
  codeTypeTables: List<any>;
  rmCodeTables: List<any>;
  resources: any;
  thirdPartyTable: string = ''
  isTpa: boolean = false;
  public claimsForm: FormGroup;
  lbl_TPAType: string = '';
  lbl_codeType: string = '';
  lbl_RMCode: string = '';
  isTpaProcess: boolean = false;
  tpaCodeList: [[]];
  abc: List<any>;
  thirdPartyCodeMapping: string = '';
  tpsHeader: string = '';
  processCodeId: number = 0;
  tpsdeleteRequest: IRequest = InterfaceCodeDeleteRequest;
  tpscreateReq: IRequest = InterfaceCodeCreateReq;
  tpsgetReq: IRequest = InterfaceCodeReq;
  ttback: string = 'back';
  mlResources: any;
  mappedName: string = '';
  groupWidth: { [key: string]: string };
  resourceSubscription: Subscription;
  tpaSubscription: Subscription;
  confirmSubscription: Subscription;
  processCodeSubscription: Subscription;
  tpaImportSubscription: Subscription;
  codeListSubscription: Subscription;
  lblThirdPartyDisclaimer: string = '';
  isallowadd: boolean = false;
  gridToolbarList: List<Button>;
  columns: string[] = ['tpaSysCode', 'rmCode'];
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  constructor(public fb: FormBuilder, private route: ActivatedRoute, private router: Router,
    private thirdPartySetupDataService: ThirdPartySetupDataService,
    private confirmationDialogService: DxcConfirmationDialogService,
    private messageService: MessageService, private config: ConfigurationsetupService) {
    let url = '';
    this.processCodeId = this.route.snapshot.params.id;
    const tpasdeleteRequest = InterfaceCodeDeleteRequest.url;
    this.tpsdeleteRequest.url = this.thirdPartySetupDataService.getUtilityPath('thirdpartysetup/tpa/' + this.processCodeId + '/recordid/{rowId}');

    const tpasgetRequest = InterfaceCodeReq.url;
    this.tpsgetReq.url = this.thirdPartySetupDataService.getUtilityPath('thirdpartysetup/' + this.processCodeId);

    const tpascreateRequest = InterfaceCodeCreateReq.url;
    this.tpscreateReq.url = this.thirdPartySetupDataService.getUtilityPath('thirdpartysetup/tpa');
    this.route.queryParamMap.subscribe((params) => {
      this.isallowadd = params.get('isallowadd') == "true" ? true : false;
      this.setGridToolbar(this.isallowadd);
    });
  }

  ngOnInit() {
    this.createFormBuilder();
    this.resourceSubscription = this.thirdPartySetupDataService.getResource().subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.thirdPartyCodeMapping = this.resources.lblthirdPartyCodeMapping.description;
      this.tpsHeader = this.resources.lblTpsHeader.description;
      this.lbl_TPAType = data._embedded.pageResources.lblTPAName.description;
      this.lbl_codeType = data._embedded.pageResources.lblSelectCodeTable.description;
      this.lbl_RMCode = data._embedded.pageResources.lblSelectRMCodeTable.description;
      this.mlResources = data._embedded.pageResources;
      this.ttback = this.mlResources.ttback.description;
      this.lblThirdPartyDisclaimer = this.mlResources.lblThirdPartyDisclaimer.description;
    });
    this.groupWidth = {
      groupResourceValue: "100%"
    }

    this.processCodeSubscription = this.thirdPartySetupDataService.GetProgessTypesData(this.processCodeId).subscribe((data: any) => {
      if (data._options && data._options.links) {
        this.toolbarList = [];
        data._options.links.forEach(link => {
          this.toolbarList.push(link);
        });
      };

      this.SetDate(data);
      this.message = {
        deleteSuccess: this.resources.lblDeleted.description,
        saveSuccess: this.resources.lblSavesuccess.description,
        tpaSysCode: this.resources.lblThirdPartySysCodedr.description,
        rmCode: this.resources.lblRiskmasterCodedr.description,
      }
    });
  }
  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      tpaCodeList: [[]],
      selectedProcessType: [[]],
      selectedCodeType: [[]],
      selectedRMCodeType: [[]],
      tpaSysSelectedCodeId: [[]],
      rmSelectedCodeId: [[]],
      selectedTPAType: [[]],
    })
  }
  onChange = () => { };

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && changes.onLoad.currentValue && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
    }
  }

  tpaSysCodesField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'tpaSysSelectedCodeId',
    viewValue: 'tpaSysCode',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'tpaSysCode',
    style: '',
    visible: true,
    required: true,
    name: 'tpaSysSelectedCodeId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  rmCodeField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'rmSelectedCodeId',
    viewValue: 'rmCode',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'rmCode',
    style: '',
    visible: true,
    required: true,
    name: 'rmSelectedCodeId',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.tpaSysCodesField,
    this.rmCodeField,
  ]);

  SetDate = (data) => {
    this.tpaSysCodesField.options = [...data.tpaSysCodes.option];
    this.rmCodeField.options = [...data.rmCodes.option];
    this.availableProcessTables = data.processNames;
    this.tpaImportTables = data.tpaImportNames;
    this.codeTypeTables = data.codeType;
    this.rmCodeTables = data.rmCodeType;
    this.isTpaProcess = data.isTpaProcess;
    var currentTable = this.processCodeId;
    this.claimsForm.get('selectedProcessType').setValue(data.document.tpaCodeMapping.selectedProcessType);
    this.claimsForm.get('selectedTPAType').setValue(data.document.tpaCodeMapping.selectedTPAType);
    this.claimsForm.get('selectedCodeType').setValue(data.document.tpaCodeMapping.selectedCodeType);
    this.claimsForm.get('selectedRMCodeType').setValue(data.document.tpaCodeMapping.selectedRMCodeType);
    this.claimsForm.get('tpaCodeList').setValue(data.mappedCodes);
    var itmVal = data.processNames.filter(function (item) {
      return item.value == currentTable;
    });
    this.mappedName = '[ ' + itmVal[0].label + ' ]';
  }

  customColumnRenderer = (data) => {
    var mappedCodes: any = {
      RMSelectedCodeId: this.crudGridComponent.expandedElement.rmSelectedCodeId,
      TPASysSelectedCodeId: this.crudGridComponent.expandedElement.tpaSysSelectedCodeId,
      Document: {
        TPACodeMapping: {
          SelectedProcessType: this.claimsForm.value.selectedProcessType,
          SelectedTPAType: this.claimsForm.value.selectedTPAType,
          SelectedCodeType: this.claimsForm.value.selectedCodeType,
          SelectedRMCodeType: this.claimsForm.value.selectedRMCodeType
        }
      }
    }
    this.crudGridComponent.expandedElement = mappedCodes;
  }


  onTpaTypeChange = (id: any) => {
    this.tpsgetReq.url = this.thirdPartySetupDataService.getUtilityPath('thirdpartysetup/' + this.processCodeId + '/tpaimport/' + id);
    this.tpaImportSubscription = this.thirdPartySetupDataService.GetTpaImportTypeData(this.processCodeId, id).subscribe((data: any) => {
      this.SetDate(data);
    });
  }

  onCodeTypeChange = (id: any) => {
    var tpavalue = 0;
    if (this.claimsForm.value.tpavalue && this.claimsForm.value.tpavalue > 0)
      tpavalue = this.claimsForm.value.selectedTPAType;

    var urlg = tpavalue > 0 ? 'thirdpartysetup/' + this.processCodeId + '/codelist/' + id + '/' + tpavalue :
      'thirdpartysetup/' + this.processCodeId + '/codelist/' + id;
    this.tpsgetReq.url = this.thirdPartySetupDataService.getUtilityPath(urlg);

    this.codeListSubscription = this.thirdPartySetupDataService.GetCodeListTypeData(this.processCodeId, id, this.claimsForm.value.selectedTPAType
    ).subscribe((data: any) => {
      this.SetDate(data);
    });
  }

  onRMCodeTypeChange = (id: any) => {

    var tpavalue = 0;
    if (this.claimsForm.value.tpavalue && this.claimsForm.value.tpavalue > 0)
      tpavalue = this.claimsForm.value.selectedTPAType;

    var urlct = tpavalue > 0 ? 'thirdpartysetup/' + this.processCodeId + '/codelist/' + this.claimsForm.value.selectedCodeType + '/rmcode/' + id + '/' + tpavalue :
      'thirdpartysetup/' + this.processCodeId + '/codelist/' + this.claimsForm.value.selectedCodeType + '/rmcode/' + id;
    this.tpsgetReq.url = this.thirdPartySetupDataService.getUtilityPath(urlct);

    this.thirdPartySetupDataService.GetRMCodeTypeData(
      this.processCodeId,
      this.claimsForm.value.selectedCodeType,
      id,
      this.tpaSubscription = this.claimsForm.value.selectedTPAType).subscribe((data: any) => {
        this.SetDate(data);
      });
  }

  backScreen = () => {
    if (this.claimsForm.dirty) {
      this.ConfirmDataChange('back');
    }
    else {
      this.router.navigate(['utilities/' + 'thirdpartysetup']);
    }
  }

  ConfirmDataChange = (from) => {
    const options = {
      title: this.mlResources.hdrconfirm.description,
      message: this.mlResources.confirmtxt.description,
      cancelText: this.mlResources.btncancel.description,
      confirmText: this.mlResources.btnok.description,
    };
    this.confirmationDialogService.confirm(options);
    this.confirmSubscription = this.confirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed) {
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
        switch (from) {
          case 'back':
            this.router.navigate(['utilities/' + 'thirdpartysetup']);
            break;
        }

      }
    });
  };

  formControlUpdater = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.BEFORESAVE:
        if (this.claimsForm.value.selectedCodeType <= 0) {
          obj.error.isError = true;
          obj.error.msg = this.resources.ValidCodetype.description;
          return false;
        }
        else if (this.claimsForm.value.selectedRMCodeType <= 0) {
          obj.error.isError = true;
          obj.error.msg = this.resources.ValidRMCodetype.description;
          return false;
        }
        else if (this.isTpaProcess && this.claimsForm.value.selectedTPAType <= 0) {
          obj.error.isError = true;
          obj.error.msg = this.resources.ValidTPAInterfaceCodes.description;
          return false;
        }
        break;
    }

    if (EAction.DELETEANDSAVE == obj.action) {
      this.claimsForm.markAsPristine();
    }
    else if (EAction.ADD == obj.action) {
      this.claimsForm.markAsPristine();
      this.claimsForm.markAsUntouched();
      this.messageService.Success(this.resources.lblSavesuccess.description);
    }
  };

  private setGridToolbar(allowAdd) {
    if(allowAdd){
    this.gridToolbarList = List<any>([
      {
        rel: 'delete',
        title: this.config.configservice.Resources?.gridRowDelete?.description,
        iconName: 'delete',
        label: this.config.configservice.Resources?.gridRowDelete?.description,
        request: this.tpsdeleteRequest,
        order: 2,
        accessKey: "d"
      }]);
     
      this.gridToolbarList = this.gridToolbarList.push({
        rel: 'add',
        title: this.config.configservice.Resources?.add?.description,
        iconName: 'add',
        label: this.config.configservice.Resources?.add?.description,
        request: this.tpscreateReq,
        order: 1,
        accessKey: "c"
      });

      this.gridToolbarList = this.gridToolbarList.push({
        rel: 'reload',
        title: this.config.configservice.Resources?.tltrefresh?.description,
        iconName: 'restore',
        label: this.config.configservice.Resources?.tltrefresh?.description,
        order: 3,
        accessKey: "r"
      });
    }
  }

  ngOnDestroy() {
    if (this.resourceSubscription != null)
      this.resourceSubscription.unsubscribe();
    if (this.confirmSubscription != null)
      this.confirmSubscription.unsubscribe();
    if (this.processCodeSubscription != null)
      this.processCodeSubscription.unsubscribe();
    if (this.tpaImportSubscription != null)
      this.tpaImportSubscription.unsubscribe();
    if (this.codeListSubscription != null)
      this.codeListSubscription.unsubscribe();
  }
}