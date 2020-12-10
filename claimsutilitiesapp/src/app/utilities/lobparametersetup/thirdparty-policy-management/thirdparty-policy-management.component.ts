import { Component, OnInit, Input} from '@angular/core';
import { FormGroup } from '@angular/forms';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';
import { Subscription } from 'rxjs';


@Component({
  selector: 'app-thirdparty-policy-management',
  templateUrl: './thirdparty-policy-management.component.html',
  styleUrls: ['./thirdparty-policy-management.component.scss']
})
export class ThirdpartyPolicyManagementComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() lobCodeValue : string;

  useEnhancedPolicySubscription:Subscription;

  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';

  constructor() { }

  ngOnInit() {
    this.useEnhancedPolicySubscription = this.parentFormGroup.get('useEnhPol').valueChanges.subscribe((val) => {
      if (val) {
        this.isVisible = true;
        this.activateValue = true;
        this.moduleName = 'useEnhPol';
        this.label = this.resources.lblUseEnhPol.description;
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

  ngOnDestroy(){
    this.useEnhancedPolicySubscription.unsubscribe();
  }

}
