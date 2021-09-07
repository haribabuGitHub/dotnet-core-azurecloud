import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup, Validators, AbstractControl } from '@angular/forms';
import { Component, OnInit, Input, OnChanges, SimpleChanges, OnDestroy } from '@angular/core';
import { DxcActivationCode } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-mediainterface-section',
  templateUrl: './mediainterface-section.component.html',
  styleUrls: ['./mediainterface-section.component.scss']
})
export class MediainterfaceSectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  UseMediaViewInterface: Subject<boolean> = new Subject();

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.parentFormGroup.get('useMediaViewInterface').valueChanges.pipe(takeUntil(this.UseMediaViewInterface)).subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useMediaViewInterface';
        this.label = this.resources.lblUseMediaViewInf.description;
      } else {
        this.isVisible = false;
        this.activateValue = false;
        this.moduleName = '';
      }
    });
  }
ngOnDestroy(): void{
  this.UseMediaViewInterface.next();
  this.UseMediaViewInterface.complete();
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
