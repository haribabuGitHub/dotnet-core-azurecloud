import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ExchangeratesetupComponent } from './exchangeratesetup.component';
import { ExchangeRateSetupRoutes } from './exchangeratesetup.routing';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { DxcCrudTableModule,DxcModalFormModule,DxcTextareaModule,DxcResourceModule,DxcNumberModule } from '@dxc-technology/halstack-angular';


@NgModule({
  declarations: [ExchangeratesetupComponent],
  imports: [
    CommonModule,
    ExchangeRateSetupRoutes,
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
export class ExchangeratesetupModule { }