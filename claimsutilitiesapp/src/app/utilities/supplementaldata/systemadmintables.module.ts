import { SupplementalDataModule } from './supplementaldata.module';
import { SystemAdminRoutes } from './systemadmintables.routing';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  ButtonModule, CodeEditorModule, DatepickerModule, DialogModule, TextinputModule,
  LabelModule, ListModule, ModalFormModule, SearchModule,
  ToolbarModule, ResourceModule, DropdownModule, ListSearchModule
} from 'dxc-claims-lib';
import { MatCardModule, MatIconModule, MatTabsModule, MatSidenav, MatSidenavModule, MatNavList, MatGridListModule, MatListModule, MatTooltipModule, MatButtonModule, MatFormFieldModule } from '@angular/material';


import { SupplementaldataComponent } from './supplementaldata.component';
import { SupplementalfielddataSectionComponent } from './supplementalfielddata-section/supplementalfielddata-section.component';
import { IndexesComponent } from './supplementalfielddata-section/indexes/indexes.component';
import { AdmintablesComponent } from './supplementalfielddata-section/admintables/admintables.component';
import { FieldsComponent } from './supplementalfielddata-section/fields/fields.component';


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
    MatFormFieldModule,
    NgxMarkjsModule,
    ToolbarModule,
    ListModule,
    SearchModule,
    ResourceModule,
    ModalFormModule,
    SupplementalDataModule,
    SystemAdminRoutes,
    DialogModule,
    ListSearchModule,
    LabelModule,
    DropdownModule,
    TextinputModule,
    DatepickerModule,
    ButtonModule
  ],
  // declarations: [ SupplementalfielddataSectionComponent,
  //   IndexesComponent, FieldsComponent, AdmintablesComponent]
})
export class SystemAdmintables { }
