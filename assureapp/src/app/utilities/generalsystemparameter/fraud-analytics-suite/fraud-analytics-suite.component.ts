import { GeneralsystemparameterService } from './../helper.service';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-fraud-analytics-suite',
  templateUrl: './fraud-analytics-suite.component.html',
  styleUrls: ['./fraud-analytics-suite.component.scss']
})
export class FraudAnalyticsSuiteComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  fasSystemList: any;
  fasFileLocationList: any;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
  }


  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.fasSystemList = this.helper.fasSystemOption;
      this.fasFileLocationList = this.helper.fasFileLocationOption;
    }
  }
}
