import { Component, Input, Optional } from '@angular/core';
import { AbstractControlDirective, AbstractControl } from '@angular/forms';

@Component({
  selector: 'show-errors',
  template: `
   <ul *ngIf="shouldShowErrors()">
     <li style="color: red" *ngFor="let error of listOfErrors()">{{error}}</li>
   </ul>
 `,
})
export class ShowErrorsComponent {

   
  @Input()
  private control: AbstractControlDirective | AbstractControl;
  
  @Optional() @Input() fieldname: string;
  @Optional() @Input() errormessages: any;
  @Optional() @Input() gridGlobalRequiredValidation: string;
  shouldShowErrors(): boolean {
    return this.control &&
      this.control.errors &&
      (this.control.dirty || this.control.touched);
  }

  listOfErrors(): string[] {
    return Object.keys(this.control.errors)
      .map(field => this.getMessage(field, this.control.errors[field]));
  }

  private getMessage(type: string, params: any) {

    if (this.errormessages['validate'+this.fieldname]) {
      return this.errormessages['validate'+this.fieldname];
    }
    else {
      return this.gridGlobalRequiredValidation ;
    } 
  }
}
