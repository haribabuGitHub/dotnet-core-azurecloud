import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup, Validators, AbstractControl } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-papervision-section',
  templateUrl: './papervision-section.component.html',
  styleUrls: ['./papervision-section.component.scss']
})
export class PapervisionSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  getUsePaperVision: Subject<boolean> = new Subject();
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';

  constructor(private helper: GeneralsystemparameterService) {}

  ngOnInit() {
    this.parentFormGroup.get('usePaperVisionInterface').valueChanges.pipe(takeUntil(this.getUsePaperVision)).subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'usePaperVisionInterface';
        this.label = this.resources.lblUsePaperVisionDocSys.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });

  }
  ngOnDestroy(): void{
    this.getUsePaperVision.next();
    this.getUsePaperVision.complete();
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
