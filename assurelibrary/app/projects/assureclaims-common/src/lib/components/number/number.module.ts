import { ButtonModule } from './../button/button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NumberComponent } from './number.component';
import { MatLabel, MatInputModule, MatCheckboxModule } from '@angular/material';



@NgModule({
  declarations: [NumberComponent],
  imports: [
    CommonModule,
    MatInputModule,
    MatCheckboxModule
  ],
  exports: [NumberComponent]
})
export class NumberModule {
  static forRoot() {
    return {
      ngModule: NumberModule
    };
  }
}
