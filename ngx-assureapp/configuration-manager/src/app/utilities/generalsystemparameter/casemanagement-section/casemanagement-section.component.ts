import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-casemanagement-section',
  templateUrl: './casemanagement-section.component.html',
  styleUrls: ['./casemanagement-section.component.scss']
})
export class CasemanagementSectionComponent implements OnInit, OnDestroy {
  isVisible = false;
  moduleName = '';
  getCaseManagement: Subject<boolean> = new Subject();
  activateValue = false;
  label = '';
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  constructor(private helper: GeneralsystemparameterService) { }
  ngOnInit() {
    this.parentFormGroup.get('useCaseMgmt').valueChanges.pipe(takeUntil(this.getCaseManagement)).subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useCaseMgmt';
        this.label = this.resources.lblUseCaseMgmt.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }
  ngOnDestroy(): void {
    this.getCaseManagement.next(); 
    this.getCaseManagement.complete();
    }
    

  closeClick = (val: { [key: string]: string }) => {
    let moduleActiveCodeName = this.moduleName + DxcActivationCode;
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
