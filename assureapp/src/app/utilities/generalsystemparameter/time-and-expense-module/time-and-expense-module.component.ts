import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-time-and-expense-module',
  templateUrl: './time-and-expense-module.component.html',
  styleUrls: ['./time-and-expense-module.component.scss']
})
export class TimeAndExpenseModuleComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  bankOptions: List<any>;
  rateOrgLevel: List<any>;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
  }


  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.bankOptions = this.helper.bankAccountOption;
      this.rateOrgLevel = this.helper.orghLevelOptions;
    }
  }

  onChange = () => {

  }

}
