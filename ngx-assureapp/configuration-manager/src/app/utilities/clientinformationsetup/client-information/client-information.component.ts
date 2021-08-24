import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { ClientInformationSetupService } from './../helper.service';
import { ConfigurationsetupService, IRequest, EMethod, baseCodesPath, ELookupType, GridMode, Mode, DxcInputTextModule } from '@dxc-technology/halstack-angular';
import { HttpParams } from '@angular/common/http';

const DistributionMediaListRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
};

const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const gridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-client-information',
  templateUrl: './client-information.component.html',
  styleUrls: ['./client-information.component.scss']
})
export class ClientInformationComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  lookupMode = Mode;
  inputMode = DxcInputTextModule;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  dataFormat = '';

  distributionMediaListRequest = DistributionMediaListRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;

  constructor(private helper: ClientInformationSetupService,
    private config: ConfigurationsetupService,) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'DISTRIBUTION_MEDIA'));
    this.distributionMediaListRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;
  }

  ngOnInit() {
    if (this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.userlocal) {
      this.dataFormat = this.config.configservice.Settings.userlocal["dateFormat"];
    }
  }
}
