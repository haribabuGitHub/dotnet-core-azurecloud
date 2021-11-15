import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatStepperModule } from '@angular/material/stepper';
import { MatTableModule } from '@angular/material/table';
import { MatTabsModule } from '@angular/material/tabs';
import { MatTooltipModule } from '@angular/material/tooltip';
import {
  DxcButtonModule, DxcCheckboxModule, DxcDateModule, DxcTextareaModule,
  DxcDialogModule, DxcDropdownModule,


  DxcInputTextModule, DxcLabelModule, DxcListModule, DxcListSearchModule, DxcLookupModule,
  DxcModalFormModule, DxcNumberModule, DxcPageErrorsModule,


  DxcCrudTableModule,
  DxcResourceModule, DxcSearchModule,

  DxcSelectModule, DxcSubHeadingModule, DxcTextEditorModule,
  DxcToolbarModule
} from '@dxc-technology/halstack-angular';
import { NgxMarkjsModule } from 'ngx-markjs';
import { AutoDiaryComponent } from './autodiary.component';
import { AutoDiaryRoutes } from './autodiary.routing';
import { AutoDiaryWizardComponent } from './autodiarywizard/autodiarywizard.component';

@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatTableModule,
    MatIconModule,
    MatSidenavModule,
    MatListModule,
    MatButtonModule,
    MatTooltipModule,
    MatTabsModule,
    MatStepperModule,
    NgxMarkjsModule,
    DxcToolbarModule,
    DxcListModule,
    DxcSubHeadingModule,
    DxcSelectModule,
    DxcSearchModule,
    DxcResourceModule,
    AutoDiaryRoutes,
    DxcModalFormModule,
    DxcDialogModule,
    DxcListSearchModule,
    DxcLabelModule,
    DxcDropdownModule,
    DxcInputTextModule,
    DxcButtonModule,
    DxcCheckboxModule,
    DxcDateModule,
    DxcTextareaModule,
    DxcLookupModule,
    DxcTextEditorModule,
    DxcNumberModule,
    DxcCrudTableModule,
    DxcPageErrorsModule,
  ],
  declarations: [AutoDiaryComponent, AutoDiaryWizardComponent]
})
export class AutodiaryModule { }
