import { FormGroup } from '@angular/forms';
import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild } from '@angular/core';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode, EUserLookupOptions } from 'dxc-claims-lib';
import { HttpParams } from '@angular/common/http';
import { baseUsersPath, baseGroupsPath, ConfigurationsetupService } from 'dxc-claims-lib';
import { LocalStorageService } from 'angular-2-local-storage';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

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


const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const LookupResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-task-manager-section',
  templateUrl: './task-manager-section.component.html',
  styleUrls: ['./task-manager-section.component.scss']
})
export class TaskManagerSectionComponent implements OnInit, OnChanges {
  @ViewChild('lbl_tmEmailNotification', {static: true}) tmEmailNotification: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  userName: string;

  lookupMode = Mode;
  GridModeValues = GridMode;
  //canvasUserListRequest = this.userGridRequest;
  userGridRequest = UserGridRequest;
  myUserGridRequest = MyUserGridRequest;
  groupGridRequest = GroupGridRequest;
  userGridStateRequest = UserGridStateRequest;
  lookupResourceRequest = LookupResourceRequest;
  groupGridStateRequest = GroupGridStateRequest;
  lookupType = ELookupType;
  userLookupOptions = EUserLookupOptions;
  resourceRequest = resourceRequest;

  taskManagerEmailOptions: any;
  constructor(private helper: GeneralsystemparameterService, private configService: ConfigurationsetupService, private _localStorageService: LocalStorageService) {
    this.userName = this._localStorageService.get('userName');
    let url = '';

    url = this.helper.getCodesPath(baseUsersPath);
    this.userGridRequest.url = url;
    this.userGridRequest.params = new HttpParams()
      .set('start', '0')

    url = this.helper.getCodesPath(baseUsersPath);
    this.myUserGridRequest.url = url;
    this.myUserGridRequest.params = new HttpParams()
      .set('start', '0')
      .set('view', 'myuser')

    url = '';
    url = this.helper.getCodesPath(baseGroupsPath);
    this.groupGridRequest.url = url;
    this.groupGridRequest.params = new HttpParams()
      .set('start', '0')

    url = '';
    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'userlookupmultitextnew'));
    this.userGridStateRequest.url = url;

    url = ''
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
    if (this.parentFormGroup.get('tmEmailNotification').value > 0) {

      this.parentFormGroup.get('tmEmailUsersList').enable();
      this.parentFormGroup.get('taskMgrJobFiles').enable();
    } else {
      this.parentFormGroup.get('tmEmailUsersList').disable();
      this.parentFormGroup.get('taskMgrJobFiles').setValue(false);
      this.parentFormGroup.get('taskMgrJobFiles').disable();
    }

    this.parentFormGroup.get('tmEmailNotification').valueChanges.subscribe((val) => {
      if (val !== undefined && parseInt(val) > 0) {
        this.tmEmailNotification.infoShow();
        this.parentFormGroup.get('taskMgrJobFiles').enable();
        this.parentFormGroup.get('tmEmailUsersList').enable();
        // this.parentFormGroup.get('multipleReInsurer').enable();
      } else {
        this.tmEmailNotification.infoHide();
        this.parentFormGroup.get('taskMgrJobFiles').setValue(false);
        this.parentFormGroup.get('tmEmailUsersList').disable();
        this.parentFormGroup.get('taskMgrJobFiles').disable();
      }
    });
  }

  taskManagerEmailOptionsChange = (event) => {
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.taskManagerEmailOptions = this.helper.taskEmailNotificationOption;
    }
  }

}
