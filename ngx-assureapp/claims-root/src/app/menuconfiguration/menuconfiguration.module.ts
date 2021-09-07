import { AppRoutingModule } from './app-routing.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NgxMarkjsModule } from 'ngx-markjs';
import { MenuConfigurationComponent } from './menu-configuration/menu-configuration.component';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatCardModule } from '@angular/material/card';
import { MatSidenavModule } from '@angular/material/sidenav';
import { FormsModule } from '@angular/forms';
import {
  DxcSearchModule, DxcSortModule
} from '@dxc-technology/halstack-angular';

@NgModule({
  declarations: [MenuConfigurationComponent],
  imports: [
    CommonModule,
    FormsModule,
    NgxMarkjsModule,
    MatCardModule,
    MatIconModule,
    AppRoutingModule,
    DxcSearchModule,
    MatTooltipModule,
    DxcSortModule,
    MatSidenavModule
  ],
  exports: [MenuConfigurationComponent]
})
export class MenuconfigurationModule { }
