import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';

@Component({
  selector: 'app-policy-tracking-section',
  templateUrl: './policy-tracking-section.component.html',
  styleUrls: ['./policy-tracking-section.component.scss']
})
export class PolicyTrackingSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;

  constructor() { }

  ngOnInit() {
  }

}
