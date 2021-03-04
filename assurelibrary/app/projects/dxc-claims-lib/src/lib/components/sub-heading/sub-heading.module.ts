import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material';
import { SubHeadingComponent } from './sub-heading.component';


@NgModule({
  declarations: [SubHeadingComponent],
  imports: [
    CommonModule,
    MatIconModule
  ],
  exports: [SubHeadingComponent]
})
export class SubHeadingModule { 
  static forRoot() {
    return {
      ngModule: SubHeadingModule
    };
  } 
 }
