import { IRequest, EMethod, Mode, GridMode, ELookupType } from 'assureclaims-common';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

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
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';

  constructor(private helper: GeneralsystemparameterService) { }



  ngOnInit() {
    this.parentFormGroup.get('xybionMBREnable').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'xybionMBREnable';
        this.label = this.resources.lblXybionMBREnable;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }


  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + ActiveCode.ActivationCode;
    if (val.isValidCode) {
      this.parentFormGroup.get(this.moduleName).setValue(true);
      this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(false);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.xybionBankOptions = this.helper.getxybionOptionList();
    }
  }
}
