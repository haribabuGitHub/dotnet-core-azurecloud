import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-payee-section',
  templateUrl: './payee-section.component.html',
  styleUrls: ['./payee-section.component.scss']
})
export class PayeeSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  
  constructor() { }

  ngOnInit() {
  }

  onChange = () => { };

  onNumberChange = (name, value) => {
    if (value !== '') {
      value = parseInt(value);
    }

    if (name === 'maxPayees') {
      if (value == '' || value < 1) {
        this.parentFormGroup.get('maxPayees').setValue(1);
      }
      else if (value > 99999) {
        this.parentFormGroup.get('maxPayees').setValue(99999);
      }
      else {
        this.parentFormGroup.get('maxPayees').setValue(value);
      }
    }
  }
}
