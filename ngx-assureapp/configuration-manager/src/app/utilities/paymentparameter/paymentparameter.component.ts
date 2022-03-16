import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { List } from 'immutable';
import { delay } from 'rxjs/operators';
import { Subscription } from 'rxjs'
import { MatTabGroup, MatTabHeader, MatTab } from '@angular/material/tabs';

//import { GlobalSearchService } from './../../core/services/global-search.service';
import { PaymentParameterService } from './helper.service';
import { MessageService, DxcResizeService, ConfigurationsetupService, DxcConfirmationDialogService, Button } from '@dxc-technology/halstack-angular';

enum Tab {
  check,
  reserves,
  payment,
  funds,
  fundsDormancySetup
}

@Component({
  selector: 'app-paymentparameter',
  templateUrl: './paymentparameter.component.html',
  styleUrls: ['./paymentparameter.component.scss'],
  providers: [PaymentParameterService]
})
export class PaymentparameterComponent implements OnInit {
  @Input() functionToCall: Function;
  @ViewChild('sectionwithcrudgrid', { static: false }) sectionWithCrudGrid: any;
  @ViewChild('tabs', { static: false }) tabs: MatTabGroup;

  public claimsForm: FormGroup;
  resources: any;
  checkList: List<any>;
  paymentList: List<any>;
  fundsList: List<any>;
  fundsDormancySetupList: List<any>;
  reservesList: List<any>;
  tabList = Tab;
  currentSelectionSection: any;
  selectedSectionName = '';
  isFormDataLoaded = false;
  toolbarList: List<Button>;
  hideSection = false;
  size;
  searchTerm = '';
  searchConfig = { separateWordSearch: false };
  isformValid = true;
  resourceSubscription: Subscription;
  getPaymentDataSubscription: Subscription;
  savePaymentDataSubscription: Subscription = new Subscription();
  private currentSubSection: any;
  private options: any;
  allowUpdateFundsDormancy: boolean = false;

