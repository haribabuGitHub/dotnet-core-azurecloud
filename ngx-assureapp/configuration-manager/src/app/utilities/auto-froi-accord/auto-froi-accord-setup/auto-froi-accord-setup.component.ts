import { Component, OnInit, ViewChild, ElementRef, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup, Validators, FormControl } from "@angular/forms";
import { Button, ConfigurationsetupService, DxcConfirmationDialogService, MessageService } from '@dxc-technology/halstack-angular';
import { MatTabGroup, MatTabHeader, MatTab } from '@angular/material/tabs';
import { AutoFroiAccordDataService } from '../helper.service';
import { pipe, Subscription } from 'rxjs';
import { take } from 'rxjs/operators';
import { List } from 'immutable';
import { emailValidator } from '../../../shared/validator/email-validator';

@Component({
  selector: 'app-auto-froi-accord-setup',
  templateUrl: './auto-froi-accord-setup.component.html',
  styleUrls: ['./auto-froi-accord-setup.component.scss'],
  providers: [AutoFroiAccordDataService]

})
export class AutoFroiAccordSetupComponent implements OnInit, OnDestroy {
  public claimsForm: FormGroup;
  toolbarList: List<Button>;
  mlResources: any;
  pageData: any;
  dataSubscription: Subscription;
  saveSubscription: Subscription;
  resourceSubscription: Subscription;
  lblheader: string = '';
  lblExcludedAdjusters: string = '';
  lblIncludedAdjusters: string = '';
  lblSenderEmail: string = '';
  lblAccordEmail: string = '';
  lblFroiEmail: string = '';
  ttmoveall: string = '';
  private options: any;
  searchTerm = '';
  availableLossComponentsList: any[] = [];
  relatedLossComponentsList: any[] = [];
  headicon: string = 'compare_arrows';
  @ViewChild('activationdialog', { read: ElementRef, static: false }) field: ElementRef;
  @ViewChild(MatTabGroup, { static: false }) tabGroup: MatTabGroup;
  @ViewChild('sectionwithcrudgrid', { static: false }) sectionWithCrudGrid: any;
  @ViewChild('tabs', { static: false }) tabs: MatTabGroup;

