import { RouterModule } from '@angular/router';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgxMarkjsModule } from 'ngx-markjs';
import { supplementalRoutes } from './supplemental.routing';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  DxcButtonModule, DxcCodeEditorModule, DxcDateModule, DxcDialogModule, DxcInputTextModule,
  DxcLabelModule, DxcListModule, DxcModalFormModule, DxcSearchModule,
  DxcToolbarModule, DxcResourceModule, DxcSelectModule, DxcListSearchModule, DxcCrudTableModule, DxcCheckboxModule
} from '@dxc-technology/halstack-angular';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';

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
    RouterModule,
    MatCardModule,
    MatIconModule,
    MatSidenavModule,
    MatListModule,
    MatButtonModule,
    MatTooltipModule,
    MatTabsModule,
    MatFormFieldModule,
    NgxMarkjsModule,
    DxcToolbarModule,
    DxcListModule,
    DxcSearchModule,
    DxcResourceModule,
    DxcModalFormModule,
    DxcCrudTableModule,
    DxcCodeEditorModule,
    DxcDialogModule,
    DxcListSearchModule,
    DxcLabelModule,
    DxcCheckboxModule,
    DxcSelectModule,
    DxcInputTextModule,
    DxcDateModule,
    DxcButtonModule
  ],
  declarations: [SupplementaldataComponent, SupplementalfielddataSectionComponent, IndexesComponent, FieldsComponent,
    AdmintablesComponent],
  exports: [SupplementaldataComponent, SupplementalfielddataSectionComponent, IndexesComponent, FieldsComponent,
    AdmintablesComponent]
})
export class SupplementalDataModule {
  static forRoot() {
    return {
      ngModule: SupplementalDataModule
    };
  }
}
