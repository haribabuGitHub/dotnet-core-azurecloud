import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges } from '@angular/core';

@Component({
  selector: 'app-data-colection-section',
  templateUrl: './data-colection-section.component.html',
  styleUrls: ['./data-colection-section.component.scss']
})
export class DataColectionSectionComponent implements OnInit, OnChanges {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  @Input() onLoad: boolean;

  licenceOptions: List<any>;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {

  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.licenceOptions = this.helper.licenceOptions;
    }
  }
  onChange = () => {

  }
}
