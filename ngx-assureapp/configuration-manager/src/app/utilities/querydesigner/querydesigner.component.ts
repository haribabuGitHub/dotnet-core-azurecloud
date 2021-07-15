import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup } from "@angular/forms";
import { ConfigurationsetupService, DxcConfirmationDialogService, DxcResizeService, MessageService } from '@dxc-technology/halstack-angular';
import { delay, take } from 'rxjs/operators';
import { QueryDesignerService } from './helper.service';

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

  };
  setFormBuilder() {

  }

  open = (name, id) => {

    this.searchName = name;
    this.searchId = id;
    this.showWizard = true;
    
  }

  selectedSection = (item) => {

    this.searchArray = this.searchData.filter((x) => x.catId == item.id);
    this.searchArray[0].searchCategoryList = this.searchArray[0].searchCategoryList.filter((x) => x.searchName);
  }

  backScreen = () => {
    this.selectedSearch = [];
    this.selectedSearch.push({ name: 'lbl' + this.searchArray[0].catName, title: this.searchArray[0].catName, id: this.searchArray[0].catId });
    this.currentSelectionSection = this.selectedSearch[0];
    this.showWizard = false;
  }

  createSearch = () => {
    this.searchName = '';
    this.searchId = 0;
    this.showWizard = true;
   
  }

  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      query: '',
      selectsearchName: false
    })
  }

  cloneSearch = (searchName, searchId) => {
	  
	  this.queryDesignerService.searchStep1(searchId)
      .pipe(take(1))
      .subscribe((data: any) => {
       this.step1Data = data.searchWizard;



      var postData: any = {


        searchName: 'Copy of ' + this.step1Data.searchName,
        searchDescription: this.step1Data.searchDescription,
        selectedSearchType: 1,

        selectedView: "0",
        selectedSearchCategory: "Adjuster",
        selectedDisplayField: "Adjuster",

        selectedFieldstoDisplay: "2003_Adjuster Abbrev._0_1",
        selectedFieldstoSearch: "2003_Adjuster Abbrev._0_1",
        allowAllUsers: true,
        selectedUserGroups: "",

      }
	  this.queryDesignerService.SaveSearch(postData)
      .pipe(take(1))
      .subscribe((data: any) => {
      if (data != null && data.errors.length === 0) {
          this.messageService.Success(this.resources.alertSaveSearch.description);
          this.loadSearchList();
        }
      });

    })
  }



  deleteSearch = (searchId) => {
    const options = {
      title: this.config.configservice.Resource.confirmation,
      message: this.config.configservice.Resource.confirmDeleteMsg,
      cancelText: this.config.configservice.Resource.cancelButtonText,
      confirmText: this.config.configservice.Resource.okayButtonText,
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
      this.searchArray = this.searchData.filter((x) => x.catId == 1);
	  this.searchArray[0].searchCategoryList = this.searchArray[0].searchCategoryList.filter((x) => x.searchName);
      this.currentSearch = [];
      for (let value of this.searchData) {
        this.currentSearch.push({ name: 'lbl' + value.catName, title: value.catName, id: value.catId });
      }
      this.currentSelectionSection = this.currentSearch[0];
    })
  }

}