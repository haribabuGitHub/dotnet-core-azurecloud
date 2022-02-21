import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { WorkersCompTransComponent } from './workerscomptrans.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { DxcCrudTableModule,DxcModalFormModule,DxcResourceModule, DxcLabelModule, DxcSelectModule } from '@dxc-technology/halstack-angular';
import { WorkersCompTransRoutes } from './workerscomptrans-routing.module';


@NgModule({
  declarations: [WorkersCompTransComponent],
  imports: [
    CommonModule,
    WorkersCompTransRoutes,
    DxcCrudTableModule,
    DxcModalFormModule,
    ReactiveFormsModule,
    FormsModule,
	  DxcResourceModule,
    DxcLabelModule,
    DxcSelectModule
  ]
})
export class WorkersCompTransModule { }
