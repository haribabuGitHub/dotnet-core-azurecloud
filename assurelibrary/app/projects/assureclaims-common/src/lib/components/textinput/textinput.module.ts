import { ButtonModule } from './../button/button.module';
import { ReactiveFormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TextinputComponent } from './textinput.component';
import {  DXCInputTextModule } from 'dxc-ngx-cdk';
import { MatInputModule, MatCheckboxModule, MatTooltipModule } from '@angular/material';


@NgModule({
  declarations: [TextinputComponent],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatInputModule,
    MatTooltipModule,
    MatCheckboxModule,
    DXCInputTextModule,
    ButtonModule
  ],
  exports: [TextinputComponent]
})
export class TextinputModule {
  static forRoot() {
    return {
      ngModule: TextinputModule
    };
  }
}
