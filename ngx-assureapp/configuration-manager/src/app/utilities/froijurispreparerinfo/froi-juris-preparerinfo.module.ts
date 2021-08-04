import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatTabsModule } from '@angular/material/tabs';
import { FroiJurisPreparerinfoComponent } from './froi-juris-preparerinfo.component';
import { FroiJurisPreparerinfoRoutes } from './froi-juris-preparerinfo-routing.module';
import { ReactiveFormsModule } from '@angular/forms';
import { DxcModalFormModule } from '@dxc-technology/halstack-angular';
import { MatIconModule } from '@angular/material/icon';
import { NgxMarkjsModule } from 'ngx-markjs';
import {
  DxcCheckboxModule,
  DxcLabelModule, DxcResourceModule, DxcSearchModule,
  DxcInputTextModule,
  DxcToolbarModule,
} from '@dxc-technology/halstack-angular';
@NgModule({
  declarations: [FroiJurisPreparerinfoComponent],
  imports: [
    CommonModule,
    NgxMarkjsModule,
    MatTabsModule,
    MatIconModule,
    FroiJurisPreparerinfoRoutes,
    DxcCheckboxModule,
    DxcResourceModule,
    DxcLabelModule,
    DxcSearchModule,
    DxcInputTextModule,
    DxcModalFormModule,
    DxcToolbarModule,
    ReactiveFormsModule
  ]
})
export class FroiJurisPreparerinfoModule { }