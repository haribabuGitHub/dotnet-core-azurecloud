import { LabelModule } from './../label/label.module';
import { TextinputModule } from './../textinput/textinput.module';
import { ShowErrorsComponent } from './../error-template.component';
import { ButtonModule } from './../button/button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssureCrudTableComponent } from './crud-table.component';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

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
    LabelModule
  ],

  exports: [AssureCrudTableComponent]
})
export class CrudTableModule {
  static forRoot() {
    return {
      ngModule: CrudTableModule
    };
  }
}
