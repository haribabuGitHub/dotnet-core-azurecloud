import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild } from '@angular/core';
import { ActivationCode } from 'dxc-claims-lib';

import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

@Component({
  selector: 'app-data-colection-section',
  templateUrl: './data-colection-section.component.html',
  styleUrls: ['./data-colection-section.component.scss']
})
export class DataColectionSectionComponent implements OnInit, OnChanges {
  @ViewChild('lbl_useIncidentCollection', {static: true}) useIncidentCollectionTextInfo: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  licenceOptions: List<any>;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  useIncidentCollection = 0;
  iconName = 'insights';
  imageposition: string = 'after';
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.useIncidentCollection = this.parentFormGroup.get('useIncidentCollection').value;
    this.helper.licenceOptions.forEach(hlo => {
      hlo.label = hlo.label.split(' ')[0];
      hlo.iconName = '';
    });
    this.licenceOptions = this.helper.licenceOptions;
    this.licenceOptions.forEach(lo => {
      lo.iconName = this.iconName;
    });
    if(this.parentFormGroup.get('useIncidentCollection').value == -1){
      this.licenceOptions.forEach(lo => {
        lo.iconName = this.iconName;
        lo.label = lo.label + ' [ ' + this.resources.lblEnding.description +' ' +this.parentFormGroup.get('incidentEvalDate').value+' ]';
      });
    }
    
    if (this.parentFormGroup.get('useIncidentCollection').value &&
      (this.parentFormGroup.get('useIncidentCollection').value == -1 || this.parentFormGroup.get('useIncidentCollection').value == -2)) {
      this.parentFormGroup.get('useDataCollectionTemplates').enable();
    }
    else {
      this.parentFormGroup.get('useDataCollectionTemplates').disable();
    }

    this.parentFormGroup.get('useIncidentCollection').valueChanges.subscribe((val) => {
      if (val == -2) {
        this.useIncidentCollectionTextInfo.infoShow();
       this.parentFormGroup.get('useDataCollectionTemplates').enable();
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useIncidentCollection';
        this.label = this.resources.lblUseDataColl.description;
      }
      else if(val == -1)
      {
        this.useIncidentCollectionTextInfo.infoShow();
        this.parentFormGroup.get('useDataCollectionTemplates').enable();
      }
       else {
        this.useIncidentCollectionTextInfo.infoHide();
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.parentFormGroup.get('useDataCollectionTemplates').disable();
      }
    });

    this.parentFormGroup.get('useDataCollectionTemplates').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useDataCollectionTemplates';
        this.label = this.resources.lblUseDataColl.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      //this.licenceOptions = this.helper.licenceOptions;
    }
  }

  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + ActivationCode;
    if(this.moduleName == 'useIncidentCollection'){
      if (val.isValidCode) {
        this.parentFormGroup.get(this.moduleName).setValue(-2);
        this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
      } else {
        this.parentFormGroup.get(this.moduleName).setValue(this.useIncidentCollection);
        this.parentFormGroup.get(moduleActiveCodeName).setValue('');
      }
      this.moduleName = '';
      this.label = '';
      this.activateValue = false;
      this.isVisible = false;
    }
    else if(this.moduleName == 'useDataCollectionTemplates'){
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

  onChange = () => {

  }
}
