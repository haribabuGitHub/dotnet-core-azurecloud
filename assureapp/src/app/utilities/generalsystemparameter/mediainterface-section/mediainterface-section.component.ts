import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup, Validators, AbstractControl } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';

@Component({
  selector: 'app-mediainterface-section',
  templateUrl: './mediainterface-section.component.html',
  styleUrls: ['./mediainterface-section.component.scss']
})
export class MediainterfaceSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.parentFormGroup.get('useMediaViewInterface').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useMediaViewInterface';
        this.label = this.resources.lblUseMediaViewInf;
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
