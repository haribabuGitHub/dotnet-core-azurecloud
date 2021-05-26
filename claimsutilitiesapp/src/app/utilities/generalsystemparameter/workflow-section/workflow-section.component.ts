import { IRequest, EMethod, Mode, GridMode, ELookupType, baseCodesPath } from 'dxc-claims-lib';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { GeneralsystemparameterService } from '../helper.service';
import { List } from 'immutable';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';
import { ActivationCode } from 'dxc-claims-lib';
import { Subscription } from 'rxjs';

const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

@Component({
  selector: 'app-workflow-section',
  templateUrl: './workflow-section.component.html',
  styleUrls: ['./workflow-section.component.scss']
})
export class WorkflowSectionComponent implements OnInit {
  @ViewChild('lbl_useWorkflow', {static: true}) useWorkflow: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  allowMultipleSelection = true;
  isVisible = false;
  checkCopartCriteriaSubscription: Subscription;
  lookupMode = Mode;
  GridModeValues = GridMode;
  lookupType = ELookupType;
  resourceRequest = resourceRequest;
  orghResource: IRequest;
  label = '';
  activateValue = false;
  moduleName = '';
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    if (this.parentFormGroup.get('useWorkflow').value) {
      this.label = this.resources.lblUseWorkflow.description;
      this.moduleName = 'useWorkflow';
      this.parentFormGroup.get('workflowUrl').enable();
    }
    else {
      this.isVisible = false;
      this.activateValue = false;
      this.moduleName = '';
      this.parentFormGroup.get('workflowUrl').disable();
    }

    this.checkCopartCriteriaSubscription = this.parentFormGroup.get('useWorkflow').valueChanges.subscribe((val) => {
      if (val) {
        this.label = this.resources.lblUseWorkflow.description;
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useWorkflow';
        this.useWorkflow.infoShow();
        this.parentFormGroup.get('workflowUrl').enable();
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.useWorkflow.infoHide();
        this.parentFormGroup.get('workflowUrl').disable();
      }
    });
  }
  ngOnDestroy(){
    this.checkCopartCriteriaSubscription.unsubscribe();
  }
  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + ActivationCode;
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

}
