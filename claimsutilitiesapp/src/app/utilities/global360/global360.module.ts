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
  ButtonModule, DialogModule, TextinputModule,
  LabelModule, SearchModule,ModalFormModule,
  ToolbarModule, ResourceModule, DropdownModule
} from 'dxc-claims-lib';
import { MatCardModule, MatIconModule, MatTooltipModule, MatButtonModule } from '@angular/material';


@NgModule({
  declarations: [
    Global360Component,
    TemplateListComponent,
    RequestForEvidenceComponent
  ],
  imports: [
    CommonModule,
    Global360Routes,
    ButtonModule,
    DialogModule,
    TextinputModule,
    LabelModule,
    SearchModule,
    ToolbarModule,
    ResourceModule,
    DropdownModule,
    MatCardModule,
    MatIconModule,
    MatTooltipModule,
    MatButtonModule,
    ModalFormModule,
    NgxMarkjsModule,
    FormsModule,
    ReactiveFormsModule
  ],
  providers: [Global360DataService],
})
export class Global360Module { }
