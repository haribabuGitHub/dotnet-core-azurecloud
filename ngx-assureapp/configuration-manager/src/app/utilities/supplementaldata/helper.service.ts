import { List } from 'immutable';
import { FormGroup, FormBuilder, Validators, AbstractControl, ValidatorFn } from '@angular/forms';
import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { ResourceRequestService, MessageService, IRequest, EMethod, baseCodesPath, baseResourcePath, baseGridStatePath } from '@dxc-technology/halstack-angular';

const suppResourcePageId = 126;
const adminTableResourcePageId = 192;
const systemTableResourcePageId = 201;
const jurisTableResourcePageId = 202;

@Injectable()

export class SupplementalDataService {
  supplementalDataForm: FormGroup;
  pageId : number;
  allowedLevel : string;
  constructor(private _reqResource: ResourceRequestService, private messageService: MessageService,
    private fb: FormBuilder) {

  }

  createFormBuilder() {
    this.supplementalDataForm = this.fb.group({
      isSystemTable: [''],
      listHead: [],
      _embedded: [],
      indexList: [[]],
      fieldList: [[]],
      listRow: [[]],
      query: ''
    });
    return this.supplementalDataForm;
  }

  setFormBuilder(value) {
    this.supplementalDataForm.patchValue(value);
  }

  validateForm(formgroup: FormGroup, resources: any): boolean {
    let isValidForm = true;
    if (formgroup.controls.userTableName.value === '') {
      this.messageService.Error(resources.alertyusertable.description, '', 'userTableName');
      isValidForm = false;
    }

    if (formgroup.controls.sysTableName.value === '') {
      this.messageService.Error(resources.alertsystemtable.description, '', 'sysTableName');
      isValidForm = false;
    }
	
    if(formgroup.controls.sysTableName.value != '' && (!isNaN(formgroup.controls.sysTableName.value.charAt(0)) ||  !isNaN(formgroup.controls.sysTableName.value.charAt(formgroup.controls.sysTableName.value.length-1))))
    {
            this.messageService.Error(resources.alertsystablenumber.description, '', 'sysTableName');
            isValidForm = false;
			
    }
	
    return isValidForm;
  }

  getResource(pageId): Observable<any> {
    const _request: IRequest = {
      url: baseResourcePath.replace('{pageid}', pageId.toString()),
      methodtype: EMethod.GET
    };
    return this._reqResource.multiLingualResource(_request);
  }

    getPageId(title: string) {
    switch (title) {
      case "supplementaldata":
	  case "supplementaltables":
        this.pageId = suppResourcePageId;
        break;
      case "jurisdictional":
	  case "juristables":
        this.pageId = jurisTableResourcePageId;
        break;
      case "administrative":
	  case "admintables":
        this.pageId = adminTableResourcePageId;
        break;
      case "sadministrative":
	  case "systemadmintables":
        this.pageId = systemTableResourcePageId;
        break;
      default:
	  this.pageId = suppResourcePageId;
        break;
    }
    return this.pageId;
  }
  
  
      getAllowedLevel(tablename: string) {
    switch (tablename.toLowerCase()) {
      case "client":
        this.allowedLevel = 'C';
        break;
      case "company":
        this.allowedLevel = 'CO';
        break;
      case "operation":
        this.allowedLevel = 'O';
        break;
      case "region":
        this.allowedLevel = 'R';
        break;
		 case "division":
        this.allowedLevel = 'D';
        break;
		 case "location":
        this.allowedLevel = 'L';
        break;
		 case "facility":
        this.allowedLevel = 'F';
        break;
		 case "department":
        this.allowedLevel = 'DT';
        break;
      default:
	  this.allowedLevel = 'DT';
        break;
    }
    return this.allowedLevel;
  }
  
  getSettings(title): Observable<any> {
    const _request: IRequest = {

      url: 'supplementaltables',

      methodtype: EMethod.GET
    };

    if (title === 'jurisdictional') {
      _request.url = 'juristables';
    }
    if (title === 'administrative') {
      _request.url = 'admintables';
    }

    if (title === 'sadministrative') {
      _request.url = 'systemadmintables';
    }
    return this._reqResource.utilityResource(_request);
  }