  constructor(private fb: FormBuilder, private helper: PaymentParameterService, private messageService: MessageService,
    private resizeSvc: DxcResizeService, private config: ConfigurationsetupService, private confirmationDialogService: DxcConfirmationDialogService
  ) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.size = x;
        if (x > 2) {
          this.hideSection = false;
        } else {
          this.hideSection = true;
        }
      });
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }

  ngOnInit() {
    this.claimsForm = this.helper.createFormBuilder();
    this.resourceSubscription = this.helper.getResource().subscribe((response) => {
      this.resources = response._embedded.pageResources;
    });

    this.getPaymentDataSubscription = this.helper.getSettings().subscribe((response) => {
      if (response._options && response._options.links) {
        this.toolbarList = List();
        let counter = 1;
        response._options.links.forEach(link => {
          link.hidden = link.rel?.toLowerCase() != 'save';
          link.label = this.config.configservice.Resources?.save?.description,
            link.iconName = link.rel?.toLowerCase();
          link.order = counter++;
          this.allowUpdateFundsDormancy = link.rel?.toLowerCase() == 'save';
          this.toolbarList = this.toolbarList.push(link);
        });
      }
      this.bindControlOptions(this.resources);
      this.helper.setFormBuilder(response);

      this.bindControl(response);
      this.setControlCustomProperties();
      this.isFormDataLoaded = true
      this.disableControls();
      this.options = {
        title: this.config.configservice.Resources.confirmation?.description,
        message: this.config.configservice.Resources.crudGridReloadConfirmationMsg?.description,
        cancelText: this.config.configservice.Resources.cancelButtonText?.description,
        confirmText: this.config.configservice.Resources.okayButtonText?.description?.toUpperCase()
      };
    });
  }

  ngAfterViewInit() {
    if (this.tabs) {
      this.tabs._handleClick = this.interceptTabChange.bind(this);
    }
  }

  bindControlOptions = (resource: { [key: string]: string }) => {
    this.checkList = this.helper.getCheckList(resource);
    this.reservesList = this.helper.getReservesList(resource);
    this.paymentList = this.helper.getPaymentList(resource);
    this.fundsList = this.helper.getFundsList(resource);
    this.fundsDormancySetupList = this.helper.getFundsDormancyList(resource);
    this.currentSelectionSection = this.checkList.get(0);
    this.selectedSectionName = this.currentSelectionSection.name;
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }

  bindControl(response) {
    this.helper.printerPaperBinOptions = response.printerPaperBinList;
    this.helper.printerOptions = response.printerList;
    this.helper.timeFrameOptions = response.timeFrameList;
    this.helper.orgLevelOptions = response.orgLevelList;
    this.helper.eftLevelOptions = response.eftCheckDateList;
    this.helper.duplicateCriteriaOptions = response.dupCriteriaList;
    this.helper.scheduleCheckOptions = response.schedulecheckList;
    this.helper.printCheckOptions = response.printCheckList;
    this.helper.orderBankAccountOptions = response.orderBankAccountList;
    this.helper.financialKeyFilterOptions = response.financialKeyFilterList;
    this.helper.orgBillReviewFeeOptions = response.orgBillReviewFeeList;
  }

  tabSelection = (tabInfo) => {
    if (this.size < 2) { this.hideSection = true; }
    switch (tabInfo.index) {
      case this.tabList.check:
        this.currentSelectionSection = this.checkList.get(0);
        break;
      case this.tabList.payment:
        this.currentSelectionSection = this.paymentList.get(0);
        break;
      case this.tabList.funds:
        this.currentSelectionSection = this.fundsList.get(0);
        break;
      case this.tabList.reserves:
        this.currentSelectionSection = this.reservesList.get(0);
        break;
      case this.tabList.fundsDormancySetup:
        this.currentSelectionSection = this.fundsDormancySetupList.get(0);
        break;
    }
    this.selectedSectionName = this.currentSelectionSection.name;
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
    this.searchTerm = '';
    if (this.size <= 2) { this.hideSection = true; }
  }

  submit = (action) => {
    if (this.claimsForm.dirty) {
      if (this.sectionWithCrudGrid && (this.sectionWithCrudGrid.constructor.name.toLowerCase() == "paymentnotificationsectioncomponent" || this.sectionWithCrudGrid.constructor.name.toLowerCase() == "checkoutputsectioncomponent")
        && this.sectionWithCrudGrid && this.sectionWithCrudGrid.crudGridComponent && this.sectionWithCrudGrid.crudGridComponent.claimsForm.dirty) {
        this.confirmationDialogService.confirm(this.options);
        this.confirmationDialogService.confirmed().subscribe(confirmed => {
          if (confirmed) {
            this.postForm();
          }
        });
      } else {
        this.postForm();
      }
    }
  }

  ngOnDestroy() {
    this.resourceSubscription.unsubscribe();
    this.getPaymentDataSubscription.unsubscribe();
    this.savePaymentDataSubscription.unsubscribe();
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

  private postForm() {
    if (this.claimsForm.invalid) {
      Object.keys(this.claimsForm.controls).forEach((key) => {
        if (this.claimsForm.controls[key].status !== 'VALID' && this.claimsForm.controls[key].errors != null) {
          if (this.claimsForm.controls[key].errors.required) {
            this.isformValid = false;
          }
        }
      });

      if (!this.isformValid) {
        this.messageService.Error(this.config.configservice.Resources.mandatoryFieldValidationUX?.description);
        return false;
      }
    }

    const setting = this.claimsForm.getRawValue();
    this.savePaymentDataSubscription = this.helper.save(setting).subscribe((response) => {
      if (response !== undefined && response !== null && response.errors !== undefined && (response.errors === null || response.errors.length === 0)) {
        if (this.sectionWithCrudGrid && this.sectionWithCrudGrid.saveFKGrid)
          this.sectionWithCrudGrid.saveFKGrid();
        else if (this.sectionWithCrudGrid && this.sectionWithCrudGrid.saveScheduleDateGrid)
          this.sectionWithCrudGrid.saveScheduleDateGrid();
        else {
          this.claimsForm.markAsPristine();
          this.claimsForm.markAsUntouched();
          this.messageService.Success(this.resources.saveSuccessMsg.description);
        }
      }
    });
  }

  private setControlCustomProperties(): void {

    // Disable/Enale RollUps
    let rollUpChecks = this.claimsForm.controls["rollUpChecks"];
    let useStopPayRollupChecks = this.claimsForm.controls["useStopPayRollupChecks"];
    if (this.claimsForm.value.printEOBStub) {
      rollUpChecks.setValue(false);
      rollUpChecks.disable();
      useStopPayRollupChecks.setValue(false)
      useStopPayRollupChecks.disable();
      this.claimsForm.get('showcheckmemoofrolledupchecks').disable();
      this.claimsForm.get('showcheckmemoofrolledupchecks').setValue(false);
    } else {
      rollUpChecks.enable();
    }

    // Disable/Enable Diary Manager
    let disableDiaryNotifyForUnapprovedEntity = this.claimsForm.controls["disableDiaryNotifyForUnapprovedEntity"];
    if (this.claimsForm.value.diaryToManager) {
      this.claimsForm.controls["queuePayment"].setValue(false);
      disableDiaryNotifyForUnapprovedEntity.disable();
    }
    else
      disableDiaryNotifyForUnapprovedEntity.enable();

    // Disable/Enable Duplicate Payment
    this.claimsForm.value.dupPayCheck ? this.claimsForm.controls["dupCriteria"].enable() : this.claimsForm.controls["dupCriteria"].disable();

    // Disable/Enable Chkmemoofrolledupchecks
    let showcheckmemoofrolledupchecks = this.claimsForm.controls["showcheckmemoofrolledupchecks"];
    if (this.claimsForm.value.rollUpChecks) {
      showcheckmemoofrolledupchecks.enable();
      this.claimsForm.controls["useStopPayRollupChecks"].enable();
    } else {
      showcheckmemoofrolledupchecks.disable();
      showcheckmemoofrolledupchecks.setValue(false);
      this.claimsForm.controls["useStopPayRollupChecks"].setValue(false);
      this.claimsForm.controls["useStopPayRollupChecks"].disable();
    }

    // Disable/Enable Sources
    let printerName = this.claimsForm.controls["printerId"];
    let paperBinForChecks = this.claimsForm.controls["paperBinForChecks"];
    let paperBinForEobs = this.claimsForm.controls["paperBinForEobs"];
    if (this.claimsForm.value.directToPrinter) {
      printerName.enable();
      paperBinForChecks.enable();
      paperBinForEobs.enable();
    }
    else {
      printerName.disable();
      paperBinForChecks.disable();
      paperBinForEobs.disable();
    }

    // Disbale/Enable PaySupChain
    let accessGrpApprove = this.claimsForm.controls["accessGrpApprove"];
    if (this.claimsForm.value.supervisoryApproval) {
      accessGrpApprove.enable()
    } else {
      accessGrpApprove.disable();
      accessGrpApprove.setValue(false);
    }

    // Disbale/Enable suppervisory approval group
    let accessGroupApproveReserve = this.claimsForm.controls["accessGroupApproveReserve"];
    if (this.claimsForm.value.useSupAppReserves) {
      accessGroupApproveReserve.enable()
    } else {
      accessGroupApproveReserve.disable();
      accessGroupApproveReserve.setValue(false);
    }

    // Disbale/Enable Queue Payment
    if (this.claimsForm.value.queuePayment) {
      this.claimsForm.controls["disableDiaryNotifyForSuperVsr"].setValue(false);
      this.claimsForm.controls["supervisoryApproval"].setValue(true);
      this.claimsForm.controls["daysForApproval"].enable();
      this.claimsForm.controls["daysForApproval"].setValue(1);
    }

    // Disable/Enable Master Bank Account
    if (this.claimsForm.value.subBankAcc) {
      this.claimsForm.controls['assignSubAcc'].enable();
      this.claimsForm.controls["accDepositBal"].enable();
      this.claimsForm.controls["useMasterBankAcc"].disable();
      this.claimsForm.controls["accMasterDepositBal"].disable();
      this.claimsForm.controls["useMasterBankAcc"].setValue(false);
      this.claimsForm.controls["accMasterDepositBal"].setValue(false);
    }
    else {
      this.claimsForm.controls["assignSubAcc"].disable();
      this.claimsForm.controls["assignSubAcc"].setValue(false);
      this.claimsForm.controls["useMasterBankAcc"].enable();
      this.claimsForm.controls["accDepositBal"].disable();
      this.claimsForm.controls["accDepositBal"].setValue(false);
      this.claimsForm.controls["accMasterDepositBal"].enable();
    }

    // Disable/Enable Trans codes
    if (this.claimsForm.value.specTranTypeCodes) {
      this.claimsForm.controls['transactionTypeCodesList'].enable();
    }
    else {
      this.claimsForm.controls["transactionTypeCodesList"].disable();
    }
  }

  private disableControls = (): void => {
    this.claimsForm.value.disabledControls.forEach((element) => {
      this.claimsForm.get(element.Item).disable()
    });
  }
}
