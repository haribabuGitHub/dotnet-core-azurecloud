import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormGroup, FormBuilder, FormControl, Validators } from '@angular/forms';
import { MessageService } from './../../message.service';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { DiaryUtilitiesHelper } from './diaryutilities.helper';
import { Button, ConfigurationsetupService } from '@dxc-technology/halstack-angular';

@Component({
  selector: 'app-diaryutilities',
  templateUrl: './diaryutilities.component.html',
  styleUrls: ['./diaryutilities.component.scss'],
  providers: [DiaryUtilitiesHelper],
})
export class DiaryutilitiesComponent implements OnInit, OnDestroy {
  resources: { [key: string]: { description: string, type: string } } = {};
  getDiaryDetails: Subscription;
  saveTransfer: Subscription;
  savePurge: Subscription;
  resourceSubscription: Subscription;
  public claimsForm: FormGroup;
  transferFormGroup: FormGroup;
  purgeFormGroup: FormGroup;
  diaryTab = true;
  owners: List<any>;
  fromUser: [0];
  toUser: [0];
  diaryOwner: List<any>;
  purgeDiary : string;
  successMessage: string;
  toolbarList: List<Button>;
  searchTerm = '';
  userId : string;
  selectedValues: string;
  lblFromOwner: string = '';
  lblToOwner: string = '';
  lblOpenDiary: string = '';
  lblCloseDiary: string = '';
  lblDiaryStatus: string = '';
  lblDueDateRange: string = '';
  lblFromDate: string = '';
  lblToDate: string = '';
  toolTipGo: string = '';
  lblDiaryOwner: string = '';
  lblHeader: string = '';
  lblTransferDiary: string = '';
  lblPurgeDiary: string = '';
  dataFormat = '';
  headicon: string = '';

  constructor(private helper: DiaryUtilitiesHelper,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private formBuilder: FormBuilder,) {
    this.resourceSubscription = this.helper.getPageResource(444).subscribe((response: any) => {
      this.resources = response._embedded.pageResources;
      this.lblFromOwner = this.resources.lblFromOwner.description;
      this.lblToOwner = this.resources.lblToOwner.description;
      this.lblOpenDiary = this.resources.lblOpenDiary.description;
      this.lblCloseDiary = this.resources.lblCloseDiary.description;
      this.lblDiaryStatus = this.resources.lblDiaryStatus.description;
      this.lblDueDateRange = this.resources.lblDueDateRange.description;
      this.lblFromDate = this.resources.lblFromDate.description;
      this.lblToDate = this.resources.lblToDate.description;
      this.toolTipGo = this.resources.toolTipGo.description;
      this.lblDiaryOwner = this.resources.lblDiaryOwner.description;
      this.lblHeader = this.resources.lblHeader.description;
      this.lblTransferDiary = this.resources.lblTransferDiary.description;
      this.lblPurgeDiary = this.resources.lblPurgeDiary.description;

      this.helper.setResource(this.resources);
    });
  }

  ngOnDestroy(): void {
    this.getDiaryDetails?.unsubscribe();
    this.resourceSubscription?.unsubscribe();
    this.saveTransfer?.unsubscribe();
    this.savePurge?.unsubscribe();
  }

  setSelected(selectElement) {
    this.purgeDiary = '';
      for (var i = 0; i < selectElement.options.length; i++) {
      var optionElement = selectElement.options[i];
      if (optionElement.selected == true) { 
          this.userId = optionElement.value.split(":")[1].slice(2, optionElement.value.split(":")[1].length - 1)
          this.purgeDiary = (this.purgeDiary != undefined) ? (this.purgeDiary + ' ' + this.userId) : this.userId;
        }
      }
  }

  createFormBuilder() {
    return this.claimsForm = this.formBuilder.group({
    })
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }

