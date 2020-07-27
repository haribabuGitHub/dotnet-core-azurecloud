import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-temp-access',
  templateUrl: './temp-access.component.html',
  styleUrls: ['./temp-access.component.scss']
})
export class TempAccessComponent implements OnInit , OnChanges{
  isVisible = false;
  moduleName = '';
  activateValue = false;
  label = '';
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };

  licenceOptions: List<any>;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.licenceOptions = this.helper.licenceOptions;
    }
  }

}
