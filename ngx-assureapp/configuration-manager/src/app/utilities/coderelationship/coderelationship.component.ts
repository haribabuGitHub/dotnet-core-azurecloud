import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { CodeRelationDataService } from './helper.service'
import { FormBuilder, FormGroup, Validators, FormControl } from "@angular/forms";
import { List } from 'immutable';
import { MessageService } from './../../message.service';
import { Observable, Subscription } from 'rxjs';
import { Button, ConfigurationsetupService, DxcConfirmationDialogService } from '@dxc-technology/halstack-angular';
import { MatTabGroup } from '@angular/material/tabs';
import { MatTabHeader } from '@angular/material/tabs';
import { MatTab } from '@angular/material/tabs/tab';
@Component({
  selector: 'app-coderelationship',
  templateUrl: './coderelationship.component.html',
  styleUrls: ['./coderelationship.component.scss'],
  providers: [CodeRelationDataService]
})
export class CodeRelationshipComponent implements OnInit {
  submitted = false;
  oppoSuits: any[]
  codeRel: {};
  relationshipTypeList: List<any>;
  relationshipSubTypeList: List<any>;
  claimTypeCodeList: List<any>;
  relationshipSubType: number;
  relationshipType: number;
  selectedClaimTypeCode: number;
  lbl_RelationshipType: string = '';
  lblheader: string = '';
  lbl_relationshipSubType: string = '';
  availableLossComponentsList: any[] = [];
  relatedLossComponentsList: any[] = [];
  coverageToRsvTypeShortId: number;
  coverageToTransTypeShortId: number;
  mappingWith: string;
  mappingTo: string;
  templogRecord: any[] = [];
  filteredRelatedOptions: Observable<string[]>;
  filteredOptions: Observable<string[]>;
  onlyOnemapp: string;
  selectMapping: string;
  ttmoveall: string;
  lblavailable: string;
  lblrelated: string;
  successmessage: string;
  searchTerm = '';
  toolbarList: List<Button>;
  public claimsForm: FormGroup;
  relationshipTypeSubscription: Subscription;
  codeListTypesSubscription: Subscription;
  availableComponentsSubscription: Subscription;
  selectedClaimType: string = '';
  mlResources: any;
  pageData: any;
  private options: any;
  selectedRelationship = '';
  selectedSubRelationship = '';
  headicon: string = 'compare_arrows';
  @ViewChild('activationdialog', { read: ElementRef, static: false }) field: ElementRef;
  @ViewChild(MatTabGroup, { static: false }) tabGroup: MatTabGroup;
  @ViewChild('sectionwithcrudgrid', { static: false }) sectionWithCrudGrid: any;
  @ViewChild('tabs', { static: false }) tabs: MatTabGroup;

