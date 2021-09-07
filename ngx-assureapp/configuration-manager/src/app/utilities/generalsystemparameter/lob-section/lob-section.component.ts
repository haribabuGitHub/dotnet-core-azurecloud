import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { take, takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-lob-section',
  templateUrl: './lob-section.component.html',
  styleUrls: ['./lob-section.component.scss']
})
export class LobSectionComponent implements OnInit, OnDestroy {
  getUseGCLOB: Subject<boolean> = new Subject();
  getUSEDILOB: Subject<boolean> = new Subject();
  getUsePCLOB: Subject<boolean> = new Subject();
  getUseVALOB: Subject<boolean> = new Subject();
  getUseWCLOB: Subject<boolean> = new Subject();
  getUseLCLOB: Subject<boolean> = new Subject();
  getUseHCLOB: Subject<boolean> = new Subject();
  isVisible = false;
  moduleName = '';
  activateValue = false;
  label = '';
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  constructor() { }

  ngOnInit() {
    if (this.parentFormGroup.get('usePolicyInterface').value !== undefined &&
      this.parentFormGroup.get('usePolicyInterface').value == true) {
      this.parentFormGroup.get('useHCLOB').enable();
    } else {
      this.parentFormGroup.get('useHCLOB').disable();
      this.parentFormGroup.get('useHCLOB').setValue(false);
    }

    this.parentFormGroup.get('useGCLOB').valueChanges.pipe(takeUntil(this.getUseGCLOB)).subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useGCLOB';
        this.label = this.resources.lblUseGC.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useDILOB').valueChanges.pipe(takeUntil(this.getUSEDILOB)).subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useDILOB';
        this.label = this.resources.lblUseNonOcc.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('usePCLOB').valueChanges.pipe(takeUntil(this.getUsePCLOB)).subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'usePCLOB';
        this.label = this.resources.lblUsePC.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useVALOB').valueChanges.pipe(takeUntil(this.getUseVALOB)).subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useVALOB';
        this.label = this.resources.lblUseVA.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useWCLOB').valueChanges.pipe(takeUntil(this.getUseWCLOB)).subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useWCLOB';
        this.label = this.resources.lblUseWC.description;

      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useLCLOB').valueChanges.pipe(takeUntil(this.getUseLCLOB)).subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useLCLOB';
        this.label = this.resources.lblUseLF.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
    this.parentFormGroup.get('useHCLOB').valueChanges.pipe(takeUntil(this.getUseHCLOB)).subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useHCLOB';
        this.label = this.resources.lblUseHC.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }
ngOnDestroy(): void{
  this.getUSEDILOB.next();
  this.getUSEDILOB.complete();
  this.getUseGCLOB.next();
  this.getUseGCLOB.complete();
  this.getUseHCLOB.next();
  this.getUseHCLOB.complete();
  this.getUseLCLOB.next();
  this.getUseLCLOB.complete();
  this.getUsePCLOB.next();
  this.getUsePCLOB.complete();
  this.getUseVALOB.next();
  this.getUseVALOB.complete();
  this.getUseWCLOB.next();
  this.getUseWCLOB.complete();
}

  closeClick = (val: { [key: string]: string }) => {
    let moduleActiveCodeName = this.moduleName + DxcActivationCode;
    moduleActiveCodeName = moduleActiveCodeName.replace('LOB' + DxcActivationCode, 'Lob' + DxcActivationCode)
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
