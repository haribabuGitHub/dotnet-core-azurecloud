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
    this.formGroup.valueChanges.subscribe(() => {
      this.routeNavigationService.setFormCtrl(this.formGroup);
    });
  }
}
