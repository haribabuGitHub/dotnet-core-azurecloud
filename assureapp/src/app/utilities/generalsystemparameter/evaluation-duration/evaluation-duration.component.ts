import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-evaluation-duration',
  templateUrl: './evaluation-duration.component.html',
  styleUrls: ['./evaluation-duration.component.scss']
})
export class EvaluationDurationComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  extendEvaluationMode ='';
  constructor() { }

  ngOnInit() {
    this.extendEvaluationMode = this.parentFormGroup.get('extendEvaluationMode').value;
  }

  openActivationCodePopup = () => {
      this.isVisible = true;
      this.activateValue = true;
      this.moduleName = 'extendEvaluationMode';
      this.label = this.resources.lblExtendEvalMode;
    };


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
}
