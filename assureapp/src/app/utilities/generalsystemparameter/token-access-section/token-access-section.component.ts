import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-token-access-section',
  templateUrl: './token-access-section.component.html',
  styleUrls: ['./token-access-section.component.scss']
})
export class TokenAccessSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };

  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  tokenAPICount = '';

  constructor() { }
  ngOnInit() {
    // this.tokenAPICount = this.parentFormGroup.get('tokenApiHitCount').get
    this.parentFormGroup.get('useToken').valueChanges.subscribe((val) => {
      if (val) {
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
