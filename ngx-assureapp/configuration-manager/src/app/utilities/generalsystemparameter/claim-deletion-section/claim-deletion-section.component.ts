import { MessageService } from './../../../message.service';
import { HttpParams } from '@angular/common/http';
import { FormGroup, FormBuilder } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, ViewChild, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';

import { GeneralsystemparameterService } from './../helper.service';
import {
  IRequest, EMethod, ELookupType, Mode,
  GridMode, EUserLookupOptions,
  baseUsersPath, baseGroupsPath,
  DxcConfirmationDialogService, ConfigurationsetupService
} from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';


const UserGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  //params: new HttpParams()
  // .set('loginName', 'dxc')
  // .set('start', '0')
};

const MyUserGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GroupGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  /* params: new HttpParams()
     .set('loginName', 'dxc')
     .set('start', '0') */
};

const UserGridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
};

const GroupGridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
};

const LookupResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-claim-deletion-section',
  templateUrl: './claim-deletion-section.component.html',
  styleUrls: ['./claim-deletion-section.component.scss']
})
export class ClaimDeletionSectionComponent implements OnInit, OnDestroy {
  @ViewChild('lbl_useClaimDelTool', {static: true}) useClaimDelTool: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  isVisible = false;
  getClaimDeletion: Subject<boolean> = new Subject();
  label = '';
  activateValue = false;
  moduleName = '';
  availableUsers: List<any>;
  isConfirmation = false;
  usersPopupisVisible = false;
  disabled = false;
  lookupMode = Mode;
  GridModeValues = GridMode;
  userGridRequest = UserGridRequest;
  myUserGridRequest = MyUserGridRequest;
  groupGridRequest = GroupGridRequest;
  userGridStateRequest = UserGridStateRequest;
  lookupResourceRequest = LookupResourceRequest;
  groupGridStateRequest = GroupGridStateRequest;
  lookupType = ELookupType;
  userLookupOptions = EUserLookupOptions;
  resourceRequest = resourceRequest;
  noteText = '';

  public claimDeletionActivationForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private helper: GeneralsystemparameterService,
    private confirmationDialogService: DxcConfirmationDialogService,
    public config: ConfigurationsetupService,
    private messageService: MessageService) {
    let url = '';

    url = this.helper.getCodesPath(baseUsersPath);
    this.userGridRequest.url = url;
    this.userGridRequest.params = new HttpParams()
      .set('start', '0');

    url = this.helper.getCodesPath(baseUsersPath);
    this.myUserGridRequest.url = url;
    this.myUserGridRequest.params = new HttpParams()
      .set('start', '0')
      .set('view', 'myuser');

    url = '';
    url = this.helper.getCodesPath(baseGroupsPath);
    this.groupGridRequest.url = url;
    this.groupGridRequest.params = new HttpParams()
      .set('start', '0');

    url = '';
    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'userlookupmultitextnew'));
    this.userGridStateRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'grouplookupmultitextnew'));
    this.groupGridStateRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '559'));
    this.lookupResourceRequest.url = url;
  }

  ngOnInit() {
    this.claimDeletionActivationForm = this.fb.group({
      selectedUserList: [],
      availableUserGroups: []
    });

    if (this.parentFormGroup.get('useClaimDelTool').value &&
      this.parentFormGroup.get('useClaimDelTool').value === true) {
      this.disabled = false;
    } else {
      this.disabled = true;
    }
    this.parentFormGroup.get('useClaimDelTool').valueChanges.pipe(takeUntil(this.getClaimDeletion)).subscribe((val) => {
      if (val) {
        this.useClaimDelTool.infoShow();
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useClaimDelTool';
        this.label = this.resources.lblUseClaimDelTool.description;
        this.isConfirmation = true;
        this.noteText = this.resources.useClaimDelToolMessage.description;
      } else {
        this.useClaimDelTool.infoHide();
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.label = this.resources.lblUseClaimDelTool.description;
        this.isConfirmation = true;
        this.noteText = '';
      }
      if (this.parentFormGroup.get('useClaimDelTool').value) {
        this.disabled = false;
      } else
        this.disabled = true;
    });
  }
  
ngOnDestroy(): void {
  this.getClaimDeletion.next(); 
  this.getClaimDeletion.complete();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
    }
  }

  openClaimDeletionUsersPopup = () => {
    this.helper.getClaimDeletionUsers().subscribe((response) => {
      this.claimDeletionActivationForm.setValue(response);
      this.helper.ClaimDeletionToolUsers = response.availableUserGroups;
      this.availableUsers = this.helper.ClaimDeletionToolUsers;
      this.usersPopupisVisible = true;
    });
  }

  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + DxcActivationCode;
    if (val.isValidCode) {
      this.parentFormGroup.get(this.moduleName).setValue(true);
      this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(false);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
  }

  saveClaimDeletionUsers = () => {
    const selectedUsers = this.claimDeletionActivationForm.get('selectedUserList').value;
    this.helper.saveClaimDeletionUsers(selectedUsers).subscribe((response) => {
      if (response) {
        this.messageService.Success(this.resources.savedsuccessfully.description);
        this.usersPopupisVisible = false;
      }
    });
  }
}
