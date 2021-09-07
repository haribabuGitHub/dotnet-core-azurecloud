import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, OnDestroy } from '@angular/core';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-securitysection',
  templateUrl: './securitysection.component.html',
  styleUrls: ['./securitysection.component.scss']
})
export class SecuritysectionComponent implements OnInit, OnDestroy {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  isVisible = false;
  ssoValue;
  getUseSSO: Subject<boolean> = new Subject();
  constructor() { }

  ngOnInit() {
    this.parentFormGroup.get('useSSO').valueChanges.pipe(takeUntil(this.getUseSSO)).subscribe((val) => {
      if (val !== undefined && val) {
        this.isVisible = true;
        this.ssoValue = true;
        // this.parentFormGroup.get('useSSO').enable();
      } else {
        this.isVisible = false;
        this.ssoValue = false;
      }
    });
  }
  ngOnDestroy(): void{
    this.getUseSSO.next();
    this.getUseSSO.complete();
  }

  closeClick = (val) => {
    if (val.isValidCode) {
      this.parentFormGroup.get('useSSO').setValue(true);
      this.parentFormGroup.get('useSSOActivationCode').setValue(val.activationCode);
    } else {
      this.parentFormGroup.get('useSSO').setValue(false);
      this.parentFormGroup.get('useSSOActivationCode').setValue('');
    }
    this.isVisible = false;
  }

}
