import { Component, OnChanges, OnInit, SimpleChanges, ViewChild } from '@angular/core';
import { MaintenanceModeService } from './helper';
import { FormBuilder, FormGroup } from "@angular/forms";
import { MessageService } from './../../message.service';
import { Button, DxcConfirmationDialogService }from '@dxc-technology/halstack-angular';
import { HttpParams } from '@angular/common/http';
import {baseUsersPath, baseGroupsPath, LocalStorageService, DxcLabelComponent, IRequest, EMethod, ELookupType, Mode, GridMode, EUserLookupOptions }from '@dxc-technology/halstack-angular';
import { take } from 'rxjs/operators';
import { List } from 'immutable';
import { Subscription } from 'rxjs';

const UserGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,  
};

const MyUserGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GroupGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,  
};

const UserGridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
};

const GroupGridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
};


const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const LookupResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-maintenancemode',
  templateUrl: './maintenancemode.component.html',
  styleUrls: ['./maintenancemode.component.scss'],
  providers: [MaintenanceModeService]
})
export class MaintenancemodeComponent implements OnInit {
  @ViewChild('lbl_maintenanceModeSetting', { static: true }) maintenanceModeSetting: DxcLabelComponent;
  submitted = false;
  userName: string;
  lookupMode = Mode;
  GridModeValues = GridMode;
  enableDisableMaintMode = false;
  taskManagerSetting = false;
  authUsers : any[]
  unAuthMsg: string;
  userGridRequest = UserGridRequest;
  myUserGridRequest = MyUserGridRequest;
  groupGridRequest = GroupGridRequest;
  userGridStateRequest = UserGridStateRequest;
  lookupResourceRequest = LookupResourceRequest;
  groupGridStateRequest = GroupGridStateRequest;
  lookupType = ELookupType;
  userLookupOptions = EUserLookupOptions;
  resourceRequest = resourceRequest;  
  searchTerm = '';
  toolbarList: List<Button>;
  public claimsForm: FormGroup;  
  resources: { [key: string]: { description: string, type: string } } = {};   
  currentSelectionSection: any;
  selectedSectionName: any;
  dataSubscription: Subscription;
  resourceSubscription: Subscription;
  saveDataSubscription: Subscription;

  constructor(public fb: FormBuilder, private maintenanceModeService: MaintenanceModeService,
    private messageService: MessageService, private confirmationDialogService: DxcConfirmationDialogService,private _localStorageService: LocalStorageService) 
    {
    this.userName = this._localStorageService.get('userName');
    let url = '';

    url = this.maintenanceModeService.getCodesPath(baseUsersPath);
    this.userGridRequest.url = url;
    this.userGridRequest.params = new HttpParams()
      .set('start', '0')

    url = this.maintenanceModeService.getCodesPath(baseUsersPath);
    this.myUserGridRequest.url = url;
    this.myUserGridRequest.params = new HttpParams()
      .set('start', '0')
      .set('view', 'myuser')

    url = '';
    url = this.maintenanceModeService.getCodesPath(baseGroupsPath);
    this.groupGridRequest.url = url;
    this.groupGridRequest.params = new HttpParams()
      .set('start', '0')

    url = '';
    url = this.maintenanceModeService.getResourcePath(this.maintenanceModeService.BaseGridStateURL.replace('{gridid}', 'userlookupmultitextnew'));
    this.userGridStateRequest.url = url;

    url = ''
    url = this.maintenanceModeService.getResourcePath(this.maintenanceModeService.BaseGridStateURL.replace('{gridid}', 'grouplookupmultitextnew'));
    this.groupGridStateRequest.url = url;

    url = '';
    url = this.maintenanceModeService.getResourcePath(this.maintenanceModeService.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.maintenanceModeService.getResourcePath(this.maintenanceModeService.ResourceRequestURL.replace('{pageid}', '559'));
    this.lookupResourceRequest.url = url;
  }

  ngOnInit(): void {
    this.claimsForm = this.createFormBuilder();
    this.toolbarList = List([{ rel: 'SAVE', title: 'Save', iconName: 'save', order: 1 }]);
    this.resourceSubscription = this.maintenanceModeService.getResource().pipe(take(1)).subscribe((data: any) => {      
      this.resources = data._embedded.pageResources;
    });
    this.dataSubscription =this.maintenanceModeService.GetMaintenance().pipe(take(1)).subscribe((data: any) => {
      this.setFormBuilder(data);
      if (data._options && data._options.links) {
        this.toolbarList = List();
        let counter = 1;
        data._options.links.forEach(link => {
          link.hidden = link.rel?.toLowerCase() != 'save'; link.label = link.rel?.toLowerCase();
          link.iconName = link.rel?.toLowerCase();
          link.order = counter++;
          this.toolbarList = this.toolbarList.push(link);
        });
      };      
    })

    this.claimsForm.get('maintenanceModeSetting').valueChanges.subscribe((val) => {
      if (val) {
        this.claimsForm.get('unAuthMsg').enable();
        this.claimsForm.get('authUsersList').enable();
      } else {
        this.claimsForm.get('unAuthMsg').disable();
        this.claimsForm.get('authUsersList').disable();
      }
    });

  };
  setFormBuilder(value) {
    this.claimsForm.get('maintenanceModeSetting').setValue(value.maintenanceModeSetting);
    this.claimsForm.get('authUsers').setValue(value.authUsers);
    this.claimsForm.get('unAuthMsg').setValue(value.unAuthMsg);    
    this.claimsForm.get('taskManagerSetting').setValue(value.taskManagerSetting);
    this.claimsForm.get('authUsersList').setValue(value.authUsersList);
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }
  
  ngOnDestroy(): void {
    if(this.resourceSubscription)this.resourceSubscription.unsubscribe();
    if(this.dataSubscription)this.dataSubscription.unsubscribe();
    if(this.saveDataSubscription)this.saveDataSubscription.unsubscribe();
  }

  onChange = (controlValue: boolean, control: string) => {
    switch (control.toLowerCase()) {
      case 'maintenancemodesetting':
        if (this.claimsForm.get('maintenanceModeSetting').value) {
          this.maintenanceModeSetting.infoShow();
        }
        else {
          this.maintenanceModeSetting.infoHide();
        }
        break; 
    }
  }

  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      maintenanceModeSetting: [false],
      authUsers: [[]],
      unAuthMsg: [''],
      taskManagerSetting: [false],
      authUsersList: [[]]
    })
  }  

  savemaintenancemodedata() {
    if (this.claimsForm.dirty) {
      
        var postData: any = { 
          maintenanceModeSetting: this.claimsForm.get('maintenanceModeSetting').value,
          authUsers : this.claimsForm.get('authUsers').value,
          unAuthMsg :this.claimsForm.get('unAuthMsg').value,
          taskManagerSetting: this.claimsForm.get('taskManagerSetting').value,
          authUsersList : this.claimsForm.get('authUsersList').value           
        }
        const isValidFormObj: any = this.maintenanceModeService.validateform(this.claimsForm, this.resources);
      if (!isValidFormObj.isValidForm) {
        setTimeout(() => {
          this.currentSelectionSection = isValidFormObj.currentSelection;
          this.selectedSectionName = isValidFormObj.currentSelection.name;
        }, 100);
        return false;
      }
      this.saveDataSubscription = this.maintenanceModeService.SaveMaintenanceStatus(postData).pipe(take(1)).subscribe((data: any) => {
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();              
        this.messageService.Success(this.resources.savedsuccessfully.description);                
        });            
    }
  }

}
