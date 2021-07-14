import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';

@Component({
  selector: 'app-automated-work-dist-section',
  templateUrl: './automated-work-dist-section.component.html',
  styleUrls: ['./automated-work-dist-section.component.scss']
})
export class AutomatedWorkDistSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  constructor(private helper: LobparametersetupService) { }

  ngOnInit() {
  }

}
