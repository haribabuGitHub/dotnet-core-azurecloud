import { ReactiveFormsModule } from '@angular/forms';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TextinputComponent } from './textinput.component';
import {  DXCInputTextModule } from 'dxc-ngx-cdk';


@NgModule({
  declarations: [TextinputComponent],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    DXCInputTextModule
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
