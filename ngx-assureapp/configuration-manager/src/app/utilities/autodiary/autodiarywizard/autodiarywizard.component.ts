import { StepperSelectionEvent } from '@angular/cdk/stepper';
import { MatStepper } from '@angular/material/stepper';

import { HttpParams } from '@angular/common/http';
import { Component, Input, OnInit, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { DomSanitizer } from '@angular/platform-browser';
import { ActivatedRoute, Router } from '@angular/router';
import {
  baseGroupsPath, baseUsersPath, ConfigurationsetupService, DxcConfirmationDialogService, ELookupType, EMethod, EUserLookupOptions, IFieldsBaseProperties,
  EAction,
  DxcCrudTableComponent, GridMode, IRequest, Mode
} from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { Subscription, Subject } from 'rxjs';
import { take, takeUntil } from 'rxjs/operators';
import { MessageService } from './../../../message.service';
import { AutoDiaryService } from './../helper.service';

const UserGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const MyUserGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const GroupGridRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,

};

const UserGridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
};

const GroupGridStateRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET,
};


const resourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};

const LookupResourceRequest: IRequest = {
  url: '',
  methodtype: EMethod.GET
};
declare var $: any;


@Component({
  selector: 'app-autodiarywizard',
  templateUrl: './autodiarywizard.component.html',
  styleUrls: ['./autodiarywizard.component.scss'],
  providers: [AutoDiaryService]
})



