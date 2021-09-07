import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-medical-management-section',
  templateUrl: './medical-management-section.component.html',
  styleUrls: ['./medical-management-section.component.scss']
})
export class MedicalManagementSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;

  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  getUseMedicalManagement: Subject<boolean> = new Subject();

  constructor() { }
  ngOnInit() {
    this.parentFormGroup.get('useMedicalManagement').valueChanges.pipe(takeUntil(this.getUseMedicalManagement)).subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useMedicalManagement';
        this.label = this.resources.lblUseMedMgmt.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }
  ngOnDestroy(): void{
    this.getUseMedicalManagement.next();
    this.getUseMedicalManagement.complete();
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
