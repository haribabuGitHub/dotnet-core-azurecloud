import { Component, OnInit, Input, OnChanges, HostListener } from '@angular/core';
import { Subscription } from 'rxjs';
import { FormBuilder, FormArray, FormControl, FormGroup, Validators } from '@angular/forms';
import { Global360DataService } from './../../helper.service';
import { MessageService } from './../../../../message.service';
import {​​​​​​​​ ActivatedRoute}​​​​​​​​ from'@angular/router';




import {
  IRequest, EMethod, baseResourcePath,
  ConfigurationsetupService, DxcConfirmationDialogService
} from '@dxc-technology/halstack-angular';
import { DomSanitizer,SafeUrl } from '@angular/platform-browser';

@Component({
  selector: 'app-request-for-evidence',
  templateUrl: './request-for-evidence.component.html',
  styleUrls: ['./request-for-evidence.component.scss'],
  providers: [Global360DataService]
})
export class RequestForEvidenceComponent implements OnInit {
  evidenceForm: FormGroup;
  @HostListener("window:message", ['$event'])
    OnMessage(event: any) {
        this.entityViewModelObj = event.data;
        if(this.entityViewModelObj){
           this.onSerachEntity(this.entityType);
           this.searchButtonClicked = false;
        }
   }
  resources: any;
  isDisable = false;
  schemaObj = [];
  allSchema = [];
  templateListOptions = [];
  templateList = [];
  brandListOptions = [];
  brandList = [];
  allOneOfSchema = [];
  frameurl: SafeUrl;
  searchButtonClicked: boolean = false;
  entityType : string;
  requestEvidenceObj = {
    href: '',
    Inputobject : {}
  }
  requestMappingObj ={
    stepsResponse : {},
    title : '',
    externalId : ''
  }
  claimNumber : string;
  eventNumber : string;
  parentFormName : string;
  entityViewModelObj :any;
  isBrandListDropdownVisible = false;
  referenceId : string;
  confirmationDialogSubscription: Subscription;
  getResourceSubscription: Subscription;
  getSettingsSubscription: Subscription;
  getMeetingFrom360Subscription: Subscription;
  getTemplateListforRecordSubscription: Subscription;
  getBrandListSubscription: Subscription;
  get360TemplateListSubscription: Subscription;
  createMeetingSubscription: Subscription;
  submitRequestForEvidenceforRecordSubscription: Subscription;
  routeSubscription: Subscription;

  constructor(private formBuilder: FormBuilder,
    private config: ConfigurationsetupService,
    private global360DataService: Global360DataService,
    private confirmationDialogService: DxcConfirmationDialogService,
    private messageService: MessageService,
    private route: ActivatedRoute,
    private sanitize : DomSanitizer) { 
      this.routeSubscription = this.route.queryParams.subscribe(
        x => {
          this.claimNumber = x['rmAClaimNumber'];
          this.parentFormName = x['parentFormName'];
          this.eventNumber = x['rmAEventNumber'];
        }
      )
      if(this.parentFormName){
        if(this.parentFormName.toUpperCase() == 'CLAIM'){
            this.referenceId = this.claimNumber;
        }else if(this.parentFormName.toUpperCase() == 'EVENT'){
            this.referenceId = this.eventNumber;
        }
      }
    }

  ngOnInit() {
      this.getMeetingFrom360();
      this.getResourceSubscription = this.global360DataService.getResource().subscribe((response: any) => {
      this.resources = response._embedded.pageResources;
    });
    

    this.evidenceForm = this.formBuilder.group({
      brand: new FormControl([0], Validators.required),
      template: new FormControl('', Validators.required),
      schemaArray: new FormArray([])

    })
  }

  getMeetingFrom360(){
    this.getMeetingFrom360Subscription = this.global360DataService.getMeetingFrom360(this.parentFormName,this.referenceId).subscribe((response : any) =>
    {
      if(response.externalId){
        this.isBrandListDropdownVisible = false;
        this.evidenceForm.get('brand').setValidators(null);
        this.evidenceForm.get('brand').updateValueAndValidity();
        this.templateListforRecord(this.parentFormName,this.referenceId);
      }else{
        this.isBrandListDropdownVisible = true;
        this.evidenceForm.get('brand').setValidators([Validators.required]);
        this.evidenceForm.get('brand').updateValueAndValidity();
        this.isDisable = true;
        this.getBrandList();
      }
    })
  }

  templateListforRecord(FormName,ReferenceId){
    this.getTemplateListforRecordSubscription = this.global360DataService.getTemplateListforRecord(FormName,ReferenceId).subscribe((response : any) =>
    {
      this.populateTemplateDropdown(response.links);
    })
  }

