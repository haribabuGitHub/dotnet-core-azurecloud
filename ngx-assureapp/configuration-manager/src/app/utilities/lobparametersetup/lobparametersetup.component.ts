import { MessageService, DxcResizeService, ConfigurationsetupService, DxcConfirmationDialogService, Button } from '@dxc-technology/halstack-angular';
import { MatTabGroup, MatTabHeader, MatTab } from '@angular/material/tabs';
import { Component, OnInit, ViewChild, ElementRef } from '@angular/core';
import { List } from 'immutable';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { delay } from 'rxjs/operators';
import { LobparametersetupService } from './helper.service';
import { Subscription } from 'rxjs';


@Component({
  selector: 'app-lobparametersetup',
  templateUrl: './lobparametersetup.component.html',
  styleUrls: ['./lobparametersetup.component.scss'],
  providers: [LobparametersetupService]
})
export class LobparametersetupComponent implements OnInit {
  @ViewChild('sectionwithcrudgrid', {static: false}) sectionWithCrudGrid: any;
  @ViewChild('tabs', {static: false}) tabs: MatTabGroup;

  resources: any;
  isDivVisible = false;
  toolbarList: List<Button>;
  isformValid = true;
  isFormDataLoaded = false;
  getsettingsSubscription: Subscription;
  saveSettingSubscription: Subscription;
  getResourcesSubscription: Subscription;

  reserveOptionsList: List<any>;
  claimOptionsList: List<any>;
  autoCloseOptionsList: List<any>;
  policyOptionsList: List<any>;
  deductiblesOptionsList: List<any>;
  thirdPartyModuleList:List<any>;

  tabList;
  lobCode = "gc";
  lobCodeValue = 241;
  currentSelectionTab = '';
  currentSelectionSection;
  selectedSectionName = '';
  visible = false;
  size;
  hideSection = false;
  searchTerm = '';
  searchConfig = { separateWordSearch: false };
  private currentSubSection:any;
  private options:any;
  private previousSubSelection:any;
  @ViewChild(MatTabGroup, { static: false }) tabGroup: MatTabGroup;

  // public claimsForm: FormGroup;
  public claimsForm: FormGroup;

  constructor(private fb: FormBuilder, private helper: LobparametersetupService,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private routes: ActivatedRoute,
    private resizeSvc: DxcResizeService,
    private confirmationDialogService: DxcConfirmationDialogService
    // private globalSearchService: GlobalSearchService
  ) {
    this.lobCode = this.routes.snapshot.routeConfig.path;
    this.initTab();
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

  initTab = () => {
    let lob = this.lobCode;
    enum Tab {
      reserveOptions = lob == "lc"? -1 : 0,
      claimOptions = lob == "lc"? 0 : 1,
      autoCloseOptions = lob == "lc"? 1 : 2,
      policyOptions = lob == "lc"? 2 : 3,
      deductiblesOptions = lob == "lc" || lob == "pc" || lob == "hc" || lob == "va"? -2 : 4,
      thirdPartyModuleList = lob == "lc" ? 3 : (lob == "pc" || lob == "hc" || lob == "va") ? 4 : 5
    }
    this.tabList = Tab;
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }

  ngAfterViewInit(){
    if(this.tabs){
      this.tabs._handleClick = this.interceptTabChange.bind(this);
    }
  }

  ngOnInit() {
    this.toolbarList = List<Button>([{ rel: 'SAVE', title: 'Save', iconName: 'save', order: 1 }]);
    this.claimsForm = this.helper.createFormBuilder();
   this.getResourcesSubscription = this.helper.getResource().subscribe((response) => {
      this.resources = response._embedded.pageResources;
    });

    this.lobCodeValue = this.helper.getLobCodeValue(this.lobCode);

    this.getsettingsSubscription = this.helper.getSettings(this.lobCode).subscribe((response) => {
      this.bindControlOptions(this.resources);
      this.helper.setFormBuilder(response);
      if (response._options && response._options.links) {
        this.toolbarList = List();
        let counter = 1;
        if (response._options.links.filter(link => { return (link.rel && link.rel.toLowerCase() == 'save') }).length > 0) {
          this.helper.allowEdit = true;
        }
        response._options.links.forEach(link => {
          link.hidden = link.rel?.toLowerCase() != 'save'; 
          link.label = this.config.configservice.Resources?.save?.description,
          link.iconName = link.rel?.toLowerCase();
          link.title = 'save';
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
    });
    this.visible = true;
  }

  searchClick = (value) => {
    this.searchTerm = value;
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
      this.saveSettingSubscription = this.helper.saveSettings(this.lobCode, setting).subscribe((response) => {
        if (response !== undefined && response !== null &&
          response.errors !== undefined && (response.errors === null ||
            response.errors.length === 0)) {
              if(this.sectionWithCrudGrid && this.sectionWithCrudGrid.saveDeductibleGrid)
              this.sectionWithCrudGrid.saveDeductibleGrid();
            else{
              this.claimsForm.markAsPristine();
              this.claimsForm.markAsUntouched();
              this.messageService.Success(this.resources.lblMsgSavedSuccessfully.description);
            }
        }
      });
    }

  }


  bindControl(response) {
    this.helper.claimClosedOptions = response.closeReserveOptionsList;
    this.helper.duplicateClaimCriteriaList = response.duplicateClaimCriteriaList;
    this.helper.claimOrEventYearList = response.claimOrEventYearList;
    this.helper.orgLevelList = response.orgLevelList;
    this.helper.printerList = response.printerList;
    this.helper.paperBinList = response.paperBinList;
    this.helper.policyDuplicateCriteriaList = response.policyDuplicateCriteriaList;
    this.helper.autoAdjustReserveOptionsList = response.autoAdjustReserveOptionsList;
    this.helper.claimDurationList = response.claimDurationList;
    this.helper.orgForClaimCaptionLevelList = response.orgForClaimCaptionLevelList;
    this.helper.lstClaimType = response.lstClaimType;
  }

  selectedSection = (item) => {
    if(!(this.sectionWithCrudGrid && this.sectionWithCrudGrid.crudGridComponent && this.sectionWithCrudGrid.crudGridComponent.claimsForm.dirty)){
      this.selectedSectionName = item.name;
      this.currentSubSection = Object.assign({}, item);
    }else{
      this.confirmationDialogService.confirm(this.options);
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.selectedSectionName = item.name;
          this.currentSubSection = Object.assign({}, item);
        }else{
          this.currentSelectionSection = Object.assign({}, this.currentSubSection ? this.currentSubSection : this.currentSelectionSection);
        }
      });
    }
    if (this.size < 2) { this.hideSection = true; }
  }

