import { ShowErrorsModule } from 'dxc-claims-lib';
import {
  SizeDetectorModule, ResizeService, ConfirmationDialogModule, AssurespinnerModule, TextEditorModule,
  ListModule,
  ModalFormModule,
  ActivationCodeModule
} from 'dxc-claims-lib';
import { SupplementalfielddataSectionComponent } from './supplementaldata/supplementalfielddata-section/supplementalfielddata-section.component';
import { IndexesComponent } from './supplementaldata/supplementalfielddata-section/indexes/indexes.component';
import { AdmintablesComponent } from './supplementaldata/supplementalfielddata-section/admintables/admintables.component';
import { FieldsComponent } from './supplementaldata/supplementalfielddata-section/fields/fields.component';

import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  MatTabsModule, MatIconModule, MatRadioButton,
  MatRadioModule, MatProgressSpinnerModule, MatButtonModule,
  MatCardModule, MatTooltipModule, MatDialogModule
} from '@angular/material';
import { NgxMatTimepickerModule } from '@angular-material-components/datetime-picker';

import {
  CheckboxModule, TextinputModule, DropdownModule, LookupModule,
  RadioModule, GridModule, DialogModule, LabelModule, PasswordModule,
  ButtonModule, NumberModule, TimepickerModule, CrudTableModule,
  ToolbarModule, DatepickerModule, ResourceModule,
  SortModule, SearchModule
} from 'dxc-claims-lib';
import { ThemeService } from 'dxc-ngx-cdk';
import { UtilitiesRoutingModule } from './utilities-routing.module';
import { UtilitiesComponent } from './utilities.component';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import { CodeRelationshipComponent } from './coderelationship/coderelationship.component';
import { SupplementaldataComponent } from './supplementaldata/supplementaldata.component';
import { Global360Component } from './global360/global360.component';
import { TemplateListComponent } from './global360/template-list/template-list.component';
import { RequestForEvidenceComponent } from './global360/template-list/request-for-evidence/request-for-evidence.component';

@NgModule({
  declarations: [
    UtilitiesComponent,
    SupplementaldataComponent, SupplementalfielddataSectionComponent, IndexesComponent, FieldsComponent, AdmintablesComponent,
    CodeRelationshipComponent,Global360Component,TemplateListComponent,RequestForEvidenceComponent
  ],
  imports: [
    CommonModule,
    ActivationCodeModule,
    ShowErrorsModule,
    MatDialogModule,
    SizeDetectorModule,
    SortModule,
    SearchModule,
    HttpClientModule,
    NgxMarkjsModule,
    MatButtonModule,
    MatTabsModule,
    MatTooltipModule,
    MatIconModule,
    MatRadioModule,
    NgxMatTimepickerModule,
    MatProgressSpinnerModule,
    UtilitiesRoutingModule,
    CheckboxModule,
    ConfirmationDialogModule,
    TextinputModule,
    DropdownModule,
    LookupModule,
    RadioModule,
    GridModule,
    CrudTableModule,
    ListModule,
    ModalFormModule,
    ToolbarModule,
    DialogModule,
    ReactiveFormsModule,
    FormsModule,
    LabelModule,
    PasswordModule,
    ButtonModule,
    NumberModule,
    TimepickerModule,
    MatCardModule,
    DatepickerModule,
    ResourceModule,
    TextEditorModule
  ],
  providers: [{
    provide: 'ThemeService', useClass:
      ThemeService
  }, ResizeService],
})
export class UtilitiesModule { }