  getBrandList(){
    this.getBrandListSubscription = this.global360DataService.getBrandList().subscribe((response : any) =>
    {
      this.brandList = response.links;
      this.populateBrandListDropdown(this.brandList);
    })
  }
  populateBrandListDropdown(brandlist){
    for (let contact of brandlist) {
      this.brandListOptions.push({ label: contact.title, value: contact.description })
    }
  }

  createMeeting(meetingInputObj){
   this.createMeetingSubscription = this.global360DataService.createMeeting(meetingInputObj,this.parentFormName,this.referenceId).subscribe((response :any) =>
   {
    if (response !== undefined && response !== null) {
      let mainDivElem : any;
      let meetingId = response._links.self.href.split('/')[4];
      if(window.parent){
        mainDivElem = window.parent.document.getElementById('frmData');
      }
      if(meetingId && mainDivElem){
        let inputElm = document.createElement("input");
        inputElm.setAttribute('id', 'global360MeetingId');
        inputElm.setAttribute('value', meetingId);
        mainDivElem.appendChild(inputElm);
      }
      this.templateListforRecord(this.parentFormName,this.referenceId);
    }
   })
  }

  populateTemplateDropdown(templateList){
    this.templateList = templateList;
    for (let contact of templateList) {
      this.templateListOptions.push({ label: contact.title, value: contact.href })
    }
  }

  submitRequestForEvidenceforRecord(evidenceInpObj){
    this.submitRequestForEvidenceforRecordSubscription = this.global360DataService.submitRequestForEvidenceforRecord(this.parentFormName, this.referenceId ,evidenceInpObj).subscribe((response : any) =>
    {
      if (response !== undefined && response !== null) {
        this.evidenceForm.reset();
        this.allSchema = [];
        this.templateListOptions = [];
        this.isBrandListDropdownVisible = false;
        this.evidenceForm.get('brand').setValidators(null);
        this.evidenceForm.get('brand').updateValueAndValidity();
        this.templateListforRecord(this.parentFormName,this.referenceId);
        this.messageService.Success(this.resources.lblSavedSuccessfully.description);
      }
    })
  }

  brandOnChanged(value) {
    let brandObj = Object.assign({}, ...this.brandList.filter(x => x.description == value));
     this.isDisable = false;
      let meetingInputObj = {
        externalId : this.referenceId,
        parentname : this.parentFormName,
        href : brandObj.href
      }
      this.createMeeting(meetingInputObj);
  }

  private unsubscribe(subscriber: Subscription) {
    if (subscriber != null) {
      subscriber.unsubscribe();
    }
  }

  templateOnChanged(value) {
    let templateObj = Object.assign({}, ...this.templateList.filter(x => x.href == value));
    if (this.allSchema.length > 0) {
      const options = {
        title: this.resources.lblConfirmationTitle.description,
        message: this.resources.lblConfirmationmessage.description,
        cancelText: this.resources.lblConfirmationcancelText.description,
        confirmText: this.resources.lblConfirmationText.description
      };
      this.confirmationDialogService.confirm(options);
      this.confirmationDialogSubscription = this.confirmationDialogService.confirmed().subscribe(confirmed => {
        this.unsubscribe(this.confirmationDialogSubscription);
        if (confirmed)
          this.rendarControls(templateObj);
        else
          this.evidenceForm.get('template').setValue(true);
      });
    }
    else {
      this.rendarControls(templateObj);
    }

  }

