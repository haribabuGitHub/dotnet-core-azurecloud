import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Subscription } from 'rxjs';
import { pairwise, startWith } from 'rxjs/operators';
import {LobparametersetupService} from './../helper.service';
import { ConfirmationDialogService, ConfigurationsetupService } from 'dxc-claims-lib';

@Component({
  selector: 'app-claim-options-section',
  templateUrl: './claim-options-section.component.html',
  styleUrls: ['./claim-options-section.component.scss']
})
export class ClaimOptionsSectionComponent implements OnInit {
  claimDurationList: any;
  orgForClaimCaptionLevelList: any;
  duplicateClaimCriteriaList: any;
  isWeeksPerMonthVisible = false;
  currentLobCode : string


  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() lobCode: string;
  multipleDisablilitySubscription: Subscription;
  constructor(private helper: LobparametersetupService, private config: ConfigurationsetupService,
    private confirmationDialogService: ConfirmationDialogService) { }

  ngOnInit() {
    this.currentLobCode = this.lobCode;
    if (this.parentFormGroup.get('checkDuplicateClaim').value) {
      this.parentFormGroup.get('duplicateClaimCriteria').enable();
      this.parentFormGroup.get('duplicateNoOfDays').enable();
    }
    else {
      this.parentFormGroup.get('duplicateClaimCriteria').disable();
      this.parentFormGroup.get('duplicateNoOfDays').disable();
    }

    this.parentFormGroup.get('checkDuplicateClaim').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('duplicateClaimCriteria').enable();
        this.parentFormGroup.get('duplicateClaimCriteria').setValue(0);
        this.parentFormGroup.get('duplicateNoOfDays').enable();
      }
      else {
        this.parentFormGroup.get('duplicateClaimCriteria').disable();
        this.parentFormGroup.get('duplicateNoOfDays').disable();
      }
    });

      if (this.parentFormGroup.get('preventCollectionsForPerReserve').value) {
       this.isWeeksPerMonthVisible = true;
      }
      else {
        this.isWeeksPerMonthVisible = false;
      }
   
    if(this.parentFormGroup.get('useAdjusterText').value ||
    !this.parentFormGroup.get('useEnhancedNotes').value){
      this.parentFormGroup.get('useClaimComments').disable();
      this.parentFormGroup.get('useClaimComments').setValue(true);
    }
    else
    {
      this.parentFormGroup.get('useClaimComments').enable();
    }

    this.parentFormGroup.get('useAdjusterText').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        if(this.parentFormGroup.get('useEnhancedNotes').value)
        {
          this.parentFormGroup.get('useClaimComments').disable();
          this.parentFormGroup.get('useClaimComments').setValue(true);
        }
        else if(!this.parentFormGroup.get('useEnhancedNotes').value){ 
        this.parentFormGroup.get('useClaimComments').disable();
        this.parentFormGroup.get('useClaimComments').setValue(true);
        }
        else
        {
          this.parentFormGroup.get('useClaimComments').enable();
        }
      }
      else {
        if(!this.parentFormGroup.get('useEnhancedNotes').value)
        {
          this.parentFormGroup.get('useClaimComments').disable();
          this.parentFormGroup.get('useClaimComments').setValue(true);
        }
        else
        {
          this.parentFormGroup.get('useClaimComments').enable();
        }
      }
    });

    this.parentFormGroup.get('useEnhancedNotes').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        if(this.parentFormGroup.get('useAdjusterText').value)
        {
          this.parentFormGroup.get('useClaimComments').disable();
          this.parentFormGroup.get('useClaimComments').setValue(true);
        }
        else{
          this.parentFormGroup.get('useClaimComments').enable();
        }
      }
      else {
        if(this.parentFormGroup.get('useAdjusterText').value)
        {
          this.parentFormGroup.get('useClaimComments').disable();
          this.parentFormGroup.get('useClaimComments').setValue(true);
        }
        else if(!this.parentFormGroup.get('useAdjusterText').value)
        {
          this.parentFormGroup.get('useClaimComments').disable();
          this.parentFormGroup.get('useClaimComments').setValue(true);
        }
        else
        {
          this.parentFormGroup.get('useClaimComments').enable();
        }
      }
    });

    this.multipleDisablilitySubscription = this.parentFormGroup.get('useMultipleClasses')
      .valueChanges
      .pipe(startWith(null), pairwise())
      .subscribe(([prev, next]: [any, any]) => {
        if (!prev && next === true) {
          const options = {
            title: this.resources.lblMultipleClass,
            message: this.resources.useDisabilityMessage,
            cancelText: this.config.configservice.Resource.cancelButtonText,
            confirmText: this.config.configservice.Resource.okayButtonText
          };
          this.confirmationDialogService.confirm(options);
          this.confirmationDialogService.confirmed().subscribe(confirmed => {
            if (!confirmed) {
              this.parentFormGroup.get('useMultipleClasses').setValue(false);
            }
          });
        }
      });

  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.claimDurationList = this.helper.claimDurationList;
      this.orgForClaimCaptionLevelList = this.helper.orgForClaimCaptionLevelList;
      this.duplicateClaimCriteriaList = this.helper.duplicateClaimCriteriaList;
    }
  }

  ngOnDestroy() {
    this.multipleDisablilitySubscription.unsubscribe();
  }

}
