import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LobparametersetupService } from './../helper.service';
import { IRequest, EMethod, baseCodesPath, ELookupType, Mode, GridMode } from 'dxc-claims-lib';

const ReserveCollectionRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,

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
  selector: 'app-reserve-collection-section',
  templateUrl: './reserve-collection-section.component.html',
  styleUrls: ['./reserve-collection-section.component.scss']
})


export class ReserveCollectionSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;


  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  reserveCollectionRequest = ReserveCollectionRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  constructor(private helper: LobparametersetupService) {
    let url = '';

    url = this.helper.getCodesPath(baseCodesPath.replace('{codetable}', 'RESERVE_TYPE'));
    this.reserveCollectionRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(
      this.helper.BaseGridStateURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridStateRequest.url = url;
  }

  ngOnInit() {
    if (this.parentFormGroup.get('preventCollectionsForPerReserve').value > 0) {
      this.parentFormGroup.get('rsvCollRsvTypeCodeList').enable();
    }
    else {
      this.parentFormGroup.get('rsvCollRsvTypeCodeList').disable();
    }
  }

}
