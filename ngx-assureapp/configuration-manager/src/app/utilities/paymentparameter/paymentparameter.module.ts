import { PaymentParameterRoutes } from './paymentparameter.routing';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgxMarkjsModule } from 'ngx-markjs';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatTabsModule } from '@angular/material/tabs';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { PaymentparameterComponent } from './paymentparameter.component';
import {
  DxcActivationCodeModule, DxcPageErrorsModule,
  DxcButtonModule, DxcCheckboxModule, DxcCrudTableModule,
  DxcDateModule, DxcDialogModule, DxcSelectModule,
  DxcLabelModule, DxcListModule, DxcListSearchModule, DxcLookupModule,
  DxcModalFormModule, DxcNumberModule, DxcResourceModule, DxcSearchModule,
  DxcTextEditorModule, DxcInputTextModule,
  DxcTimeModule, DxcToolbarModule, DxcSubHeadingModule
} from '@dxc-technology/halstack-angular';

import { CheckSetupSectionComponent } from '../paymentparameter/check-setup-section/check-setup-section.component';
import { PrinterSectionComponent } from '../paymentparameter/printer-section/printer-section.component';
import { CheckOutputSectionComponent } from '../paymentparameter/check-output-section/check-output-section.component';
import { SupApprovalSectionComponent } from '../paymentparameter/sup-approval-section/sup-approval-section.component';
import { PaymentNotificationSectionComponent } from '../paymentparameter/payment-notification-section/payment-notification-section.component';
import { ScheduleDateSectionComponent } from '../paymentparameter/schedule-date-section/schedule-date-section.component';
import { OrderBankAcoountSectionComponent } from '../paymentparameter/order-bank-account-section/order-bank-account-section.component';
import { FinancialKeySectionComponent } from '../paymentparameter/financial-key-section/financial-key-section.component'
import { RollUpSectionComponent } from '../paymentparameter/roll-up-section/roll-up-section.component';
import { EobSectionComponent } from '../paymentparameter/eob-section/eob-section.component';
import { PrintCheckSectionComponent } from '../paymentparameter/print-check-section/print-check-section.component';
import { OrphanReserveSectionComponent } from '../paymentparameter/orphan-reserve-section/orphan-reserve-section.component';
import { SummarySectionComponent } from '../paymentparameter/summary-section/summary-section.component';
import { SupapprovalNotificationSectionComponent } from '../paymentparameter/supapproval-notification-section/supapproval-notification-section.component';
import { BankAccountSectionComponent } from '../paymentparameter/bank-account-section/bank-account-section.component';
import { BillReviewSectionComponent } from '../paymentparameter/bill-review-section/bill-review-section.component';
import { DuplicateCheckSectionComponent } from '../paymentparameter/duplicate-check-section/duplicate-check-section.component';
import { LssSectionComponent } from '../paymentparameter/lss-section/lss-section.component';
import { PayeeSectionComponent } from '../paymentparameter/payee-section/payee-section.component';
import { ReadytoPrintSectionComponent } from '../paymentparameter/readyto-print-section/readyto-print-section.component';
import { PaymentSupApprovalSectionComponent } from '../paymentparameter/payment-sup-approval-section/payment-sup-approval-section.component';
import { PaymentSupapprovalNotificationSectionComponent } from '../paymentparameter/payment-supapproval-notification-section/payment-supapproval-notification-section.component';
import { PrefixsuffixSectionComponent } from '../paymentparameter/prefixsuffix-section/prefixsuffix-section.component';
import { SplitPaymentSectionComponent } from '../paymentparameter/split-payment-section/split-payment-section.component';
import { VoidSectionComponent } from '../paymentparameter/void-section/void-section.component';
import { DistributionTypeSectionComponent } from '../paymentparameter/distribution-type-section/distribution-type-section.component';
import { WorkLossSectionComponent } from '../paymentparameter/work-loss-section/work-loss-section.component';
import { TransTypeSectionComponent } from '../paymentparameter/trans-type-section/trans-type-section.component';
import { OptionsPaymentSectionComponent } from '../paymentparameter/options-payment-section/options-payment-section.component';
import { OptionsReserveSectionComponent } from '../paymentparameter/options-reserve-section/options-reserve-section.component';
import { FundsDormancySetupComponent } from './fundsdormancysetup/fundsdormancysetup.component';
@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatIconModule,
    MatSidenavModule,
    MatListModule,
    MatButtonModule,
    MatTooltipModule,
    MatTabsModule,
    NgxMarkjsModule,
    DxcToolbarModule,
    DxcListModule,
    DxcSubHeadingModule,
    DxcSearchModule,
    DxcResourceModule,
    DxcModalFormModule,
    DxcDialogModule,
    DxcListSearchModule,
    DxcLabelModule,
    DxcSelectModule,
    DxcInputTextModule,
    DxcDateModule,
    DxcButtonModule,
    DxcTimeModule,
    DxcCheckboxModule,
    DxcLookupModule,
    DxcTextEditorModule,
    DxcCrudTableModule,
    DxcNumberModule,
    DxcActivationCodeModule,
    DxcPageErrorsModule,
    PaymentParameterRoutes
  ],
  declarations: [PaymentparameterComponent,
    PaymentparameterComponent,
    CheckSetupSectionComponent,
    PrinterSectionComponent,
    CheckOutputSectionComponent,
    OptionsPaymentSectionComponent,
    OptionsReserveSectionComponent,
    SupApprovalSectionComponent,
    PaymentNotificationSectionComponent,
    ScheduleDateSectionComponent,
    OrderBankAcoountSectionComponent,
    FinancialKeySectionComponent,
    RollUpSectionComponent,
    EobSectionComponent, PrintCheckSectionComponent,
    OrphanReserveSectionComponent,
    SummarySectionComponent,
    SupapprovalNotificationSectionComponent,
    BankAccountSectionComponent,
    BillReviewSectionComponent,
    DuplicateCheckSectionComponent,
    LssSectionComponent,
    PayeeSectionComponent,
    ReadytoPrintSectionComponent,
    PaymentSupApprovalSectionComponent,
    PaymentSupapprovalNotificationSectionComponent,
    PrefixsuffixSectionComponent,
    SplitPaymentSectionComponent,
    VoidSectionComponent,
    DistributionTypeSectionComponent,
    WorkLossSectionComponent,
    TransTypeSectionComponent,
    FundsDormancySetupComponent
  ]
})
export class PaymentparameterModule { }
