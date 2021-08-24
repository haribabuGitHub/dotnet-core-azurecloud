import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { zipValidatorDirective } from "./zip-validator";
import { phoneValidatorDirective } from './phone-validator';
import { taxValidatorDirective } from './tax-validator';

@NgModule({
  declarations: [zipValidatorDirective, phoneValidatorDirective, taxValidatorDirective],
  exports: [zipValidatorDirective, phoneValidatorDirective, taxValidatorDirective],
  imports: [
    CommonModule
  ]
})
export class ValidatorModule { }
