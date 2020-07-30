import { SCREEN_SIZE } from './../size-detector.enum';
import { ResizeService } from './../size-detector.service';
import { SizeDetectorComponent } from './size-detector.component';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

@NgModule({
  declarations: [SizeDetectorComponent],
  imports: [
    CommonModule
  ]
  , exports: [SizeDetectorComponent]
})
export class SizeDetectorModule {
  static forRoot() {
    return {
      ngModule: SizeDetectorModule,
      providers: [ResizeService, SCREEN_SIZE]
    };
  }
}
