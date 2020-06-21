import { ButtonModule } from './../button/button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PasswordComponent } from './password.component';
import { MatLabel, MatInputModule, MatCheckboxModule } from '@angular/material';



@NgModule({
  declarations: [PasswordComponent],
  imports: [
    CommonModule,
    MatInputModule,
    MatCheckboxModule,
    ButtonModule
  ], exports: [PasswordComponent]
})
export class PasswordModule {
  static forRoot() {
    return {
      ngModule: PasswordModule
    };
  }
}
