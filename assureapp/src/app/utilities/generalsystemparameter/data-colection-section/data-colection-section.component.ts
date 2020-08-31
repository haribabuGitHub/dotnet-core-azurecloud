import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-data-colection-section',
  templateUrl: './data-colection-section.component.html',
  styleUrls: ['./data-colection-section.component.scss']
})
export class DataColectionSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  licenceOptions: List<any>;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  useIncidentCollection = 0;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.useIncidentCollection = this.parentFormGroup.get('useIncidentCollection').value;

    if (this.parentFormGroup.get('useIncidentCollection').value !== undefined &&
      (this.parentFormGroup.get('useIncidentCollection').value == -1 || this.parentFormGroup.get('useIncidentCollection').value == -2)) {
      this.parentFormGroup.get('useDataCollectionTemplates').enable();
    }
    else {
      this.parentFormGroup.get('useDataCollectionTemplates').disable();
    }

    this.parentFormGroup.get('useIncidentCollection').valueChanges.subscribe((val) => {
      if (val == -2) {
       this.parentFormGroup.get('useDataCollectionTemplates').enable();
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useIncidentCollection';
        this.label = this.resources.lblUseDataColl;
      }
      else if(val == -1)
      {
        this.parentFormGroup.get('useDataCollectionTemplates').enable();
      }
       else {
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
        this.label = this.resources.lblUseDataColl;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.licenceOptions = this.helper.licenceOptions;
    }
  }

  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + ActiveCode.ActivationCode;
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
