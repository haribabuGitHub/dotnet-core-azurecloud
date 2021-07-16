import { NgModule } from '@angular/core';
import { NgxMarkjsModule } from 'ngx-markjs';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Global360DataService } from './helper.service'
import { Global360Routes } from './global360-routing.module';
import { Global360Component } from './global360.component';
import { TemplateListComponent } from './template-list/template-list.component';
import { RequestForEvidenceComponent } from './template-list/request-for-evidence/request-for-evidence.component';
import {
  DxcButtonModule, DxcDialogModule, DxcInputTextModule, DxcCrudTableModule,
  DxcLabelModule, DxcSearchModule, DxcModalFormModule,
  DxcToolbarModule, DxcResourceModule, DxcSelectModule
} from '@dxc-technology/halstack-angular';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatButtonModule } from '@angular/material/button';
import { Global360TemplateMappingStepsComponent } from './template-list/global360-template-mapping-steps/global360-template-mapping-steps.component';


@NgModule({
  declarations: [
    Global360Component,
    TemplateListComponent,
    RequestForEvidenceComponent,
    Global360TemplateMappingStepsComponent
  ],
  imports: [
    CommonModule,
    Global360Routes,
    DxcButtonModule,
    DxcDialogModule,
    DxcInputTextModule,
    DxcLabelModule,
    DxcSearchModule,
    DxcToolbarModule,
    DxcResourceModule,
    DxcSelectModule,
    MatCardModule,
    MatIconModule,
    MatTooltipModule,
    MatButtonModule,
    DxcModalFormModule,
    NgxMarkjsModule,
    FormsModule,
    ReactiveFormsModule,
    DxcCrudTableModule
  ],
  providers: [Global360DataService],
})
export class Global360Module { }
