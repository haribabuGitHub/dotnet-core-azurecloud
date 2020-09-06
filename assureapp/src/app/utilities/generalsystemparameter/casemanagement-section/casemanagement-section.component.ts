import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-casemanagement-section',
  templateUrl: './casemanagement-section.component.html',
  styleUrls: ['./casemanagement-section.component.scss']
})
export class CasemanagementSectionComponent implements OnInit {
  isVisible = false;
  moduleName = '';
  activateValue = false;
  label = '';
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  constructor(private helper: GeneralsystemparameterService) { }
  ngOnInit() {
    this.parentFormGroup.get('useCaseMgmt').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useCaseMgmt';
        this.label = this.resources.lblUseCaseMgmt;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }

  closeClick = (val: { [key: string]: string }) => {
    let moduleActiveCodeName = this.moduleName + ActiveCode.ActivationCode;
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
