import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DialogComponent } from './dialog.component';
import { DXCDialogModule } from 'dxc-ngx-cdk';

@NgModule({
  declarations: [DialogComponent],
  imports: [
    CommonModule,
    DXCDialogModule
  ]
})
export class DialogModule { }
