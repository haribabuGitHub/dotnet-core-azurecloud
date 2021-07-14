import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';

@Component({
  selector: 'app-deductible-options-section',
  templateUrl: './deductible-options-section.component.html',
  styleUrls: ['./deductible-options-section.component.scss']
})
export class DeductibleOptionsSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  constructor(private helper: LobparametersetupService) { }

  ngOnInit() {
  }

  changetoUpperCase(name) {
   this.parentFormGroup.get(name).setValue(this.parentFormGroup.get(name).value.toUpperCase());
  }

}