  constructor(public fb: FormBuilder, private autoFroiAccordDataService: AutoFroiAccordDataService, private config: ConfigurationsetupService,
    private messageService: MessageService, private confirmationDialogService: DxcConfirmationDialogService,
  ) {
  }
  ngOnDestroy(): void {
    this.saveSubscription?.unsubscribe();
    this.resourceSubscription?.unsubscribe();
    this.dataSubscription?.unsubscribe();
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

    this.resourceSubscription = this.autoFroiAccordDataService.getResource().pipe(take(1)).subscribe((data: any) => {
      this.lblheader = data._embedded.pageResources.lblheader.description;
      this.lblExcludedAdjusters = data._embedded.pageResources.lblExcludedAdjusters.description;
      this.lblIncludedAdjusters = data._embedded.pageResources.lblIncludedAdjusters.description;
      this.lblSenderEmail = data._embedded.pageResources.lblSenderEmail.description;
      this.lblAccordEmail = data._embedded.pageResources.lblAccordEmail.description;
      this.lblFroiEmail = data._embedded.pageResources.lblFroiEmail.description;
      this.ttmoveall = data._embedded.pageResources.ttmoveall.description;
      this.mlResources = data._embedded.pageResources;
    });

    return this.autoFroiAccordDataService.AutoFroiAccordSetup().subscribe((response: any) => {
      if (response._options && response._options.links) {
        this.toolbarList = List();
        let counter = 1;
        response._options.links.forEach(link => {
          link.hidden = link.rel?.toLowerCase() != 'save';
          link.label = this.config.configservice.Resources?.save?.description,
          link.iconName = link.rel?.toLowerCase();
          link.order = counter++;
          this.toolbarList = this.toolbarList.push(link);
        });
      };
      this.availableLossComponentsList = response.excAdjustersList;
      this.relatedLossComponentsList = response.incAdjustersList;
      this.setFormBuilder(response);
    })
  };

  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      chkEmailFroi: [false],
      chkEmailAcord: [false],
      emailFrom: ['', { validators: emailValidator(this.messageService, this.config.configservice.Resources), 'updateOn': 'blur' }],
      selectedAvilableCodes: [],
      selectedRelatedCodes: [],
    });
  }

  setFormBuilder(value) {
    this.claimsForm.get('chkEmailFroi').setValue(value.chkEmailFroi == 'False' ? false : true);
    this.claimsForm.get('chkEmailAcord').setValue(value.chkEmailAcord == 'False' ? false : true);
    this.claimsForm.get('emailFrom').setValue(value.emailFrom == false ? '' : value.emailFrom);
  }


  savefroidata() {
    if (this.claimsForm.dirty) {
      var postData: any = {
        errors: [],
        excAdjustersList: this.availableLossComponentsList,
        incAdjustersList: this.relatedLossComponentsList,
        chkEmailAcord: this.claimsForm.value.chkEmailAcord == true ? 'True' : 'False',
        chkEmailFroi: this.claimsForm.value.chkEmailFroi == true ? 'True' : 'False',
        emailFrom: this.claimsForm.value.emailFrom,
      }
      this.saveSubscription = this.autoFroiAccordDataService.SaveAutoFroiAccordSetup(postData).pipe(take(1)).subscribe((data: any) => {
        if (data != null && data.errors.length > 0) {

        }
        else {
          this.setFormBuilder(data);
          this.claimsForm.markAsPristine();
          this.claimsForm.markAsUntouched();
          this.messageService.Success(this.mlResources.SavedSuccessMessage.description);
        }
      });
    }
  }


  movetoRelated(itm: any): void {
    this.relatedLossComponentsList.push(itm);
    this.availableLossComponentsList = this.availableLossComponentsList.filter(item => item !== itm);
    this.claimsForm.markAsTouched();
    this.claimsForm.markAsDirty();
  }


  movetoAvalable(itm: any): void {
    this.availableLossComponentsList.push(itm);
    this.relatedLossComponentsList = this.relatedLossComponentsList.filter(item => item !== itm);
    this.claimsForm.markAsTouched();
    this.claimsForm.markAsDirty();
  }

  moveAllToRelated() {
    var chvalue = this.claimsForm.controls.selectedAvilableCodes.value;
    if(chvalue != null && chvalue.length > 0){
       this.MoveIntoRelated();
    }
    else{
      for (let itm of this.availableLossComponentsList) {
        this.relatedLossComponentsList.push(itm);
      }
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
      this.availableLossComponentsList.length = 0;
    }
  }

  moveAllToAvailable() {
    var chvalue = this.claimsForm.controls.selectedRelatedCodes.value;
    if(chvalue != null && chvalue.length > 0){
      this.MoveIntoAvailable();
    }
    else{
      for (let itm of this.relatedLossComponentsList) {
        this.availableLossComponentsList.push(itm);
      }
      this.claimsForm.markAsTouched();
      this.claimsForm.markAsDirty();
      this.relatedLossComponentsList.length = 0;
    }
  }

  MoveIntoRelated() {
    var chvalue = this.claimsForm.controls.selectedAvilableCodes.value;
    for (var i = 0; i <= chvalue.length - 1; i++) {
      var itm = this.availableLossComponentsList.filter((typecode) => {
        return typecode.value == chvalue[i];
      });
      if (itm.length > 0) {
        this.relatedLossComponentsList.push(itm[0]);
        this.availableLossComponentsList = this.availableLossComponentsList.filter(item => item !== itm[0]);
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
      }
      if(itm != null)
			{
		    this.claimsForm.value.selectedAvilableCodes = this.claimsForm.value.selectedAvilableCodes.filter(elements => elements !== itm[0].value);
			  this.claimsForm.controls.selectedAvilableCodes.setValue(this.claimsForm.controls.selectedAvilableCodes.value.filter(elemnObj => elemnObj !== itm[0].value));
			}
    }
    return false;
  }

  MoveIntoAvailable() {
    var chvalue = this.claimsForm.controls.selectedRelatedCodes.value;
    for (var i = 0; i <= chvalue.length - 1; i++) {
      var itm = this.relatedLossComponentsList.filter((typecode) => {
        return typecode.value == chvalue[i];
      });
      if (itm.length > 0) {
        this.availableLossComponentsList.push(itm[0]);
        this.relatedLossComponentsList = this.relatedLossComponentsList.filter(item => item !== itm[0]);
        this.claimsForm.markAsTouched();
        this.claimsForm.markAsDirty();
      }
      if(itm != null)
			{
		    this.claimsForm.value.selectedRelatedCodes = this.claimsForm.value.selectedRelatedCodes.filter(elements => elements !== itm[0].value);
			  this.claimsForm.controls.selectedRelatedCodes.setValue(this.claimsForm.controls.selectedRelatedCodes.value.filter(elemnObj => elemnObj !== itm[0].value));
			}
    }

    return false;
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }
}
