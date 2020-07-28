import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { FormGroup, Validators, AbstractControl } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode } from 'assureclaims-common';
import { HttpParams } from '@angular/common/http';
import { baseCodesPath, baseResourcePath, baseGridStatePath } from '../../../core/services/service-resource.constant';

const CodeGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
  params: new HttpParams()
    .set('gridId', 'codelookuptext1')
    .set('start', '0')
};

const ResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};
@Component({
  selector: 'app-document-general-section',
  templateUrl: './document-general-section.component.html',
  styleUrls: ['./document-general-section.component.scss']
})
export class DocumentGeneralSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = ResourceRequest;
  gridCodeStateRequest = GridStateRequest;
  canvasDocumentModelRequest = CodeGridRequest;

  constructor(private helper: GeneralsystemparameterService) {
    let url = '';

    url = this.helper.getCodesPath(this.helper.CodeGridRequestURL);
    this.canvasDocumentModelRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL);
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getCodesPath(
      this.helper.CodeGridRequestURL.replace('{gridid}', 'codelookuptextnew'));
    this.gridCodeStateRequest.url = url;

  }

  ngOnInit() {
  }

}
