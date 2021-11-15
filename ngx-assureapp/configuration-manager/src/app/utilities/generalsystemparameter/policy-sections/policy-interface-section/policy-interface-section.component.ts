import { GeneralsystemparameterService } from './../../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild, OnDestroy } from '@angular/core';
import { pairwise, startWith, takeUntil } from 'rxjs/operators'
import { Subject, Subscription} from 'rxjs'
import { DxcConfirmationDialogService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';


@Component({
  selector: 'app-policy-interface-section',
  templateUrl: './policy-interface-section.component.html',
  styleUrls: ['./policy-interface-section.component.scss']
})
export class PolicyInterfaceSectionComponent implements OnInit, OnChanges, OnDestroy {
  @ViewChild('lbl_usePolicyInterface', {static: true}) usePolicyInterface: DxcLabelComponent;
  getPolicySearchOptions: any;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  isConfirmation = false;
  allowPolicySearchSubscription:Subscription;
  usePolicyInterfaceSubscription:Subscription;
  getUsePolicy: Subject<boolean> = new Subject();

  constructor(private helper: GeneralsystemparameterService,
    private confirmationDialogService: DxcConfirmationDialogService,
    public config: ConfigurationsetupService) { }

  ngOnInit() {
    if (this.parentFormGroup.get('usePolicyInterface').value !== undefined &&
      this.parentFormGroup.get('usePolicyInterface').value == true) {
      this.parentFormGroup.get('allowPolicySearch').enable();
      this.parentFormGroup.get('noReqFieldsForPolicySearch').enable();
      this.parentFormGroup.get('useHCLOB').enable();
      // this.parentFormGroup.get('fnolReserve').enable();
      this.parentFormGroup.get('policySearchCount').enable();
      this.parentFormGroup.get('useCodeMapping').enable();
      this.parentFormGroup.get('uploadCheckTotal').enable();
      this.parentFormGroup.get('allowAutoLogin').enable();
      this.parentFormGroup.get('enableTPAAccess').enable();
      this.parentFormGroup.get('searchExternalPolicy').enable();
    }
    else {
      this.parentFormGroup.get('allowPolicySearch').disable();
      this.parentFormGroup.get('noReqFieldsForPolicySearch').disable();
      this.parentFormGroup.get('policySearchCount').disable();
      this.parentFormGroup.get('useCodeMapping').disable();
      this.parentFormGroup.get('uploadCheckTotal').disable();
      this.parentFormGroup.get('searchExternalPolicy').disable();
      this.parentFormGroup.get('allowAutoLogin').disable();
      this.parentFormGroup.get('enableTPAAccess').disable();
      // this.parentFormGroup.get('fnolReserve').disable();
      this.parentFormGroup.get('useHCLOB').disable();

      this.parentFormGroup.get('allowPolicySearch').setValue(false);
      this.parentFormGroup.get('useHCLOB').setValue(false);
      // this.parentFormGroup.get('fnolReserve').setValue(false);
      this.parentFormGroup.get('noReqFieldsForPolicySearch').setValue(false);
      this.parentFormGroup.get('policySearchCount').setValue(0);
      this.parentFormGroup.get('useCodeMapping').setValue(false);
      this.parentFormGroup.get('uploadCheckTotal').setValue(false);
      this.parentFormGroup.get('allowAutoLogin').setValue(false);
      this.parentFormGroup.get('enableTPAAccess').setValue(false);
    }

    if (this.parentFormGroup.get('isFinancialkeyPolicyType').value && this.parentFormGroup.get('usePolicyInterface').value) {
      this.parentFormGroup.get('allowPolicySearch').enable();
    }
    else {
      this.parentFormGroup.get('allowPolicySearch').disable();
      this.parentFormGroup.get('allowPolicySearch').setValue(false);
    }

    this.usePolicyInterfaceSubscription = this.parentFormGroup.get('usePolicyInterface').valueChanges.pipe(takeUntil(this.getUsePolicy)).subscribe((val) => {
      if (val !== undefined && val) {
        if(this.parentFormGroup.get('isFinancialkeyPolicyType').value) {
          this.parentFormGroup.get('allowPolicySearch').enable();
        } else {
          this.parentFormGroup.get('allowPolicySearch').disable();
          this.parentFormGroup.get('allowPolicySearch').setValue(false);
        }
        this.usePolicyInterface.infoShow();
        this.parentFormGroup.get('noReqFieldsForPolicySearch').enable();
        // this.parentFormGroup.get('fnolReserve').enable();
        this.parentFormGroup.get('policySearchCount').enable();
        this.parentFormGroup.get('useCodeMapping').enable();
        this.parentFormGroup.get('uploadCheckTotal').enable();
        this.parentFormGroup.get('allowAutoLogin').enable();
        this.parentFormGroup.get('enableTPAAccess').enable();
        this.parentFormGroup.get('searchExternalPolicy').enable();
      } else {
        this.usePolicyInterface.infoHide();
        this.parentFormGroup.get('allowPolicySearch').disable();
        this.parentFormGroup.get('noReqFieldsForPolicySearch').disable();
        this.parentFormGroup.get('policySearchCount').disable();
        this.parentFormGroup.get('useCodeMapping').disable();
        this.parentFormGroup.get('uploadCheckTotal').disable();
        this.parentFormGroup.get('searchExternalPolicy').disable();
        this.parentFormGroup.get('allowAutoLogin').disable();
        this.parentFormGroup.get('enableTPAAccess').disable();
        // this.parentFormGroup.get('fnolReserve').disable();

        this.parentFormGroup.get('allowPolicySearch').setValue(false);
        // this.parentFormGroup.get('fnolReserve').setValue(false);
        this.parentFormGroup.get('noReqFieldsForPolicySearch').setValue(false);
        this.parentFormGroup.get('policySearchCount').setValue(0);
        this.parentFormGroup.get('useCodeMapping').setValue(false);
        this.parentFormGroup.get('uploadCheckTotal').setValue(false);
        this.parentFormGroup.get('allowAutoLogin').setValue(false);
        this.parentFormGroup.get('enableTPAAccess').setValue(false);

      }
    });
    
    this.allowPolicySearchSubscription = this.parentFormGroup.get('allowPolicySearch')
      .valueChanges
      .pipe(startWith(null), pairwise())
      .subscribe(([prev, next]: [any, any]) => {
        if (!prev && next === true) {
          const options = {
            title: this.resources.allowPolicySearchHeadingMessage.description,
            message: this.resources.allowPolicySearchMessage.description,
            cancelText: this.config.configservice.Resources.cancelButtonText?.description,
            confirmText: this.config.configservice.Resources.okayButtonText?.description
          };
          this.confirmationDialogService.confirm(options);
          this.confirmationDialogService.confirmed().subscribe(confirmed => {
            if (!confirmed) {
              this.parentFormGroup.get('allowPolicySearch').setValue(false);
            }
          });
        }
      });
  }

  onChange = (name, value) => {
    if (value !== '') {
      value = parseInt(value);
    }
    if (name === 'policySearchCount') {
      if (value == '' || value < 1) {
        this.parentFormGroup.get('policySearchCount').setValue(1);
      }
      else if (value > 999) {
        this.parentFormGroup.get('policySearchCount').setValue(999);
      }
      else {
        this.parentFormGroup.get('policySearchCount').setValue(value);
      }
    }
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.getPolicySearchOptions = this.helper.policySearchOptions;
    }
  }
  ngOnDestroy() {
    this.allowPolicySearchSubscription.unsubscribe();
    this.usePolicyInterfaceSubscription.unsubscribe();
    this.getUsePolicy.next();
    this.getUsePolicy.complete();
  }
}
