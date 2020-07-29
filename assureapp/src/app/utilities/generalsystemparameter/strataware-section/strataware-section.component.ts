import { HttpParams } from '@angular/common/http';
import { List } from 'immutable';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode, EUserLookupOptions} from 'assureclaims-common';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import { baseUsersPath, baseGroupsPath, baseGridStatePath } from '../../../core/services/service-resource.constant';

@Component({
  selector: 'app-strataware-section',
  templateUrl: './strataware-section.component.html',
  styleUrls: ['./strataware-section.component.scss']
})
export class StratawareSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;
  userGridRequest: IRequest = {
    // url: this.configService.configservice['CODESERVER'] + '/users',
    url: baseUsersPath,
    methodtype: EMethod.GET,
    params: new HttpParams()
      .set('loginName', 'dxc')
      .set('start', '0')
  };
  
  groupGridRequest: IRequest = {
    url: baseGroupsPath,
    methodtype: EMethod.GET,
    params: new HttpParams()
      .set('loginName', 'dxc')
      .set('start', '0')
  };
  
  userGridStateRequest: IRequest = {
    url: baseGridStatePath.replace('{gridid}', 'userlookupmultitext'),
    methodtype: EMethod.GET,
  };
  
  groupGridStateRequest: IRequest = {
    url: baseGridStatePath.replace('{gridid}', 'grouplookupmultitext'),
    methodtype: EMethod.GET,
  };

  lookupMode = Mode;
  GridModeValues = GridMode;
  canvasUserListRequest = this.userGridRequest;
  lookupType = ELookupType;
  userLookupOptions = EUserLookupOptions;
  resourceRequest = {
    
  };


  constructor() { }

  ngOnInit() {

    if(this.parentFormGroup.get('strataWare').value)
    {
      
      this.parentFormGroup.get('enableSingleuser').enable();
    }

    else 
    {
      this.parentFormGroup.get('enableSingleuser').disable();
      this.parentFormGroup.get('stratawareUserName').disable();
      


    }

    this.parentFormGroup.get('enableSingleuser').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('stratawareUserName').enable();
      }
      else{
        this.parentFormGroup.get('stratawareUserName').disable();
      }
    });

    this.parentFormGroup.get('strataWare').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('enableSingleuser').enable();

      }
      else{
        this.parentFormGroup.get('enableSingleuser').disable();
        this.parentFormGroup.get('stratawareUserName').disable();


      }
    });

  }

}
