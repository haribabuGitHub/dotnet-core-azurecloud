import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgxMarkjsModule } from 'ngx-markjs';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { AutoassignadjustercustomizationRoutingModule } from './autoassignadjustercustomization-routing.module';
import { AutoassignadjustercustomizationComponent } from './autoassignadjustercustomization.component';
import { DxcCheckboxModule, DxcResourceModule, DxcToolbarModule, DxcModalFormModule, DxcLabelModule } from '@dxc-technology/halstack-angular';
import { MatTooltipModule } from '@angular/material/tooltip';


@NgModule({
  declarations: [AutoassignadjustercustomizationComponent],
  imports: [
    CommonModule,
    DxcModalFormModule,
    DxcCheckboxModule,
    MatTooltipModule,
    DxcToolbarModule,
    DxcResourceModule,
    DxcLabelModule,
    NgxMarkjsModule,
    FormsModule,
    ReactiveFormsModule,
    AutoassignadjustercustomizationRoutingModule
  ]
})
export class AutoassignadjustercustomizationModule { }
