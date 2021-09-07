import { HttpParams } from '@angular/common/http';
import { List } from 'immutable';
import {
  IRequest, EMethod, ELookupType, Mode, baseUsersPath, baseGroupsPath,
  GridMode, EUserLookupOptions, ConfigurationsetupService, LocalStorageService
} from '@dxc-technology/halstack-angular';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild, OnDestroy } from '@angular/core';
import { GeneralsystemparameterService } from '../helper.service';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';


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
  selector: 'app-strataware-section',
  templateUrl: './strataware-section.component.html',
  styleUrls: ['./strataware-section.component.scss']
})
export class StratawareSectionComponent implements OnInit, OnDestroy {
  @ViewChild('lbl_strataWare', {static: true}) strataWare: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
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
  getEnableSingleUser: Subject<boolean> = new Subject();

  constructor(private helper: GeneralsystemparameterService, private configService: ConfigurationsetupService, private _localStorageService: LocalStorageService) {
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

    if (this.parentFormGroup.get('strataWare').value) {
      this.parentFormGroup.get('enableSingleuser').enable();
    } else {
      this.parentFormGroup.get('enableSingleuser').setValue(false);
      this.parentFormGroup.get('enableSingleuser').disable();
      this.parentFormGroup.get('stratawareUserName').disable();
    }

    if (this.parentFormGroup.get('enableSingleuser').value) {
      this.parentFormGroup.get('stratawareUserName').enable();
    } else {
      this.parentFormGroup.get('stratawareUserName').disable();
    }

    this.parentFormGroup.get('enableSingleuser').valueChanges.pipe(takeUntil(this.getEnableSingleUser)).subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('stratawareUserName').enable();
      } else {
        this.parentFormGroup.get('stratawareUserName').disable();
      }
    });

    this.parentFormGroup.get('strataWare').valueChanges.subscribe((val) => {
      if (val) {
        this.strataWare.infoShow();
        this.parentFormGroup.get('enableSingleuser').enable();
      } else {
        this.strataWare.infoHide();
        this.parentFormGroup.get('enableSingleuser').setValue(false);
        this.parentFormGroup.get('enableSingleuser').disable();
        this.parentFormGroup.get('stratawareUserName').disable();
      }
    });

  }
  ngOnDestroy(): void{
    this.getEnableSingleUser.next();
    this.getEnableSingleUser.complete();
  }

}
