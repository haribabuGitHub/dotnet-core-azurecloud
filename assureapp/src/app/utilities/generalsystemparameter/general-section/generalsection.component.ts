import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-generalsection',
  templateUrl: './generalsection.component.html',
  styleUrls: ['./generalsection.component.scss']
})
export class GeneralsectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
    this.parentFormGroup.get('multipleInsurer').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('multipleReInsurer').enable();
      } else {
        this.parentFormGroup.get('multipleReInsurer').setValue(false);
        this.parentFormGroup.get('multipleReInsurer').disable();
      }
    });
  }

}