  constructor(public fb: FormBuilder, private codeRelationDataService: CodeRelationDataService,
    private config: ConfigurationsetupService,
    private messageService: MessageService, private confirmationDialogService: DxcConfirmationDialogService,
  ) {
  }
  ngAfterViewInit() {
    if (this.tabs) {
      this.tabs._handleClick = this.interceptTabChange.bind(this);
    }
  }
  private interceptTabChange(tab: MatTab, tabHeader: MatTabHeader, idx: number) {
    if (this.sectionWithCrudGrid && this.sectionWithCrudGrid.crudGridComponent && this.sectionWithCrudGrid.crudGridComponent.claimsForm.dirty) {
      this.confirmationDialogService.confirm(this.options);
      let tabArguments = arguments;
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          return MatTabGroup.prototype._handleClick.apply(this.tabs, tabArguments);
        }
      });
    } else {
      MatTabGroup.prototype._handleClick.apply(this.tabs, arguments);
    }
  }
  ngOnInit() {
    this.claimsForm = this.createFormBuilder();
    this.toolbarList = List([{ rel: 'SAVE', title: 'Save', iconName: 'save', order: 1 }]);
    this.codeRelationDataService.getResource().subscribe((data: any) => {
      this.lbl_RelationshipType = data._embedded.pageResources.lblRelationshipType.description;
      this.lbl_relationshipSubType = data._embedded.pageResources.lblRelationshipSubType.description;
      this.lblheader = data._embedded.pageResources.lblHeading.description;
      this.onlyOnemapp = data._embedded.pageResources.alertonlyone.description;
      this.selectMapping = data._embedded.pageResources.alertselecttype.description;
      this.ttmoveall = data._embedded.pageResources.ttmoveall.description;
      this.lblavailable = data._embedded.pageResources.lblAvailable.description;
      this.lblrelated = data._embedded.pageResources.lblRelated.description;
      this.successmessage = data._embedded.pageResources.savedsuccessfully.description;
      this.mlResources = data._embedded.pageResources;
    });
    return this.codeRelationDataService.CodeRelationships().subscribe((response: any) => {
      this.setFormBuilder(response);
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
      };
      this.relationshipTypeList = response.relationshipTypeList;
      this.relationshipSubTypeList = response.relationshipSubTypeList;
      this.claimTypeCodeList = response.claimTypeCodeList;
      this.availableLossComponentsList = response.availableLossComponentsList;
      this.relatedLossComponentsList = response.relatedLossComponentsList;
      this.mappingWith = response.mappingWith;
      this.mappingTo = response.mappingTo;
      this.coverageToRsvTypeShortId = response.coverageToRsvTypeShortId;
      this.coverageToTransTypeShortId = response.coverageToTransTypeShortId;
      this.pageData = response;
      this.selectedRelationship = this.getSelectedLabel(this.relationshipTypeList, this.claimsForm.get('relationshipType').value);
      this.selectedSubRelationship = this.getSelectedLabel(this.relationshipSubTypeList, this.claimsForm.get('relationshipSubType').value);
    })
  };
  setFormBuilder(value) {
    this.claimsForm.get('relationshipType').setValue(value.relationshipType);
    this.claimsForm.get('selectedClaimTypeCode').setValue(value.selectedClaimTypeCode);
    this.claimsForm.get('relationshipSubType').setValue(value.relationshipSubType);
  }

  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      relationshipType: [0],
      relationshipSubType: [0],
      selectedClaimTypeCode: [0],
      selectedAvilableCodes: [],
      selectedRelatedCodes: [],
    })
  }

  public handleError = (controlName: string, errorName: string) => {
    return this.claimsForm.controls[controlName].hasError(errorName);
  }

  onRelationshipTypeChange(id: any) {
    if (this.claimsForm.dirty) {
      this.ConfirmDataChange(1, id);
    }
    else {
      this.GetRelationShipData(id);
    }

    this.selectedRelationship = this.getSelectedLabel(this.relationshipTypeList, id);
  }

  GetRelationShipData(id) {
    this.relationshipSubTypeList = List<any>();
    this.relationshipSubType = null;
    this.claimTypeCodeList = List<any>();
    this.selectedClaimTypeCode = null;
    this.selectedClaimType = '';
    this.relationshipTypeSubscription = this.codeRelationDataService.GetRelationshipType(id).subscribe((data: any) => {
      this.setFormBuilder(data);
      this.relationshipSubTypeList = data.relationshipSubTypeList;
      this.claimTypeCodeList = data.claimTypeCodeList;
      this.availableLossComponentsList = data.availableLossComponentsList;
      this.relatedLossComponentsList = data.relatedLossComponentsList;
      this.coverageToRsvTypeShortId = data.coverageToRsvTypeShortId;
      this.coverageToTransTypeShortId = data.coverageToTransTypeShortId;
      this.mappingWith = data.mappingWith;
      this.mappingTo = data.mappingTo;
      this.pageData = data;
      this.claimsForm.markAsPristine();
      this.claimsForm.markAsUntouched();
      this.selectedSubRelationship = this.getSelectedLabel(this.relationshipSubTypeList, this.claimsForm.get('relationshipSubType').value);
    });
  }

  onRelationshipSubTypeChange(id: any) {
    if (this.claimsForm.dirty) {
      this.ConfirmDataChange(2, id);
    }
    else {
      this.GetSubTypeData(id);
    }
    this.selectedSubRelationship = this.getSelectedLabel(this.relationshipSubTypeList, id);
  }

  GetSubTypeData(id) {
    this.selectedClaimType = '';
    this.claimTypeCodeList = List<any>();
    this.selectedClaimTypeCode = null;
    this.codeListTypesSubscription = this.codeRelationDataService.GetCodeListTypes(this.claimsForm.value.relationshipType, id).subscribe((data: any) => {
      this.setFormBuilder(data);
      this.claimTypeCodeList = data.claimTypeCodeList;
      this.availableLossComponentsList = data.availableLossComponentsList;
      this.relatedLossComponentsList = data.relatedLossComponentsList;
      this.coverageToRsvTypeShortId = data.coverageToRsvTypeShortId;
      this.coverageToTransTypeShortId = data.coverageToTransTypeShortId;
      this.mappingWith = data.mappingWith;
      this.mappingTo = data.mappingTo;
      this.pageData = data;
      this.claimsForm.markAsPristine();
      this.claimsForm.markAsUntouched();
    });
  }
  onselectedClaimTypeCodeChange(id: any) {
    if (this.claimsForm.dirty) {
      this.ConfirmDataChange(3, id);
    }
    else {
      this.GetClaimTypeData(id);
    }

  };

  GetClaimTypeData(id) {
    if (id > 0) {
      var mapping = this.claimTypeCodeList.filter((typecode) => {
        return typecode.value == id;
      });
      this.selectedClaimType = mapping[0].label;
    }
    else {
      this.selectedClaimType = '';
    }

    this.availableComponentsSubscription = this.codeRelationDataService.GetAvailableComponents(this.claimsForm.value.relationshipType,
      this.claimsForm.value.relationshipSubType,
      id).subscribe((data: any) => {
        this.setFormBuilder(data);
        this.claimTypeCodeList = data.claimTypeCodeList;
        this.selectedClaimTypeCode = data.selectedClaimTypeCode;
        this.availableLossComponentsList = data.availableLossComponentsList;
        this.relatedLossComponentsList = data.relatedLossComponentsList;
        this.coverageToRsvTypeShortId = data.coverageToRsvTypeShortId;
        this.coverageToTransTypeShortId = data.coverageToTransTypeShortId;
        this.pageData = data;
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
      });
  }

  savecoderelationdata() {
    if (this.claimsForm.dirty) {
      if (this.selectedClaimTypeCode > 0) {
        var postData: any = {
          availableLossComponentsList: this.availableLossComponentsList,
          claimTypeCodeList: this.claimTypeCodeList,
          coverageToRsvTypeShortId: this.coverageToRsvTypeShortId,
          coverageToTransTypeShortId: this.coverageToTransTypeShortId,
          errors: [],

          relatedLossComponentsList: this.relatedLossComponentsList,
          relationshipSubType: this.claimsForm.value.relationshipSubType,

          relationshipSubTypeList: this.relationshipSubTypeList,
          relationshipType: this.claimsForm.value.relationshipType,

          relationshipTypeList: this.relationshipTypeList,
          selectedClaimTypeCode: this.claimsForm.value.selectedClaimTypeCode,

        }
        this.codeRelationDataService.SaveCodeRelationships(postData).subscribe((data: any) => {
          if (data != null && data.errors.length > 0) {

          }
          else {
            this.relationshipSubTypeList = data.relationshipSubTypeList;
            this.claimTypeCodeList = data.claimTypeCodeList;
            this.setFormBuilder(data);
            this.mappingWith = data.mappingWith;
            this.mappingTo = data.mappingTo;
            this.availableLossComponentsList = data.availableLossComponentsList;
            this.relatedLossComponentsList = data.relatedLossComponentsList;
            this.coverageToRsvTypeShortId = data.coverageToRsvTypeShortId;
            this.coverageToTransTypeShortId = data.coverageToTransTypeShortId;
            this.pageData = data;
            this.claimsForm.markAsPristine();
            this.claimsForm.markAsUntouched();
            this.messageService.Success(this.successmessage);
          }
        });
      }
      else {
        var msg = this.selectMapping.replace(/#/, this.mappingTo);
        msg = msg.replace('#', this.mappingWith);
        this.messageService.Error(msg, '', 'mat-select-2');
      }
    }
  }

  movetoRelated(itm: any): void {
    if (this.selectedClaimTypeCode > 0) {
      if (this.coverageToRsvTypeShortId == this.claimsForm.value.relationshipType
        || this.coverageToTransTypeShortId == this.claimsForm.value.relationshipType) {

        if (this.relatedLossComponentsList.length > 0) {
          var msg = this.onlyOnemapp.replace(/#/, this.mappingWith);
          msg = msg.replace('#', this.mappingTo);
          this.messageService.Error(msg, '', 'mat-select-2');
        }
        else {
          this.relatedLossComponentsList.push(itm);
          this.availableLossComponentsList = this.availableLossComponentsList.filter(item => item !== itm);
          this.claimsForm.markAsTouched();
          this.claimsForm.markAsDirty();
        }
      }
      else {
        this.relatedLossComponentsList.push(itm);
        this.availableLossComponentsList = this.availableLossComponentsList.filter(item => item !== itm);
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
      }
    }
    else {
      var msg = this.selectMapping.replace(/#/, this.mappingTo);
      msg = msg.replace('#', this.mappingWith);
      this.messageService.Error(msg, '', 'mat-select-2');
    }
  }


  movetoAvalable(itm: any): void {
    if (this.selectedClaimTypeCode > 0) {
      this.availableLossComponentsList.push(itm);
      this.relatedLossComponentsList = this.relatedLossComponentsList.filter(item => item !== itm);
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
    }
    else {
      var msg = this.selectMapping.replace(/#/, this.mappingTo);
      msg = msg.replace('#', this.mappingWith);
      this.messageService.Error(msg, '', 'mat-select-2');
    }
  }

  moveAllToRelated() {
    if (this.selectedClaimTypeCode > 0) {

      if (this.coverageToRsvTypeShortId == this.claimsForm.value.relationshipType
        || this.coverageToTransTypeShortId == this.claimsForm.value.relationshipType) {
        var msg = this.onlyOnemapp.replace(/#/, this.mappingWith);
        msg = msg.replace('#', this.mappingTo);
        this.messageService.Error(msg, '', 'mat-select-2');
      }
      else {

        for (let itm of this.availableLossComponentsList) {
          this.relatedLossComponentsList.push(itm);
        }
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
        this.availableLossComponentsList.length = 0;
      }
    }
    else {
      var msg = this.selectMapping.replace(/#/, this.mappingTo);
      msg = msg.replace('#', this.mappingWith);
      this.messageService.Error(msg, '', 'mat-select-2');
    }
  }

  moveAllToAvailable() {
    if (this.selectedClaimTypeCode > 0) {
      for (let itm of this.relatedLossComponentsList) {
        this.availableLossComponentsList.push(itm);
      }
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
      this.relatedLossComponentsList.length = 0;
    }
    else {
      var msg = this.selectMapping.replace(/#/, this.mappingTo);
      msg = msg.replace('#', this.mappingWith);
      this.messageService.Error(msg, '', 'mat-select-2');
    }
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }
  ngOnDestroy() {
    this.relationshipTypeSubscription.unsubscribe();
    this.codeListTypesSubscription.unsubscribe();
    this.availableComponentsSubscription.unsubscribe();
  }

  ConfirmDataChange(from, ddlValue) {
    const options = {
      title: this.mlResources.hdrconfirm.description,
      message: this.mlResources.confirmtxt.description,
      cancelText: this.mlResources.btncancel.description,
      confirmText: this.mlResources.btnok.description,
    };
    this.confirmationDialogService.confirm(options);
    this.confirmationDialogService.confirmed().subscribe(confirmed => {
      if (confirmed) {
        switch (from) {
          case 1:
            this.claimsForm.markAsPristine();
            this.claimsForm.markAsUntouched();
            this.GetRelationShipData(ddlValue);
            break;
          case 2:
            this.GetSubTypeData(ddlValue);
            break;
          case 3:
            this.GetClaimTypeData(ddlValue);
            break;
        }
      }
      else {
        switch (from) {
          case 1:
            this.claimsForm.get('relationshipType').setValue(this.pageData.relationshipType);
            break;
          case 2:
            this.claimsForm.get('relationshipSubType').setValue(this.pageData.relationshipSubType);
            break;
          case 3:
            this.claimsForm.get('selectedClaimTypeCode').setValue(this.pageData.selectedClaimTypeCode);
            break;
        }
      }
    });
  }

  MoveIntoRelated() {
    var chvalue = this.claimsForm.controls.selectedAvilableCodes.value;
    if (this.selectedClaimTypeCode > 0) {
      if (this.coverageToRsvTypeShortId == this.claimsForm.value.relationshipType
        || this.coverageToTransTypeShortId == this.claimsForm.value.relationshipType) {

        if (this.relatedLossComponentsList.length > 0) {
          var msg = this.onlyOnemapp.replace(/#/, this.mappingWith);
          msg = msg.replace('#', this.mappingTo);
          this.messageService.Error(msg, '', 'mat-select-2');
          this.claimsForm.markAsPristine();
          this.claimsForm.markAsUntouched();
        }
        else {
          for (var i = 0; i <= chvalue.length - 1; i++) {
            var itm = this.availableLossComponentsList.filter((typecode) => {
              return typecode.id == chvalue[i];
            });
            if (itm.length > 0) {
              this.relatedLossComponentsList.push(itm[0]);
              this.availableLossComponentsList = this.availableLossComponentsList.filter(item => item !== itm[0]);
              this.claimsForm.markAsTouched();
              this.claimsForm.markAsDirty();
            }
          }
        }
      }
      else {
        for (var i = 0; i <= chvalue.length - 1; i++) {
          var itm = this.availableLossComponentsList.filter((typecode) => {
            return typecode.id == chvalue[i];
          });
          if (itm.length > 0) {
            this.relatedLossComponentsList.push(itm[0]);
            this.availableLossComponentsList = this.availableLossComponentsList.filter(item => item !== itm[0]);
            this.claimsForm.markAsTouched();
            this.claimsForm.markAsDirty();
          }
        }
      }
    }
    else {
      var msg = this.selectMapping.replace(/#/, this.mappingTo);
      msg = msg.replace('#', this.mappingWith);
      this.messageService.Error(msg, '', 'mat-select-2');
      this.claimsForm.markAsPristine();
      this.claimsForm.markAsUntouched();
    }
    return false;
  }

  MoveIntoAvailable() {
    var chvalue = this.claimsForm.controls.selectedRelatedCodes.value;
    if (this.selectedClaimTypeCode > 0) {
      for (var i = 0; i <= chvalue.length - 1; i++) {
        var itm = this.relatedLossComponentsList.filter((typecode) => {
          return typecode.id == chvalue[i];
        });
        if (itm.length > 0) {
          this.availableLossComponentsList.push(itm[0]);
          this.relatedLossComponentsList = this.relatedLossComponentsList.filter(item => item !== itm[0]);
          this.claimsForm.markAsTouched();
          this.claimsForm.markAsDirty();
        }
      }
    }
    else {
      var msg = this.selectMapping.replace(/#/, this.mappingTo);
      msg = msg.replace('#', this.mappingWith);
      this.messageService.Error(msg, '', 'mat-select-2');
      this.claimsForm.markAsPristine();
      this.claimsForm.markAsUntouched();
    }
    return false;
  }

  private getSelectedLabel(listItems, matchValue) {
    let selectedItem = listItems.filter((items) => {
      return items.value == matchValue
    });
    return (selectedItem as any).length > 0 ? selectedItem[0].label : '';
  }
}