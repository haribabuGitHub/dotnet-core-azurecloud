import { baseCodesPath, baseResourcePath, baseGridStatePath } from './../../../core/services/service-resource.constant';
import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import { IRequest, EMethod, IResource, ELookupType, Mode, RowSelectionType, GridMode } from 'assureclaims-common';
import { HttpParams } from '@angular/common/http';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

const EventTypeRequest: IRequest = {
  url: baseCodesPath.replace('{codetable}', 'POLICY_CLAIM_LOB'),
  methodtype: EMethod.GET,

};

const resourceRequest: IRequest = {
  url: baseResourcePath.replace('{pageid}', '9112'),
  methodtype: EMethod.GET
};

const gridStateRequest: IRequest = {
  url: baseGridStatePath.replace('{gridid}', 'codelookuptextnew'),
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-eventsection',
  templateUrl: './eventsection.component.html',
  styleUrls: ['./eventsection.component.scss']
})
export class EventsectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  orghLevel: any;
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  eventTypeRequest = EventTypeRequest;
  resourceRequest = resourceRequest;
  gridStateRequest = gridStateRequest;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';

  constructor(private helper: GeneralsystemparameterService) {
    this.eventTypeRequest.url = this.helper.getCodesPath(this.eventTypeRequest.url);
    this.resourceRequest.url = this.helper.getResourcePath(this.resourceRequest.url);
    this.gridStateRequest.url = this.helper.getResourcePath(this.gridStateRequest.url);
   }

  ngOnInit() {
    this.parentFormGroup.get('usePSOReportingSys').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'usePSOReportingSys';
        this.label = this.resources.lblUsePSORepSys;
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
      this.orghLevel = this.helper.orghLevelOptions;
    }
  }
}
