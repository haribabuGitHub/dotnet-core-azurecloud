import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CheckstubtextComponent } from './checkstubtext.component';
import { CheckStubTextSetupRoutes } from './checkstubtext-routing.module';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {DxcCrudTableModule,DxcModalFormModule,DxcResourceModule,DxcDropdownModule, DxcLookupModule, DxcTextareaComponent, DxcTextareaModule} from '@dxc-technology/halstack-angular';



@NgModule({
  declarations: [CheckstubtextComponent],
  imports: [
    CommonModule,
    CheckStubTextSetupRoutes,
    DxcCrudTableModule,
    DxcModalFormModule,
    ReactiveFormsModule,
    FormsModule,
    DxcResourceModule,
    DxcLookupModule,
    DxcTextareaModule,
  ]
})
export class CheckstubtextModule { }