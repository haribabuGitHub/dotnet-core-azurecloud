import { MatTooltipModule } from '@angular/material';
import { ButtonModule } from './../button/button.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToolbarComponent } from './toolbar.component';



@NgModule({
  declarations: [ToolbarComponent],
  imports: [
    CommonModule,
    ButtonModule,
    MatTooltipModule
  ],
  exports: [ToolbarComponent]
})
export class ToolbarModule {
  static forRoot() {
    return {
      ngModule: ToolbarModule
    };
  }
}
