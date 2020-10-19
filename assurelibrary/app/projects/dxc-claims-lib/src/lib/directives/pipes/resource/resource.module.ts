import { ResourcePipe } from './resource.pipe';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

@NgModule({
  imports: [
    CommonModule
  ],
  declarations: [ResourcePipe],
  exports: [ResourcePipe]
})
export class ResourceModule {
  static forRoot() {
    return {
      ngModule: ResourceModule
    };
  }
}
