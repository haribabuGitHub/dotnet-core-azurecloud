import { Component, OnInit, SimpleChanges, ViewChild } from '@angular/core';
import { ThirdPartySetupDataService } from '../helper.service'
import {
  IDropdownProperties, IFieldsBaseProperties, EFieldsType,
  IRequest, EMethod, IResource, ELookupType, Mode, GridMode, EAction, DxcConfirmationDialogService, MessageService,
  ConfigurationsetupService,
  Button
} from '@dxc-technology/halstack-angular';
import { FormBuilder, FormGroup } from "@angular/forms";
import { List } from 'immutable';
import { ActivatedRoute, Router } from '@angular/router'
import { DxcCrudTableComponent } from '@dxc-technology/halstack-angular';
import { Subscription } from 'rxjs';

const TPSReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const TPSCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.POST
};

const TPSDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-processcodemapping',
  templateUrl: './processcodemappings.component.html',
  styleUrls: ['./processcodemappings.component.scss'],
  providers: [ThirdPartySetupDataService]
})
export class ProcesscodemappingsComponent implements OnInit {
  toolbarList: Array<any>;
  printOptionsList: any;
  message: { [key: string]: string };
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  tpaCodeMappings: any;
  processTables: [];
  rmTables: [];
  thirdPartyTable: string = ''
  rmxTable: string = ''
  headertxt: string = '';
  public claimsForm: FormGroup;
  tpaCodeList: [[]];
  resources: any;
  lblTpsHeader: string = '';
  processCodeId: number = 0;
  tpsdeleteRequest: IRequest = TPSDeleteRequest;
  tpscreateReq: IRequest = TPSCreateReq;
  tpsgetReq: IRequest = TPSReq;
  ttback: string = 'back';
  mlResources: any;
  mappedName: string = '';
  resourceSubscription: Subscription;
  processCodeSubscription: Subscription;
  confirmSubscription: Subscription;
  groupWidth: { [key: string]: string };
  isallowadd: boolean = false;
  columns: string[] = ['thirdPartyTable', 'rmxTable'];
  gridToolbarList: List<Button>;
  @ViewChild('crudgridcomponent', { static: false }) crudGridComponent: DxcCrudTableComponent;

  constructor(public fb: FormBuilder, private route: ActivatedRoute, private router: Router,
    private thirdPartySetupDataService: ThirdPartySetupDataService, private confirmationDialogService: DxcConfirmationDialogService
    , private messageService: MessageService, private config: ConfigurationsetupService) {
    let url = '';
    this.processCodeId = this.route.snapshot.params.id;
    const tpasdeleteRequest = TPSDeleteRequest.url;
    this.tpsdeleteRequest.url = this.thirdPartySetupDataService.getUtilityPath('thirdpartysetup/processcodemapping/' + this.processCodeId + '/processcode/{mapRowId}');

    const tpasgetRequest = TPSReq.url;
    this.tpsgetReq.url = this.thirdPartySetupDataService.getUtilityPath('thirdpartysetup/processcodemapping/processid/' + this.processCodeId);

    const tpascreateRequest = TPSCreateReq.url;
    this.tpscreateReq.url = this.thirdPartySetupDataService.getUtilityPath('thirdpartysetup/processcodemapping/processid/' + this.processCodeId);
    this.route.queryParamMap.subscribe((params) => {
      this.isallowadd = params.get('isallowadd') == "true" ? true : false;
      this.setGridToolbar(this.isallowadd);
    });
  }

  ngOnInit() {
    this.createFormBuilder();
    this.toolbarList = [{ rel: 'SAVE', title: 'Save' }];
    this.resourceSubscription = this.thirdPartySetupDataService.getResource().subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.lblTpsHeader = this.resources.lblTpsHeader.description;
      this.mlResources = data._embedded.pageResources;
      this.ttback = this.mlResources.ttback.description;
    });
    this.groupWidth = {
      groupResourceValue: "100%"
    }
    this.processCodeSubscription = this.thirdPartySetupDataService.Processcodemapping(this.processCodeId).subscribe((data: any) => {
      if (data._options && data._options.links) {
        this.toolbarList = [];
        data._options.links.forEach(link => {
          this.toolbarList.push(link);
        });
      };
      this.message = {
        deleteSuccess: this.resources.lblDeleted.description,
        saveSuccess: this.resources.lblSavesuccess.description,
        rmxTable: this.resources.lblRmaTable.description,
        thirdPartyTable: data.processTableName,
      }
      this.processTables = data.processTables;
      this.rmTables = data.rmTables;
      this.headertxt = data.tpApageText;
      this.thirdPartyTable = data.processTableName;
      this.rmxTable = this.resources.lblRmaTable.description;
      this.tpaCodeMappings = data.processMappings;
      this.processTablesField.options = this.processTables;
      this.rmTablesField.options = this.rmTables;
      this.tpsdeleteRequest = this.tpsdeleteRequest;
      this.mappedName = '[ ' + data.processTableName.slice(0, -11) + ' ]';
      this.claimsForm.get('tpaCodeList').setValue(data._embedded.processMappings);
    });
  }
  createFormBuilder = () => {
    return this.claimsForm = this.fb.group({
      tpaCodeList: [[]],
    })
  }
  onChange = () => { };

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && changes.onLoad.currentValue && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.processTablesField.options = this.processTables;
      this.rmTablesField.options = this.rmTables;
    }
  }

  processTablesField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'processTableValue',
    viewValue: 'thirdPartyTable',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'thirdPartyTable',
    style: '',
    visible: true,
    required: true,
    name: 'processTableValue',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  rmTablesField: IDropdownProperties = {
    theme: 'light',
    multiple: false,
    valueProperty: 'rmaTableNameValue',
    viewValue: 'rmxTable',
    disableRipple: false,
    iconPosition: '',
    margin: '',
    disabled: false,
    readonly: false,
    label: 'rmxTable',
    style: '',
    visible: true,
    required: true,
    name: 'rmaTableNameValue',
    options: [],
    fieldType: EFieldsType.dropdown,
    isApplyChangeEvent: false
  };

  upsertFields: List<IFieldsBaseProperties> = List([
    this.processTablesField,
    this.rmTablesField,
  ]);

  customColumnRenderer(data) {
    data.option = 'rmxTable' + "|" + 'thirdPartyTable';
    data.value = 'thirdPartyTable' + "|" + 'rmxTable';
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
  }

  formControlUpdater = (obj) => {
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
    if (allowAdd){
    this.gridToolbarList = List<Button>([
      {    
      rel: 'delete',
      title: this.config.configservice.Resources?.gridRowDelete?.description,
      iconName: 'delete',
      label: this.config.configservice.Resources?.gridRowDelete?.description,
      request: this.tpsdeleteRequest,
      order: 3,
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
        order: 4,
        accessKey: "r"
      });
    }
  }

  ngOnDestroy() {
    if (this.resourceSubscription != null)
      this.resourceSubscription.unsubscribe();
    if (this.processCodeSubscription != null)
      this.processCodeSubscription.unsubscribe();
    if (this.confirmSubscription != null)
      this.confirmSubscription.unsubscribe();
  }
}