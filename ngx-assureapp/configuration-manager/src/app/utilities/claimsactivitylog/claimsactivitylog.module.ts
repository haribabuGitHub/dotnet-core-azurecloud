import {
  ClaimsactivitylogComponent
} from './claimsactivitylog/claimsactivitylog.component';
import {
  NgModule
} from '@angular/core';
import {
  CommonModule
} from '@angular/common';

import {
  ClaimsActivityLogSetupRoutes
} from './claimsactivitylog-routing.module';
import {
  FormsModule,
  ReactiveFormsModule
} from '@angular/forms';
import {
  DxcCrudTableModule,
  DxcModalFormModule,
  DxcTextEditorModule,
  DxcResourceModule
} from '@dxc-technology/halstack-angular';


@NgModule({
  declarations: [ClaimsactivitylogComponent],
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    ClaimsActivityLogSetupRoutes,
    DxcModalFormModule,
    DxcTextEditorModule,
    DxcCrudTableModule,
    DxcResourceModule
  ]
})

export class ClaimsactivitylogModule {}
