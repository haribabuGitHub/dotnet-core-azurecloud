import { Component, ElementRef, ViewChild, OnInit, Input, Output, EventEmitter, forwardRef, ViewEncapsulation } from '@angular/core';
import { IRequest, EMethod } from '../../../models/startup/configuration.model';
import { HttpParams } from '@angular/common/http';
import { ELookupType, Mode, GridMode, EUserLookupOptions } from '../../../models/lookup/lookup';
import { IUsers } from '../../../models/lookup/lookup.model';
import { BaselookupComponent } from '../baselookup/baselookup.component';
import { BaseComponent } from '../../basecomponent';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { Helper } from '../../../helpers/grid/helper';
import { EventType } from '../../../models/grid/grid.model';
import { LookupService } from '../../../services/lookup/lookup.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'assureclaims-common-user-lookup',
  templateUrl: './userlookup.component.html',
  styleUrls: ['./userlookup.component.scss'],
  encapsulation: ViewEncapsulation.None,
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => UserLookupComponent),
    multi: true,

  }]
})
export class UserLookupComponent extends BaseComponent implements ControlValueAccessor {

  @ViewChild('baseLookup', { static: false }) baseLookup: BaselookupComponent<IUsers | Array<IUsers>>;;

  @Input('id') id: string;
  @Input('lookuptype') lookupType: ELookupType = ELookupType.MULTI;
  @Input('mode') mode: Mode = Mode.GRID;
  @Input('gridmode') gridMode: GridMode = GridMode.MODAl;
  @Input('label') label: string;
  @Input('key') key: string;
  @Input('isrequired') required: boolean;
  @Input('usergridrequest') userGridRequest: IRequest;
  @Input('groupgridrequest') groupGridRequest: IRequest;
  @Input('usergridstaterequest') userGridStateRequest: IRequest;
  @Input('groupgridstaterequest') groupGridStateRequest: IRequest;
  @Input('resourcerequest') resourceRequest: IRequest;
  @Input('lookupresourcerequest') lookupResourceRequest: IRequest;
  @Input('disabled') disabled: false;
  @Input('userlookupoptions') userlookupoptions: Array<EUserLookupOptions> = [EUserLookupOptions.MyUsers, EUserLookupOptions.Users, EUserLookupOptions.Groups];
  @Output()
  resultChange: EventEmitter<IUsers | Array<IUsers>> = new EventEmitter<IUsers | Array<IUsers>>();

  @Input()
  get result() {
    return this.resultValue;
  }

  set result(val) {
    console.log('call user lookup');
    this.resultValue = val;
    this.resultChange.emit(this.resultValue);
    this.registerOnChangeFn(this.resultValue);
  }

  resultValue;
  selectedIndex: number = 0;
  allowMyUsers: boolean = false;
  allowUsers: boolean = false;
  allowGroups: boolean = false;
  gridRequest: IRequest;
  gridStateRequest: IRequest;
  gridId: string = '';
  rowIdentity: string = '';
  resources: any;
  constructor(private commonServiceEvent: Helper, private lookupService: LookupService,) {
    super();
  }

  ngOnInit() {
    this.UpdateLookupOptions();
    this.GetLookupResources();
  }

  registerOnChangeFn = (value) => { };
  registerOnTouchFn = () => { };

  lookupEvent = (value) => {
  };

  getMyUsersList = () => {
    this.gridStateRequest = this.userGridStateRequest;
    this.gridId = "myusersgrid";
    this.rowIdentity = "users";
    this.gridRequest = this.userGridRequest;
    if (this.gridRequest) {
      if (this.gridRequest.params && (!this.gridRequest.params.has('view'))) {
        this.gridRequest.params = this.gridRequest.params.append('view', 'myuser');
      }
      else if(this.gridRequest.params == null) {
        this.gridRequest.params = new HttpParams().set('view', 'myuser');
      }
    }
  }

