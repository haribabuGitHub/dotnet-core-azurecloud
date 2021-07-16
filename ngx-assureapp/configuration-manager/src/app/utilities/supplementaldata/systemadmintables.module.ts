import { SupplementalDataModule } from './supplementaldata.module';
import { SystemAdminRoutes } from './systemadmintables.routing';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  DxcButtonModule, DxcCodeEditorModule, DxcDateModule, DxcDialogModule, DxcInputTextModule,
  DxcLabelModule, DxcListModule, DxcModalFormModule, DxcSearchModule,
  DxcToolbarModule, DxcResourceModule, DxcSelectModule, DxcListSearchModule
} from '@dxc-technology/halstack-angular';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';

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
    MatFormFieldModule,
    NgxMarkjsModule,
    DxcToolbarModule,
    DxcListModule,
    DxcSearchModule,
    DxcResourceModule,
    DxcModalFormModule,
    SupplementalDataModule,
    SystemAdminRoutes,
    DxcDialogModule,
    DxcListSearchModule,
    DxcLabelModule,
    DxcSelectModule,
    DxcInputTextModule,
    DxcDateModule,
    DxcButtonModule
  ],
  // declarations: [ SupplementalfielddataSectionComponent,
  //   IndexesComponent, FieldsComponent, AdmintablesComponent]
})
export class SystemAdmintables { }
