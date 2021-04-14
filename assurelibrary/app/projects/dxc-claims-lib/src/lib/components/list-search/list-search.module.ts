import { TextinputModule } from './../textinput/textinput.module';
import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ListSearchComponent } from './list-search.component';

@NgModule({
  imports: [
    CommonModule,
    TextinputModule
  ],
  declarations: [ListSearchComponent],
  exports: [ListSearchComponent]
})
export class ListSearchModule {
  static forRoot() {
    return {
      ngModule: ListSearchModule
    };
  }
}
