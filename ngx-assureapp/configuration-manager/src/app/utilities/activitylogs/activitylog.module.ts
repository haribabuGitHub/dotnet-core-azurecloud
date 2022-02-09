import {
    ActivityLogComponent
  } from './activitylogs/activitylog.component';
  import {
    NgModule
  } from '@angular/core';
  import {
    CommonModule
  } from '@angular/common';
  
  import {
    ActivityLogSetupRoutes
  } from './activitylog-routing.module';
  import {
    FormsModule,
    ReactiveFormsModule
  } from '@angular/forms';
  import {
    DxcCrudTableModule,
    DxcModalFormModule,
    DxcResourceModule,
    DxcLabelModule,
    DxcInputTextModule,
    DxcTextEditorModule,
    DxcButtonModule,
    DxcDateModule,
    DxcDropdownModule,
    DxcSelectModule,
    DxcGridModule
  } from '@dxc-technology/halstack-angular';

import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatButtonModule } from '@angular/material/button';
  
  @NgModule({
    declarations: [ActivityLogComponent],
    imports: [
      CommonModule,
      FormsModule,
      ReactiveFormsModule,
      ActivityLogSetupRoutes,
      DxcModalFormModule,
      DxcInputTextModule,
      DxcTextEditorModule,
      DxcCrudTableModule,
      DxcResourceModule,
      DxcLabelModule,
      DxcInputTextModule,
      DxcButtonModule,
      DxcDateModule,
      MatCardModule,
      MatIconModule,
      MatTooltipModule,
      MatButtonModule,
      DxcDropdownModule,
      DxcSelectModule,
      DxcGridModule
    ]
  })
  
  export class ActivityLogModule {}
  