import { Component, Input, OnInit } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { OccurenceParameterService } from '../helper.service';

@Component({
  selector: 'app-facility-info-section',
  templateUrl: './facility-info-section.component.html',
  styleUrls: ['./facility-info-section.component.scss']
})
export class FacilityInfoSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() onLoad: boolean;
  @Input() resources: any;

  constructor(private helper: OccurenceParameterService) { }

  ngOnInit(): void {
  }

}

