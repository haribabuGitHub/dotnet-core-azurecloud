import { NgxMarkjsModule } from 'ngx-markjs';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CodeRelationshipComponent } from './coderelationship.component';
import { MatCardModule, MatIconModule, MatSidenavModule, MatListModule, MatButtonModule, MatTooltipModule, MatTabsModule } from '@angular/material';
import {
  ActivationCodeModule, ShowErrorsModule,
  ButtonModule, CheckboxModule, CrudTableModule,
  DatepickerModule, DialogModule, DropdownModule,
  LabelModule, ListModule, ListSearchModule, LookupModule,
  ModalFormModule, NumberModule, ResourceModule, SearchModule,
  TextEditorModule, TextinputModule,
  TimepickerModule, ToolbarModule, SubHeadingModule
} from 'dxc-claims-lib';
import { CodeRelationshipRoutes } from './coderelationship.routing';
@NgModule({
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    MatCardModule,
    MatIconModule,
    MatSidenavModule,
    MatListModule,
    MatButtonModule,
    MatTooltipModule,
    MatTabsModule,
    NgxMarkjsModule,
    ToolbarModule,
    ListModule,
    SubHeadingModule,
    SearchModule,
    ResourceModule,
    CodeRelationshipRoutes,
    ModalFormModule,
    DialogModule,
    ListSearchModule,
    LabelModule,
    DropdownModule,
    TextinputModule,
    DatepickerModule,
    ButtonModule,
    TimepickerModule,
    CheckboxModule,
    LookupModule,
    TextEditorModule,
    CrudTableModule,
    NumberModule,
    ActivationCodeModule,
    ShowErrorsModule,
  ],
  declarations: [CodeRelationshipComponent]
})
export class CoderelationshipModule { }
