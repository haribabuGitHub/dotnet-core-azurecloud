import { Component, Input, OnInit, ViewChild, ElementRef } from '@angular/core';
import { ThirdPartySetupDataService } from '../helper.service'
import { FormBuilder, FormGroup, Validators, FormControl } from "@angular/forms";
import { List } from 'immutable';
import { MessageService } from '../../../message.service';
import { IRequest, EMethod, DxcConfirmationDialogService } from '@dxc-technology/halstack-angular';
import { MatTabGroup } from '@angular/material/tabs';
import { Subscription } from 'rxjs';

const TPSReq: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const TPSCreateReq: IRequest = {
  url: '',
  methodtype: EMethod.PUT
};

const TPSDeleteRequest: IRequest = {
  url: '',
  methodtype: EMethod.DELETE
};
@Component({
  selector: 'app-thirdpartysetup',
  templateUrl: './thirdpartysetup.component.html',
  styleUrls: ['./thirdpartysetup.component.scss'],
  providers: [ThirdPartySetupDataService]
})
export class ThirdpartysetupComponent implements OnInit {
  @Input() functionToCall: Function;
  @ViewChild('sectionwithcrudgrid', { static: false }) sectionWithCrudGrid: any;
  @ViewChild('tabs', { static: false }) tabs: MatTabGroup;

  public claimsForm: FormGroup;
  toolbarList: Array<any>;
  processTypes: List<any>;
  searchTerm = '';
  lblThrdPartyInterfaceNamedr: string = '';
  processTables: List<any>;
  progessId: number = 0;
  resources: any;
  lblTpsHeader: string = '';
  ttinterfacemap: string = '';
  tttbalemap: string = '';
  tttdelete: string ='';
  ttaddtable: string ='';
  isSavePermitted: boolean = false;
  mappedCodes: List<any>;
  isTpaProcess: boolean = false;
  resourceSubscription: Subscription;
  thirdpartysetupSubscription: Subscription;
  saveThirdpartysetupSubscription: Subscription;
  removeThirdpartysetupSubscription: Subscription;
  confirmSubscription: Subscription;

  constructor(public fb: FormBuilder, private thirdPartySetupDataService: ThirdPartySetupDataService,
    private messageService: MessageService, private confirmationDialogService: DxcConfirmationDialogService
  ) {
    let url = '';
  }


  ngOnInit() {
    this.claimsForm = this.createFormBuilder();
    this.toolbarList = [{ rel: 'SAVE', title: 'Save' }];

    this.thirdPartySetupDataService.getResource().subscribe((data: any) => {
      this.lblThrdPartyInterfaceNamedr = data._embedded.pageResources.lblThrdPartyInterfaceNamedr.description;
      this.resources = data._embedded.pageResources;
      this.lblTpsHeader = this.resources.lblTpsHeader.description;
      this.ttinterfacemap = this.resources.ttinterfacemap.description;
      this.tttbalemap = this.resources.tttbalemap.description;
      this.tttdelete = this.resources.tttdelete.description;
      this.ttaddtable = this.resources.ttaddtable.description;
    });

    this.thirdpartysetupSubscription = this.thirdPartySetupDataService.Thirdpartysetup().subscribe((data: any) => {
      this.processTypes = data._embedded.processType;
      if (data._options && data._options.links) {
        this.toolbarList = [];
        data._options.links.forEach(link => {
          this.toolbarList.push(link);
          if (link.rel.toLowerCase() == 'save') {
            this.isSavePermitted = true;
          }
        });
      }
    });
  };

  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      interfacename: ['', Validators.required],
      query: ''
    });
  };

  searchClick = (value) => {
    this.searchTerm = value;
  }

  savetpainterface = () => {
    if (this.claimsForm.value.interfacename != null && this.claimsForm.value.interfacename != '') {
      var postData: any = {
        name: this.claimsForm.value.interfacename,
      }

      this.saveThirdpartysetupSubscription = this.thirdPartySetupDataService.SaveThirdpartysetup(postData).subscribe((data: any) => {
        if (data != null && data.error != null && data.errors.length > 0) {

        }
        else {
          this.messageService.Success(this.resources.lblSavesuccess.description);
          this.claimsForm.get('interfacename').setValue('');
          this.thirdpartysetupSubscription = this.thirdPartySetupDataService.Thirdpartysetup().subscribe((data: any) => {
            this.processTypes = data._embedded.processType;
          })
        }
      });
    }
    else {
      var msg = this.resources.InterfaceNameExist.description;
      this.messageService.Error(msg, '', 'interfacename');
    }
  }

  deleteRow = (processId) => {
    this.removeThirdpartysetupSubscription = this.thirdPartySetupDataService.RemoveThirdpartysetup(processId).subscribe((data: any) => {
      if (data != null && data.error != null && data.errors.length > 0) {

      }
      else {
        this.messageService.Success(this.resources.lblDeleted.description);
        this.thirdpartysetupSubscription = this.thirdPartySetupDataService.Thirdpartysetup().subscribe((data: any) => {
          this.processTypes = data._embedded.processType;
        });
      }
    });
  }

  deleteProcessName = (processId) => {
    const options = {
      title: this.resources.hdrconfirm?.description,
      message: this.resources.removeRecord?.description,
      cancelText: this.resources.btncancel?.description,
      confirmText: this.resources.btnok?.description
    };
    this.confirmationDialogService.confirm(options);
    this.confirmSubscription = this.confirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed) {
        this.deleteRow(processId);
      }
    });
  }

  ngOnDestroy() {
    if (this.resourceSubscription != null)
      this.resourceSubscription.unsubscribe();
    if (this.thirdpartysetupSubscription != null)
      this.thirdpartysetupSubscription.unsubscribe();
    if (this.saveThirdpartysetupSubscription != null)
      this.saveThirdpartysetupSubscription.unsubscribe();
    if (this.removeThirdpartysetupSubscription != null)
      this.removeThirdpartysetupSubscription.unsubscribe();
    if (this.confirmSubscription != null)
      this.confirmSubscription.unsubscribe();
  }
} 