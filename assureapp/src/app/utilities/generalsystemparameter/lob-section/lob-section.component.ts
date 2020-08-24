import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';
@Component({
  selector: 'app-lob-section',
  templateUrl: './lob-section.component.html',
  styleUrls: ['./lob-section.component.scss']
})
export class LobSectionComponent implements OnInit {
  isVisible = false;
  moduleName = '';
  activateValue = false;
  label = '';
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
    if(this.parentFormGroup.get('usePolicyInterface').value !== undefined && 
    this.parentFormGroup.get('usePolicyInterface').value == true)
    {
      this.parentFormGroup.get('useHCLOB').enable();
    }
    else
    {
      this.parentFormGroup.get('useHCLOB').disable();
      this.parentFormGroup.get('useHCLOB').setValue(false);
    }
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
    this.parentFormGroup.get('useGCLOB').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useGCLOB';
        this.label = this.resources.lblUseGC;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useDILOB').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useDILOB';
        this.label = this.resources.lblUseNonOcc;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('usePCLOB').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'usePCLOB';
        this.label = this.resources.lblUsePC;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useVALOB').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useVALOB';
        this.label = this.resources.lblUseVA;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useWCLOB').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useWCLOB';
        this.label = this.resources.lblUseWC;

      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useLCLOB').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useLCLOB';
        this.label = this.resources.lblUseLF;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useHCLOB').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useHCLOB';
        this.label = this.resources.lblUseHC;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }


  closeClick = (val: { [key: string]: string }) => {
    let moduleActiveCodeName = this.moduleName + ActiveCode.ActivationCode;
    moduleActiveCodeName = moduleActiveCodeName.replace('LOB' + ActiveCode.ActivationCode, 'Lob' + ActiveCode.ActivationCode)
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
