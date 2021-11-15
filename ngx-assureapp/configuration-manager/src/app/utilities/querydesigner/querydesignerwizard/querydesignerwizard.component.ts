import { StepperSelectionEvent } from '@angular/cdk/stepper';
import { MatStepper } from '@angular/material/stepper';

import { HttpParams } from '@angular/common/http';
import { Component, Input, OnInit, OnDestroy} from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { DomSanitizer } from '@angular/platform-browser';
import { ActivatedRoute, Router } from '@angular/router';
import { baseGroupsPath, baseUsersPath, ConfigurationsetupService, DxcConfirmationDialogService, ELookupType, EMethod, EUserLookupOptions,IFieldsBaseProperties,
  EAction,
  DxcCrudTableComponent, GridMode, IRequest, Mode } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { Subscription, Subject } from 'rxjs';
import { take, takeUntil } from 'rxjs/operators';
import { MessageService } from './../../../message.service';
import { QueryDesignerService } from './../helper.service';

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
  selector: 'app-querydesignerwizard',
  templateUrl: './querydesignerwizard.component.html',
  styleUrls: ['./querydesignerwizard.component.scss'],
  providers: [QueryDesignerService]
})



export class QueryDesignerWizardComponent implements OnInit, OnDestroy {
  public claimsForm: FormGroup;
  @Input() parentFormGroup: FormGroup;
  @Input() searchId: any;
  @Input() searchList: any;
  @Input() mode: any;
   searchSubscription: Subject<boolean> = new Subject();
   fieldSubscription: Subject<boolean> = new Subject();
   dynamicSearchSubscription: Subject<boolean> = new Subject();
  searchNames: any;
  selectedFields: any;
  selectedSearchFields: any;
  userGroupsList: any; 
  availableSearchList: any;
  stepTableData: any[] = [];
  userGroups: any;
  step2Data: any;
  fieldTypes: any;
  searchValue = '';
  userName = '';
  step1Details: any;
  popupVisible = false;
  searchData: any;
  searchArray: any;
  currentSelectionSection: any;
  currentSearch: any;
  fieldOptions: any;
  outputFieldstoSearch: any;
  outputSearchFields: any;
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
  columnsToDisplay = ['action', 'name'];
  message: { [key: string]: string };
  selectedSearch: any;
  isVoidFlagEnabled: boolean;
  userList: any;
  selectedUserGroup: any;
  userGroupList: any;
  selectedUser: any;
  isDynamicSearch: boolean;
  hidestep2 = true;
  hidestep3 = true;
  showstep4 = true;
  changeHeaderForStep4 = false;
  selectedFieldtoSearch: any[] = [];
  selectedDisplaytoSearch: any[] = [];
  fieldCategoryList: any[] = [];
  selectedFieldRow: any;
  selectedDisplayFieldRow: any;
  dataLoadedforStep2: boolean;
  dataLoadedforAdminTableStep: boolean;
  dataLoadedforStep3: boolean;
  dataLoadedforStep4: boolean;
  adminTableList: any;
  moveAllButton: any;
  availableFieldDescription: any;
  searchFieldDescription: any;
  displayFieldDescription: any;
  displayDescription: any;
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
    private messageService: MessageService, private helper: QueryDesignerService) {
    this.claimsForm = this.helper.createFormBuilder(); 

    this.helper.getResource(256)
      .pipe(take(1))
      .subscribe((response: any) => {
      this.resources = response._embedded.pageResources;
	  this.moveAllButton = this.resources.btnMoveAll.description;
	  this.availableFieldDescription = this.resources.lblAvlFields.description;
	  this.searchFieldDescription = this.resources.lblSearchFields.description;
	  this.displayFieldDescription = this.resources.lblfieldsDisplay.description;
	  this.displayDescription = this.resources.lblfieldsDisplay1.description;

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
	
    this.isVoidFlagEnabled = false;
    this.isDynamicSearch = false;
  }

  ngOnInit() {
	   
	  this.message = {
      name: 'Name',
      label: 'Name'
    }
	
	this.dataLoadedforStep2 = false;
	this.dataLoadedforStep3 = false;
	this.dataLoadedforStep4 = false;
	this.dataLoadedforAdminTableStep = false;
    if (this.mode) {
      this.claimsForm.get('dynamicSearch').disable();
    }
   this.helper.searchStep1(this.searchId)
      .pipe(take(1))
      .subscribe((data: any) => {
      this.step1Details = data;
      this.searchNames = data.searchWizard.searchType.level;

      this.claimsForm.get('searchName').setValue(this.step1Details.searchWizard.searchName);
      this.claimsForm.get('searchDescription').setValue(this.step1Details.searchWizard.searchDesc);
	  if(this.searchId > 0)
	  {
		  this.selectedSearch = this.searchNames.filter((x) => x.selected == 1)[0].value;
	  }
	  else
	  {
		  this.selectedSearch = 1;
	  }
	  
      this.claimsForm.get('searchType').setValue(this.selectedSearch); 
 
      this.claimsForm.get('tmUsersList').setValue(this.step1Details.searchWizard.userGroupsList); 
	  this.isVoidFlagEnabled = this.step1Details.searchWizard.defaultChkboxValue == 'True' ? true : false;
	  this.claimsForm.get('searchFlag').setValue(this.isVoidFlagEnabled);  
        this.isDynamicSearch = this.step1Details.searchWizard.chkDynamicSearch == 'True' ? true : false;
        this.claimsForm.get('dynamicSearch').setValue(this.isDynamicSearch);
		if(this.searchId > 0)
	{
		if(this.claimsForm.value.searchType == '20' && this.adminTableList == null)
				{
					this.dataLoadedforAdminTableStep = true; 
					this.loadAdmintableStep();
					
				}
		 if(this.step2Data == null)
				{
					this.dataLoadedforStep2 = true;
					this.loadStep2();
					
				}
	}
    })


    
         this.claimsForm.get('dynamicSearch').valueChanges.pipe(takeUntil(this.dynamicSearchSubscription)).
    subscribe((val) => {
      if (val) {
        this.hidestep2 = false;
        this.hidestep3 = false;
       this.showstep4 = true;
       this.changeHeaderForStep4 = true;
      }

      else {
        this.hidestep2 = true;
        this.hidestep3 = true;
        this.showstep4 = true;
        this.changeHeaderForStep4 = false;
      }
    });


	
	this.claimsForm.valueChanges.subscribe((val) => {
		if(this.claimsForm.dirty && !this.parentFormGroup.dirty)
		{
			this.parentFormGroup.markAsTouched();
            this.parentFormGroup.markAsDirty();
		}
		
	});

  }

  selectionChange(event: StepperSelectionEvent, stepper: MatStepper) {
	
	if(event.selectedIndex == 1 && !this.dataLoadedforStep2)
	{
		if(this.claimsForm.value.searchType == '20' && !this.dataLoadedforAdminTableStep)
		{
			this.stepDetails('step1a', stepper);
		}
		else
		{
			this.stepDetails('step2', stepper);
		}
	}
	if(event.selectedIndex == 2 && !this.dataLoadedforStep3)
	{
		if(this.claimsForm.value.searchType == '20')
		{
			this.stepDetails('step2', stepper);
		}
		else
		{
			this.stepDetails('step3', stepper);
		}

	}
	if(event.selectedIndex == 3  && !this.dataLoadedforStep4)
	{
		if(this.claimsForm.value.searchType == '20')  
		{
			this.stepDetails('step3', stepper);
		}
		else
		{
			this.stepDetails('step4', stepper);
		}

	}
	
	if(event.selectedIndex == 4)
	{
		this.stepDetails('step4', stepper);
	}

	
  }


  previousStep(stepper: MatStepper)
  {
	  stepper.previous();
  }
  
   nextStep(stepper: MatStepper, stepName)
  {
	  this.stepDetails(stepName, stepper);
  }
  
  stepDetails(stepName, stepper: MatStepper) {
  
    if (stepName == 'step2' || stepName == 'step1a') {
		const filteredValue =  this.searchList[0].searchCategoryList.filter((x) => (x.searchName === this.claimsForm.value.searchName));
		
		if(this.claimsForm.value.searchName == '')
		{
			stepper.selectedIndex = 0;
			this.messageService.Error(this.resources.FormName.description);
          return false;
		}
		else if(this.searchId == 0 && filteredValue.length > 0) 
		{
			stepper.selectedIndex = 0;
			
			this.messageService.Error(this.resources.SearchNameAlreadyExists.description);
          return false;
		}
		else
		{
			if(this.claimsForm.value.searchType == '20' && stepper.selectedIndex == 0)
			{
				if(this.adminTableList == undefined && !this.dataLoadedforAdminTableStep)
				{
					this.dataLoadedforAdminTableStep = true; 
					this.loadAdmintableStep();
					
				}
			}
		    else
		    {
			    if(this.step2Data == undefined)
				{
					this.dataLoadedforStep2 = true;
					this.loadStep2();
					
				}
		    }

			if(this.claimsForm.value.searchType == '20' && stepName == 'step1a')
			{
				stepper.selectedIndex = 2; 
			}
			else
			{
				stepper.selectedIndex = 1; 
			}
			

			
			
		}
      
    }
    if (this.claimsForm.get('dynamicSearch').value) {
      stepName = 'step4';
    }
	 if (stepName == 'step3') {
		if(this.selectedFieldtoSearch && this.selectedFieldtoSearch.length == 0)
		{
			stepper.selectedIndex = this.claimsForm.value.searchType == '20' ? 2 : 1;
			this.messageService.Error(this.resources.SelectSearchFields.description);
			return false;
		}
		else
		{
			
			if(this.searchId == 0)
			{
			this.selectedDisplaytoSearch.length = 0;
			var searchViewList = this.selectedFieldtoSearch;
			 if (searchViewList.length > 0) {
      searchViewList.forEach((element: any) => {
        this.selectedDisplaytoSearch.push(element);
      });
	  
    const displayData = this.selectedDisplaytoSearch;
    this.selectedDisplaytoSearch = [...displayData];
	
    }
			}
			this.dataLoadedforStep3 = true;
			if(this.claimsForm.value.searchType == '20')
			{
				stepper.selectedIndex = 3; 
			}
			else
			{
				stepper.selectedIndex = 2; 
			}
			
	
	
		}
	 }
	 
	  if (stepName == 'step4') {
		if(this.selectedDisplaytoSearch && this.selectedDisplaytoSearch.length == 0 && !this.claimsForm.get('dynamicSearch').value) 
		{
			stepper.selectedIndex = this.claimsForm.value.searchType == '20' ? 3 : 2;
			this.messageService.Error(this.resources.SelectDisplayFields.description);
			return false;
		}
		else
		{
			
			if(this.claimsForm.value.userGroup == 0)
		  {
			  this.claimsForm.controls.userGroup.setValue(1);
		  }
			
			if(this.searchId > 0 && this.userGroupList == undefined)
			{
				this.dataLoadedforStep4 = true; 
				this.loadStep4();
				
				
			}
			
			if(this.claimsForm.value.searchType == '20')
			{
				stepper.selectedIndex = 4; 
			}
			else if(!this.claimsForm.get('dynamicSearch').value)
			{
				stepper.selectedIndex = 3; 
			}
			
		}
    }
  }


  transform(items: List<any>, searchelement: string, term: string): any {
    let valueArray;
    if (List.isList(items)) {
      valueArray = items.toJS();
    } else {
      valueArray = items;
    }

    if (valueArray && valueArray.length > 0) {
      return valueArray.filter(item => (item[searchelement].toLowerCase().indexOf(term.toLowerCase()) !== -1));

    }

  }

  valueChanged(event) {
	   if(event != "")
	 {
		 
		 this.fieldCategoryList = this.availableSearchList.filter((x) => x.value == event)[0].displayField;
  
	 }
	 else
	 {
		 this.fieldCategoryList = [];
	 }

  }
    MoveIntoSearch() {
	}
  
  moveAllToSearch()
  {
	  
	     var availableField = this.claimsForm.value.selectedAvailableField;
	  if(availableField != null && availableField.length > 0)
		  
		{
        this.claimsForm.markAsDirty();
		  for (let itm of availableField) {
			  
			   var filterData = this.selectedFieldtoSearch.filter((x) => x.selectedFieldText.split('_')[1] == itm.split('_')[1]);
	 
	    if(filterData.length == 0)
		{
			var filterField = this.fieldCategoryList.filter((x) => x.selectedFieldText.split('_')[1] == itm.split('_')[1]);
	 
			this.selectedFieldtoSearch.push(filterField[0]);
			 this.claimsForm.markAsTouched();
       
		}
         if(itm != null)
			{
		    this.claimsForm.value.selectedAvailableField = this.claimsForm.value.selectedAvailableField.filter(elements => elements !== itm);
			this.claimsForm.controls.selectedAvailableField.setValue(this.claimsForm.controls.selectedAvailableField.value.filter(elemnObj => elemnObj !== itm));
			
			
			}
        }
		
		}
	  
	  else 
	  {
		  this.claimsForm.markAsDirty(); 
		  for (let itm of this.fieldCategoryList) {
			  
			   var filterData = this.selectedFieldtoSearch.filter((x) => x.name.split('-')[0] == itm.name.split('-')[0]);
	 
	    if(filterData.length == 0)
		{
			this.selectedFieldtoSearch.push(itm);
		}
         
        }
        this.claimsForm.markAsTouched();
        
        
	  }
	   
	  
  }
  
    moveAllToDisplay()
  {
	  
	  	  
	     var displayField = this.claimsForm.value.selectedDisplayField;
	  if(displayField != null && displayField.length > 0)
		  
		{
       this.claimsForm.markAsDirty(); 
		  for (let itm of displayField) {
			  
			   var filterDisplayData = this.selectedDisplaytoSearch.filter((x) => x.selectedFieldText.split('_')[1] == itm.split('_')[1]);
	 
	    if(filterDisplayData.length == 0)
		{
			var filterDisplayField = this.stepTableData.filter((x) => x.selectedFieldText.split('_')[1] == itm.split('_')[1]);
	 
			this.selectedDisplaytoSearch.push(filterDisplayField[0]);
			 this.claimsForm.markAsTouched();
        
		}
         if(itm != null)
			{
		    this.claimsForm.value.selectedDisplayField = this.claimsForm.value.selectedDisplayField.filter(elementObj => elementObj !== itm);
			this.claimsForm.controls.selectedDisplayField.setValue(this.claimsForm.controls.selectedDisplayField.value.filter(objElement => objElement !== itm));
			
			
			}
        }
		
		}
	  else
	  {
		  this.claimsForm.markAsDirty(); 
		  for (let itm of this.stepTableData) {
			  
			   var filterData = this.selectedDisplaytoSearch.filter((x) => x.name.split('-')[0] == itm.name.split('-')[0]);
	 
	    if(filterData.length == 0)
		{
			this.selectedDisplaytoSearch.push(itm);
		}
         
        }
        this.claimsForm.markAsTouched();
        
        
	  }
	   
	  
  }
  
     moveUp(element) {
		  this.claimsForm.markAsDirty();
		  if(this.claimsForm.value.selectedSearchField && this.claimsForm.value.selectedSearchField.length == 1)
		  {
			   const index: number = this.selectedFieldtoSearch.indexOf(element);
     if (index > 0) {
       this.move(index, index - 1);
     }
		  }
		  else
		  {
			  this.messageService.Error(this.resources.selectedFieldAlert.description);
          return; 
		  }
    


   }

   moveDown(element) {
	    this.claimsForm.markAsDirty(); 
		if(this.claimsForm.value.selectedSearchField && this.claimsForm.value.selectedSearchField.length == 1)
		  
		{
     const index: number = this.selectedFieldtoSearch.indexOf(element);
     if (index < this.selectedFieldtoSearch.length -1) {
      this.move(index, index + 1);
   }
		}
		 else
		  {
			  this.messageService.Error(this.resources.selectedFieldAlert.description);
          return; 
		  }

   }
   
   editProperty(data: any): void
  
  {
	  this.claimsForm.markAsDirty(); 
	  if(data && data != undefined )
	  {
		this.rowData = data;
	this.fieldTypes = this.step2Data.searchWizard.controlTypeList;
    if (this.rowData.querytype == '3' || this.rowData.querytype == '14') {

      this.fieldOptions = this.fieldTypes.filter((x) => x.value == '3' || x.value == '14');
      this.popupVisible = true;
      if(this.searchId == 0 && parseInt(this.claimsForm.controls.selectedFieldOption.value) == 0)
	  {
		  this.claimsForm.controls.selectedFieldOption.setValue(this.fieldOptions[0].value);
	  }
	  else
	  {
		  this.claimsForm.controls.selectedFieldOption.setValue(this.rowData.selectedFieldText.split('_').pop());
	  }
	  


    }

    else if (this.rowData.querytype == '6' || this.rowData.querytype == '15') {
      this.fieldOptions = this.fieldTypes.filter((x) => x.value == '6' || x.value == '15');
      this.popupVisible = true;
	  if(this.searchId == 0 && parseInt(this.claimsForm.controls.selectedFieldOption.value) == 0)
	  {
		  this.claimsForm.controls.selectedFieldOption.setValue(this.fieldOptions[0].value);
	  }
	  else
	  {
		  this.claimsForm.controls.selectedFieldOption.setValue(this.rowData.selectedFieldText.split('_').pop());
	  } 
    }

    else {
      this.messageService.Error(this.resources.alertPropertyChange.description);
      this.popupVisible = false;
    }   
	  }
	  else
	  {
		this.messageService.Error(this.resources.SelectFieldToViewProp.description);
          return;  
	  }
	   
  }
   
    move(origin, destination) {
     var temp = this.selectedFieldtoSearch[destination];
    this.selectedFieldtoSearch[destination] = this.selectedFieldtoSearch[origin];
     this.selectedFieldtoSearch[origin] = temp;
     const data = this.selectedFieldtoSearch;
     this.selectedFieldtoSearch = [...data];
   }
   
	removeSearchField(item: any): void
  {
	   var searchText = this.claimsForm.value.selectedSearchField;
	  if(searchText != null)
		  
		{

		for (var i = 0; i <= searchText.length - 1; i++) {
            var itemValue = this.selectedFieldtoSearch.filter((obj) => {
              return obj.selectedFieldText.split('_')[1] == searchText[i].split('_')[1];
            });
            if (itemValue.length > 0) {
              this.selectedFieldtoSearch = this.selectedFieldtoSearch.filter(element => element !== itemValue[0]);
              this.claimsForm.markAsTouched();
              this.claimsForm.markAsDirty();
            }
          }
			
		}
	   else
		  {
			  this.messageService.Error(this.resources.selectedFieldAlert.description);
          return; 
		  }
  }
  
  removeDisplayField(item: any): void
  {
	   var displayText = this.claimsForm.value.selectedDisplayCategoryField;
	  if(displayText != null)
		  
		{

		for (var i = 0; i <= displayText.length - 1; i++) {
            var itemValue = this.selectedDisplaytoSearch.filter((obj) => {
              return obj.selectedFieldText.split('_')[1] == displayText[i].split('_')[1];
            });
            if (itemValue.length > 0) {
              this.selectedDisplaytoSearch = this.selectedDisplaytoSearch.filter(element => element !== itemValue[0]);
              this.claimsForm.markAsTouched();
              this.claimsForm.markAsDirty();
            }
          }
			
		}
	   else
		  {
			  this.messageService.Error(this.resources.selectedFieldAlert.description);
          return; 
		  }
  }
	
  
       moveDisplayFieldUp(element) {
		    this.claimsForm.markAsDirty(); 
			if(this.claimsForm.value.selectedDisplayCategoryField && this.claimsForm.value.selectedDisplayCategoryField.length == 1)
		  {
     const index: number = this.selectedDisplaytoSearch.indexOf(element);
     if (index > 0) {
       this.moveDisplayField(index, index - 1);
     }
		  }
		  else
		  {
			 this.messageService.Error(this.resources.selectedFieldAlert.description);
          return;  
		  }


   }

   moveDisplayFieldDown(element) {
	    this.claimsForm.markAsDirty(); 
		if(this.claimsForm.value.selectedDisplayCategoryField && this.claimsForm.value.selectedDisplayCategoryField.length == 1)
		  {
     const index: number = this.selectedDisplaytoSearch.indexOf(element);
     if (index < this.selectedDisplaytoSearch.length -1) {
      this.moveDisplayField(index, index + 1);
   }
		  }
		  else
		  {
			 this.messageService.Error(this.resources.selectedFieldAlert.description);
          return;  
		  }

   }
   
   moveDisplayField(originValue, destinationValue) {
     var tempValue = this.selectedDisplaytoSearch[destinationValue];
    this.selectedDisplaytoSearch[destinationValue] = this.selectedDisplaytoSearch[originValue];
     this.selectedDisplaytoSearch[originValue] = tempValue;
     const DisplayFielddata = this.selectedDisplaytoSearch;
     this.selectedDisplaytoSearch = [...DisplayFielddata];
   }
  
  getSelectedRow(data: any): void
  
  {
	  this.claimsForm.markAsDirty(); 
	  this.selectedFieldRow = data;
  }
  
  getSelectedDisplayRow(data: any): void
  
  {
	  this.claimsForm.markAsDirty(); 
	  this.selectedDisplayFieldRow = data;
  }
  
  setFieldRequired(element: any): void
  {
	  
	 this.claimsForm.markAsDirty(); 
	  if(this.claimsForm.value.selectedSearchField && this.claimsForm.value.selectedSearchField.length == 1 && element)
		  
		{
			element.required = !element.required;
			 if (element != null && !element.required && element.selectedFieldText.includes('1^')) {
            element.selectedFieldText = element.selectedFieldText.replace('1^', '');
          }
		  
		  
		}
	   else
		  {
			  this.messageService.Error(this.resources.selectedFieldAlert.description);
          return; 
		  }
  }
  
  moveAllToAvailableFields()
  {
	   var searchText = this.claimsForm.value.selectedSearchField;
	  if(searchText != null && searchText.length > 0)
		  
		{

		for (var i = 0; i <= searchText.length - 1; i++) {
            var itemValue = this.selectedFieldtoSearch.filter((obj) => {
              return obj.selectedFieldText.split('_')[1] == searchText[i].split('_')[1];
            });
            if (itemValue.length > 0) {
              this.selectedFieldtoSearch = this.selectedFieldtoSearch.filter(element => element !== itemValue[0]);
			  
              this.claimsForm.markAsTouched();
              this.claimsForm.markAsDirty();
            }
			if(searchText[i] != null)
			{
		    this.claimsForm.value.selectedSearchField = this.claimsForm.value.selectedSearchField.filter(elementValueObject => elementValueObject !== searchText[i]);
			this.claimsForm.controls.selectedSearchField.setValue(this.claimsForm.controls.selectedSearchField.value.filter(elementObjs => elementObjs !== searchText[i]));
			
			
			}
			
          }
			
		}
	  
	 
    else{
	     this.selectedFieldtoSearch.length = 0;
		 searchText = [];
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
    }	  
  }
  
    moveAllToAvailableDisplayFields()
  {
	   var displayText = this.claimsForm.value.selectedDisplayCategoryField;
	  if(displayText != null && displayText.length > 0)
		  
		{

		for (var i = 0; i <= displayText.length - 1; i++) {
            var itemValue = this.selectedDisplaytoSearch.filter((obj) => {
              return obj.selectedFieldText.split('_')[1] == displayText[i].split('_')[1];
            });
            if (itemValue.length > 0) {
              this.selectedDisplaytoSearch = this.selectedDisplaytoSearch.filter(element => element !== itemValue[0]);
			  
              this.claimsForm.markAsTouched();
              this.claimsForm.markAsDirty();
            }
			if(displayText[i] != null)
			{
		    this.claimsForm.value.selectedDisplayCategoryField = this.claimsForm.value.selectedDisplayCategoryField.filter(elementVal => elementVal !== displayText[i]);
			this.claimsForm.controls.selectedDisplayCategoryField.setValue(this.claimsForm.controls.selectedDisplayCategoryField.value.filter(elemObj => elemObj !== displayText[i]));
			
			
			}
          }
			
		}
	 
	  else
	  {
		 this.selectedDisplaytoSearch.length = 0;
		 displayText = [];
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
	  }  
  }
    getDisplayRow()
  
  {
	 var selectedDisplayRow = this.claimsForm.controls.selectedDisplayCategoryField.value;
	  var selectedItem = this.selectedDisplaytoSearch.filter((x) => x.selectedFieldText.split('_')[1] == selectedDisplayRow[0].split('_')[1]);
	  this.selectedDisplayFieldRow = selectedItem[0];
	  this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
	 
  }
    getSearchRow()
  
  {
	  var selectedSearchRow = this.claimsForm.controls.selectedSearchField.value;
	  var item = this.selectedFieldtoSearch.filter((x) => x.selectedFieldText.split('_')[1] == selectedSearchRow[0].split('_')[1]);
	  this.selectedFieldRow = item[0];
	  this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
	 
  }
  
  MoveIntoDisplayField()
  {
	    var selectedValue = this.claimsForm.controls.selectedDisplayField.value;
	   var filterDisplayData = this.selectedDisplaytoSearch.filter((x) => x.selectedFieldText.split('_')[1] == selectedValue[0].split('_')[1]);
	 
	 var displayItem = this.stepTableData.filter((x) => x.selectedFieldText.split('_')[1] == selectedValue[0].split('_')[1]);
	 
	    if(filterDisplayData.length == 0)
		{
			this.selectedDisplaytoSearch.push(displayItem[0]);
			this.claimsForm.markAsTouched();
              this.claimsForm.markAsDirty();
		}
	  
  }
  
    MoveIntoSearchField() {
	    var selectedSearchValue = this.claimsForm.controls.selectedAvailableField.value;
	   var filterData = this.selectedFieldtoSearch.filter((x) => x.selectedFieldText.split('_')[1] == selectedSearchValue[0].split('_')[1]);
	 
	 var searchItem = this.fieldCategoryList.filter((x) => x.selectedFieldText.split('_')[1] == selectedSearchValue[0].split('_')[1]);
	 
	    if(filterData.length == 0)
		{
			this.selectedFieldtoSearch.push(searchItem[0]);
			this.claimsForm.markAsTouched();
              this.claimsForm.markAsDirty();
		}
   }
  
   movetoSearchFields(item: any): void {
	  
	   this.claimsForm.markAsDirty(); 
	   var filterData = this.selectedFieldtoSearch.filter((x) => x.name.split('-')[0] == item.name.split('-')[0]);
	 
	    if(filterData.length == 0)
		{
			this.selectedFieldtoSearch.push(item);
		}
   }
   
    movetoDisplayFields(item: any): void {
	  this.claimsForm.markAsDirty(); 
	   var filterData = this.selectedDisplaytoSearch.filter((x) => x.name.split('-')[0] == item.name.split('-')[0]);
	 
	    if(filterData.length == 0) 
		{
			this.selectedDisplaytoSearch.push(item);
		}
   }
  
 displayValueChanged(event) {
	 if(event != "")
	 {
		  this.stepTableData = this.availableSearchList.filter((x) => x.value == event)[0].displayField;
    
	
	 }
	 else
	 {
		this.stepTableData = []; 
	 }
   

  }
  
   adminTableChanged(event) {
	 if(event != "" && this.dataLoadedforAdminTableStep)
	 {
		this.loadStep2();
	  this.fieldCategoryList = [];
    this.selectedFieldtoSearch = [];
    this.stepTableData = []; 
    this.selectedDisplaytoSearch = [];
	 }
	 
   

  }
  submit = ($event) => {

     if(this.claimsForm.value.userGroup == '2' && this.claimsForm.value.tmUsersList.length == 0)
	 {
		 this.messageService.Error(this.resources.SelectUser.description);
          return false;
	 }
  
    this.outputFieldstoSearch = this.selectedFieldtoSearch;
	var requiredSearch = this.outputFieldstoSearch.filter((x) => x.required);
	requiredSearch.forEach(element => {
          if (element != null && !element.selectedFieldText.includes('1^')) {
            element.selectedFieldText = "1^" + element.selectedFieldText;
          }
        });
    if(this.claimsForm.value.searchName !='' && this.outputFieldstoSearch.length > 0)
	{
	
    this.selectedFields = this.outputFieldstoSearch.map(function (a) { return a.selectedFieldText }).toString();
    this.selectedFields = this.selectedFields.replaceAll(",", "|");
	
	 if(this.claimsForm.value.userGroup == '2' && this.claimsForm.value.tmUsersList.length > 0)
	 {
		this.userList = [];
      for (let value of this.claimsForm.value.tmUsersList) {
        this.userList.push({ name: value.type + '_' + value.id + '_' + value.name });
      } 
	  this.selectedUserGroup = this.userList.map(function (a) { return a.name; }).join("|").toString();
    
	 }
	 
	 this.outputSearchFields = this.selectedDisplaytoSearch;
	 if(this.outputSearchFields.length > 0)
	 {
		  this.selectedSearchFields = this.outputSearchFields.map(function (a) { return a.selectedFieldText; }).join("|").toString();
	 }
	 
      this.getPostData();

    }
    if (this.claimsForm.value.searchName != '' && this.claimsForm.get('dynamicSearch').value) {
      if (this.claimsForm.value.userGroup == '2' && this.claimsForm.value.tmUsersList.length > 0) {
        this.userList = [];
        this.claimsForm.value.tmUsersList.forEach(element => {
          this.userList.push({ name: element.type + '_' + element.id + '_' + element.name });
        });
        this.selectedUserGroup = this.userList.map(function (a) { return a.name; }).join("|").toString();

      }
      this.getPostData();
    }

  }
  getPostData() {
    var postData: any = {


      searchName: this.claimsForm.value.searchName,
      searchDescription: this.claimsForm.value.searchDescription,
      selectedSearchType: this.claimsForm.value.searchType,
      SelectedAdminTable: this.claimsForm.value.adminTableType,
      selectedView: this.searchId,
      selectedSearchCategory: this.claimsForm.value.availableSearchId,
      selectedDisplayCategory: this.claimsForm.value.displaySearchId,
      
	  selectedFieldstoDisplay: this.selectedSearchFields,
      selectedFieldstoSearch: this.selectedFields,
      allowAllUsers: this.claimsForm.value.userGroup == '2' ? false : true,
      selectedUserGroups: this.claimsForm.value.userGroup == '2' ? this.selectedUserGroup : '',
      IsVoidFlagEnabled: this.claimsForm.value.searchFlag,
      IsDynamicSearch: this.claimsForm.get('dynamicSearch').value

    }
	if(this.searchId > 0)
	{
	const options = {
      title: this.resources.hdrconfirm.description,
      message: this.resources.confirmtxt.description,
      cancelText: this.resources.btncancel.description,
      confirmText: this.resources.btnok.description,
	  dialogwidth: '60vw'
    };
    this.confirmationDialogService.confirm(options);
    this.confirmationDialogService.confirmed().pipe(take(1)).subscribe((response) => {
      if (response) {
		
	 this.helper.SaveSearch(postData)
      .pipe(take(1))
      .subscribe((data: any) => {
      if (data != null && data.errors.length === 0) {
        this.messageService.Success(this.resources.alertSaveSearch.description);
		this.reloadCurrentRoute();
      }
    });
	  }
	})	
	}
	
	else
	{
		this.helper.SaveSearch(postData)
      .pipe(take(1))
      .subscribe((data: any) => {
      if (data != null && data.errors.length === 0) {
        this.messageService.Success(this.resources.alertSaveSearch.description);
		this.reloadCurrentRoute();
      }
    });
	}
  }

  reloadCurrentRoute() {
    const currentUrl = this.router.url;
    this.router.navigateByUrl('/', {skipLocationChange: true}).then(() => {
        this.router.navigate([currentUrl]);
    });
}

saveFieldProperty = (rowData, fieldId) => {
	this.rowData.selectedFieldText = this.rowData.selectedFieldText.substring(0, this.rowData.selectedFieldText.lastIndexOf("_") + 1) + fieldId;
	this.popupVisible = false;
}

  backScreen = () => {

    if (this.claimsForm.dirty) {
      const options = {
        title: this.config.configservice.Resources.confirmation?.description,
        message: this.config.configservice.Resources.cancelChanges?.description,
        cancelText: this.config.configservice.Resources.cancelButtonText?.description,
        confirmText: this.config.configservice.Resources.confirmTitle?.description,
        dialogwidth: '60vw'
      };
      this.confirmationDialogService.confirm(options);
      this.confirmDialogSubscription = this.confirmationDialogService.confirmed().subscribe((response) => {
        if (response) {
          this.router.navigate(['utilities/querydesigner']);
        }
      })
    }
    else {
      this.router.navigate(['utilities/querydesigner']);
    }

  }

    private loadStep4() {
	  this.helper.searchStep4(this.searchId)
      .pipe(take(1))
      .subscribe((data: any) => {
		  this.userGroupList = data.searchWizard;
		  if(this.userGroupList.selectUsersSelected == '1')
		  {
			  this.claimsForm.controls.userGroup.setValue(2);
			  this.selectedUser = [];
			    for (let value of this.userGroupList.usersPermitted.listrow.rowtext) {
        this.selectedUser.push({ name: value.title, type: value.type, id: value.id });
      }
	  if(this.userGroupList.groupsPermitted.listrow.rowtext.length > 0)
	  {
		for (let value of this.userGroupList.groupsPermitted.listrow.rowtext) {
        this.selectedUser.push({ name: value.title, type: value.type, id: value.id }); 
      }  
	  }
	  this.claimsForm.controls.tmUsersList.setValue(this.selectedUser);
		  }
		  else
		  {
			 this.claimsForm.controls.userGroup.setValue(1); 
		  }
		  
		  
	  });
	}
	 private loadAdmintableStep() {


    var postData: any = {
      searchName: this.claimsForm.value.searchName,
      searchDescription: this.claimsForm.value.searchDescription,
      selectedSearchType: this.claimsForm.value.searchType
	  
    }
     this.helper.AdmintableStepDetails(postData, this.searchId)
      .pipe(take(1))
      .subscribe((data: any) => {
      this.adminTableList = data.searchWizard.admTable.level;
	  if(this.searchId > 0)
	  {
		  const  tableId = this.adminTableList.filter((x) => x.sysname == this.step1Details.searchWizard.admTable.sysname)[0].value;
		  this.claimsForm.get('adminTableType').setValue(tableId); 
	  }
	  else
	  {
		 this.claimsForm.get('adminTableType').setValue(this.adminTableList[0].value);  
	  }
	  })
	 }
	
  private loadStep2() {


    var postData: any = {
      searchName: this.claimsForm.value.searchName,
      searchDescription: this.claimsForm.value.searchDescription,
      selectedSearchType: this.claimsForm.value.searchType,
      SelectedAdminTable: this.claimsForm.value.adminTableType 

    }
     this.helper.Step2Details(postData, this.searchId)
      .pipe(take(1))
      .subscribe((data: any) => {
      this.step2Data = data;
      this.availableSearchList = data.searchWizard.fldsAvlDisp.displayCategory;
      this.userGroupsList = data.searchWizard.userLevelList;
	  if(this.searchId > 0)

	  {
		  if(this.step2Data.searchWizard.fldsToSrch.fieldToSearch.length > 0)
		  {
			 this.step2Data.searchWizard.fldsToSrch.fieldToSearch.forEach(element => {
          if (element != null) {
            element.status = true;
			element.selectedFieldText = element.id + '_' + element.name + '_' + element.suppflag + '_' + element.querytype;
			if(element.required == -1)
			{
				element.required = true;
				element.selectedFieldText = "1^" + element.selectedFieldText;
			}

          }
        });
		 
		  this.selectedFieldtoSearch =  data.searchWizard.fldsToSrch.fieldToSearch;
		  }

		  if(this.step2Data.searchWizard.fldsToDisp.fieldToDisplay.length > 0)
		  {
			 this.step2Data.searchWizard.fldsToDisp.fieldToDisplay.forEach(element => {
          if (element != null) {
            element.status = true;
			element.selectedFieldText = element.id + '_' + element.name + '_' + element.suppflag + '_' + element.querytype;
			if(element.required == -1)
			{
				element.required = true;
				element.selectedFieldText = "1^" + element.selectedFieldText; 
			}

          }
        });
		
		  this.selectedDisplaytoSearch =  data.searchWizard.fldsToDisp.fieldToDisplay;
		  }
		  
	  }
    })
  }

  private loadSearchList(catId) {
	  
	  this.helper.SearchList()
      .pipe(take(1))
      .subscribe((data: any) => {
      this.searchData = data._embedded.searchCategory;
      this.searchArray = this.searchData.filter((x) => x.catId == catId);
      this.currentSearch = [];
      for (let value of this.searchData) {
        this.currentSearch.push({ name: 'lbl' + value.catName, title: value.catName, id: value.catId });
      }
      this.currentSelectionSection = this.currentSearch[0];
    })
  }
  
    ngOnDestroy() {
    this.searchSubscription.next(true)
    this.searchSubscription.complete()
    this.dynamicSearchSubscription.next(true)
    this.dynamicSearchSubscription.complete()
	 this.fieldSubscription.next(true)
    this.fieldSubscription.complete()
  }
  

}


