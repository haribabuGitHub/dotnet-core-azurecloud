import { AppRoutingModule } from './app-routing.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MenuConfigurationComponent } from './menu-configuration/menu-configuration.component';
import { MatCardModule, MatIconModule } from '@angular/material';
import { FormsModule } from '@angular/forms';
import {
  SearchModule
} from 'dxc-claims-lib';

@NgModule({
  declarations: [MenuConfigurationComponent],
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatIconModule,
    AppRoutingModule,
    SearchModule
  ],
  exports: [MenuConfigurationComponent]
})
export class MenuconfigurationModule { }
