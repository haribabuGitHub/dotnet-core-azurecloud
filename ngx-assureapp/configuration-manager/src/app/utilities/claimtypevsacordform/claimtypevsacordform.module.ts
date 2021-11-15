import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ClaimtypevsacordformComponent } from './claimtypevsacordform.component';
import { ClaimtypevsacordformRoutes } from './claimtypevsacordform-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {DxcCrudTableModule,DxcModalFormModule,DxcResourceModule,DxcDropdownModule} from '@dxc-technology/halstack-angular';



@NgModule({
  declarations: [ClaimtypevsacordformComponent],
  imports: [
    CommonModule,
    ClaimtypevsacordformRoutes,
    DxcCrudTableModule,
    DxcModalFormModule,
    ReactiveFormsModule,
    FormsModule,
    DxcResourceModule,
    DxcDropdownModule
  ]
})
export class ClaimtypevsacordformModule { }
