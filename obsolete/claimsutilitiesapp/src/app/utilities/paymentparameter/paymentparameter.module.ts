import { PaymentParameterRoutes } from './paymentparameter.routing';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgxMarkjsModule } from 'ngx-markjs';
import { MatCardModule, MatIconModule, MatSidenavModule, MatListModule, MatButtonModule, MatTooltipModule, MatTabsModule } from '@angular/material';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { PaymentparameterComponent } from './paymentparameter.component';
import {ThemesModule} from '../../themes/themes.module';

import {
  ActivationCodeModule, ShowErrorsModule,
  ButtonModule, CheckboxModule, CrudTableModule,
  DatepickerModule, DialogModule, DropdownModule,
  LabelModule, ListModule, ListSearchModule, LookupModule,
  ModalFormModule, NumberModule, ResourceModule, SearchModule,
  TextEditorModule, TextinputModule,
  TimepickerModule, ToolbarModule, SubHeadingModule
} from 'dxc-claims-lib';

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


@NgModule({
  imports: [
    ThemesModule,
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
    ToolbarModule,
    ListModule,
    SubHeadingModule,
    SearchModule,
    ResourceModule,
    ModalFormModule,
    DialogModule,
    ListSearchModule,
    LabelModule,
    DropdownModule,
    TextinputModule,
    DatepickerModule,
    ButtonModule,
    TimepickerModule,
    CheckboxModule,
    LookupModule,
    TextEditorModule,
    CrudTableModule,
    NumberModule,
    ActivationCodeModule,
    ShowErrorsModule,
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
    TransTypeSectionComponent
  ]
})
export class PaymentparameterModule { }
