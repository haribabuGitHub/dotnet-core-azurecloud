import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-securitysection',
  templateUrl: './securitysection.component.html',
  styleUrls: ['./securitysection.component.scss']
})
export class SecuritysectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  isVisible = false;
  ssoValue;
  constructor() { }

  ngOnInit() {
    this.parentFormGroup.get('useSSO').valueChanges.subscribe((val) => {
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
