import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';

@Component({
  selector: 'app-deductibles-mapping-section',
  templateUrl: './deductibles-mapping-section.component.html',
  styleUrls: ['./deductibles-mapping-section.component.scss']
})
export class DeductiblesMappingSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  constructor(private helper: LobparametersetupService) { }

  ngOnInit() {
  }

}
