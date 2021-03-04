import { LabelModule } from './../label/label.module';
import { TextinputModule } from './../textinput/textinput.module';
import { DropdownModule } from './../dropdown/dropdown.module';
import { LookupModule } from './../lookup/lookup.module';
import { DatepickerModule } from './../datepicker/datepicker.module';
import { TextareaModule } from './../textarea/textarea.module';
import { CheckboxModule } from './../checkbox/checkbox.module';
import { ShowErrorsComponent } from './../error-template.component';
import { ButtonModule } from './../button/button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssureCrudTableComponent } from './crud-table.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CrudGridHelper } from './../../helpers/crud-grid/crud-grid-helper';
import { DialogModule } from './../dialog/dialog.module';
import { DXCDialogModule } from 'dxc-ngx-cdk';
import { SubHeadingModule} from  './../sub-heading/sub-heading.module'

import {
  MatTableModule, MatPaginatorModule, MatFormFieldModule, MatInputModule, MatDialogModule,
  MatButtonModule, MatIconModule, MatGridListModule,
  MatSortModule, MatCardModule, MatTooltipModule, MatDatepickerModule, MatNativeDateModule
} from '@angular/material';

@NgModule({
  declarations: [AssureCrudTableComponent, ShowErrorsComponent],
  imports: [
    CommonModule, MatTableModule, MatPaginatorModule, MatFormFieldModule, MatInputModule, MatDialogModule,
    MatButtonModule, MatIconModule,
    MatGridListModule, MatSortModule, MatCardModule, MatTooltipModule, MatDatepickerModule, MatNativeDateModule,
    FormsModule,
    ReactiveFormsModule,
    ButtonModule,
    TextinputModule,
    DropdownModule,
    DatepickerModule,
    TextareaModule,
    LabelModule,
    LookupModule,
    CheckboxModule,
    DXCDialogModule,
    DialogModule,
    SubHeadingModule
  ],

  exports: [AssureCrudTableComponent]
})
export class CrudTableModule {
  static forRoot() {
    return {
      ngModule: CrudTableModule,
      providers: [CrudGridHelper]
    };
  }
}
