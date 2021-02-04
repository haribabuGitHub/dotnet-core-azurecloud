import { SizeDetectorModule, ResizeService, ConfirmationDialogModule, AssurespinnerModule, TextEditorModule } from 'dxc-claims-lib';
// import { ResizeService } from 'dxc-claims-lib';
import { ClaimdesktopSectionComponent } from './generalsystemparameter/claimdesktop-section/claimdesktop-section.component';
// import { IsRequired } from './../core/validators/validation';
// import { ModalFormComponent } from './../core/components/modal-form.component';
// import { MenuComponent } from './../core/components/menu/menu.component';
import { ShowErrorsComponent } from './error-template.component';
import { DocumentSectionComponent } from './generalsystemparameter/document-section/document-section.component';
import { ScriptEditorSectionComponent } from './generalsystemparameter/script-editor-section/script-editor-section.component';
import { XybionSectionComponent } from './generalsystemparameter/xybion-section/xybion-section.component';
import { ScopeSectionComponent } from './generalsystemparameter/scope-section/scope-section.component';
import { Digital360SectionComponent } from './generalsystemparameter/digital360-section/digital360-section.component';
import { StratawareSectionComponent } from './generalsystemparameter/strataware-section/strataware-section.component';
import { ViewPostSectionComponent } from './generalsystemparameter/view-post-section/view-post-section.component';
import { TpaImportSectionComponent } from './generalsystemparameter/tpa-import-section/tpa-import-section.component';
import { ImageRightSectionComponent } from './generalsystemparameter/image-right-section/image-right-section.component';
import { SupplementalfielddataSectionComponent } from './supplementaldata/supplementalfielddata-section/supplementalfielddata-section.component';
import { IndexesComponent } from './supplementaldata/supplementalfielddata-section/indexes/indexes.component';
import { AdmintablesComponent } from './supplementaldata/supplementalfielddata-section/admintables/admintables.component';

import { FieldsComponent } from './supplementaldata/supplementalfielddata-section/fields/fields.component';
import { OfacSectionComponent } from './generalsystemparameter/ofac-section/ofac-section.component';
import { PolicyInterfaceSectionComponent } from
  './generalsystemparameter/policy-sections/policy-interface-section/policy-interface-section.component'
import { RuleEngineSectionComponent } from './generalsystemparameter/rule-engine-section/rule-engine-section.component';
import { ActivityLogSectionComponent } from './generalsystemparameter/activity-log-section/activity-log-section.component';
import { VssSectionComponent } from './generalsystemparameter/vss-section/vss-section.component';
import { BillingSectionComponent } from './generalsystemparameter/billing-section/billing-section.component';
import { EmailModuleSectionComponent } from './generalsystemparameter/email-sections/email-module-section/email-module-section.component';
import { DataColectionSectionComponent } from './generalsystemparameter/data-colection-section/data-colection-section.component';
import { LobSectionComponent } from './generalsystemparameter/lob-section/lob-section.component';
import { ClueReportingSectionComponent } from './generalsystemparameter/clue-reporting-section/clue-reporting-section.component';
import { BrsSectionComponent } from './generalsystemparameter/brs-section/brs-section.component';
import { NotesSectionComponent } from './generalsystemparameter/notes-section/notes-section.component';
import { AdjusterTextSectionComponent } from './generalsystemparameter/adjuster-text-section/adjuster-text-section.component';
import { FreeTextSectionComponent } from './generalsystemparameter/free-text-section/free-text-section.component';
import { DiarySectionComponent } from './generalsystemparameter/diary-section/diary-section.component';
import { EmployeeWorkDaysSectionComponent } from './generalsystemparameter/employee-work-days-section/employee-work-days-section.component';
import { EmployeeWorkShiftSectionComponent }
  from './generalsystemparameter/employee-work-shift-section/employee-work-shift-section.component';
import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  MatTabsModule, MatIconModule, MatRadioButton,
  MatRadioModule, MatProgressSpinnerModule, MatButtonModule,
  MatCardModule, MatTooltipModule, MatDialogModule
} from '@angular/material';
import { NgxMatTimepickerModule } from '@angular-material-components/datetime-picker';

import {
  CheckboxModule, TextinputModule, DropdownModule, LookupModule,
  RadioModule, GridModule, DialogModule, LabelModule, PasswordModule,
  ButtonModule, NumberModule, TimepickerModule, CrudTableModule,
  ToolbarModule, DatepickerModule, ResourceModule,
  SortModule, SearchModule
} from 'dxc-claims-lib';
import { ThemeService } from 'dxc-ngx-cdk';