  deleterAdminTable(usertable, systable): Observable<any> {
    const _request: IRequest = {

      url: 'admintables/' + usertable + '/' + systable,

      methodtype: EMethod.DELETE
    };

    return this._reqResource.utilityResource(_request);
  }

  
    validateFieldsForm(formgroup: FormGroup, resources: any, fielddata: any): boolean {
    let isValidForm = true;
	
	if(fielddata.data.selectedfieldType == "17" && !Array.isArray(fielddata.data.gridLookupField1))
	{
		this.messageService.Error(resources.alertgridfields.description);
        isValidForm = false;
	}
	
	if(fielddata.data.selectedfieldType == "26" && !Array.isArray(fielddata.data.supplementalgrid))
	{
		this.messageService.Error(resources.alertsuppfields.description);
        isValidForm = false;
	}
	
	if(fielddata.data.userPrompt != null)
	{
		if(fielddata.data.userPrompt.length > 4000)
		{
			this.messageService.Error(resources.alertuserpromptlength.description);
            isValidForm = false;
		}
		
		if(fielddata.data.userPrompt.includes(',') || fielddata.data.userPrompt.includes('_'))
		{
			this.messageService.Error(resources.alertuserpromptfield.description);
            isValidForm = false;
		}
		
	}

	if(fielddata.data.sysFieldName != null && (fielddata.data.rowId == null || fielddata.data.rowId == 0))
	{
		if(!isNaN(fielddata.data.sysFieldName.charAt(0)))
		{
			this.messageService.Error(resources.alertsysfieldnumber.description);
            isValidForm = false;
			
		}
		
		if(fielddata.data.sysFieldName.match(/[\W]/) != null)
		{
			this.messageService.Error(resources.alertsystemfield.description);
            isValidForm = false;
			
		}
		
	}

	if(fielddata.data.codeFileId === '' || fielddata.data.codeFileId === '0')
	{
		if (fielddata.data.selectedfieldType == "23")
		{
			this.messageService.Error(resources.alerthyperlink.description);
            isValidForm = false;
		}
		
		if (fielddata.data.selectedfieldType == "6" || fielddata.data.selectedfieldType == "5" || fielddata.data.selectedfieldType == "14")
		{
			this.messageService.Error(resources.alertcodefields.description);
            isValidForm = false;
		}
		
		if (fielddata.data.selectedfieldType == "8" || fielddata.data.selectedfieldType == "16" || fielddata.data.selectedfieldType == "36")
		{
			this.messageService.Error(resources.alertentityfields.description);
            isValidForm = false;
		}
	}

	if (fielddata.data.selectedfieldType == "41" && (fielddata.data.adminTrackTableName === '')) {
        this.messageService.Error(resources.alertadmintable.description);
        isValidForm = false;
    }
	
	if (fielddata.data.selectedfieldType == "22" && (fielddata.data.ddUsersGroups === '')) {
        this.messageService.Error(resources.alertuserfields.description);
        isValidForm = false;
    }
	
	if (fielddata.data.selectedfieldType == "0" ) {
		
		if(fielddata.data.ddInputformat === '')
		{
			this.messageService.Error(resources.alertinputformat.description);
			isValidForm = false; 
		}
		
		if(fielddata.data.ddInputformat != '')
		{
		if(fielddata.data.ddInputformat === 'FreeForm')
		{
			if (fielddata.data.size === '' || isNaN(fielddata.data.size) || fielddata.data.size < 1 || fielddata.data.size > 255) {
	        this.messageService.Error(resources.alertfieldSize.description);
			isValidForm = false; 
	    }
		
	        if (fielddata.data.size.indexOf(".") != -1) {
	        this.messageService.Error(resources.alertfielddecimalsize.description);
      
	        isValidForm = false;
	    }
      
		}
		else
		{
		if(fielddata.data.pattern === '')
		{
			this.messageService.Error(resources.alertpattern.description);
			isValidForm = false; 
		}
		}
		
		}
	
    }
	
    return isValidForm;
  }
  
  getUtilityPath(href: string): string {
    return this._reqResource.createUtiltyPath(href);
  }

  getFieldData(tablename, controlId, title): Observable<any> {
    const _request: IRequest = {
      url: title + '/' + tablename + '/controls/' + controlId,
      methodtype: EMethod.GET

    };
    return this._reqResource.utilityResource(_request);
  }

  getAdminTablesData(usertable, sysTableName): Observable<any> {
    const _request: IRequest = {
      url: 'supplementaltables/administrativetablefields' + '?UserTable=' + usertable + '&AdminTables=' + sysTableName,
      methodtype: EMethod.GET

    };
    return this._reqResource.utilityResource(_request);
  }

  markFasFields(sysTableName, tableType, chkAllFASReportable): Observable<any> {
    const _request: IRequest = {
      url: 'supplementaltables/markFieldsFasreportable' + '?sysTableName=' + sysTableName + '&tableType=' + tableType + '&enableFas=' + chkAllFASReportable,
      methodtype: EMethod.PATCH

    };
    return this._reqResource.utilityResource(_request);
  }

  getCodesPath(href: string): string {
    return this._reqResource.createCodePath(href);
  }

  getFasReportableList() {
    let fasReportableList = ['EVENT_SUPP','CLAIM_SUPP','CLAIMANT_SUPP','POLICY_SUPP','UNIT_X_CLAIM_SUPP','CLAIM_X_PROPERTYLOSS_SUPP','CLAIM_X_LIABILITYLOSS_SUPP','CLAIM_ADJ_SUPP',
  'LITIGATION_SUPP','DEFENDANT_SUPP','EXPERT_SUPP','EMP_SUPP','PI_X_INJURY_SUPP','ENTITY_SUPP'];

	  
    return fasReportableList;
  }

  getResourcePath(href: string): string {
    return this._reqResource.createResourcePath(href);
  }

  getEntityPath(href: string): string {
    return this._reqResource.createEnitiyPath(href);
  }

  saveSupplementals(tablename, tabletype, title): Observable<any> {
    const _request: IRequest = {
      url: 'supplementaltables/tables/' + tablename + '/tabletype/' + tabletype + '/powerview',
      methodtype: EMethod.POST

    };
    if (title != 'supplementaltables') {
      _request.url = title + '/' + tablename + '/powerview';
    }
    return this._reqResource.utilityResource(_request);
  }

  addTables(tabledetails, type): Observable<any> {
    const _request: IRequest = {
      url: 'admintables',
      methodtype: EMethod.POST,
      body: tabledetails
    };
    return this._reqResource.utilityResource(_request);
  }
  
  gridDetails(gridDetails): Observable<any> {
    const _request: IRequest = {
      url: 'supplementaltables/grids/0/fields',
      methodtype: EMethod.POST,
      body: gridDetails
    };
    return this._reqResource.utilityResource(_request);
  }
  

  fieldsDataChanged(fielddetails): Observable<any> {
    const _request: IRequest = {
      url: 'supplementaltables/comboboxdata',
      methodtype: EMethod.POST,
      body: fielddetails
    };
    return this._reqResource.utilityResource(_request);
  }

  getIndexList(tablename): Observable<any> {
    const _request: IRequest = {
      url: 'supplementaltables/tables/' + tablename + '/indexes',
      methodtype: EMethod.GET
    };
    return this._reqResource.utilityResource(_request);
  }

}
