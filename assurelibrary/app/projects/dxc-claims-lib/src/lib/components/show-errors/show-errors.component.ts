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

  private errorMessages =
    (key: string, params?: { [key: string]: string }): string => {
      let msg = '';

      switch (key) {
        case 'required':
          msg = 'This field is required';
          break;
        case 'minlength':
          msg = 'The min number of characters is ' + params.requiredLength;
          break;
        case 'maxlength':
          msg = 'The max allowed number of characters is ' + params.requiredLength;
          break;
        case 'pattern':
          msg = 'The required pattern is: ' + params.requiredPattern;
          break;
        case 'invalidNumber':
          msg = 'Invalid Number';
          break;
        case 'countryCity':
          msg = params.message;
          break;
        case 'uniqueName':
          msg = params.message;
          break;
        case 'telephoneNumbers':
          msg = params.message;
        default:
          break;
      }
      return msg
    };

  @Input()
  private control: AbstractControlDirective | AbstractControl;
@Optional() @Input() fieldname : string;
@Optional()  @Input() pagevalidations : any;

  shouldShowErrors(): boolean {
    return this.control &&
      this.control.errors &&
      (this.control.dirty || this.control.touched);
  }

  listOfErrors = (): string[] => {
    return Object.keys(this.control.errors)
      .map(field => this.getMessage(field, this.control.errors[field]));
  }

  private getMessage(type: string, params: any) {
    return this.errorMessages(type, params);
  }

}
