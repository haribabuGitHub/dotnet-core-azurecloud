import { IRequest, EMethod, Mode, GridMode, ELookupType } from 'assureclaims-common';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import { HttpParams } from '@angular/common/http';

const gridRequest: IRequest = {
  url: '/RiskmasterAPI/codes/list',
  methodtype: EMethod.POST,
  params: new HttpParams()
    .set('gridId', 'codelookuptext1')
    .set('start', '0')
    .set('view', 'user'),
};

const resourceRequest: IRequest = {
  url: '/RiskmasterAPI/resources/pages/9122',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-xybion-section',
  templateUrl: './xybion-section.component.html',
  styleUrls: ['./xybion-section.component.scss']
})
export class XybionSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
    @Input() onLoad: boolean;

  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  canvasDocumentModelRequest = gridRequest;
  resourceRequest = resourceRequest;
  xybionBankOptions: any
  constructor(private helper: GeneralsystemparameterService) { }


  ngOnInit() {
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.xybionBankOptions = this.helper.getxybionOptionList();
    }
  }
}
