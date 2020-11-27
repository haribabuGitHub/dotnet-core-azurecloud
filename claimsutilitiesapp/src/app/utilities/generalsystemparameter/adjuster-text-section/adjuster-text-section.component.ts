import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import { GeneralsystemparameterService } from '../helper.service';
import { List } from 'immutable';
import {
  IRequest, EMethod, ELookupType, Mode, baseUsersPath, baseGroupsPath,
  GridMode, EUserLookupOptions, ConfigurationsetupService
} from 'dxc-claims-lib';
import { HttpParams } from '@angular/common/http';
import { LocalStorageService } from 'angular-2-local-storage';


const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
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

const LookupResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GroupGridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
};


const UserGridRequest: IRequest = {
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

@Component({
  selector: 'app-adjuster-text-section',
  templateUrl: './adjuster-text-section.component.html',
  styleUrls: ['./adjuster-text-section.component.scss']
})
export class AdjusterTextSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  createDiaryAttachmentListOption: List<any>;
  assignDiaryAdjusterListOption: List<any>;

  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  userName: string;

  lookupMode = Mode;
  GridModeValues = GridMode;
  userGridRequest = UserGridRequest;
  userGridStateRequest = UserGridStateRequest;
  myUserGridRequest = MyUserGridRequest;
  groupGridRequest = GroupGridRequest;
  lookupResourceRequest = LookupResourceRequest;
  groupGridStateRequest = GroupGridStateRequest;
  resourceRequest = resourceRequest;
  
  lookupType = ELookupType;
  userLookupOptions = EUserLookupOptions;
  constructor(private helper: GeneralsystemparameterService,private _localStorageService: LocalStorageService) { 
    this.userName = this._localStorageService.get('userName');
    let url = '';

    url = this.helper.getCodesPath(baseUsersPath);
    this.userGridRequest.url = url;
    this.userGridRequest.params = new HttpParams()
      .set('start', '0');

    url = '';
    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'userlookuptextnew'));
    this.userGridStateRequest.url = url;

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
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '559'));
    this.lookupResourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'grouplookupmultitextnew'));
    this.groupGridStateRequest.url = url;


  }

  ngOnInit() {
    this.createDiaryAttachmentListOption = this.helper.createDiaryAttachmentListOption;
    this.assignDiaryAdjusterListOption = this.helper.assignDiaryAdjusterListOption;

    if (this.parentFormGroup.get('createDiaryAttachment').value==0) {
      this.parentFormGroup.get('assignDiaryAdjuster').disable();
      this.parentFormGroup.get('createDiaryAttachUserName').disable();
    } else {      
      this.parentFormGroup.get('assignDiaryAdjuster').enable();
      this.parentFormGroup.get('createDiaryAttachUserName').enable();
    }

    this.parentFormGroup.get('createDiaryAttachment').valueChanges.subscribe((val) => {
      if (val==0) {
        this.parentFormGroup.get('assignDiaryAdjuster').disable();
        this.parentFormGroup.get('createDiaryAttachUserName').disable();
      } else {
        this.parentFormGroup.get('assignDiaryAdjuster').enable();
        this.parentFormGroup.get('createDiaryAttachUserName').enable();
      }
    });
  }
  onchange = () => {    
  }
}
