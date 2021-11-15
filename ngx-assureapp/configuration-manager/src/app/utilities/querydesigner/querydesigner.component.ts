import { Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup } from "@angular/forms";
import { ConfigurationsetupService, DxcConfirmationDialogService, DxcResizeService, MessageService } from '@dxc-technology/halstack-angular';
import { delay, take } from 'rxjs/operators';
import { QueryDesignerService } from './helper.service';
import { QueryDesignerWizardComponent } from './querydesignerwizard/querydesignerwizard.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-querydesigner',
  templateUrl: './querydesigner.component.html',
  styleUrls: ['./querydesigner.component.scss'],
  providers: [QueryDesignerService]
})
export class QueryDesignerComponent implements OnInit { 
  public claimsForm: FormGroup;
  isUpdatePermission: boolean;
  hideSection = false;
  showWizard = false;
  step1Data: any;
  step2Data: any;
  searchTerm = '';
  searchName = '';
  size;
  currentSelectionSection: any;
  searchDetails: any;
  resources: any;
  selectedSearch: any;
  searchData: any;
  searchArray: any;
  searchId: any;
  currentSearch: any;
 popupVisible = false;
 selectedSearchId: any;
 isEditMode = false;
 @ViewChild(QueryDesignerWizardComponent) child: QueryDesignerWizardComponent;
  constructor(public fb: FormBuilder, private queryDesignerService: QueryDesignerService, private resizeSvc: DxcResizeService,
    private config: ConfigurationsetupService,
    private messageService: MessageService, private confirmationDialogService: DxcConfirmationDialogService,
  ) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.size = x;
        if (x >= 2) {
          this.hideSection = false;
        } else {
          this.hideSection = true;
        }
      });
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }

  ngAfterViewInit() {

  }

  ngOnInit() {
	this.isUpdatePermission = false;
    this.searchId = 0;
    this.claimsForm = this.createFormBuilder();
    
	this.queryDesignerService.getResource(257)
      .pipe(take(1))
      .subscribe((data: any) => {
        this.resources = data._embedded.pageResources;
        this.loadSearchList();
      });

	  this.claimsForm.get('query').valueChanges.subscribe((val) => {
	
	    this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
     
    });
  };
  setFormBuilder() {

  }

  open = (name, id) => {

    this.searchName = name;
    this.searchId = id;
    this.showWizard = true;
    this.isEditMode = true;
  }
  
   searchClick = (value) => {
    this.searchTerm = value;
  }

  selectedSection = (item) => {
    this.searchTerm = '';
    this.searchArray = this.searchData.filter((x) => x.catId == item.id);
    this.searchArray[0].searchCategoryList = this.searchArray[0].searchCategoryList.filter((x) => x.searchName);
  }

  backScreen = () => {
	   if (this.child && this.child.claimsForm.dirty) {
      const options = {
        title: this.config.configservice.Resources.confirmation?.description,
        message: this.config.configservice.Resources.cancelChanges?.description,
        cancelText: this.config.configservice.Resources.cancelButtonText?.description,
        confirmText: this.config.configservice.Resources.confirmTitle?.description,
        dialogwidth: '60vw'
      };
      this.confirmationDialogService.confirm(options);
      this.confirmationDialogService.confirmed().pipe(take(1)).subscribe((response) => {
        if (response) {
         this.loadSelectedSearch();
        }
      })
    }
    else {
      this.loadSelectedSearch();
    }
  }

  createSearch = () => {
    this.searchName = '';
    this.searchId = 0;
    this.showWizard = true;
   
  }

  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      query: '',
      selectsearchName: false,
	  cloneSearchName: ['']
    })
  }
  
  saveSearchName = (searchName) => {
	
	const filteredValue =  this.searchArray[0].searchCategoryList.filter((x) => (x.searchName === searchName));
		
       if(searchName == '')
		{
			this.messageService.Error(this.resources.FormName.description);
          return false;
		}
		else if(filteredValue.length > 0)
		{
			this.messageService.Error(this.resources.SearchNameAlreadyExists.description);
          return false;
		}
			
        else
        {
			searchName = searchName.substring(0, 50);
		this.queryDesignerService.searchStepDetails(this.selectedSearchId)
      .pipe(take(1))
      .subscribe((data: any) => {
       var postData = data;
        postData.selectedView = "0";
		postData.searchName = searchName;
        if(!postData.allowAllUsers && postData.selectedUserGroups != "" && postData.selectedUserGroups.endsWith("|"))
		{
			postData.selectedUserGroups = postData.selectedUserGroups.substring(0, postData.selectedUserGroups.length - 1);
		}
		
		const filteredValue =  this.searchArray[0].searchCategoryList.filter((x) => (x.searchName === postData.searchName));
		
		if(filteredValue.length > 0) 
		{
		  this.messageService.Error(this.resources.SearchNameAlreadyExists.description);
          return false;	
		}
		else
		{
	  this.queryDesignerService.SaveSearch(postData)
      .pipe(take(1))
      .subscribe((data: any) => {
      if (data != null && data.errors.length === 0) {
		   this.claimsForm.markAsPristine();
          this.claimsForm.markAsUntouched();
          this.messageService.Success(this.resources.alertSaveSearch.description);
          this.loadSearchList();
        }
      });
		}
	
    })
	this.popupVisible = false;
    }

	 
}


  cloneSearch = (searchName, searchId) => {
	  
	  this.selectedSearchId = searchId;
	  this.popupVisible = true;
      this.claimsForm.controls.cloneSearchName.setValue('');
   
  }



  deleteSearch = (searchId) => {
    const options = {
      title: this.config.configservice.Resources.confirmation?.description,
      message: this.config.configservice.Resources.confirmDeleteMsg?.description,
      cancelText: this.config.configservice.Resources.cancelButtonText?.description,
      confirmText: this.config.configservice.Resources.okayButtonText?.description,
      dialogwidth: '60vw'
    };
    this.confirmationDialogService.confirm(options);
    this.confirmationDialogService.confirmed().subscribe((response) => {
      if (response) {
        this.queryDesignerService.deleteSearch(searchId)
      .pipe(take(1))
      .subscribe(() => {
          this.messageService.Success(this.resources.alertDeleteSearch.description);
          this.loadSearchList();
        })
      }
    })
  }

   private loadSelectedSearch() {
	      this.selectedSearch = [];
          this.selectedSearch.push({ name: 'lbl' + this.searchArray[0].catName, title: this.searchArray[0].catName, id: this.searchArray[0].catId });
          this.currentSelectionSection = this.selectedSearch[0];
          this.showWizard = false;
		  this.claimsForm.markAsPristine();
          this.claimsForm.markAsUntouched();
   }
  private loadSearchList() {
    this.queryDesignerService.SearchList().subscribe((data: any) => {
      this.setFormBuilder();
      
      this.searchData = data._embedded.searchCategory;
	  
	  if (data._options && data._options.links) {
        
        const filteredValue =  data._options.links.filter((x) => (x.rel.toLowerCase() === "save"));
        if (filteredValue.length > 0)
        {
          this.isUpdatePermission = true;
        }
      }
	  
	   if(this.searchArray != null)
	  {
		 this.searchArray = this.searchData.filter((x) => x.catId == this.searchArray[0].catId);  
	  }
	  else
	  {
		  this.searchArray = this.searchData.filter((x) => x.catId == 1);
	  } 
	  this.searchArray[0].searchCategoryList = this.searchArray[0].searchCategoryList.filter((x) => x.searchName);
      this.currentSearch = [];
      for (let value of this.searchData) {
        this.currentSearch.push({ name: 'lbl' + value.catName, title: value.catName, id: value.catId });
      }
	  
	  this.currentSelectionSection = this.currentSearch.filter((x) => x.id == this.searchArray[0].catId)[0]; 
	  
    })
  }

}