  tabSelection = (currentTab) => {
    if (this.size < 2) { this.hideSection = true; }
      switch (currentTab.index) {
        case this.tabList.reserveOptions:
          this.currentSelectionSection = this.reserveOptionsList.get(0);
          break;
        case this.tabList.claimOptions:
          this.currentSelectionSection = this.claimOptionsList.get(0);
          break;
        case this.tabList.autoCloseOptions:
          this.currentSelectionSection = this.autoCloseOptionsList.get(0);
          break;
        case this.tabList.policyOptions:
          this.currentSelectionSection = this.policyOptionsList.get(0);
          break;
        case this.tabList.deductiblesOptions:
          this.currentSelectionSection = this.deductiblesOptionsList.get(0);
          break;
        case this.tabList.thirdPartyModuleList:
          this.currentSelectionSection = this.thirdPartyModuleList.get(0);
        default:
          break;
      }
    this.selectedSectionName = this.currentSelectionSection.name;
  }

  bindControlOptions = (resource: { [key: string]: string }) => {
    this.reserveOptionsList = this.helper.getReserveOptionsList(resource);
    this.claimOptionsList = this.helper.getClaimOptionsList(resource);
    this.autoCloseOptionsList = this.helper.getautoCloseOptionsList(resource);
    this.policyOptionsList = this.helper.getpolicyOptionsList(resource);
    this.deductiblesOptionsList = this.helper.getDeductiblesList(resource);
    this.thirdPartyModuleList = this.helper.getThirdPartyModuleList(resource);
    this.currentSelectionSection = this.reserveOptionsList.get(0);
    if(this.lobCode == "lc")
    {
      this.currentSelectionSection = this.claimOptionsList.get(0);
    }
    this.selectedSectionName = this.currentSelectionSection.name;
  }

  ngOnDestroy() {
    this.getsettingsSubscription.unsubscribe();
    this.getResourcesSubscription.unsubscribe();
    if(this.saveSettingSubscription != null)
    {
    this.saveSettingSubscription.unsubscribe();
    }
  }

  private interceptTabChange(tab: MatTab, tabHeader: MatTabHeader, idx: number) {
    if(this.sectionWithCrudGrid && this.sectionWithCrudGrid.crudGridComponent && this.sectionWithCrudGrid.crudGridComponent.claimsForm.dirty){
      this.confirmationDialogService.confirm(this.options);
      let tabArguments = arguments;
      this.confirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          return MatTabGroup.prototype._handleClick.apply(this.tabs, tabArguments);
        }
      });
    }else{
      MatTabGroup.prototype._handleClick.apply(this.tabs, arguments);
    }
  }
}
