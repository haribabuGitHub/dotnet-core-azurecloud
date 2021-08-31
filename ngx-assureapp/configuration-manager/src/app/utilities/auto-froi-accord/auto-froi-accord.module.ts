import { NgxMarkjsModule } from 'ngx-markjs';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatButtonModule } from '@angular/material/button';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatTabsModule } from '@angular/material/tabs';
import {
  DxcActivationCodeModule, DxcPageErrorsModule,
  DxcButtonModule, DxcCheckboxModule, DxcCrudTableModule,
  DxcDateModule, DxcDialogModule, DxcDropdownModule,
  DxcLabelModule, DxcListModule, DxcListSearchModule, DxcLookupModule,
  DxcModalFormModule, DxcNumberModule, DxcResourceModule, DxcSearchModule,
  DxcTextEditorModule, DxcInputTextModule,
  DxcTimeModule, DxcToolbarModule, DxcSubHeadingModule
} from '@dxc-technology/halstack-angular';

import { AutoFroiAccordRoutingModule } from './auto-froi-accord-routing.module';
import { AutoFroiAccordSetupComponent } from './auto-froi-accord-setup/auto-froi-accord-setup.component';
import { ValidatorModule } from '../../shared/validator/validator.module';


@NgModule({
  declarations: [AutoFroiAccordSetupComponent],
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
    DxcDropdownModule,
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
    AutoFroiAccordRoutingModule,
    ValidatorModule
  ]
})
export class AutoFroiAccordModule { }
