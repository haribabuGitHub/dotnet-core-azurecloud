import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { OshaReportComponent } from './oshareportqueue.component';
import { FAQComponent } from './faq/faq.component';
import { OshaReportSetupRoutes } from './oshareportqueue-routing.module';
import { MatTooltipModule } from '@angular/material/tooltip';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {DxcCrudTableModule,DxcModalFormModule,DxcTextareaModule,DxcResourceModule,DxcNumberModule, DxcSafeModule, DxcButtonModule} from '@dxc-technology/halstack-angular';

@NgModule({
  declarations: [OshaReportComponent,FAQComponent],
  imports: [
    CommonModule,
    OshaReportSetupRoutes,
    DxcButtonModule,
    MatIconModule,
    DxcCrudTableModule,
    MatTooltipModule,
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