export class AutoDiaryWizardComponent implements OnInit, OnDestroy {
  public claimsForm: FormGroup;
  @Input() parentFormGroup: FormGroup;
  @Input() diaryId: any;
  step2Data: any;
  fieldTypes: any;
  searchValue = '';
  diaryStepDetails: any;
  diaryTemplateList: any;
  priorityLevelList: any;
  notifySecurityMgmtUserList: any;
  availableStepFilters: any[] = [];
  selectedFilterList: any[] = [];
  autoDiaryWorkActivityList: any[] = [];
  selectedDiaryWorkActivityList: any[] = [];
  autoDiaryFilterList: any[] = [];
  selectedDiaryFilterList: any[] = [];
  escalateHighestlevelList: any;
  minsHrslList: any;
  eventSuppFields: any;
  intervalList: any;
  popupVisible = false;
  fieldOptions: any;
  confirmDialogSubscription: Subscription;
  lookupMode = Mode;
  GridModeValues = GridMode;
  userGridRequest = UserGridRequest;
  myUserGridRequest = MyUserGridRequest;
  groupGridRequest = GroupGridRequest;
  userGridStateRequest = UserGridStateRequest;
  lookupResourceRequest = LookupResourceRequest;
  groupGridStateRequest = GroupGridStateRequest;
  lookupType = ELookupType;
  userLookupOptions = EUserLookupOptions;
  resourceRequest = resourceRequest;
  resources: any;
  formSubscription: Subscription;
  columnsToDisplay = ['action', 'name'];
  message: { [key: string]: string };
  selectedUserGroup: any;
  userGroupList: any;
  selectedUser: any;
  selectedFieldRow: any;
  moveAllButton: any;
  availableFieldDescription: any;
  searchFieldDescription: any;
  displayFieldDescription: any;
  displayDescription: any;
  dataFormat = '';
  dataLoadedforStep3: boolean;
  dataLoadedforStep4: boolean;
  dataLoadedforStep2: boolean;
  routeUser: any;
  useEventSubscription:Subscription;
  useNotifyUserSubscription:Subscription;
  getEventFields: Subject<boolean> = new Subject();
  getNotifyFields: Subject<boolean> = new Subject();
  dataLoadedforStep6: boolean;
  public modelRequest: IRequest = {
    url: '',
    methodtype: EMethod.GET
  }
  rowData: any;
  constructor(private fb: FormBuilder, private route: ActivatedRoute,
    private config: ConfigurationsetupService,
    private router: Router,
    private confirmationDialogService: DxcConfirmationDialogService,

    private sanitizer: DomSanitizer,
    private messageService: MessageService, private helper: AutoDiaryService) {
    this.claimsForm = this.helper.createFormBuilder();

    this.helper.getResource(122)
      .pipe(take(1))
      .subscribe((response: any) => {
        this.resources = response._embedded.pageResources;
        this.moveAllButton = this.resources.btnMoveAll?.description;
        this.availableFieldDescription = this.resources.lblAvailFilter?.description;
        this.searchFieldDescription = this.resources.lblSelectedFilter?.description;
        this.displayFieldDescription = this.resources.lblAvailActivities?.description;
        this.displayDescription = this.resources.lblSelectedActivities?.description;

      });

    let url = '';

    url = this.helper.getCodesPath(baseUsersPath);
    this.userGridRequest.url = url;
    this.userGridRequest.params = new HttpParams()
      .set('start', '0')

    url = this.helper.getCodesPath(baseUsersPath);
    this.myUserGridRequest.url = url;
    this.myUserGridRequest.params = new HttpParams()
      .set('start', '0')
      .set('view', 'myuser')

    url = '';
    url = this.helper.getCodesPath(baseGroupsPath);
    this.groupGridRequest.url = url;
    this.groupGridRequest.params = new HttpParams()
      .set('start', '0')

    url = '';
    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'userlookupmultitextnew'));
    this.userGridStateRequest.url = url;

    url = ''
    url = this.helper.getResourcePath(this.helper.BaseGridStateURL.replace('{gridid}', 'grouplookupmultitextnew'));
    this.groupGridStateRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '9112'));
    this.resourceRequest.url = url;

    url = '';
    url = this.helper.getResourcePath(this.helper.ResourceRequestURL.replace('{pageid}', '559'));
    this.lookupResourceRequest.url = url;

  }

  ngOnInit() {
	this.dataLoadedforStep3 = false;
	this.dataLoadedforStep4 = false;
	this.dataLoadedforStep6 = false;
	this.dataLoadedforStep2 = false;
    if (this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.userlocal) {
      this.dataFormat = this.config.configservice.Settings.userlocal["dateFormat"];
    }
	
	this.claimsForm.get('definationId').setValue(this.diaryId);
	this.useEventSubscription = this.claimsForm.get('eventSuppUser').valueChanges.pipe(takeUntil(this.getEventFields)).subscribe((val) => {
      if (val != null && val) {
		  this.claimsForm.get('suppEventFields').enable();
	  }
	  else
	  {
		 this.claimsForm.get('suppEventFields').disable(); 
	  }
	});
	
	this.useNotifyUserSubscription = this.claimsForm.get('notifyUser').valueChanges.pipe(takeUntil(this.getNotifyFields)).subscribe((val) => {
      if (val != null && val == 1) {
		  this.claimsForm.get('escalationLevel').enable();
		  if (this.diaryId == 0 || this.claimsForm.get('escalationLevel').value == 0) {
		  this.claimsForm.get('escalationLevel').setValue(2);
		  }
	  }
	  else
	  {
		 this.claimsForm.get('escalationLevel').disable(); 
		 this.claimsForm.get('escalationLevel').setValue(0);
	  }
	});

    this.formSubscription = this.claimsForm.valueChanges.subscribe((val) => {
      if (this.claimsForm.dirty && !this.parentFormGroup.dirty) {
        this.parentFormGroup.markAsTouched();
        this.parentFormGroup.markAsDirty();
      }

    });

    this.helper.diaryStepDetails(this.diaryId)
      .pipe(take(1))
      .subscribe((data: any) => {
        this.diaryStepDetails = data;
        this.diaryTemplateList = data.diaryTemplate.level;
		this.diaryTemplateList = this.diaryTemplateList.sort((a, b) => a.name.localeCompare(b.name));
        this.priorityLevelList = data.priorityLevelList;
		this.eventSuppFields = data.sendDiariesTo.suppField.level;
        this.escalateHighestlevelList = data.escalateHighestlevelList;
        this.notifySecurityMgmtUserList = data.notifySecurityMgmtUserList;
        this.minsHrslList = data.minsHrslList;
        this.intervalList = data.intervalList;
        this.availableStepFilters = data.filters.avlFilters.level;
        this.autoDiaryWorkActivityList = data.autoDiaryWorkActivityList.activity;

        if (this.diaryId > 0) {
          this.claimsForm.get('diaryTemplate').setValue(this.diaryTemplateList[0].value);
          this.claimsForm.get('autoDiaryName').setValue(this.diaryStepDetails.diaryName);
          this.claimsForm.get('diaryDate').setValue(this.diaryStepDetails.diaryDate);
          this.claimsForm.get('dueDays').setValue(this.diaryStepDetails.noOfDays);
          this.claimsForm.get('priorityLevel').setValue(this.diaryStepDetails.priorityLevel.selectedid);

          this.claimsForm.get('sendDiaryFlag').setValue(this.diaryStepDetails.sendDiariesTo.userCreated);
          this.claimsForm.get('sendlastDiaryFlag').setValue(this.diaryStepDetails.sendDiariesTo.userModified);
          this.claimsForm.get('sendAdjusterDiaryFlag').setValue(this.diaryStepDetails.sendDiariesTo.adjAssig);
          this.claimsForm.get('sendSupervisorDiaryFlag').setValue(this.diaryStepDetails.sendDiariesTo.adjAssigSupervisor);
	      this.claimsForm.get('eventSuppUser').setValue(this.diaryStepDetails.sendDiariesTo.eventSuppUser);
          this.claimsForm.get('suppEventFields').setValue(this.diaryStepDetails.sendDiariesTo.suppField.selectedid);
          this.claimsForm.get('totalTasktime').setValue(this.diaryStepDetails.estTime);
 		  this.claimsForm.get('selectedInterval').setValue(this.diaryStepDetails.minsHrs);
 		  this.claimsForm.get('billableDiaryTime').setValue(this.diaryStepDetails.timeAssoFlag);
 		  this.claimsForm.get('emailDiary').setValue(this.diaryStepDetails.exportToEmailFlag); 
		  
		  this.claimsForm.get('escalationLevel').setValue(this.diaryStepDetails.escalateHighestlevel);
		  this.claimsForm.get('notifyUser').setValue(this.diaryStepDetails.securityMgmtRelationship);
		  this.claimsForm.get('notificationDays').setValue(this.diaryStepDetails.notificationDays);
 		  this.claimsForm.get('rerouteDays').setValue(this.diaryStepDetails.usersRouted.reRoutedDays);
                  this.claimsForm.get('autoDiaryInstruction').setValue(this.diaryStepDetails.instruction);
          
        }
        else {
          this.claimsForm.get('diaryTemplate').setValue(1);
          this.claimsForm.get('priorityLevel').setValue(1);
          this.claimsForm.get('tmUsersList').setValue([]);
          this.claimsForm.get('selectedUser').setValue([]);
          this.claimsForm.get('rerouteUser').setValue([]);
		  this.claimsForm.get('selectedInterval').setValue(0);
 		  this.claimsForm.get('billableDiaryTime').setValue(0);
 		  this.claimsForm.get('emailDiary').setValue(0);
        }
		
	    if (this.claimsForm.get('eventSuppUser').value != null &&
          this.claimsForm.get('eventSuppUser').value) {
		  this.claimsForm.get('suppEventFields').enable();
	    }
	    else
	    {
		this.claimsForm.get('suppEventFields').disable();
	    }

		if (this.claimsForm.get('notifyUser').value != null &&
          this.claimsForm.get('notifyUser').value == 1) {
		  this.claimsForm.get('escalationLevel').enable();
		  if (this.diaryId == 0 || this.claimsForm.get('escalationLevel').value == 0) {
		  this.claimsForm.get('escalationLevel').setValue(2);
		  }
	    }
	    else
	    {
		this.claimsForm.get('escalationLevel').disable();
		this.claimsForm.get('escalationLevel').setValue(0);
		
	    }
      })

  }

  selectionChange(event: StepperSelectionEvent, stepper: MatStepper) {
    switch (event.selectedIndex.toString()) {

      case '1':
        if(!this.dataLoadedforStep2)
		{
		 this.stepDetails('step2', stepper);	
		}
        break;
      case '2':
        if(!this.dataLoadedforStep3)
		{
		 this.stepDetails('step3', stepper);	
		}
        break;
      case '3':
	    if(!this.dataLoadedforStep4)
		{
		 this.stepDetails('step4', stepper);	
		}
        break;
      case '4':
        this.stepDetails('step5', stepper);
        break;
      case '5':
        if(!this.dataLoadedforStep6)
		{
		 this.stepDetails('step6', stepper);	
		}
        break;

    }
  }


  previousStep(stepper: MatStepper) {
    stepper.previous();
  }

  nextStep(stepper: MatStepper, stepName) {
    this.stepDetails(stepName, stepper);
  }

  stepDetails(stepName, stepper: MatStepper) {

    switch (stepName) {

      case 'step2':
        if (this.claimsForm.value.autoDiaryName == '') {
          stepper.selectedIndex = 0;
          this.messageService.Error(this.resources.diaryNameAlert?.description);
          return false;
        }

        else {
	      this.availableStepFilters = this.diaryStepDetails.filters.avlFilters.level.filter((x) => x.templateid == this.claimsForm.value.diaryTemplate);
          if(this.diaryId > 0)
		  {
			  this.selectedFilterList = this.diaryStepDetails.filters.selectedFilters.level;
			  for (let item of this.selectedFilterList)
		   {
			  this.availableStepFilters = this.availableStepFilters.filter((x) => x.name != item.name);

		   }
		  }
          this.dataLoadedforStep2 = true; 
          stepper.selectedIndex = 1;

        }
        break;
      case 'step3':
	    if(this.diaryId > 0)
		{
			  this.selectedUser = [];
			    for (let value of this.diaryStepDetails.sendDiariesTo.sendUsers.level) {
                this.selectedUser.push({ name: value.userName, type: value.userType, id: value.id });
                }
	  
	        this.claimsForm.controls.tmUsersList.setValue(this.selectedUser); 
		}
		this.dataLoadedforStep3 = true; 
        stepper.selectedIndex = 2;
        break;
      case 'step4':
	    if(this.diaryId > 0)
		{
			  this.routeUser = [];
			    for (let value of this.diaryStepDetails.usersNotified.usersNotifiedLevelList.level) {
                this.routeUser.push({ name: value.userName, type: value.userType, id: value.id });
                }
	  
	        this.claimsForm.controls.selectedUser.setValue(this.routeUser); 
			
			this.routeUser = [];
			    for (let value of this.diaryStepDetails.usersRouted.usersRoutedLevels.level) {
                this.routeUser.push({ name: value.userName, type: value.userType, id: value.id });
                }
	  
	        this.claimsForm.controls.rerouteUser.setValue(this.routeUser); 
		} 
		this.dataLoadedforStep4 = true; 
        stepper.selectedIndex = 3;
        break;
      case 'step5':
        stepper.selectedIndex = 4;
        break;
      case 'step6':
	
		if(this.diaryId > 0 && this.diaryStepDetails.workActivity.workActivityLevelList.level.length > 0)
		  {
			 this.diaryStepDetails.workActivity.workActivityLevelList.level.forEach(element => {
          if (element != null) {
            	element.text = element.name; 
			
          }
        });
		
		  this.selectedDiaryWorkActivityList = this.diaryStepDetails.workActivity.workActivityLevelList.level;
		  var activityList = this.diaryStepDetails.workActivity.workActivityIdList.split('|');
		   for (let item of activityList)
		   {
			  this.autoDiaryWorkActivityList = this.autoDiaryWorkActivityList.filter((x) => x.id != item);

		   }
		  
		  }
		this.dataLoadedforStep6 = true; 
        stepper.selectedIndex = 5;
        break;

    }

  }


  editProperty(data: any): void {
    this.claimsForm.markAsDirty();
    if (data) {
      this.rowData = data;
      this.popupVisible = true;
	  
	if (this.rowData.filterType == 0 || this.rowData.filterType == 3 || this.rowData.filterType == 5) {
      let filterValue = this.rowData.data != null ? this.rowData.data : this.rowData.defValue;
      
      this.claimsForm.controls.filterTypeName.setValue(filterValue);
	
    }
	if (this.rowData.filterType == 1) {

      this.claimsForm.controls.filterFlag.setValue(this.rowData.defValue);
	
    }
	if (this.rowData.filterType == 2) {
       
	  	this.helper.GetDiaryFilters(this.rowData)
      .pipe(take(1))
      .subscribe((data: any) => {
      if (data != null) {
         this.autoDiaryFilterList = data.avlBodyParts.option;
		 this.selectedDiaryFilterList = data.selBodyParts.option;
      }
    });
    }
    }
    else {
      this.messageService.Error(this.resources.SelectFieldToViewProp?.description);
      return;
    }

  }


  moveAllToSelectedFilters() {
    var chvalue = this.claimsForm.controls.availableFilters.value;
    if (chvalue != null && chvalue.length > 0) {
      this.MoveIntoSelectedFilters();
    }
    else {
      this.selectedFilterList.push(...this.availableStepFilters);
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
      this.availableStepFilters.length = 0;
    }
  }

  moveAllToSelectedActivities() {
    var chvalue = this.claimsForm.controls.availableActivities.value;
    if (chvalue != null && chvalue.length > 0) {
      this.MoveIntoSelectedActivities();
    }
    else {
      this.selectedDiaryWorkActivityList.push(...this.autoDiaryWorkActivityList);
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
      this.autoDiaryWorkActivityList.length = 0;
    }
  }
  
    moveAllToSelDiaryFilters() {
    var chvalue = this.claimsForm.controls.avlDiaryFilters.value;
    if (chvalue != null && chvalue.length > 0) {
      this.MoveIntoSelFilters();
    }
    else {
      this.selectedDiaryFilterList.push(...this.autoDiaryFilterList);
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
      this.autoDiaryFilterList.length = 0;
    }
  }

  MoveIntoSelectedActivities() {
    for (var i = 0; i <= this.claimsForm.controls.availableActivities.value.length - 1; i++) {
      var itm = this.autoDiaryWorkActivityList.filter((typecode) => {
        return typecode.id == this.claimsForm.controls.availableActivities.value[i];
      });
      if (itm.length > 0) {
        this.selectedDiaryWorkActivityList.push(itm[0]);
        this.autoDiaryWorkActivityList = this.autoDiaryWorkActivityList.filter(item => item !== itm[0]);
        if (this.claimsForm.controls.availableActivities.value[i] != null) {
          this.claimsForm.value.availableActivities = this.claimsForm.value.availableActivities.filter(elements => elements !== this.claimsForm.controls.availableActivities.value[i]);
          this.claimsForm.controls.availableActivities.setValue(this.claimsForm.controls.availableActivities.value.filter(elemnObj => elemnObj !== this.claimsForm.controls.availableActivities.value[i]));


        }
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
      }

    }
    return false;
  }
  
    MoveIntoSelFilters() {
    for (var i = 0; i <= this.claimsForm.controls.avlDiaryFilters.value.length - 1; i++) {
      var itm = this.autoDiaryFilterList.filter((typecode) => {
        return typecode.id == this.claimsForm.controls.avlDiaryFilters.value[i];
      });
      if (itm.length > 0) {
        this.selectedDiaryWorkActivityList.push(itm[0]);
        this.autoDiaryFilterList = this.autoDiaryFilterList.filter(item => item !== itm[0]);
        if (this.claimsForm.controls.avlDiaryFilters.value[i] != null) {
          this.claimsForm.value.avlDiaryFilters = this.claimsForm.value.avlDiaryFilters.filter(elements => elements !== this.claimsForm.controls.avlDiaryFilters.value[i]);
          this.claimsForm.controls.avlDiaryFilters.setValue(this.claimsForm.controls.avlDiaryFilters.value.filter(elemnObj => elemnObj !== this.claimsForm.controls.avlDiaryFilters.value[i]));


        }
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
      }

    }
    return false;
  }

  MoveIntoSelectedFilters() {
    for (var i = 0; i <= this.claimsForm.controls.availableFilters.value.length - 1; i++) {
      var itm = this.availableStepFilters.filter((typecode) => {
        return typecode.id == this.claimsForm.controls.availableFilters.value[i];
      });
      if (itm.length > 0) {
        this.selectedFilterList.push(itm[0]);
        this.availableStepFilters = this.availableStepFilters.filter(item => item !== itm[0]);
        if (this.claimsForm.controls.availableFilters.value[i] != null) {
          this.claimsForm.value.availableFilters = this.claimsForm.value.availableFilters.filter(elements => elements !== this.claimsForm.controls.availableFilters.value[i]);
          this.claimsForm.controls.availableFilters.setValue(this.claimsForm.controls.availableFilters.value.filter(elemnObj => elemnObj !== this.claimsForm.controls.availableFilters.value[i]));


        }
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
      }
    }
    return false;
  }

  moveAllToAvailableActivities() {
    var chvalue = this.claimsForm.controls.selectedActivities.value;
    if (chvalue != null && chvalue.length > 0) {
      this.MoveIntoAvailableActivities();
    }
    else {
      for (let itm of this.selectedDiaryWorkActivityList) {
        if (itm.id > 0) {
          this.autoDiaryWorkActivityList.push(itm);
        }
      }
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
      this.selectedDiaryWorkActivityList.length = 0;
    }
  }
  
    moveAllToAvlFilters() {
    var chvalue = this.claimsForm.controls.selDiaryFilters.value;
    if (chvalue != null && chvalue.length > 0) {
      this.MoveIntoAvlFilters();
    }
    else {
      for (let itm of this.selectedDiaryFilterList) {
        if (itm.value > 0) {
          this.autoDiaryFilterList.push(itm);
        }
      }
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
      this.selectedDiaryFilterList.length = 0;
    }
  }

  moveAllToAvailableFilters() {
    var chvalue = this.claimsForm.controls.selectedFilters.value;
    if (chvalue != null && chvalue.length > 0) {
      this.MoveIntoAvailableFilters();
    }
    else {
      this.availableStepFilters.push(...this.selectedFilterList);
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
      this.selectedFilterList.length = 0;
    }
  }

  MoveIntoAvailableActivities() {
    var chvalue = this.claimsForm.controls.selectedActivities.value;
    for (var i = 0; i <= chvalue.length - 1; i++) {
      var itm = this.selectedDiaryWorkActivityList.filter((typecode) => {
        return typecode.id == chvalue[i];
      });
      if (itm.length > 0 && itm[0].id > 0) {
        this.autoDiaryWorkActivityList.push(itm[0]);
        this.selectedDiaryWorkActivityList = this.selectedDiaryWorkActivityList.filter(item => item !== itm[0]);
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
      }

      if (chvalue[i] != null) {
        this.claimsForm.value.selectedActivities = this.claimsForm.value.selectedActivities.filter(elements => elements !== chvalue[i]);
        this.claimsForm.controls.selectedActivities.setValue(this.claimsForm.controls.selectedActivities.value.filter(elemnObj => elemnObj !== chvalue[i]));


      }
    }

    return false;
  }
  
    MoveIntoAvlFilters() {
    var chvalue = this.claimsForm.controls.selDiaryFilters.value;
    for (var i = 0; i <= chvalue.length - 1; i++) {
      var itm = this.selectedDiaryFilterList.filter((typecode) => {
        return typecode.id == chvalue[i];
      });
      if (itm.length > 0) {
        this.autoDiaryFilterList.push(itm[0]);
        this.selectedDiaryFilterList = this.selectedDiaryFilterList.filter(item => item !== itm[0]);
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
      }

      if (chvalue[i] != null) {
        this.claimsForm.value.selDiaryFilters = this.claimsForm.value.selDiaryFilters.filter(elements => elements !== chvalue[i]);
        this.claimsForm.controls.selDiaryFilters.setValue(this.claimsForm.controls.selDiaryFilters.value.filter(elemnObj => elemnObj !== chvalue[i]));


      }
    }

    return false;
  }

  MoveIntoAvailableFilters() {
    for (var i = 0; i <= this.claimsForm.controls.selectedFilters.value.length - 1; i++) {
      var itm = this.selectedFilterList.filter((typecode) => {
        return typecode.id == this.claimsForm.controls.selectedFilters.value[i];
      });
      if (itm.length > 0) {
        this.availableStepFilters.push(itm[0]);
        this.selectedFilterList = this.selectedFilterList.filter(item => item !== itm[0]);
        if (this.claimsForm.controls.selectedFilters.value[i] != null) {
          this.claimsForm.value.selectedFilters = this.claimsForm.value.selectedFilters.filter(elements => elements !== this.claimsForm.controls.selectedFilters.value[i]);
          this.claimsForm.controls.selectedFilters.setValue(this.claimsForm.controls.selectedFilters.value.filter(elemnObj => elemnObj !== this.claimsForm.controls.selectedFilters.value[i]));

        }
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
      }

    }

    return false;
  }

  movetoAvailableActivities(itm: any): void {
    if (itm.id > 0) {
      this.autoDiaryWorkActivityList.push(itm);

    }
    this.selectedDiaryWorkActivityList = this.selectedDiaryWorkActivityList.filter(item => item !== itm);
    this.claimsForm.markAsTouched();
    this.claimsForm.markAsDirty();
  }


  movetoAvlFilters(itm: any): void {
    this.autoDiaryFilterList.push(itm);

    this.selectedDiaryFilterList = this.selectedDiaryFilterList.filter(item => item !== itm);
    this.claimsForm.markAsTouched();
    this.claimsForm.markAsDirty();
  }


  movetoSelectedActivities(itm: any): void {
    this.selectedDiaryWorkActivityList.push(itm);
    this.autoDiaryWorkActivityList = this.autoDiaryWorkActivityList.filter(item => item !== itm);
    this.claimsForm.markAsTouched();
    this.claimsForm.markAsDirty();
  }
  
    movetoSelFilters(itm: any): void {
    this.selectedDiaryFilterList.push(itm);
    this.autoDiaryFilterList = this.autoDiaryFilterList.filter(item => item !== itm);
    this.claimsForm.markAsTouched();
    this.claimsForm.markAsDirty();
  }

  movetoSelectedFilters(itm: any): void {
    this.selectedFilterList.push(itm);
    this.availableStepFilters = this.availableStepFilters.filter(item => item !== itm);
    this.claimsForm.markAsTouched();
    this.claimsForm.markAsDirty();
  }

  addCustomActivityName(activityName) {
    if (activityName != "") {
      const filteredValue = this.selectedDiaryWorkActivityList.filter((x) => (x.text === activityName));
      if (filteredValue.length == 0) {
        this.selectedDiaryWorkActivityList.push({ id: 0, text: activityName });
      }
      this.claimsForm.get('customActivityName').setValue('');
    }


  }


  getSelectedRow(data: any): void {
    this.claimsForm.markAsDirty();
    this.selectedFieldRow = data;
  }

  getSelectedAvailableFiltersRow(data: any): void {
    this.claimsForm.markAsDirty();
    this.selectedFieldRow = data;
  }

  getAvailableFiltersRow() {
    var selectedRow = this.claimsForm.controls.selectedFilters.value;
    var item = this.selectedFilterList.filter((x) => x.id == selectedRow[0]);
    this.selectedFieldRow = item[0];
    this.claimsForm.markAsTouched();
    this.claimsForm.markAsDirty();

  }



  submit = ($event) => {
  let diaryTemplateName = this.diaryTemplateList.filter((x) => x.value == this.claimsForm.value.diaryTemplate)[0].name;
  let entityName = "";
  if(this.claimsForm.value.suppEventFields != null)
  {
	 entityName = this.eventSuppFields.filter((x) => x.id == this.claimsForm.value.suppEventFields)[0].text;  
  }
  this.claimsForm.get('diaryTemplateName').setValue(diaryTemplateName);
  this.claimsForm.get('eventSuppplementalName').setValue(entityName);
  this.claimsForm.get('workActivityList').setValue(this.selectedDiaryWorkActivityList);

  const setting = this.claimsForm.getRawValue();
	
		this.helper.SaveDiary(setting)
      .pipe(take(1))
      .subscribe((data: any) => {
      if (data != null) {
        this.messageService.Success(this.resources.alertSaveDiary?.description);
		this.reloadCurrentRoute();
      }
    });
  }

  reloadCurrentRoute() {
    const currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigate([currentUrl]);
    });
  }

  saveFieldProperty = (rowData, value) => {
    if (rowData.filterType == 0 || rowData.filterType == 3 || rowData.filterType == 5) {
		rowData.data = value;
	}
    this.popupVisible = false; 
  }



  ngOnDestroy() {

    if (this.formSubscription != null) {
      this.formSubscription.unsubscribe();
    }
	this.useEventSubscription.unsubscribe();
    this.useNotifyUserSubscription.unsubscribe();
	this.getEventFields.next();
    this.getEventFields.complete();
	this.getNotifyFields.next();
    this.getNotifyFields.complete();
  }


}


