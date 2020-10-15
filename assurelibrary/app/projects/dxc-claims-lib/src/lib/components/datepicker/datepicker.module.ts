
import { FormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DxcDateModule } from 'dxc-ngx-cdk';
import { DatepickerComponent } from './datepicker.component';
import { DateAdapter, MatFormFieldModule, MAT_DATE_FORMATS, MAT_DATE_LOCALE } from "@angular/material";
import { MomentDateAdapter } from "@angular/material-moment-adapter";
import { AppDateFormat } from "./date.validator";

@NgModule({
  declarations: [DatepickerComponent],
  imports: [
    CommonModule,
    FormsModule,
    DxcDateModule
  ],
  exports: [DatepickerComponent]

})
export class DatepickerModule {
  static forRoot() {
    return {
      ngModule: DatepickerModule
    };
  }
}