  rendarControls(e) {
    this.allSchema = []
    this.schemaObj = [];
    this.allOneOfSchema = [];
    let reqSchemaArr = [];
    if(e.schema && e.schema.required){
      e.schema.required.forEach(element => {
      reqSchemaArr.push({[element] : e.schema.properties[element]});
      });
    }

    for (var scmObj in Object.assign({}, ...reqSchemaArr)) {
      if (e.schema.properties[scmObj].type == "array") {
        let SchemaArray = {};
        let vaidation = {};
        let OneOfArr = {};
        let OneOf = [];
        let title = "";
        let scmObjArr = [];
        let oneOfCollection = [];

        for (var itmIndx in e.schema.properties[scmObj].items) {

          if(e.schema.properties[scmObj].items[itmIndx].required.length == 1 && e.schema.properties[scmObj].items[itmIndx].required[0] == 'id'){
            continue;
          }

          SchemaArray = [e.schema.properties[scmObj].items[itmIndx].properties]
          vaidation = [e.schema.properties[scmObj].items[itmIndx].required];
          title = e.schema.properties[scmObj].items[itmIndx].title;

          let oneOfCollectObj = {};
          if (e.schema.properties[scmObj].items[itmIndx].hasOwnProperty('allOf')) {
            OneOfArr = e.schema.properties[scmObj].items[itmIndx].allOf;
            for (let o in OneOfArr) {
              let arrg = [];
              for (let p in OneOfArr[o]) {
                for (let q in OneOfArr[o][p]) {
                  OneOf.push(OneOfArr[o][p][q].required);
                  arrg.push(OneOfArr[o][p][q].required);
                }
              }
              oneOfCollectObj[o] = arrg;
            }
          }
          else {
            OneOfArr = e.schema.properties[scmObj].items[itmIndx].oneOf
            for (let o in OneOfArr) {
              for (let p in OneOfArr[o]) {
                OneOf.push(OneOfArr[o][p]);
              }
            }
            oneOfCollectObj[0] = OneOf;
          }

          
          this.createProperty(scmObj, SchemaArray, vaidation, OneOf, title)
          scmObjArr.push(this.schemaObj);
          this.schemaObj = [];
          if (OneOf.length > 0)
             oneOfCollection.push(oneOfCollectObj);
             OneOf = [];
        }
        this.allSchema.push({ [scmObj]: [scmObjArr] });
        this.schemaObj = [];

        if (oneOfCollection.length > 0)
          this.allOneOfSchema.push({ [scmObj]: [oneOfCollection] });
        oneOfCollection = [];

      }
    }

    this.initializeFormArray();

  }


  get formControls() { return this.evidenceForm.controls; }

  createProperty(scmObj, SchemaArray, vaidation, OneOf, title) {
    var ArrObj = {};

    for (var index in SchemaArray) {

      ArrObj = SchemaArray[index];
      for (var PropName in ArrObj) {
        var propObj = {};
        if (PropName == "id" && scmObj != "data"){
          //Nothing to do
        }else{
           propObj["name"] = PropName;
        
        if (scmObj == "data")
          propObj["title"] = title;
        else
          propObj["title"] = scmObj;

        if (ArrObj[PropName].hasOwnProperty('const'))
          propObj["const"] = ArrObj[PropName].const;

        propObj["type"] = ArrObj[PropName].type;

        if (vaidation[0] != undefined && vaidation[0].some(x => x == PropName))
          propObj["required"] = true;
        else
          propObj["required"] = false;

        if (OneOf.length > 0 && OneOf.some(x => x == PropName) && !vaidation[0].some(x => x == PropName))
          propObj["oneofRequired"] = true;
        else
          propObj["oneofRequired"] = false;

        if(vaidation[0] && vaidation.length == 1 && vaidation[0] == 'label') {
          propObj["visible"] = false;
        }
        else {
          propObj["visible"] = true;
        }

        this.schemaObj.push(propObj);
        }
      }

    }
  }

  initializeFormArray() {
      this.formControls.schemaArray= new FormArray(this.allSchema.map(row => {
        let formGroupParent = new FormGroup({});
        Object.keys(row).forEach(key => {
          var formGroup = new FormGroup({});
          const ListArray = new FormArray([]);
          for (var propValue of row[key]) {
            for (var UpperObj of propValue) {
              const formGroupC = new FormGroup({});
              for (var innerObject of UpperObj) {
                if (innerObject.const)
                  formGroupC.addControl(innerObject.name, new FormControl(innerObject.const));
                else {
                  if (innerObject.required)
                    formGroupC.addControl(innerObject.name, new FormControl('', Validators.required));
                    else if (innerObject.oneofRequired)
                    formGroupC.addControl(innerObject.name, new FormControl(''));
                    //else
                    //formGroupC.addControl(innerObject.name, new FormControl(''));
                }
              }
              ListArray.push(formGroupC);
            }
            formGroup = new FormGroup({ [key]: ListArray });
 
          }
          formGroupParent = formGroup;
        }
 
        );
        return formGroupParent;
      }))
  }

  onFormSubmit() {
    this.evidenceForm.updateValueAndValidity();
    if (this.evidenceForm.valid) {
      if (this.allOneOfSchema.length > 0) {
        var OneOfIsvalid = this.IsValidOneOfList();
        if (!OneOfIsvalid) {
          this.messageService.Error(this.resources.lblMandatoryFields.description, '', '');
          return;
        }
      }
      this.requestEvidenceObj = {
        Inputobject : Object.assign({}, ...this.evidenceForm.value.schemaArray),
        href : this.evidenceForm.get('template').value
      }
       this.submitRequestForEvidenceforRecord(this.requestEvidenceObj);
    }
    else {
      this.messageService.Error(this.resources.lblMandatoryFields.description, '', '');
      return;
    }
  }



