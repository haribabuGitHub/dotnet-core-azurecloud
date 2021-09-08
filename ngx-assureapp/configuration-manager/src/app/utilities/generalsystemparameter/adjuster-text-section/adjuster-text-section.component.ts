import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { GeneralsystemparameterService } from '../helper.service';
import { List } from 'immutable';
import {
  IRequest, EMethod, ELookupType, Mode, baseUsersPath, baseGroupsPath,
  GridMode, EUserLookupOptions, LocalStorageService
} from '@dxc-technology/halstack-angular';
import { HttpParams } from '@angular/common/http';
import { Subject, Subscription } from 'rxjs';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { take, takeUntil } from 'rxjs/operators';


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
  @ViewChild('lbl_useAdjusterStatusTracking', {static: true}) useAdjusterStatusTracking: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  docAttachNotificationOptionList: List<any>;
  notifyAdjusterOptionList: List<any>;
  documentAttachNotificationOptionSubscription: Subject<boolean> =new Subject();
  getAdjusterText: Subscription;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  disabled = false;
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
    this.notifyAdjusterOptionList = this.helper.notifyAdjusterOptionList;
    this.docAttachNotificationOptionList = this.helper.docAttachNotificationOptionList;

    if (this.parentFormGroup.get('documentAttachNotificationOption').value==0) {
      this.parentFormGroup.get('notifyAdjuterOption').disable();
      this.parentFormGroup.get('docAttachNotficationDefaultUserName').disable();
      this.parentFormGroup.get('docAttachEmailSubjectFormat').disable(); 
      this.disabled = true;     
     
    } else {      
      this.parentFormGroup.get('notifyAdjuterOption').enable();
      this.parentFormGroup.get('docAttachNotficationDefaultUserName').enable();
      this.parentFormGroup.get('docAttachEmailSubjectFormat').enable();    
      this.disabled = false;     
    }

    this.parentFormGroup.get('documentAttachNotificationOption').valueChanges.pipe(takeUntil(this.documentAttachNotificationOptionSubscription)).subscribe((val) => {
      if (val==0) {
        this.parentFormGroup.get('notifyAdjuterOption').disable();
        this.parentFormGroup.get('docAttachNotficationDefaultUserName').disable();
        this.parentFormGroup.get('docAttachEmailSubjectFormat').disable();
        this.disabled = true;     
      
      } else {
        this.parentFormGroup.get('notifyAdjuterOption').enable();
        this.parentFormGroup.get('docAttachNotficationDefaultUserName').enable();
        this.parentFormGroup.get('docAttachEmailSubjectFormat').enable();
        this.disabled = false;     
      }
    });
	
    this.getAdjusterText =	this.parentFormGroup.get('useAdjusterStatusTracking').valueChanges.pipe(take(1)).subscribe((val) => {
      if (val) {
        this.useAdjusterStatusTracking.infoShow();        
      } else {
        this.useAdjusterStatusTracking.infoHide();      
      }
    });
  }

  ngOnDestroy()
  {
    this.documentAttachNotificationOptionSubscription.next();
    this.documentAttachNotificationOptionSubscription.complete();
    if(this.getAdjusterText != null){
      this.getAdjusterText.unsubscribe();
    }
  }
  
 
}
