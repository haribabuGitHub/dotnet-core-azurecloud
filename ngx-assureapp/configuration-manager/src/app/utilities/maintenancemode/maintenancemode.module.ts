import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MaintenancemodeRoutingModule } from './maintenancemode-routing.module';
import { MaintenancemodeComponent } from './maintenancemode.component';
import { NgxMarkjsModule } from 'ngx-markjs';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {
  DxcActivationCodeModule,
  DxcButtonModule, DxcCheckboxModule,
  DxcDateModule, DxcDialogModule, DxcSelectModule,
  DxcLabelModule, DxcResourceModule, DxcSearchModule, DxcTextEditorModule,DxcTextareaModule, DxcListSearchModule,
  DxcInputTextModule,
  DxcToolbarModule, DxcModalFormModule, DxcListModule, DxcLookupModule, DxcNumberModule, DxcTimeModule, DxcCrudTableModule
  , DxcSubHeadingModule
}from '@dxc-technology/halstack-angular';
@NgModule({
  declarations: [MaintenancemodeComponent],  
  imports: [
    CommonModule,
    MaintenancemodeRoutingModule,    
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    NgxMarkjsModule,
    DxcSearchModule,
    DxcResourceModule,
    DxcButtonModule, 
    DxcCheckboxModule,
    DxcDialogModule, 
    DxcSelectModule,
    DxcLabelModule,
    DxcSearchModule,
    DxcInputTextModule,
    DxcToolbarModule,
    DxcModalFormModule,
    DxcListModule,
    DxcListSearchModule,
    DxcLookupModule,
    DxcTextareaModule,  
    
  ]
})
export class MaintenancemodeModule { }
