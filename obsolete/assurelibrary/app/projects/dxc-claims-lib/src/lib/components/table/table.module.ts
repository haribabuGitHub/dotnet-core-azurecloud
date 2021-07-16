import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TableComponent } from './table.component';

import {
  MatTableModule, MatPaginatorModule, MatFormFieldModule, MatInputModule, MatDialogModule,
  MatButtonModule, MatIconModule, MatGridListModule,
  MatSortModule, MatCardModule, MatTooltipModule, MatDatepickerModule, MatNativeDateModule
} from '@angular/material';


@NgModule({
  declarations: [TableComponent],
  imports: [
    CommonModule, MatTableModule, MatPaginatorModule, MatFormFieldModule, MatInputModule, MatDialogModule,
    MatButtonModule, MatIconModule,
    MatGridListModule, MatSortModule, MatCardModule, MatTooltipModule, MatDatepickerModule, MatNativeDateModule,
    FormsModule,
    ReactiveFormsModule,

  ],
  exports: [TableComponent]
})
export class TableModule {
  static forRoot() {
    return {
      ngModule: TableModule
    };
  }
}
