import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReportaccessrightsComponent } from './reportaccessrights.component';
import { ReportAccessRightsRoutes } from './reportaccessrights-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {DxcCrudTableModule,DxcModalFormModule,DxcTextareaModule,DxcResourceModule,DxcNumberModule} from '@dxc-technology/halstack-angular';



@NgModule({
  declarations: [ReportaccessrightsComponent],
  imports: [
    CommonModule,
    ReportAccessRightsRoutes,
    DxcCrudTableModule,
    DxcModalFormModule,
    DxcTextareaModule,
    DxcCrudTableModule,
    DxcModalFormModule,
    DxcTextareaModule,
    ReactiveFormsModule,
    FormsModule,
    DxcResourceModule,
    DxcNumberModule
  ]
})
export class ReportaccessrightsModule { }