import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-temp-access',
  templateUrl: './temp-access.component.html',
  styleUrls: ['./temp-access.component.scss']
})
export class TempAccessComponent implements OnInit , OnChanges{
  isVisible = false;
  moduleName = '';
  activateValue = false;
  label = '';
  tempAccessMode = 0;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  licenceOptions: List<any>;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
   this.tempAccessMode = this.parentFormGroup.get('useTempAccess').value;
   this.parentFormGroup.get('useTempAccess').valueChanges.subscribe((val) => {
    if (val == -2) {
      this.isVisible = true;
      this.activateValue = true;
      this.moduleName = 'useTempAccess';
      this.label = this.resources.lblUseTempAccess;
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
    } else {
      this.parentFormGroup.get(this.moduleName).setValue(this.tempAccessMode);
      this.parentFormGroup.get(moduleActiveCodeName).setValue('');
    }
    this.moduleName = '';
    this.label = '';
    this.activateValue = false;
    this.isVisible = false;
  }
}
