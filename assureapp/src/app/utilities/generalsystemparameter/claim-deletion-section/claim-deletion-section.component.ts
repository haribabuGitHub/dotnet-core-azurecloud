import { FormGroup, FormBuilder } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges } from '@angular/core';
import * as ActiveCode from '../../activationcode/activationcode/activation.interface';
import { GeneralsystemparameterService } from './../helper.service';
import { MessageService,ConfirmationDialogService, ConfigurationsetupService } from 'assureclaims-common';
import { List } from 'immutable';

@Component({
  selector: 'app-claim-deletion-section',
  templateUrl: './claim-deletion-section.component.html',
  styleUrls: ['./claim-deletion-section.component.scss']
})
export class ClaimDeletionSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;
  isVisible = false;
  label = '';
  activateValue = false;
  moduleName = '';
  availableUsers: List<any>;
  isConfirmation = false;
  usersPopupisVisible = false;
  disabled = false;
  public claimDeletionActivationForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private helper: GeneralsystemparameterService,
    private confirmationDialogService: ConfirmationDialogService,
    public config: ConfigurationsetupService,
    private messageService:MessageService) { }

  ngOnInit() {
    this.claimDeletionActivationForm = this.fb.group({
      selectedUserList: [],
      availableUserGroups: []
    });

    if (this.parentFormGroup.get('useClaimDelTool').value &&
      this.parentFormGroup.get('useClaimDelTool').value === true) {
      this.disabled = false;
    } else {
      this.disabled = true;
    }
    this.parentFormGroup.get('useClaimDelTool').valueChanges.subscribe((val) => {
      if (val && !this.isConfirmation) {
        const options = {
          title: this.resources.useClaimDelToolHeadingMessage,
          message: this.resources.useClaimDelToolMessage,
          cancelText: this.config.configservice.Resource.cancelButtonText,
          confirmText: this.config.configservice.Resource.okayButtonText
        };
        this.confirmationDialogService.confirm(options);
        this.confirmationDialogService.confirmed().subscribe(confirmed => {
          if (confirmed) {
            this.disabled = false;
            this.isVisible = true;
            this.activateValue = true;
            this.moduleName = 'useClaimDelTool';
            this.label = this.resources.lblUseClaimDelTool;
            this.isConfirmation = true;
          } else {
            this.isVisible = false;
            this.activateValue = false;
            this.moduleName = '';
            this.disabled = true;
          }
        });
      }
      this.isConfirmation = false;
      if(this.parentFormGroup.get('useClaimDelTool').value)
      {
        this.disabled = false;
      }
      else
      this.disabled = true;
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
    }
  }

  openClaimDeletionUsersPopup = () => {
    this.helper.getClaimDeletionUsers().subscribe((response) => {
      this.claimDeletionActivationForm.setValue(response);
      this.helper.ClaimDeletionToolUsers = response.availableUserGroups;
      this.availableUsers = this.helper.ClaimDeletionToolUsers;
      this.usersPopupisVisible = true;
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

  saveClaimDeletionUsers = () => {
    const selectedUsers = this.claimDeletionActivationForm.get('selectedUserList').value;
    this.helper.saveClaimDeletionUsers(selectedUsers).subscribe((response) => {
      if (response) {
        this.messageService.Success(this.resources.savedsuccessfully);
      }
    });

  }

}
