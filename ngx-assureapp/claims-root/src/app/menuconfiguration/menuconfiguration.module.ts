import { AppRoutingModule } from './app-routing.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MenuConfigurationComponent } from './menu-configuration/menu-configuration.component';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { FormsModule } from '@angular/forms';
import {
  DxcSearchModule, DxcSortModule
} from '@dxc-technology/halstack-angular';

@NgModule({
  declarations: [MenuConfigurationComponent],
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatIconModule,
    AppRoutingModule,
    DxcSearchModule,
    DxcSortModule
  ],
  exports: [MenuConfigurationComponent]
})
export class MenuconfigurationModule { }
