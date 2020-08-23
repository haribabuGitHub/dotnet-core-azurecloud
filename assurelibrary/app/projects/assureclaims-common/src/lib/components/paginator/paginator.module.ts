import { ButtonModule } from './../button/button.module';
import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PaginatorComponent } from './paginator.component';
import { DxcButtonModule, DxcPaginatorModule } from 'dxc-ngx-cdk';
import {MatTooltipModule } from '@angular/material';


@NgModule({
  declarations: [PaginatorComponent],
  imports: [
    CommonModule,
    ButtonModule,
    DxcPaginatorModule,
    MatTooltipModule
  ],
  exports: [PaginatorComponent]
})
export class PaginatorModule {
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: PaginatorModule
    };
  }
}