import { UtilitiesRoutingModule } from './utilities-routing.module';
import { UtilitiesComponent } from './utilities.component';
import { ListComponent } from '../utilities/list/list.component';

import { PaymentparameterComponent } from './paymentparameter/paymentparameter.component';
import { CheckSetupSectionComponent } from './paymentparameter/check-setup-section/check-setup-section.component';
import { PrinterSectionComponent } from './paymentparameter/printer-section/printer-section.component';
import { CheckOutputSectionComponent } from './paymentparameter/check-output-section/check-output-section.component';
import { SupApprovalSectionComponent } from './paymentparameter/sup-approval-section/sup-approval-section.component';
import { PaymentNotificationSectionComponent } from './paymentparameter/payment-notification-section/payment-notification-section.component';
import { ScheduleDateSectionComponent } from './paymentparameter/schedule-date-section/schedule-date-section.component';
import { OrderBankAcoountSectionComponent } from './paymentparameter/order-bank-account-section/order-bank-account-section.component';
import { FinancialKeySectionComponent } from './paymentparameter/financial-key-section/financial-key-section.component'
import { RollUpSectionComponent } from './paymentparameter/roll-up-section/roll-up-section.component';
import { EobSectionComponent } from './paymentparameter/eob-section/eob-section.component';
import { PrintCheckSectionComponent } from './paymentparameter/print-check-section/print-check-section.component';

import { GeneralsystemparameterComponent } from './generalsystemparameter/generalsystemparameter.component';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { ClaimsectionComponent } from './generalsystemparameter/claim-section/claimsection.component';
import { EmailsectionComponent } from './generalsystemparameter/email-sections/email-section/emailsection.component';
import { EventsectionComponent } from './generalsystemparameter/event-section/eventsection.component';
import { GeneralsectionComponent } from './generalsystemparameter/general-section/generalsection.component';
import { PolicysectionComponent } from './generalsystemparameter/policy-sections/policy-section/policysection.component';
import { SecuritysectionComponent } from './generalsystemparameter/security-section/securitysection.component';
import { MaintenancesectionComponent } from './generalsystemparameter/maintenance-section/maintenancesection.component';
import { RecordlimitsectionComponent } from './generalsystemparameter/recordlimit-section/recordlimitsection.component';
import { EmployeegeneralSectionComponent } from './generalsystemparameter/employee-general-section/employeegeneral-section.component';
import { OdgSectionComponent } from './generalsystemparameter/odg-section/odg-section.component';
import { ActivationcodeComponent } from './activationcode/activationcode/activationcode.component';
import { MemoheightComponent } from './memoheight/memoheight/memoheight.component';

