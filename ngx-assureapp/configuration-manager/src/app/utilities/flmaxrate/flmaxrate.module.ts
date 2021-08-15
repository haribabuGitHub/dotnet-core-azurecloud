import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FlmaxrateComponent } from './flmaxrate.component';
import { FLMaxRateSetupRoutes } from './flmaxrate-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {DxcCrudTableModule,DxcModalFormModule,DxcTextareaModule,DxcResourceModule} from '@dxc-technology/halstack-angular';



@NgModule({
  declarations: [FlmaxrateComponent],
  imports: [
    CommonModule,
    FLMaxRateSetupRoutes,
    DxcCrudTableModule,
    DxcModalFormModule,
    DxcTextareaModule,
    DxcCrudTableModule,
    DxcModalFormModule,
    DxcTextareaModule,
    ReactiveFormsModule,
    FormsModule,
    DxcResourceModule
  ]
})
export class FlmaxrateModule { }