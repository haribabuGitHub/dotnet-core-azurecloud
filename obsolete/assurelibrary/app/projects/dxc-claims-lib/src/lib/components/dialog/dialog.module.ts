import { ButtonModule } from './../button/button.module';
import { MatTooltipModule, MatIconModule } from '@angular/material';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DialogComponent } from './dialog.component';
import { DXCDialogModule } from 'dxc-ngx-cdk';
import { AutofocusModule } from 'angular-autofocus-fix';

@NgModule({
  declarations: [DialogComponent],
  imports: [
    CommonModule,
    MatTooltipModule,
    MatIconModule,
    DXCDialogModule,
    AutofocusModule,
    ButtonModule
  ],
  exports: [DialogComponent]
})
export class DialogModule {
  static forRoot() {
    return {
      ngModule: DialogModule
    };
  }
}