import { TaskManagerSectionComponent } from './generalsystemparameter/task-manager-section/task-manager-section.component';
import { ClaimDeletionSectionComponent } from './generalsystemparameter/claim-deletion-section/claim-deletion-section.component';
import { TokenAccessSectionComponent } from './generalsystemparameter/token-access-section/token-access-section.component';
import { MedicalManagementSectionComponent } from './generalsystemparameter/medical-management-section/medical-management-section.component';
import { TempAccessComponent } from './generalsystemparameter/temp-access/temp-access.component';
import { EvaluationDurationComponent } from './generalsystemparameter/evaluation-duration/evaluation-duration.component';
import { EntityCleanupUtilityComponent } from './generalsystemparameter/entity-cleanup-utility/entity-cleanup-utility.component';
import { FraudAnalyticsSuiteComponent } from './generalsystemparameter/fraud-analytics-suite/fraud-analytics-suite.component';
import { TimeAndExpenseModuleComponent } from './generalsystemparameter/time-and-expense-module/time-and-expense-module.component';
import { DocumentGeneralSectionComponent } from './generalsystemparameter/document-general-section/document-general-section.component';
import { NgxMarkjsModule } from 'ngx-markjs';
import { AmailSectionComponent } from './generalsystemparameter/amail-section/amail-section.component';
import { ClientProgramSectionComponent } from './generalsystemparameter/client-program-section/client-program-section.component';
import { CasemanagementSectionComponent } from './generalsystemparameter/casemanagement-section/casemanagement-section.component';
import { PapervisionSectionComponent } from './generalsystemparameter/papervision-section/papervision-section.component';
import { MediainterfaceSectionComponent } from './generalsystemparameter/mediainterface-section/mediainterface-section.component';
import { ModalFormComponent } from '../modal-form.component';
import { LobparametersetupComponent } from './lobparametersetup/lobparametersetup.component';
import { OnclaimClosedSectionComponent } from './lobparametersetup/onclaim-closed-section/onclaim-closed-section.component';
import { IncludeinClaimidSectionComponent } from './lobparametersetup/includein-claimid-section/includein-claimid-section.component'
import { AutoAdjustOptionsSectionComponent } from './lobparametersetup/auto-adjust-options-section/auto-adjust-options-section.component';
import { AutomailmergePrintingSectionComponent } from './lobparametersetup/automailmerge-printing-section/automailmerge-printing-section.component';
import { AutomatedWorkDistSectionComponent } from './lobparametersetup/automated-work-dist-section/automated-work-dist-section.component';
import { AutoCloseOptionSectionComponent } from './lobparametersetup/auto-close-option-section/auto-close-option-section.component';
import { PolicyManagementSectionComponent } from './lobparametersetup/policy-management-section/policy-management-section.component';
import { ReserveOptionsSectionComponent } from './lobparametersetup/reserve-options-section/reserve-options-section.component';
import { ClaimOptionsSectionComponent } from './lobparametersetup/claim-options-section/claim-options-section.component';
import { DeductibleOptionsSectionComponent } from './lobparametersetup/deductible-options-section/deductible-options-section.component';
import { PaymentOptionsSectionComponent } from './lobparametersetup/payment-options-section/payment-options-section.component';
import { ReserveCollectionSectionComponent } from './lobparametersetup/reserve-collection-section/reserve-collection-section.component';
import { DeductiblesMappingSectionComponent } from './lobparametersetup/deductibles-mapping-section/deductibles-mapping-section.component';
import { DuplicateClaimCriteriaComponent } from './lobparametersetup/duplicate-claim-criteria/duplicate-claim-criteria.component';
// import { ResourcePipe } from '../core/pipes/resource.pipe';


import { OrphanReserveSectionComponent } from './paymentparameter/orphan-reserve-section/orphan-reserve-section.component';
import { SummarySectionComponent } from './paymentparameter/summary-section/summary-section.component';
import { SupapprovalNotificationSectionComponent } from './paymentparameter/supapproval-notification-section/supapproval-notification-section.component';
import { BankAccountSectionComponent } from './paymentparameter/bank-account-section/bank-account-section.component';
import { BillReviewSectionComponent } from './paymentparameter/bill-review-section/bill-review-section.component';
import { DuplicateCheckSectionComponent } from './paymentparameter/duplicate-check-section/duplicate-check-section.component';
import { LssSectionComponent } from './paymentparameter/lss-section/lss-section.component';
import { PayeeSectionComponent } from './paymentparameter/payee-section/payee-section.component';
import { ReadytoPrintSectionComponent } from './paymentparameter/readyto-print-section/readyto-print-section.component';
import { PaymentSupApprovalSectionComponent } from './paymentparameter/payment-sup-approval-section/payment-sup-approval-section.component';
import { PaymentSupapprovalNotificationSectionComponent } from './paymentparameter/payment-supapproval-notification-section/payment-supapproval-notification-section.component';
import { PrefixsuffixSectionComponent } from './paymentparameter/prefixsuffix-section/prefixsuffix-section.component';
import { SplitPaymentSectionComponent } from './paymentparameter/split-payment-section/split-payment-section.component';
import { VoidSectionComponent } from './paymentparameter/void-section/void-section.component';
import { DistributionTypeSectionComponent } from './paymentparameter/distribution-type-section/distribution-type-section.component';
import { WorkLossSectionComponent } from './paymentparameter/work-loss-section/work-loss-section.component';
import { TransTypeSectionComponent } from './paymentparameter/trans-type-section/trans-type-section.component';
import { OptionsPaymentSectionComponent } from './paymentparameter/options-payment-section/options-payment-section.component';
import { OptionsReserveSectionComponent } from './paymentparameter/options-reserve-section/options-reserve-section.component';
import { PremonitionSectionComponent } from './generalsystemparameter/premonition-section/premonition-section.component';
import { ThirdpartyPolicyManagementComponent } from './lobparametersetup/thirdparty-policy-management/thirdparty-policy-management.component';
import { PolicyTrackingSectionComponent } from './lobparametersetup/policy-tracking-section/policy-tracking-section.component';
import { CodeRelationshipComponent } from './coderelationship/coderelationship.component';
import { SupplementaldataComponent } from './supplementaldata/supplementaldata.component';

