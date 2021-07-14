import {  MatInputModule } from '@angular/material';
import { TextareaComponent } from './textarea.component';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';



@NgModule({
  declarations: [TextareaComponent],
  imports: [
    CommonModule,
    MatInputModule
  ],
  exports: [TextareaComponent]
})
export class TextareaModule {
    static forRoot() {
      return {
        ngModule: TextareaModule
      };
    }
}
