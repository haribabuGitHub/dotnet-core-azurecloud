import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';
import { GeneralsystemparameterService } from './../helper.service';
import { ConfirmationDialogService, ConfigurationsetupService } from 'assureclaims-common';
import { List } from 'immutable';

@Component({
  selector: 'app-claim-deletion-section',
  templateUrl: './claim-deletion-section.component.html',
  styleUrls: ['./claim-deletion-section.component.scss']
})
export class ClaimDeletionSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  availableUsers: List<any>;
  isConfirmation = false;

  constructor(private helper: GeneralsystemparameterService,
    private confirmationDialogService: ConfirmationDialogService,
    public config: ConfigurationsetupService) { }

  ngOnInit() {
    this.helper.getClaimDeletionUsers().subscribe((response) => {
      this.availableUsers = response.availableUserGroups;
    });
    this.parentFormGroup.get('useClaimDelTool').valueChanges.subscribe((val) => {
      if (val && this.isConfirmation == false) {
        const options = {
          title: this.resources.useClaimDelToolHeadingMessage,
          message: this.resources.useClaimDelToolMessage,
          cancelText: this.config.configservice.Resource.cancelButtonText,
          confirmText: this.config.configservice.Resource.okayButtonText
        };
        this.confirmationDialogService.confirm(options);
        this.confirmationDialogService.confirmed().subscribe(confirmed => {
          if (confirmed) {
            this.isVisible = true;
            this.activateValue = true;
            this.moduleName = 'useClaimDelTool';
            this.label = this.resources.lblUseClaimDelTool;
            this.isConfirmation = true;
          }
          else {
            this.isVisible = false;
            this.activateValue = false;
            this.moduleName = '';
          }
        });
      }
      this.isConfirmation = false;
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

}
