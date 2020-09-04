import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';
import { ConfigurationsetupService } from 'dxc-claims-lib';

@Component({
  selector: 'app-employee-work-shift-section',
  templateUrl: './employee-work-shift-section.component.html',
  styleUrls: ['./employee-work-shift-section.component.scss']
})
export class EmployeeWorkShiftSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  timeFormat: string = '12';
  constructor(
    private config: ConfigurationsetupService) { }

  ngOnInit() {
    if(this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.userlocal){
     this.timeFormat = (this.config.configservice.Settings.userlocal as unknown as {[key: string]: string}).timeFormat;
    }
  }

}
