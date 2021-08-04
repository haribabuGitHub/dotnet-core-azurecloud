import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { OccurenceParameterService } from '../helper.service';
import { IRequest, EMethod, ELookupType, Mode, GridMode, baseCodesPath } from '@dxc-technology/halstack-angular';

const CodeGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const CodeGridRequest1: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};
@Component({
  selector: 'app-event-config-section',
  templateUrl: './event-config-section.component.html',
  styleUrls: ['./event-config-section.component.scss']
})
export class EventConfigSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() onLoad: boolean;
  @Input() resources: any;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  gridCodeStateRequest = GridStateRequest;
  eventConfigRequest = CodeGridRequest;
  sentinelIndicatorRequest = CodeGridRequest1;

  constructor(private helper: OccurenceParameterService) { 
  let url = '';

  url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'EVENT_CATEGORY'));
  this.eventConfigRequest.url = url;

  url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'EVENT_INDICATOR'));
  this.sentinelIndicatorRequest.url = url;

  url = '';
  url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
  this.resourceRequest.url = url;

  url = '';
  url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridCodeStateRequest.url = url;

  }
  ngOnInit() {
  }

}
