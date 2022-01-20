import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { OshaAvailableReportComponent } from './oshaavailablereport/oshaavailablereport.component';
import { FAQComponent } from './faq/faq.component';
import { OshaAvailableReportSetupRoutes } from './oshaavailablereport-routing.module';
import { MatTooltipModule } from '@angular/material/tooltip';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {DxcCrudTableModule,DxcModalFormModule,DxcTextareaModule,DxcResourceModule,DxcNumberModule, DxcSafeModule, DxcButtonModule} from '@dxc-technology/halstack-angular';

@NgModule({
  declarations: [OshaAvailableReportComponent],
  imports: [
    CommonModule,
    OshaAvailableReportSetupRoutes,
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
    DxcSafeModule.forRoot(),
  ]
})
export class OshaAvailableReportModule { }