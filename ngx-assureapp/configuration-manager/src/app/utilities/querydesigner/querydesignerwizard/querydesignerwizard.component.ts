import { StepperSelectionEvent } from '@angular/cdk/stepper';
import { HttpParams } from '@angular/common/http';
import { Component, Input, OnInit } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { DomSanitizer } from '@angular/platform-browser';
import { ActivatedRoute, Router } from '@angular/router';
import { baseGroupsPath, baseUsersPath, ConfigurationsetupService, DxcConfirmationDialogService, ELookupType, EMethod, EUserLookupOptions,IFieldsBaseProperties,
  EAction,
  DxcCrudTableComponent, GridMode, IRequest, Mode } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { take } from 'rxjs/operators';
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



export class QueryDesignerWizardComponent implements OnInit {
  public claimsForm: FormGroup;
  
  @Input() searchId: any;
  searchNames: any;
  SelectedFields: any;
  userGroupsList: any;
  availableSearchList: any;
  stepTableData: any;
  userGroups: any;
  step2Data: any;
  fieldTypes: any;
  searchValue = '';
  userName = '';
  step1Details: any;
  dataSource: any;
  popupVisible = false;
  searchData: any;
  searchArray: any;
  currentSelectionSection: any;
  currentSearch: any;
  fieldOptions: any;
  outputFieldstoSearch: any;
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
	  
	  this.message = {
      name: 'Name',
      label: 'Name'
    }
	
  this.claimsForm.controls.messageList.setValue([[]]);
  this.claimsForm.controls.displayFieldList.setValue([[]]);
	  this.helper.searchStep1(this.searchId)
      .pipe(take(1))
      .subscribe((data: any) => {
      this.step1Details = data;
      this.searchNames = data.searchWizard.searchType.level;

      this.claimsForm.get('searchName').setValue(this.step1Details.searchWizard.searchName);
      this.claimsForm.get('searchDescription').setValue(this.step1Details.searchWizard.searchDescription);
      this.claimsForm.get('searchType').setValue(1);


    })

    this.claimsForm.get('includeAllSearch').valueChanges.subscribe((val) => {
      if (val) {
        this.dataSource.forEach(element => {
          if (element != null) {
            element.status = true;
          }
        });
      }

      else {
        this.dataSource.forEach(element => {
          if (element != null) {
            element.status = false;
          }
        });
      }
    });


  }

  selectionChange(event: StepperSelectionEvent) {
    console.log(event.selectedStep.label);
    let stepLabel = event.selectedStep.label;
 
  }

  stepDetails(stepName) {
    if (stepName == 'step2') {
      this.loadStep2();
    }
  }


  includeAllSearch(event) {
    if (event) {
      this.dataSource.forEach(element => {
        if (element != null) {
          element.status = true;
        }
      });
    }

    else {
      this.dataSource.forEach(element => {
        if (element != null) {
          element.status = false;
        }
      });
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


  applyFilter(filterValue: string) {
    this.filterPredicate();
    this.dataSource.filter = filterValue.trim().toLowerCase();
  }

  valueChanged(event) {
    this.stepTableData = this.availableSearchList.filter((x) => x.value == event)[0].displayField;
    if (this.dataSource != undefined) {
      this.stepTableData.forEach((element: any) => {
        this.dataSource.push(element);
      });
    }
    else {
      this.dataSource = this.stepTableData;
    }
	
	this.helper.messageOptions = this.dataSource;

    const data = this.dataSource;
    this.dataSource = [...data];
	this.claimsForm.controls.messageList.setValue(this.dataSource);

  }
  
 displayValueChanged(event) {
    this.stepTableData = this.availableSearchList.filter((x) => x.value == event)[0].displayField;
    if (this.dataSource != undefined) {
      this.stepTableData.forEach((element: any) => {
        this.dataSource.push(element);
      });
    }
    else {
      this.dataSource = this.stepTableData;
    }
	
	this.helper.fieldOptions = this.dataSource;
	
      

    const data = this.dataSource;
    this.dataSource = [...data];
	this.claimsForm.controls.displayFieldList.setValue(this.dataSource);

  }
  
  upsertFields: List<IFieldsBaseProperties> = List([
    
  ]);
  
    formControlUpdater = (obj) => {
    const action = obj.action;
    const form = obj.form;
    switch (action) {
      case EAction.ONCUSTOMEDIT:
	   this.rowData = obj.data;
	this.fieldTypes = this.step2Data.searchWizard.controlTypeList;
    if (this.rowData.querytype == '3' || this.rowData.querytype == '14') {

      this.fieldOptions = this.fieldTypes.filter((x) => x.value == '3' || x.value == '14' || x.value == '');
      this.popupVisible = true;



    }

    else if (this.rowData.querytype == '6' || this.rowData.querytype == '15') {
      this.fieldOptions = this.fieldTypes.filter((x) => x.value == '6' || x.value == '15' || x.value == '');
      this.popupVisible = true;
    }

    else {
      this.messageService.Error(this.resources.alertPropertyChange.description);
      this.popupVisible = false;
    }

        
        break;
    }
  }

  changedisplay = () => {
  }

  submit = ($event) => {

    this.outputFieldstoSearch = this.dataSource.filter((x) => x.status);

    this.SelectedFields = this.outputFieldstoSearch.map(function (a) { return a.selectedFieldText }).toString();
    this.SelectedFields = this.SelectedFields.replaceAll(",", "|");
    var postData: any = {


      searchName: this.claimsForm.value.searchName,
      searchDescription: this.claimsForm.value.searchDescription,
      selectedSearchType: this.claimsForm.value.searchType,

      selectedView: this.searchId,
      selectedSearchCategory: this.claimsForm.value.availableSearchId,
      selectedDisplayField: this.claimsForm.value.displaySearchId,

      selectedFieldstoDisplay: this.SelectedFields,
      selectedFieldstoSearch: this.SelectedFields,
      allowAllUsers: true,
      selectedUserGroups: "",

    }
	
	 this.helper.SaveSearch(postData)
      .pipe(take(1))
      .subscribe((data: any) => {
      if (data != null && data.errors.length === 0) {
        this.messageService.Success(this.resources.alertSaveSearch.description);
        this.loadSearchList(this.claimsForm.value.searchType);
        
      }
    });


  }


  backScreen = () => {

    if (this.claimsForm.dirty) {
      const options = {
        title: this.config.configservice.Resource.confirmation,
        message: this.config.configservice.Resource.cancelChanges,
        cancelText: this.config.configservice.Resource.cancelButtonText,
        confirmText: this.config.configservice.Resource.confirmTitle,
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


  private filterPredicate() {
    var columnNames = this.columnsToDisplay;
    this.dataSource.filterPredicate = function (data: any, filter: string): boolean {
      const filteredColumns = columnNames.reduce((obj, key) => { obj[key] = data[key]; return obj; }, {});
      let dataList = (Object.bind(filteredColumns)).filter((item) => (item && (item.toString().toLowerCase().indexOf(filter.toLowerCase()) > -1)));
      return dataList.length > 0 ? true : false;
    };
  }

  private loadStep2() {


    var postData: any = {
      searchName: this.claimsForm.value.searchName,
      searchDescription: this.claimsForm.value.searchDescription,
      selectedSearchType: this.claimsForm.value.searchType,


    }
     this.helper.Step2Details(postData, 0)
      .pipe(take(1))
      .subscribe((data: any) => {
      this.step2Data = data;
      this.availableSearchList = data.searchWizard.fldsAvlDisp.displayCategory;
      this.userGroupsList = data.searchWizard.userLevelList;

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

}