  ngOnInit() {
    this.claimsForm = this.createFormBuilder();
    this.toolbarList = List([{ rel: 'SAVE', title: 'Save', iconName: 'save', order: 1 }]);
    this.dataFormat = this.config.configservice.Settings.userlocal["dateFormat"]
    this.getDiaryDetails = this.helper.getDiaryUtilities().subscribe((response) => {
      if (response._options && response._options.links) {
        this.toolbarList = List();
        let counter = 1;
        response._options.links.forEach(link => {
          link.hidden = link.rel?.toLowerCase() != 'save'; 
          link.label = this.config.configservice.Resources?.save?.description;
          link.iconName = link.rel?.toLowerCase();
          link.order = counter++;
          this.toolbarList = this.toolbarList.push(link);
        });
      }
      this.owners = response.owners;
    });

      this.transferFormGroup = new FormGroup({
      fromUser: new FormControl('', Validators.required),
      toUser: new FormControl('', Validators.required),
      ownersOption: new FormControl('', Validators.required),
      open: new FormControl(true, Validators.required),
      close: new FormControl(false, Validators.required),
      from: new FormControl('', Validators.required),
      to: new FormControl('', Validators.required),
    })
  
    this.purgeFormGroup = new FormGroup({
      diaryOwner: new FormControl('', Validators.required),
      purgeOpenDiary: new FormControl(true, Validators.required),
      purgeCloseDiary: new FormControl(false, Validators.required),
      purgeFromDate: new FormControl('', Validators.required),
      purgeToDate: new FormControl('', Validators.required),
      purgeDiary: new FormControl('', Validators.required),
    })
  }

  saveTransferDiary = () => {
    if (this.transferFormGroup.get('fromUser').value == 0) {
      this.messageService.Error(this.resources.diaryFromOwnerCheck.description);
      return false;
    }
    if (this.transferFormGroup.get('toUser').value == 0) {
      this.messageService.Error(this.resources.diaryToOwnerCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('fromUser').value) == (this.transferFormGroup.get('toUser').value)) {
      this.messageService.Error(this.resources.transferpartyCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('open').value == false) && (this.transferFormGroup.get('close').value == false)) {
      this.messageService.Error(this.resources.diaryStatusCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('from').value == '') && (this.transferFormGroup.get('to').value != '')) {
      this.messageService.Error(this.resources.dateRangeCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('to').value == '') && (this.transferFormGroup.get('from').value != '')) {
      this.messageService.Error(this.resources.dateRangeCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('from').value == '') && (this.transferFormGroup.get('to').value == '')) {
      this.messageService.Error(this.resources.selectRangeCheck.description);
      return false;
    }
    if (this.transferFormGroup.get('from').value > this.transferFormGroup.get('to').value) {
      this.messageService.Error(this.resources.dateCompare.description);
      return false;
    }
    this.saveTransfer = this.helper.saveTransferDiary(this.transferFormGroup.value).subscribe((response) => {
    });
  }



  savePurgeDiary = () => {
    if(this.purgeDiary != undefined){
    this.purgeFormGroup.patchValue({
      purgeDiary: this.purgeDiary.slice(1,this.purgeDiary.length)
    });
  }

    if (this.purgeFormGroup.get('purgeDiary').value == '') {
      this.messageService.Error(this.resources.diaryOwnerCheck.description);
      return false;
    }
    if ((this.purgeFormGroup.get('purgeOpenDiary').value == false) && (this.purgeFormGroup.get('purgeCloseDiary').value == false)) {
      this.messageService.Error(this.resources.diaryStatusCheck.description);
      return false;
    }
    if ((this.purgeFormGroup.get('purgeFromDate').value == '') && (this.purgeFormGroup.get('purgeToDate').value != '')) {
      this.messageService.Error(this.resources.dateRangeCheck.description);
      return false;
    }
    if ((this.purgeFormGroup.get('purgeToDate').value == '') && (this.purgeFormGroup.get('purgeFromDate').value != '')) {
      this.messageService.Error(this.resources.dateRangeCheck.description);
      return false;
    }
    if ((this.purgeFormGroup.get('purgeFromDate').value == '') && (this.purgeFormGroup.get('purgeToDate').value == '')) {
      this.messageService.Error(this.resources.selectRangeCheck.description);
      return false;
    }
    if (this.purgeFormGroup.get('purgeFromDate').value > this.purgeFormGroup.get('purgeToDate').value) {
      this.messageService.Error(this.resources.dateCompare.description);
      return false;
    }

    this.savePurge = this.helper.savePurgeDiary(this.purgeFormGroup.value).subscribe((response) => {
      if (response) {
        this.messageService.Success(this.resources.successMessage.description);
      }
    });
    this.purgeDiary = '';
  }
}