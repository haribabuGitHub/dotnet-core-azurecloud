import { HttpParams } from '@angular/common/http';
import { IRequest, EMethod, ELookupType, EUserLookupOptions } from 'assureclaims-common';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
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
  lookupType = ELookupType;
  userLookupOptions = EUserLookupOptions;

  userGridRequest: IRequest = {
    // url: this.configService.configservice['CODESERVER'] + '/users',
    url: baseUsersPath,
    methodtype: EMethod.GET,
    params: new HttpParams()
      .set('loginName', 'dxc')
      .set('start', '0')
  };

  userGridStateRequest: IRequest = {
    url: baseGridStatePath.replace('{gridid}', 'userlookupmultitext'),
    methodtype: EMethod.GET,
  };


  constructor() { }

  ngOnInit() {
  }

}