  getUsersList = () => {
    this.gridStateRequest = this.userGridStateRequest;
    this.gridId = "usersgrid";
    this.rowIdentity = "users";
    this.gridRequest = this.userGridRequest;
    if (this.gridRequest) {
      if (this.gridRequest.params && this.gridRequest.params.has('view')) {
        this.gridRequest.params = this.gridRequest.params.delete('view');
      }
    }
  }

  getGroupsList = () => {
    this.gridStateRequest = this.groupGridStateRequest;
    this.gridId = "groupsgrid";
    this.rowIdentity = "groups";
    this.gridRequest = this.groupGridRequest;
  }

  tabSelection = (tabInfo) => {
    if (tabInfo && tabInfo.tab) {
      let tabLabel = tabInfo.tab.textLabel;
      this.baseLookup.showGrid = false;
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
      this.selectedIndex = tabInfo.index;      
      setTimeout(() => {this.baseLookup.showGrid = true });
      this.baseLookup.showGrid = true;
      //this.baseLookup.reloadLookupGrid();
    }
  }

  gridEventResponse = (ev): boolean => {
    let returnValue = false;
    switch (ev.eventtype) {
      case EventType.CLICK:
        if (ev.cell && ev.cell.colId == 'isFavorite') {    
          const row = ev.data;
          if (row && row._options && row._options.links) {
            let link = row._options.links.filter((x) => (x.rel &&  x.rel.toLowerCase() === 'update' && x.method && x.method.toLowerCase() === 'patch'));
            if(link.length > 0)
            {
              let request:IRequest = {
                url: link[0].href,
                methodtype: EMethod.PATCH,
                body: {
                  IsFavorite: !row.isFavorite
                } 
              };
              this.lookupService.updateFavoriteUser(request).subscribe((response) => {
                this.baseLookup.showGrid = false;
                if (response == true) {                
                  returnValue = false;
                }
                setTimeout(() => {this.baseLookup.showGrid = true }, 100);
              });
            }
          }
        }
        break;
      default:
        break;
    }
    return returnValue;
  }

  displayFn = (user: IUsers) => {
    if (user && user.name) {
      return user.name;
    } else {
      return '';
    }
  }

  setResult = (val) => {
    var resultValues = [];
    switch (this.lookupType) {
      case ELookupType.MULTI:
        if (!this.resultValue) {
          this.resultValue = [];
        }
        if (val.constructor === Array) {
          val.forEach(element => {
            const filteredValue = this.resultValue.filter((x) => (x.id === element.id && x.type === element.type));
            if (filteredValue == null || (filteredValue != null && filteredValue.length === 0) && element != null && element.id > 0) {
              resultValues.push(element);
            }
          });
        } else {
          const filteredValue = this.resultValue.filter((x) => (x.id === val.id && x.type === val.type));
          if (!filteredValue && val.id > 0) {
            resultValues.push(val);
          }
        }
        break;
      default:
        resultValues = val != null && val.id > 0 ? val : resultValues;
        break;
    }
    return resultValues;
  }

  writeValue(val: any): void {
    if (val)
      this.resultValue = val;
    else
      this.resultValue = this.lookupType === ELookupType.MULTI ? [] : {};
  }

  registerOnChange(fn: any): void {
    this.registerOnChangeFn = fn;
  }

  registerOnTouched(fn: any): void {
    this.registerOnTouchFn = fn;
  }

  setDisabledState(value): void {
    this.disabled = value;
  }

  private UpdateLookupOptions(): void {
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
    if (this.userlookupoptions.indexOf(EUserLookupOptions.MyUsers) >= 0)
      this.getMyUsersList();
    else if (this.userlookupoptions.indexOf(EUserLookupOptions.Users) >= 0)
      this.getUsersList();
    else if (this.userlookupoptions.indexOf(EUserLookupOptions.Groups) >= 0)
      this.getGroupsList();
  }

  private GetLookupResources(): void{
    this.lookupService.getResource(this.lookupResourceRequest).subscribe((resource: any) => {
      if(resource && resource._embedded && resource._embedded.pageResources)
				this.resources = resource._embedded.pageResources;
    });
  }
}
