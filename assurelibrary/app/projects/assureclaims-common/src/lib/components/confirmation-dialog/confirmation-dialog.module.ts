import { NgModule, ModuleWithProviders } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ConfirmationDialogComponent } from './confirmation-dialog.component';
import { ConfirmationDialogService } from './confirmation-dialog.service';
import { MatDialogModule, MatButtonModule, MatTooltipModule } from '@angular/material';

@NgModule({
  declarations: [ConfirmationDialogComponent],
  imports: [
    CommonModule,
    MatDialogModule,
    MatTooltipModule,
    MatButtonModule
  ],
  exports: [ConfirmationDialogComponent],
  entryComponents: [ConfirmationDialogComponent]
})
export class ConfirmationDialogModule {
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: ConfirmationDialogModule,
      providers: [ConfirmationDialogService]
    };
  }
}
