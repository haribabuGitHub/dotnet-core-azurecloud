import { GeneralsystemparameterService } from './../helper.service';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-data-colection-section',
  templateUrl: './data-colection-section.component.html',
  styleUrls: ['./data-colection-section.component.scss']
})
export class DataColectionSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  licenceOptions: List<any>;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.licenceOptions = this.helper.getLicenceOptions();

  }

}
