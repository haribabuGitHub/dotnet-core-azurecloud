import { MatTabGroup, MatTabHeader, MatTab } from '@angular/material/tabs';
import { MessageService } from './../../message.service';
import { DxcResizeService, DxcConfirmationDialogService, ConfigurationsetupService, Button, DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { Component, OnInit, ViewChild, ElementRef, OnDestroy } from '@angular/core';
import { List, OrderedMap } from 'immutable';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { GeneralsystemparameterService } from './helper.service';
import { delay } from 'rxjs/operators';
import { Subscription } from 'rxjs';


enum Tab {
  system,
  employee,
  diarytext,
  claimmodule,
  thirdpartymodule
}

@Component({
  selector: 'app-generalsystemparameter',
  templateUrl: './generalsystemparameter.component.html',
  styleUrls: ['./generalsystemparameter.component.scss'],
  providers: [GeneralsystemparameterService]
})
export class GeneralsystemparameterComponent implements OnInit, OnDestroy {
  resources: any;
  isDivVisible = false;
  toolbarList: List<Button>;
  isformValid = true;
  isFormDataLoaded = false;
  systemSectionList: List<any>;
  employeeSectionList: List<any>;
  diaryTextSectionList: List<any>;
  assureClaimModuleSectionList: List<any>;
  thirdPartySectionList: List<any>;
  xybionBankOptions: List<any>;

  tabList = Tab;
  currentSelectionTab = '';
  currentSelectionSection;
  selectedSectionName = '';
  visible = false;
  size;
  hideSection = false;
  searchTerm = '';
  searchConfig = { separateWordSearch: false, exclude: ['mat-icon'] };
  private currentSubSection: any;
  private options: any;
  rateOrgLevel: any;
  bankOptions: any;
  useAllTransType:any;
  resourceSubscription: Subscription;

  @ViewChild('activationdialog', { read: ElementRef, static: false }) field: ElementRef;
  @ViewChild(MatTabGroup, { static: false }) tabGroup: MatTabGroup;
  @ViewChild('sectionwithcrudgrid', { static: false }) sectionWithCrudGrid: any;
  @ViewChild('tabs', { static: false }) tabs: MatTabGroup;
  @ViewChild('lbl_useTnE', { static: true }) useTnE: DxcLabelComponent;
  public claimsForm: FormGroup;


  constructor(private fb: FormBuilder, private helper: GeneralsystemparameterService,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private confirmationDialogService: DxcConfirmationDialogService,
    // private routeNavigationService: RouteNavigationService,
    private resizeSvc: DxcResizeService,
    // private globalSearchService: GlobalSearchService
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

  ngAfterViewInit() {
    if (this.tabs) {
      this.tabs._handleClick = this.interceptTabChange.bind(this);
    }
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }
  submit = (action) => {
    if (this.claimsForm.dirty) {

      if (this.claimsForm.invalid) {
        const controlKeys = Object.keys(this.claimsForm.controls);
        // // Object.keys(this.claimsForm.controls).forEach((key) => {

        // // });

        for (let i = 0; i < controlKeys.length; i++) {
          if (this.claimsForm.controls[controlKeys[i]].status !== 'VALID'
            && this.claimsForm.controls[controlKeys[i]].errors != null) {
            if (this.claimsForm.controls[controlKeys[i]].errors.required) {
              this.isformValid = false;
              this.messageService.Error(this.config.configservice.Resources.mandatoryFieldValidationUX?.description, '', controlKeys[i]);
              const currentTabSelection = this.helper.tabSectionFocus(controlKeys[i], this.tabGroup, this.resources);
              setTimeout(() => {
                this.currentSelectionSection = currentTabSelection;
                this.selectedSectionName = currentTabSelection.name;
              }, 100);
              return false;
              break;
            }
          }
        }
      }

      const isValidFormObj: any = this.helper.validateform(this.claimsForm, this.resources, this.tabGroup);
      if (!isValidFormObj.isValidForm) {
        setTimeout(() => {
          this.currentSelectionSection = isValidFormObj.currentSelection;
          this.selectedSectionName = isValidFormObj.currentSelection.name;
        }, 100);
        return false;
      }

      const setting = this.claimsForm.getRawValue();
      this.helper.save(setting, action).subscribe((response) => {
        if (response !== undefined && response !== null &&
          response.errors !== undefined && (response.errors === null ||
            response.errors.length === 0)) {
          if (this.sectionWithCrudGrid && this.sectionWithCrudGrid.saveTPAGrid)
            this.sectionWithCrudGrid.saveTPAGrid();
          else {
            this.claimsForm.markAsPristine();
            this.claimsForm.markAsUntouched();
            this.messageService.Success(this.resources.saveSuccessMsg.description);
          }
        }
      });

    }

  }

  ngOnInit() {
    this.toolbarList = List([{ rel: 'SAVE', title: 'Save', iconName: 'save', order: 1 }]);
    this.claimsForm = this.helper.createFormBuilder();
    this.helper.getResource().subscribe((response) => {
      this.resources = response._embedded.pageResources;
      this.bindControlOptions(this.resources);
    });
    this.helper.getSettings().subscribe((response) => {
      this.helper.setFormBuilder(response);
      if (response._options && response._options.links) {
        this.toolbarList = List();
        let counter = 1;
        if (response._options.links.filter(link => { return (link.rel && link.rel.toLowerCase() == 'save') }).length > 0) {
          this.helper.allowEdit = true;
        }
        response._options.links.forEach(link => {
          link.hidden = link.rel?.toLowerCase() != 'save';
          link.label = this.config.configservice.Resources?.save?.description;
          link.iconName = link.rel?.toLowerCase();
          link.order = counter++;
          this.toolbarList = this.toolbarList.push(link);
        });
      }
      this.bindControl(response);
      this.isFormDataLoaded = true;
      this.options = {
        title: this.config.configservice.Resources.confirmation?.description,
        message: this.config.configservice.Resources.crudGridReloadConfirmationMsg?.description,
        cancelText: this.config.configservice.Resources.cancelButtonText?.description,
        confirmText: this.config.configservice.Resources.okayButtonText?.description?.toUpperCase()
      };
    })

    this.visible = true;
   this.resourceSubscription = this.claimsForm.get('useTnE').valueChanges.subscribe((val) => {
      if (val) {
        this.claimsForm.get('rateOrgLvl').enable();
        this.claimsForm.get('bankAccount').enable();
        this.claimsForm.get('useAllTransTypes').enable();
      } else {
        this.claimsForm.get('rateOrgLvl').disable();
        this.claimsForm.get('bankAccount').disable();
        this.claimsForm.get('useAllTransTypes').disable();
      }
    });
  }
  
  setFormBuilder(value) {
    this.claimsForm.get('useTnE').setValue(value.useTnE);
    this.claimsForm.get('rateOrgLvl').setValue(value.rateOrgLevel);
    this.claimsForm.get('bankAccount').setValue(value.bankOptions);    
    this.claimsForm.get('useAllTransTypes').setValue(value.useAllTransType);
  }

  bindControl(response) {
    this.helper.AutoPopulateClaimDateRptOption = response.autoPopulateClaimDateRptList;
    this.helper.orghLevelOptions = response.orgLevelList;
    this.helper.licenceOptions = response.incidentCollectionList;
    this.helper.assignAdjusterOption = response.autoAssignAdjusterList;
    this.helper.claimLobListOption = response.claimLobList;
    this.helper.fasSystemOption = response.fasSystemList;
    this.helper.bankAccountOption = response.bankAccountList;
    this.helper.fasFileLocationOption = response.fasFileLocationList;
    this.helper.jurisInPolicyTrackingOption = response.jurisInPolicyTrackingList;
    this.helper.policySearchOptions = response.searchExternalPolicyList;
    this.helper.taskEmailNotificationOption = response.taskManagerEmailList;
    this.helper.notesOptions = response.ehnNotesSortOrderList;
    this.helper.finHistoryEvalListOption = response.finHistoryEvalList;
    this.helper.EnhancedNotesThresholdOption = response.enhancedNotesThresholdList;
    this.helper.docAttachNotificationOptionList = response.docAttachNotificationOptionList;
    this.helper.notifyAdjusterOptionList = response.notifyAdjusterOptionList;
    this.helper.importToolFileLocationOption = response.importToolFileLocationList;
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }
  
  ngOnDestroy(): void {
    if(this.resourceSubscription)this.resourceSubscription.unsubscribe();
  }

  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      useTnE: [false],
      rateOrgLevel: '',
      bankOptions: '',
      useAllTransType: ''
    })
  }

  selectedSection = (item) => {
    if (!(this.sectionWithCrudGrid && this.sectionWithCrudGrid.crudGridComponent && this.sectionWithCrudGrid.crudGridComponent.claimsForm.dirty)) {
      this.selectedSectionName = item.name;
      this.currentSubSection = Object.assign({}, item);
    } else {
      this.confirmationDialogService.confirm(this.options);
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.selectedSectionName = item.name;
          this.currentSubSection = Object.assign({}, item);
        } else {
          this.currentSelectionSection = Object.assign({}, this.currentSubSection ? this.currentSubSection : this.currentSelectionSection);
        }
      });
    }
    if (this.size < 2) { this.hideSection = true; }
    // const value = this.searchTerm;
    // this.searchTerm = '';
    // setTimeout(() => {
    //   this.searchTerm = value;
    // }, 0);
  }

  onChange = () => {

  }

  tabSelection = (currentTab) => {
    if (this.size < 2) { this.hideSection = true; }
    switch (currentTab.index) {
      case this.tabList.system:
        this.currentSelectionSection = this.systemSectionList.get(0);
        break;
      case this.tabList.employee:
        this.currentSelectionSection = this.employeeSectionList.get(0);
        break;
      case this.tabList.diarytext:
        this.currentSelectionSection = this.diaryTextSectionList.get(0);
        break;
      case this.tabList.claimmodule:
        this.currentSelectionSection = this.assureClaimModuleSectionList.get(0);
        break;
      case this.tabList.thirdpartymodule:
        this.currentSelectionSection = this.thirdPartySectionList.get(0);
        break;
      default:
        break;
    }
    this.selectedSectionName = this.currentSelectionSection.name;
    // const value = this.searchTerm;
    // this.searchTerm = '';
    // setTimeout(() => {
    //   this.searchTerm = value;
    // }, 0);
  }

  bindControlOptions = (resource: any) => {
    this.systemSectionList = this.helper.getsystemSectionList(resource);
    this.employeeSectionList = this.helper.getemployeeSectionList(resource);
    this.diaryTextSectionList = this.helper.getdDiaryTextSectionList(resource);
    this.assureClaimModuleSectionList = this.helper.getclaimModuleSectionList(resource);
    this.thirdPartySectionList = this.helper.getThidPartySectionList(resource);
    this.currentSelectionSection = this.systemSectionList.get(0);
    this.selectedSectionName = this.currentSelectionSection.name;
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
}
