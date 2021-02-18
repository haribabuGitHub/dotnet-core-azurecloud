import { LOBParameterRoutes } from './lobparametersetup.routing';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgxMarkjsModule } from 'ngx-markjs';
import { MatCardModule, MatIconModule, MatSidenavModule, MatListModule, MatButtonModule, MatTooltipModule, MatTabsModule } from '@angular/material';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import {
  ActivationCodeModule, ShowErrorsModule,
  ButtonModule, CheckboxModule, CrudTableModule,
  DatepickerModule, DialogModule, DropdownModule,
  LabelModule, ListModule, ListSearchModule, LookupModule,
  ModalFormModule, NumberModule, ResourceModule, SearchModule,
  TextEditorModule, TextinputModule,
  TimepickerModule, ToolbarModule
} from 'dxc-claims-lib';


import { LobparametersetupComponent } from './lobparametersetup.component';
import { OnclaimClosedSectionComponent } from '../lobparametersetup/onclaim-closed-section/onclaim-closed-section.component';
import { IncludeinClaimidSectionComponent } from '../lobparametersetup/includein-claimid-section/includein-claimid-section.component'
import { AutoAdjustOptionsSectionComponent } from '../lobparametersetup/auto-adjust-options-section/auto-adjust-options-section.component';
import { AutomailmergePrintingSectionComponent } from '../lobparametersetup/automailmerge-printing-section/automailmerge-printing-section.component';
import { AutomatedWorkDistSectionComponent } from '../lobparametersetup/automated-work-dist-section/automated-work-dist-section.component';
import { AutoCloseOptionSectionComponent } from '../lobparametersetup/auto-close-option-section/auto-close-option-section.component';
import { PolicyManagementSectionComponent } from '../lobparametersetup/policy-management-section/policy-management-section.component';
import { ReserveOptionsSectionComponent } from '../lobparametersetup/reserve-options-section/reserve-options-section.component';
import { ClaimOptionsSectionComponent } from '../lobparametersetup/claim-options-section/claim-options-section.component';
import { DeductibleOptionsSectionComponent } from '../lobparametersetup/deductible-options-section/deductible-options-section.component';
import { PaymentOptionsSectionComponent } from '../lobparametersetup/payment-options-section/payment-options-section.component';
import { ReserveCollectionSectionComponent } from '../lobparametersetup/reserve-collection-section/reserve-collection-section.component';
import { DeductiblesMappingSectionComponent } from '../lobparametersetup/deductibles-mapping-section/deductibles-mapping-section.component';
import { DuplicateClaimCriteriaComponent } from '../lobparametersetup/duplicate-claim-criteria/duplicate-claim-criteria.component';
import { ThirdpartyPolicyManagementComponent } from '../lobparametersetup/thirdparty-policy-management/thirdparty-policy-management.component';
import { PolicyTrackingSectionComponent } from '../lobparametersetup/policy-tracking-section/policy-tracking-section.component';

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
    ToolbarModule,
    ListModule,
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
    LOBParameterRoutes
  ],
  declarations: [LobparametersetupComponent,
    LobparametersetupComponent,
    OnclaimClosedSectionComponent, IncludeinClaimidSectionComponent,
    AutoAdjustOptionsSectionComponent, AutomailmergePrintingSectionComponent,
    AutomatedWorkDistSectionComponent, AutoCloseOptionSectionComponent,
    PolicyManagementSectionComponent,
    ReserveOptionsSectionComponent, ClaimOptionsSectionComponent,
    DeductibleOptionsSectionComponent, PaymentOptionsSectionComponent,
    ReserveCollectionSectionComponent, DeductiblesMappingSectionComponent, DuplicateClaimCriteriaComponent,
    ThirdpartyPolicyManagementComponent,
    PolicyTrackingSectionComponent

]
})
export class LobparametersetupModule { }
