import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { OshaReportComponent } from './oshareportqueue.component';
import { OshaReportSetupRoutes } from './oshareportqueue-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {DxcCrudTableModule,DxcModalFormModule,DxcTextareaModule,DxcResourceModule,DxcNumberModule, DxcSafeModule} from '@dxc-technology/halstack-angular';

@NgModule({
  declarations: [OshaReportComponent],
  imports: [
    CommonModule,
    OshaReportSetupRoutes,
    MatIconModule,
    DxcCrudTableModule,
    DxcModalFormModule,
    DxcTextareaModule,
    DxcModalFormModule,
    DxcTextareaModule,
    ReactiveFormsModule,
    FormsModule,
    DxcResourceModule,
    DxcNumberModule,
    DxcSafeModule.forRoot()
  ]
})
export class OshaReportModule { }