  IsValidOneOfList() {
    var isValid = false;
    var OnefObject = Object.assign({}, ...this.allOneOfSchema);
    for (let row of this.evidenceForm.value.schemaArray) {
      for (let Name in row) {
        Object.keys(OnefObject).every(key => {
          if (key == Name) {
            let inDx = 0;
            for (let arr of row[key]) {
              var OneOfCollectObj = [];
              isValid = false;

              for (let i in OnefObject[key][0][inDx]) {
                let propObj = {};
                for (let propName in arr) {

                  if (OnefObject[key][0][inDx][i].some(x => x == propName)) {
                    propObj[propName] = arr[propName];
                  }
                }
                OneOfCollectObj.push(propObj);
              }
              for (let j in OneOfCollectObj) {
                isValid = false;
                if (OneOfCollectObj[j].hasOwnProperty('fieldName'))
                  isValid = true;
                else {
                  for (let k in OneOfCollectObj[j]) {
                    if (OneOfCollectObj[j][k].length > 0)
                      isValid = true;
                  }
                }
                if (!isValid) {
                  return isValid;
                }
              }
              inDx = inDx + 1;
            }

          }
        })
      }

    };
    return isValid;
  }
  onSearch(entityType) {
    let url = this.config.configservice.SERVER.UXRMASERVER +'/riskmasterux/search/#/searchcriteria?forType=clmntlastname&ref=claimantEntity&sysFormName=requestforevidence&isfromlookup=true&ViewID=-1&formname=-4&screenflag=2&hideglobalsearch=false&lookupType=1';
    this.frameurl = this.sanitize.bypassSecurityTrustResourceUrl(url);
    this.searchButtonClicked = true;
    this.entityType = entityType;
  }

  onSerachEntity(EntityType)
  {
    const formArray = this.evidenceForm.get('schemaArray') as FormArray;
  
     for(let j of formArray.controls)
     {
      let formGrpArr=j as FormArray;
       for(let formGrpupPropName in formGrpArr.controls)
       {
           let FmGroup=(formGrpArr.get(formGrpupPropName) as FormGroup).controls;
           for (let idx in FmGroup)
           {
           let arrGroup=(FmGroup[idx] as FormGroup).controls;
           if(arrGroup.hasOwnProperty('label') && arrGroup.label.value.toLowerCase()==EntityType.toLowerCase())
           {
           for(let prop in  arrGroup )
           {
             if(prop.toUpperCase() != 'LABEL'){
             let output=this.getMatchJsonEnttiy(prop);
             arrGroup[prop].setValue(output);
             this.evidenceForm.get('schemaArray').updateValueAndValidity();
             }
           }
          }
          }
       }
     };
  }
  
  getMatchJsonEnttiy(prop)
  {
     let returnValue='';
     switch(prop.toLowerCase()) {
     case 'name':
      returnValue=this.entityViewModelObj["firstName"]==''?this.entityViewModelObj["lastName"]:this.entityViewModelObj["firstName"]+' '+this.entityViewModelObj["lastName"];
      break;
     case 'email':
      returnValue=this.entityViewModelObj["contactEmail"];
      break;
     case 'addressline1':
      returnValue=this.entityViewModelObj["addr1"];
      break;
     case 'addressline2':
      returnValue=this.entityViewModelObj["addr2"];
      break;
      case 'city':
        returnValue=this.entityViewModelObj["city"];
      break;
      case 'postcode':
        returnValue=this.entityViewModelObj["zipCode"];
      break;
      case 'country':
        returnValue=this.entityViewModelObj["countryCode"].desc;
      break;
      case 'state':
        returnValue=this.entityViewModelObj["stateId"].desc;
      break;
      case 'phonemobile' :
        returnValue = this.setPhoneDetails();
        break;
    }
   return returnValue;
  }

  setPhoneDetails(){
    let returnValue = '';
    if(this.entityViewModelObj.contactPhoneType.shortCode== 'M'){
      returnValue = this.entityViewModelObj.contactPhone;
    }
    else if(this.entityViewModelObj.phone1 || this.entityViewModelObj.phone2){
	    returnValue = this.entityViewModelObj.phone1 ? this.entityViewModelObj.phone1 : this.entityViewModelObj.phone2;
    }
    else if(this.entityViewModelObj.contactPhoneType.shortCode== 'H' || this.entityViewModelObj.contactPhoneType.shortCode== 'O'){
      returnValue = this.entityViewModelObj.contactPhone;
    }
    return returnValue;
  }

  ngOnDestroy(){
    this.getResourceSubscription.unsubscribe();
    this.getSettingsSubscription.unsubscribe();
    this.routeSubscription.unsubscribe();
    }


}
