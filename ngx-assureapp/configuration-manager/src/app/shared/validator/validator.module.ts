import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { zipValidatorDirective } from "./zip-validator";
import { phoneValidatorDirective } from './phone-validator';
import { taxValidatorDirective } from './tax-validator';
import { emailValidatorDirective } from './email-validator';

@NgModule({
  declarations: [zipValidatorDirective, phoneValidatorDirective, taxValidatorDirective, emailValidatorDirective],
  exports: [zipValidatorDirective, phoneValidatorDirective, taxValidatorDirective, emailValidatorDirective],
  imports: [
    CommonModule
  ]
})
export class ValidatorModule { }
