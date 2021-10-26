import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WorklossrestrictionsComponent } from './worklossrestrictions.component';
import { WorklossRestrictionsRoutes } from './worklossrestrictions.routing';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { DxcCrudTableModule,DxcModalFormModule,DxcTextareaModule,DxcResourceModule,DxcNumberModule,DxcDropdownModule } from '@dxc-technology/halstack-angular';


@NgModule({
  declarations: [WorklossrestrictionsComponent],
  imports: [
    CommonModule,
    WorklossRestrictionsRoutes,
    DxcCrudTableModule,
    DxcModalFormModule,
    DxcTextareaModule,
    DxcCrudTableModule,
    DxcModalFormModule,
    DxcTextareaModule,
    ReactiveFormsModule,
    FormsModule,
	DxcResourceModule,
    DxcNumberModule,
	DxcDropdownModule

  ]
})
export class WorklossrestrictionsModule { }