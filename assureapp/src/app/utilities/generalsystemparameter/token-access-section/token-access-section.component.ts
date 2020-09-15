import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-token-access-section',
  templateUrl: './token-access-section.component.html',
  styleUrls: ['./token-access-section.component.scss']
})
export class TokenAccessSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;
  isInfiniteText = false;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  tokenAPICount = '';
  startTokenCount = '';
  endTokenCount = '';
  licenceOptions: List<any>;
  tokenMode = '';
  constructor(private helper: GeneralsystemparameterService) { }
  ngOnInit() {
    this.startTokenCount = this.parentFormGroup.get('tokenApiHitCount').value.split(':')[0];
    this.endTokenCount = this.parentFormGroup.get('tokenApiHitCount').value.split(':')[1];
    this.tokenMode = this.parentFormGroup.get('useToken').value;
    this.isInfiniteText = (this.parentFormGroup.get('tokenApiHitCount').value !== '' && this.parentFormGroup.get('tokenApiHitCount').value.split(':')[1] === '-1') ? true : false;
    this.parentFormGroup.get('useToken').valueChanges.subscribe((val) => {
      if (val == -2) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useToken';
        this.label = this.resources.lblUseToken;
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
    if (val.isValidCode) {
      this.parentFormGroup.get(this.moduleName).setValue(-2);
      this.parentFormGroup.get(moduleActiveCodeName).setValue(val.activationCode);
      this.parentFormGroup.get('tokenApiHit').setValue(parseFloat(val.activationValue));
      if (val.activationValue !== '' && val.activationValue === '-1') {
        this.isInfiniteText = true;
      } else {
        this.startTokenCount = val.activationValue;
        this.endTokenCount = val.activationValue;
        this.isInfiniteText = false;
      }
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(this.tokenMode);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
      this.parentFormGroup.get('tokenApiHit').setValue(0);
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
  }

}
