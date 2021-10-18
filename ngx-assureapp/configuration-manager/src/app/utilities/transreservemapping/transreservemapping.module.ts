import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TransreservemappingComponent } from './transreservemapping.component';
import { TransreservemappingRoutes } from './transreservemapping-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {DxcCrudTableModule,DxcModalFormModule,DxcResourceModule,DxcDropdownModule} from '@dxc-technology/halstack-angular';



@NgModule({
  declarations: [TransreservemappingComponent],
  imports: [
    CommonModule,
    TransreservemappingRoutes,
    DxcCrudTableModule,
    DxcModalFormModule,
    ReactiveFormsModule,
    FormsModule,
    DxcResourceModule,
    DxcDropdownModule
  ]
})
export class TransreservemappingModule { }
