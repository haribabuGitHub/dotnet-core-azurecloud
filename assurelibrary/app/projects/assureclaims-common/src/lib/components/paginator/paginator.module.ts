import { ButtonModule } from './../button/button.module';
import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PaginatorComponent } from './paginator.component';
import { DxcButtonModule, DxcPaginatorModule } from 'dxc-ngx-cdk';


@NgModule({
  declarations: [PaginatorComponent],
  imports: [
    CommonModule,
    ButtonModule,
    DxcPaginatorModule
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
