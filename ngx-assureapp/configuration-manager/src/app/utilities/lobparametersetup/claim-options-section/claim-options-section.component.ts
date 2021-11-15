import { Component, OnInit, Input, OnChanges, SimpleChanges,ViewChild } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Subscription } from 'rxjs';
import { pairwise, startWith } from 'rxjs/operators';
import {LobparametersetupService} from './../helper.service';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { DxcConfirmationDialogService, ConfigurationsetupService } from '@dxc-technology/halstack-angular';

@Component({
  selector: 'app-claim-options-section',
  templateUrl: './claim-options-section.component.html',
  styleUrls: ['./claim-options-section.component.scss']
})
export class ClaimOptionsSectionComponent implements OnInit {
  claimDurationList: any;
  orgForClaimCaptionLevelList: any;
  isWeeksPerMonthVisible = false;
  currentLobCode : string


  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() lobCodeValue: string;
  @ViewChild('lbl_useAdjusterText', {static: true}) lbl_useAdjusterText: DxcLabelComponent;
  @ViewChild('lbl_useEnhancedNotes', {static: true}) lbl_useEnhancedNotes: DxcLabelComponent;
  multipleDisablilitySubscription: Subscription;
  useAdjusterTextSubscription: Subscription;
  useEnhancedNotesSubscription: Subscription;
  confirmationDialogSubscription: Subscription;

  constructor(private helper: LobparametersetupService, private config: ConfigurationsetupService,
    private confirmationDialogService: DxcConfirmationDialogService) { }

  ngOnInit() {
    this.currentLobCode = this.lobCodeValue;
    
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

   this.useAdjusterTextSubscription = this.parentFormGroup.get('useAdjusterText').valueChanges.subscribe((val) => {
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
        this.lbl_useAdjusterText.infoShow();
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
        this.lbl_useAdjusterText.infoHide();
      }
    });

    this.useEnhancedNotesSubscription = this.parentFormGroup.get('useEnhancedNotes').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        if(this.parentFormGroup.get('useAdjusterText').value)
        {
          this.parentFormGroup.get('useClaimComments').disable();
          this.parentFormGroup.get('useClaimComments').setValue(true);
        }
        else{
          this.parentFormGroup.get('useClaimComments').enable();
        }
        this.lbl_useEnhancedNotes.infoShow();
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
        this.lbl_useEnhancedNotes.infoHide();
      }
    });

    this.multipleDisablilitySubscription = this.parentFormGroup.get('useMultipleClasses')
      .valueChanges
      .pipe(startWith(null), pairwise())
      .subscribe(([prev, next]: [any, any]) => {
        if ((prev || prev == null) && next === false) {
          const options = {
            title: this.resources.lblMultipleClass.description,
            message: this.resources.useDisabilityMessage.description,
            cancelText: this.config.configservice.Resources.cancelButtonText?.description,
            confirmText: this.config.configservice.Resources.okayButtonText?.description
          };
          this.confirmationDialogService.confirm(options);
          this.confirmationDialogSubscription = this.confirmationDialogService.confirmed().subscribe(confirmed => {
            this.unsubscribe(this.confirmationDialogSubscription);
            if (!confirmed) {
              this.parentFormGroup.get('useMultipleClasses').setValue(true);
            }
          });
        }
      });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.claimDurationList = this.helper.claimDurationList;
      this.orgForClaimCaptionLevelList = this.helper.orgForClaimCaptionLevelList;
    }
  }

  ngOnDestroy() {
    this.unsubscribe(this.multipleDisablilitySubscription);
    this.unsubscribe(this.useAdjusterTextSubscription);
    this.unsubscribe(this.useEnhancedNotesSubscription);
  }

  private unsubscribe(subscriber: Subscription) {
    if (subscriber != null) {
      subscriber.unsubscribe();
    }
  }
}
