import { Component, ContentChild, OnInit, AfterContentInit } from '@angular/core';
import { ControlContainer, FormGroup } from '@angular/forms'
import { RouteNavigationService } from '../services/route-navigation.service';

@Component({
  selector: 'modal-form',
  template: `
    <ng-content></ng-content>
  `
})
export class ModalFormComponent implements OnInit, AfterContentInit {

  @ContentChild(ControlContainer, { static: true }) formGroup: FormGroup;

  constructor(private routeNavigationService: RouteNavigationService) { }

  ngOnInit(): void {
    console.log(this.formGroup.value); // null
  }

  ngAfterContentInit() {
    console.log(this.formGroup.value); // {firstName: "", lastName: ""}
    console.log(this.formGroup.dirty);
    console.log(Object.getOwnPropertyNames(this.formGroup)); // seems correct?
    this.formGroup.valueChanges.subscribe(() => {
      debugger;
      this.routeNavigationService.setFormCtrl(this.formGroup);
      console.groupCollapsed('value change');
      console.log('value', this.formGroup.value);
      console.log('valid', this.formGroup.valid);
      console.log('dirty', this.formGroup.dirty);
      console.groupEnd()

    })
  }
}
