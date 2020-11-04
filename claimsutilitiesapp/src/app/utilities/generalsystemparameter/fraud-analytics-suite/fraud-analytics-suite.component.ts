import { List } from 'immutable';
import { GeneralsystemparameterService } from './../helper.service';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

@Component({
  selector: 'app-fraud-analytics-suite',
  templateUrl: './fraud-analytics-suite.component.html',
  styleUrls: ['./fraud-analytics-suite.component.scss']
})
export class FraudAnalyticsSuiteComponent implements OnInit, OnChanges {

  @ViewChild('lbl_enableFAS', {static: true}) enableFAS: LabelComponent;
  @ViewChild('lbl_fileLocationSelection', {static: false}) fileLocationSelection: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: { description: string, type: string } };
  @Input() onLoad: boolean;

  fasSystemList: List<any>;
  fasFileLocationList: List<any>;
  isFTPLocation = false;
  isSharedLocation = false;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  noteText = '';

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    if (this.parentFormGroup.get('fileLocationSelection').value === 1) {
      this.isFTPLocation = true;
      this.isSharedLocation = false;
    } else if (this.parentFormGroup.get('fileLocationSelection').value === 2) {
      this.isFTPLocation = false;
      this.isSharedLocation = true;
    } else {
      this.isFTPLocation = false;
      this.isSharedLocation = false;
    }

    this.parentFormGroup.get('fileLocationSelection').valueChanges.subscribe((val) => {
      if (val === 2) {
       this.fileLocationSelection.infoShow();
        this.isFTPLocation = false;
        this.isSharedLocation = true;
      } else if (val === 1) {
        this.fileLocationSelection.infoShow();
        this.isFTPLocation = true;
        this.isSharedLocation = false;
      } else {
        this.fileLocationSelection.infoHide();
        this.isFTPLocation = false;
        this.isSharedLocation = false;
      }
    });
    this.parentFormGroup.get('enableFAS').valueChanges.subscribe((val) => {
      if (val) {
        this.enableFAS.infoShow();  
        
      } else {
        this.enableFAS.infoHide();
      }
    });

    this.parentFormGroup.get('fasSystem').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'fasSystem';
        for (let i = 0; i < this.parentFormGroup.get('fasSystemList').value.length; i++) {
          if (this.parentFormGroup.get('fasSystemList').value[i].value === 1) {
            this.label = this.parentFormGroup.get('fasSystemList').value[i].label;
          }
        }
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }


  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.fasSystemList = this.helper.fasSystemOption;
      this.fasFileLocationList = this.helper.fasFileLocationOption;
    }
  }

  onChange(event, type) {

  }

  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + ActiveCode.ActivationCode;
    if (val.isValidCode) {
      this.parentFormGroup.get(this.moduleName).setValue(1);
      this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(0);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
  }
}
