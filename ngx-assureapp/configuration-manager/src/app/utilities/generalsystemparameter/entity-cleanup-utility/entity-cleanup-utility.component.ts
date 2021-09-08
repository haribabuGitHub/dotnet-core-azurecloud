import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild, OnDestroy } from '@angular/core';
import { DxcLabelComponent, DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-entity-cleanup-utility',
  templateUrl: './entity-cleanup-utility.component.html',
  styleUrls: ['./entity-cleanup-utility.component.scss']
})
export class EntityCleanupUtilityComponent implements OnInit, OnDestroy {
  @ViewChild('lbl_useEntityCleanUp', {static: true}) useEntityCleanUp: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  getUseEntityCleanUp: Subject<boolean> = new Subject();
  constructor() { }

  ngOnInit() {
    if (this.parentFormGroup.get('useEntityCleanUp').value &&
      this.parentFormGroup.get('useEntityCleanUp').value == true) {
      this.parentFormGroup.get('changePayeeName').enable();
    }
    else {
      this.parentFormGroup.get('changePayeeName').disable();
      this.parentFormGroup.get('changePayeeName').setValue(false);
    }

    this.parentFormGroup.get('useEntityCleanUp').valueChanges.pipe(takeUntil(this.getUseEntityCleanUp)).subscribe((val) => {
      if (val) {
        this.useEntityCleanUp.infoShow();
        this.parentFormGroup.get('changePayeeName').enable();
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useEntityCleanUp';
        this.label = this.resources.lblUseEntityCleanupTool.description;
      } else {
        this.useEntityCleanUp.infoHide();
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
        this.parentFormGroup.get('changePayeeName').disable();
        this.parentFormGroup.get('changePayeeName').setValue(false);
      }
    });
  }
  ngOnDestroy(): void{
    this.getUseEntityCleanUp.next();
    this.getUseEntityCleanUp.complete();
  }


  closeClick = (val: { [key: string]: string }) => {
    const moduleActiveCodeName = this.moduleName + DxcActivationCode;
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
