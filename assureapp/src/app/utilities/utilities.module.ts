import { SortByPipe } from './../core/pipes/sort.pipe';
import { ClaimdesktopSectionComponent } from './generalsystemparameter/claimdesktop-section/claimdesktop-section.component';
import { IsRequired } from './../core/validators/validation';
import { ModalFormComponent } from './../core/components/modal-form.component';
import { MenuComponent } from './../core/components/menu/menu.component';
import { UtilityMenuComponent } from './menu/menu.component';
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
import { EmployeeWorkShiftSectionComponent } from './generalsystemparameter/employee-work-shift-section/employee-work-shift-section.component';
import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule, MatIconModule, MatRadioButton, MatRadioModule, MatProgressSpinnerModule, MatButtonModule, MatCardModule, MatTooltipModule } from '@angular/material';
import { NgxMatTimepickerModule } from '@angular-material-components/datetime-picker';

import {
  CheckboxModule, TextinputModule, DropdownModule, LookupModule,
  RadioModule, GridModule, DialogModule, LabelModule, PasswordModule,
  ButtonModule, NumberModule, TimepickerModule, CrudTableModule,
  ConfirmationDialogModule,
  ToolbarModule
} from 'dxc-claims-lib';
import { ThemeService } from 'dxc-ngx-cdk';

import { UtilitiesRoutingModule } from './utilities-routing.module';
import { UtilitiesComponent } from './utilities.component';
import { ListComponent } from '../utilities/list/list.component';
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
import { ResourcePipe } from '../core/pipes/resource.pipe';

@NgModule({
  declarations: [ModalFormComponent, UtilitiesComponent, GeneralsystemparameterComponent,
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
    TokenAccessSectionComponent,
    AmailSectionComponent,
    MedicalManagementSectionComponent,
    UtilityMenuComponent, MenuComponent, IsRequired,
    TempAccessComponent, EvaluationDurationComponent,
    EntityCleanupUtilityComponent,
    FraudAnalyticsSuiteComponent,
    TimeAndExpenseModuleComponent, DocumentGeneralSectionComponent,
    AmailSectionComponent,
    ClientProgramSectionComponent,
    SortByPipe, ResourcePipe, CasemanagementSectionComponent,
    PapervisionSectionComponent, MediainterfaceSectionComponent
  ],
  imports: [
    CommonModule,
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
    TextinputModule,
    DropdownModule,
    LookupModule,
    RadioModule,
    GridModule,
    ToolbarModule,
    DialogModule,
    ReactiveFormsModule,
    FormsModule,
    LabelModule,
    PasswordModule,
    ButtonModule,
    NumberModule,
    TimepickerModule,
    CrudTableModule,
    MatCardModule
  ],
  providers: [{ provide: 'ThemeService', useClass: ThemeService }],
})
export class UtilitiesModule { }