@NgModule({
  declarations: [
    UtilitiesComponent, GeneralsystemparameterComponent,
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
    ListComponent, ClaimsectionComponent,
    EmailsectionComponent, EventsectionComponent,
    GeneralsectionComponent, PolicysectionComponent,
    SecuritysectionComponent, MaintenancesectionComponent,
    RecordlimitsectionComponent, EmployeegeneralSectionComponent,
    EmployeeWorkShiftSectionComponent, DiarySectionComponent, FreeTextSectionComponent,
    AdjusterTextSectionComponent, NotesSectionComponent, BrsSectionComponent,
    ClueReportingSectionComponent, LobSectionComponent, DataColectionSectionComponent,
    EmailModuleSectionComponent, BillingSectionComponent, VssSectionComponent, ActivityLogSectionComponent,
    ScriptEditorSectionComponent, RuleEngineSectionComponent, PolicyInterfaceSectionComponent,
    OfacSectionComponent, ImageRightSectionComponent, ViewPostSectionComponent, TpaImportSectionComponent,
    OdgSectionComponent, StratawareSectionComponent, Digital360SectionComponent, ScopeSectionComponent,
    XybionSectionComponent, DocumentSectionComponent, EmployeeWorkDaysSectionComponent,
    ClueReportingSectionComponent, ActivationcodeComponent, MemoheightComponent, TaskManagerSectionComponent,
    ShowErrorsComponent,
    ClaimDeletionSectionComponent,
    ClaimdesktopSectionComponent,
    MedicalManagementSectionComponent,
    TempAccessComponent, EvaluationDurationComponent, EntityCleanupUtilityComponent,
    FraudAnalyticsSuiteComponent, TimeAndExpenseModuleComponent,
    DocumentGeneralSectionComponent, LobparametersetupComponent,
    OnclaimClosedSectionComponent, IncludeinClaimidSectionComponent,
    AutoAdjustOptionsSectionComponent, AutomailmergePrintingSectionComponent,
    AutomatedWorkDistSectionComponent, AutoCloseOptionSectionComponent,
    PolicyManagementSectionComponent,
    ReserveOptionsSectionComponent, ClaimOptionsSectionComponent,
    DeductibleOptionsSectionComponent, PaymentOptionsSectionComponent,
    TokenAccessSectionComponent,
    AmailSectionComponent,
    MedicalManagementSectionComponent,
    ReserveCollectionSectionComponent, DeductiblesMappingSectionComponent,DuplicateClaimCriteriaComponent,
    // MenuComponent, IsRequired,
    TempAccessComponent, EvaluationDurationComponent,
    EntityCleanupUtilityComponent,
    FraudAnalyticsSuiteComponent,
    TimeAndExpenseModuleComponent, DocumentGeneralSectionComponent,
    AmailSectionComponent,
    ClientProgramSectionComponent,
    // ResourcePipe, SortByPipe,
    CasemanagementSectionComponent,
    PapervisionSectionComponent, MediainterfaceSectionComponent,
    ModalFormComponent,
    SupplementaldataComponent, SupplementalfielddataSectionComponent,IndexesComponent,FieldsComponent, AdmintablesComponent,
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
    PremonitionSectionComponent,
    ThirdpartyPolicyManagementComponent,
    PolicyTrackingSectionComponent,
    CodeRelationshipComponent
  ],
  imports: [
    CommonModule,
    MatDialogModule,
    SizeDetectorModule,
    SortModule,
	SearchModule,
    HttpClientModule,
    NgxMarkjsModule,
    MatButtonModule,
    MatTabsModule,
    MatTooltipModule,
    MatIconModule,
    MatRadioModule,
    NgxMatTimepickerModule,
    MatProgressSpinnerModule,
    UtilitiesRoutingModule,
    CheckboxModule,
    ConfirmationDialogModule,
    TextinputModule,
    DropdownModule,
    LookupModule,
    RadioModule,
    GridModule,
    CrudTableModule,
    ToolbarModule,
    DialogModule,
    ReactiveFormsModule,
    FormsModule,
    LabelModule,
    PasswordModule,
    ButtonModule,
    NumberModule,
    TimepickerModule,
    MatCardModule,
    DatepickerModule,
    ResourceModule,
    TextEditorModule
  ],
  providers: [{
    provide: 'ThemeService', useClass:
      ThemeService
  }, ResizeService],
})
export class UtilitiesModule { }
