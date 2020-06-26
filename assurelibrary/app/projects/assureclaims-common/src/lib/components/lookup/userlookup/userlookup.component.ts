import { Component, ElementRef, ViewChild, OnInit, Input, Output, EventEmitter, forwardRef } from '@angular/core';
import { IRequest, EMethod } from '../../../models/startup/configuration.model';
import { HttpParams } from '@angular/common/http';
import { ELookupType, Mode, GridMode, EUserLookupOptions } from '../../../models/lookup/lookup';
import { IUsers } from '../../../models/lookup/lookup.model';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Helper } from '../../../helpers/grid/helper';
import { EAction as Action, EAction } from '../../../models/startup/configuration.model';
import { isBuffer } from 'util';
import { Console } from 'console';

@Component({
  selector: 'assureclaims-common-user-lookup',
  templateUrl: './userlookup.component.html',
  styleUrls: ['./userlookup.component.scss'],
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => UserLookupComponent),
    multi: true
  }]
})
export class UserLookupComponent extends BaseComponent implements ControlValueAccessor {
  resultValue: IUsers | Array<IUsers>;
  @ViewChild('appFoo', { static: false }) appFoo: BaselookupComponent<IUsers | Array<IUsers>>;

  @Input('id') id: string;
  @Input('lookuptype') lookupType: ELookupType = ELookupType.MULTI;
  @Input('mode') mode: Mode = Mode.GRID;
  @Input('gridmode') gridMode: GridMode = GridMode.MODAl;
  @Input('label') label: string;
  @Input('key') key: string;
  @Input('isrequired') required: boolean;
  @Input('sourcerequest') userRequest: IRequest;
  @Input('resourcerequest') resourceRequest: IRequest;
  @Input('disabled') disabled: false;
  @Input('userlookupoptions') userlookupoptions: Array<EUserLookupOptions> = [EUserLookupOptions.MyUsers, EUserLookupOptions.Users, EUserLookupOptions.Groups];
  @Output()
  resultChange: EventEmitter<IUsers | Array<IUsers>> = new EventEmitter<IUsers | Array<IUsers>>();
  @Input()
  get result() {
    return this.resultValue;
  }

  set result(val) {
    debugger;
    console.log('call user lookup');
    this.resultValue = val;
    this.resultChange.emit(this.resultValue);
    this.registerOnChangeFn(this.resultValue);
  }


  allowMyUsers: boolean = false;
  allowUsers: boolean = false;
  allowGroups: boolean = false;

  constructor(private commonServiceEvent: Helper,) {
    super();
  }

  ngOnInit() {
    this.UpdateLookupOptions();
  }

  registerOnChangeFn = (value) => { };
  registerOnTouchFn = () => { };

  lookupEvent = (value) => {
    debugger;
    console.log('lookup event');
    console.log(value);
  };

  getMyUsersList = () => {
    this.userRequest = {
      url: 'http://localhost/RiskmasterAPI/users/customlist',
      methodtype: EMethod.POST,
      params: new HttpParams()
        .set('gridId', 'userlookupmultitext')
        .set('start', '0')
        .set('view', 'myuser'),
      body: {
        'LookupString': '',
        'OptionFlag': '',
        'Parentform': 'routediary',
        'SystemUserGroup': '',
        'caller': null,
        'lookupmode': ''
      }
    };
  }

  getUsersList = () => {
    this.userRequest = {
      url: 'http://localhost/RiskmasterAPI/users/customlist',
      methodtype: EMethod.POST,
      params: new HttpParams()
        .set('gridId', 'userlookupmultitext')
        .set('start', '0')
        .set('view', 'user'),
      body: {
        'LookupString': '',
        'OptionFlag': '',
        'Parentform': 'routediary',
        'SystemUserGroup': '',
        'caller': null,
        'lookupmode': ''
      }
    };
  }

  getGroupsList = () => {
    this.userRequest = {
      url: 'http://localhost/RiskmasterAPI/users/customlist',
      methodtype: EMethod.POST,
      params: new HttpParams()
        .set('gridId', 'userlookupmultitext')
        .set('start', '0')
        .set('view', 'group'),
      body: {
        'LookupString': '',
        'OptionFlag': '',
        'Parentform': 'routediary',
        'SystemUserGroup': '',
        'caller': null,
        'lookupmode': ''
      }
    };
  }

  tabSelection = (tabInfo) => {
    debugger;
    if (tabInfo && tabInfo.tab) {
      console.log(tabInfo);
      let tabLabel = tabInfo.tab.textLabel;
      switch (tabLabel) {
        case EUserLookupOptions.MyUsers:
          this.getMyUsersList();
          break;
        case EUserLookupOptions.Users:
          this.getUsersList();
          break;
        case EUserLookupOptions.Groups:
          this.getGroupsList();
          break;
      }
    }
  }

  displayFn = (user: IUsers) => {
    if (user && user.name) {
      return user.name;
    } else {
      return '';
    }
  }

  writeValue(val: any): void {
    this.resultValue = val;
  }

  registerOnChange(fn: any): void {
    this.registerOnChangeFn = fn;
  }

  registerOnTouched(fn: any): void {
    this.registerOnTouchFn = fn;
  }

  private UpdateLookupOptions(): void {
    debugger;
    this.userlookupoptions.forEach(option => {
      switch (option) {
        case EUserLookupOptions.MyUsers:
          this.allowMyUsers = true;
          break;
        case EUserLookupOptions.Users:
          this.allowUsers = true;
          break;
        case EUserLookupOptions.Groups:
          this.allowGroups = true;
          break;
      }
    });
  }
}
