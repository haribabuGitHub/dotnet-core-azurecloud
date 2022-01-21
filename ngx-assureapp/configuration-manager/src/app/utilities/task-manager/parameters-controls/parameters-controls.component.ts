import { Component, Input, OnInit } from '@angular/core';
import { FormGroup, FormControl } from '@angular/forms';
import { Subject } from 'rxjs';
import { take, takeUntil } from 'rxjs/operators';

@Component({
  selector: 'app-parameters-controls',
  templateUrl: './parameters-controls.component.html',
  styleUrls: ['./parameters-controls.component.scss']
})
export class ParametersControlsComponent implements OnInit {

  @Input('parentFormGroup') parentFormGroup: FormGroup;
  @Input('heading') heading: string = '';
  @Input('resources') resources: any;

  subscriptions: Subject<boolean> = new Subject();
  moduleName: string = '';
  constructor() { }

  ngOnInit(): void {
    this.parentFormGroup.get('systemModuleName').valueChanges.pipe(takeUntil(this.subscriptions)).subscribe(value => {
      this.moduleName = value;
    });
  }

}
