import { ButtonModule } from './../button/button.module';
import { LabelModule } from './../label/label.module';
import { ShowErrorsModule } from './../show-errors/show-errors.module';
import { DialogModule } from './../dialog/dialog.module';
import { TextinputModule } from './../textinput/textinput.module';
import { ReactiveFormsModule } from '@angular/forms';
import { ActivationcodeService } from './activationcode.service';
import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivationcodeComponent } from './activation-code.component';

@NgModule({
  imports: [
    CommonModule,
    ReactiveFormsModule,
    TextinputModule,
    LabelModule, ButtonModule,
    DialogModule, ShowErrorsModule
  ],
  declarations: [ActivationcodeComponent],
  exports: [ActivationcodeComponent]
})
export class ActivationCodeModule {
  static forRoot() {
    return {
      ngModule: ActivationCodeModule
    };
  }
 }
