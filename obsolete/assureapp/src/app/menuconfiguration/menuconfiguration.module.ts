import { AppRoutingModule } from './app-routing.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MenuConfigurationComponent } from './menu-configuration/menu-configuration.component';
import {ThemesModule} from 'dxc-claims-lib';
import { MatCardModule, MatIconModule } from '@angular/material';
//, MatSlideToggleModule
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import {
  SearchModule, SortModule, ThemeButtonModule
} from 'dxc-claims-lib';

@NgModule({
  declarations: [MenuConfigurationComponent],
  imports: [
    ThemesModule,
    CommonModule,
    FormsModule,
    MatCardModule,
    MatIconModule,
    //MatSlideToggleModule,
    AppRoutingModule,
    SearchModule,
    SortModule,
    ThemeButtonModule
  ],
  exports: [MenuConfigurationComponent]
})
export class MenuconfigurationModule { }
