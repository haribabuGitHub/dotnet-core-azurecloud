import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IaiabcfundsComponent } from './iaiabcfunds.component';
import { IaiabcfundsRoutes } from './iaiabcfunds.routing';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatTabsModule } from '@angular/material/tabs';
import { MatIconModule } from '@angular/material/icon';
import { DxcCrudTableModule, DxcModalFormModule, DxcResourceModule, DxcDropdownModule } from '@dxc-technology/halstack-angular';

@NgModule({
  declarations: [IaiabcfundsComponent],
  imports: [
    CommonModule,
    IaiabcfundsRoutes,
    DxcCrudTableModule,
    DxcModalFormModule,
    ReactiveFormsModule,
    FormsModule,
    DxcResourceModule,
    DxcDropdownModule,
    MatTabsModule,
    MatIconModule
  ]
})
export class IaiabcfundsModule { }
