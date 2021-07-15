import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule } from '@angular/material/tabs';
import { MatIconModule } from '@angular/material/icon';
import { MatRadioModule } from '@angular/material/radio';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatDialogModule } from '@angular/material/dialog';
import { NgxMatTimepickerModule } from '@angular-material-components/datetime-picker';

import {
  DxcCheckboxModule, DxcInputTextModule, DxcSelectModule, DxcLookupModule,
  DxcRadioModule, DxcGridModule, DxcDialogModule, DxcLabelModule,
  DxcButtonModule, DxcNumberModule, DxcTimeModule, DxcCrudTableModule,
  DxcToolbarModule, DxcDateModule,
  DxcResourceModule,
  DxcSortModule, DxcSearchModule, DxcSizeDetectorModule,
  DxcResizeService,
  DxcConfirmationDialogModule,
  DxcPageErrorsModule,
  DxcTextEditorModule,
  DxcListModule,
  DxcSubHeadingModule,
  DxcModalFormModule,
  DxcActivationCodeModule
} from '@dxc-technology/halstack-angular';
import { UtilitiesRoutingModule } from './utilities-routing.module';
import { UtilitiesComponent } from './utilities.component';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';

@NgModule({
  declarations: [
    UtilitiesComponent
  ],
  imports: [
    CommonModule,
    DxcActivationCodeModule,
    DxcPageErrorsModule,
    MatDialogModule,
    DxcSizeDetectorModule,
    DxcSortModule,
    DxcSearchModule,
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
    DxcCheckboxModule,
    DxcConfirmationDialogModule,
    DxcInputTextModule,
    DxcSelectModule,
    DxcLookupModule,
    DxcRadioModule,
    DxcGridModule,
    DxcCrudTableModule,
    DxcListModule,
    DxcSubHeadingModule,
    DxcModalFormModule,
    DxcToolbarModule,
    DxcDialogModule,
    ReactiveFormsModule,
    FormsModule,
    DxcLabelModule,
    DxcButtonModule,
    DxcNumberModule,
    DxcTimeModule,
    MatCardModule,
    DxcDateModule,
    DxcResourceModule,
    DxcTextEditorModule
  ],
  providers: [DxcResizeService],
})
export class UtilitiesModule { }
