import { FormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TimepickerComponent } from './timepicker.component';
// import { NgxMatTimepickerModule, NgxMatNativeDateModule } from '@angular-material-components/datetime-picker';
import {NgxMaterialTimepickerModule} from 'ngx-material-timepicker';



@NgModule({
  declarations: [TimepickerComponent],
  imports: [
    CommonModule,
    FormsModule,
    NgxMaterialTimepickerModule
  ],
  exports: [TimepickerComponent, NgxMaterialTimepickerModule]
})
export class TimepickerModule {
  static forRoot() {
    return {
      ngModule: TimepickerModule
    };
  }
}
