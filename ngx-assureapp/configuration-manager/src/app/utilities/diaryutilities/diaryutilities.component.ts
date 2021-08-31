import { Component, OnInit } from '@angular/core';
import { FormGroup, FormBuilder, FormControl, Validators } from '@angular/forms';
import { MessageService } from './../../message.service';
import { List } from 'immutable';
import { DiaryUtilitiesHelper } from './diaryutilities.helper';
import { ConfigurationsetupService } from '@dxc-technology/halstack-angular';

@Component({
  selector: 'app-diaryutilities',
  templateUrl: './diaryutilities.component.html',
  styleUrls: ['./diaryutilities.component.scss'],
  providers: [DiaryUtilitiesHelper],
})
export class DiaryutilitiesComponent implements OnInit {
  resources: { [key: string]: { description: string, type: string } } = {};
  public claimsForm: FormGroup;
  transferFormGroup: FormGroup;
  purgeFormGroup: FormGroup;
  sectionList = List<any>();
  diaryTab = true;
  Owners: List<any>;
  FromUser: [0];
  ToUser: [0];
  diaryOwner: Array<any>;
  purgediary : string;
  successmessage: string;
  toolbarList: Array<any>;
  searchTerm = '';
  userid : string;
  selectedValues: string;
  lblFromOwner: string = '';
  lblToOwner: string = '';
  lblOpenDiary: string = '';
  lblCloseDiary: string = '';
  lbldiaryStatus: string = '';
  lblDueDateRange: string = '';
  lblFromDate: string = '';
  lblToDate: string = '';
  toolTipGo: string = '';
  lblDiaryOwner: string = '';
  lblheader: string = '';
  dataFormat = '';
  headicon: string = '';

  constructor(private helper: DiaryUtilitiesHelper,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private formBuilder: FormBuilder,) {
    this.helper.getPageResource(444).subscribe((response: any) => {
      this.resources = response._embedded.pageResources;
      this.lblFromOwner = this.resources.lblFromOwner.description;
      this.lblToOwner = this.resources.lblToOwner.description;
      this.lblOpenDiary = this.resources.lblOpenDiary.description;
      this.lblCloseDiary = this.resources.lblCloseDiary.description;
      this.lbldiaryStatus = this.resources.lbldiaryStatus.description;
      this.lblDueDateRange = this.resources.lblDueDateRange.description;
      this.lblFromDate = this.resources.lblFromDate.description;
      this.lblToDate = this.resources.lblToDate.description;
      this.toolTipGo = this.resources.toolTipGo.description;
      this.lblDiaryOwner = this.resources.lblDiaryOwner.description;
      this.lblheader = this.resources.lblheader.description;

      this.helper.setResource(this.resources);
      this.sectionList = this.helper.getSectionList().filter((x) => x.id != -1);
    });
  }

  setSelected(selectElement) {
    this.purgediary = '';
      for (var i = 0; i < selectElement.options.length; i++) {
      var optionElement = selectElement.options[i];
      if (optionElement.selected == true) { 
          this.userid = optionElement.value.slice(4, optionElement.value.length-1)
          this.purgediary = (this.purgediary != undefined) ? (this.purgediary + ' ' + this.userid) : this.userid;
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
    this.toolbarList = [{ rel: 'SAVE', title: 'Save' }];
    this.dataFormat = this.config.configservice.Settings.userlocal["dateFormat"]
    this.helper.getDiaryUtilities().subscribe((response) => {
      if (response._options && response._options.links) {
        this.toolbarList = [];
        response._options.links.forEach(link => {
          this.toolbarList.push(link);
        });
      }
      this.Owners = response.owners;
    });

      this.transferFormGroup = new FormGroup({
      FromUser: new FormControl('', Validators.required),
      ToUser: new FormControl('', Validators.required),
      OwnersOption: new FormControl('', Validators.required),
      Open: new FormControl(true, Validators.required),
      Close: new FormControl(false, Validators.required),
      From: new FormControl('', Validators.required),
      To: new FormControl('', Validators.required),
    })
  
    this.purgeFormGroup = new FormGroup({
      diaryOwner: new FormControl('', Validators.required),
      purgeOpenDiary: new FormControl(true, Validators.required),
      purgeCloseDiary: new FormControl(false, Validators.required),
      purgeFromDate: new FormControl('', Validators.required),
      purgeToDate: new FormControl('', Validators.required),
      purgediary: new FormControl('', Validators.required),
    })
  }

  saveTransferDiary = () => {
    if (this.transferFormGroup.get('FromUser').value == 0) {
      this.messageService.Error(this.resources.DiaryFromOwnerCheck.description);
      return false;
    }
    if (this.transferFormGroup.get('ToUser').value == 0) {
      this.messageService.Error(this.resources.DiaryToOwnerCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('FromUser').value) == (this.transferFormGroup.get('ToUser').value)) {
      this.messageService.Error(this.resources.TransferpartyCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('Open').value == false) && (this.transferFormGroup.get('Close').value == false)) {
      this.messageService.Error(this.resources.DiaryStatusCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('From').value == '') && (this.transferFormGroup.get('To').value != '')) {
      this.messageService.Error(this.resources.DateRangeCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('To').value == '') && (this.transferFormGroup.get('From').value != '')) {
      this.messageService.Error(this.resources.DateRangeCheck.description);
      return false;
    }
    if ((this.transferFormGroup.get('From').value == '') && (this.transferFormGroup.get('To').value == '')) {
      this.messageService.Error(this.resources.SelectRangeCheck.description);
      return false;
    }
    if (this.transferFormGroup.get('From').value > this.transferFormGroup.get('To').value) {
      this.messageService.Error(this.resources.DateCompare.description);
      return false;
    }
    this.helper.saveTransferDiary(this.transferFormGroup.value).subscribe((response) => {
      if (response) {
      }
    });
  }



  savePurgeDiary = () => {
    if(this.purgediary != undefined){
    this.purgeFormGroup.patchValue({
      purgediary: this.purgediary.slice(1,this.purgediary.length)
    });
  }

    if (this.purgeFormGroup.get('purgediary').value == '') {
      this.messageService.Error(this.resources.DiaryOwnerCheck.description);
      return false;
    }
    if ((this.purgeFormGroup.get('purgeOpenDiary').value == false) && (this.purgeFormGroup.get('purgeCloseDiary').value == false)) {
      this.messageService.Error(this.resources.DiaryStatusCheck.description);
      return false;
    }
    if ((this.purgeFormGroup.get('purgeFromDate').value == '') && (this.purgeFormGroup.get('purgeToDate').value != '')) {
      this.messageService.Error(this.resources.DateRangeCheck.description);
      return false;
    }
    if ((this.purgeFormGroup.get('purgeToDate').value == '') && (this.purgeFormGroup.get('purgeFromDate').value != '')) {
      this.messageService.Error(this.resources.DateRangeCheck.description);
      return false;
    }
    if ((this.purgeFormGroup.get('purgeFromDate').value == '') && (this.purgeFormGroup.get('purgeToDate').value == '')) {
      this.messageService.Error(this.resources.SelectRangeCheck.description);
      return false;
    }
    if (this.purgeFormGroup.get('purgeFromDate').value > this.purgeFormGroup.get('purgeToDate').value) {
      this.messageService.Error(this.resources.DateCompare.description);
      return false;
    }

    this.helper.savePurgeDiary(this.purgeFormGroup.value).subscribe((response) => {
      if (response) {
        this.messageService.Success(this.resources.successmessage.description);
      }
    });
    this.purgediary = '';
  }
}
