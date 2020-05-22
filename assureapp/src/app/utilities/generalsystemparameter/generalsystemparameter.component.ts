import { Component, OnInit } from '@angular/core';
import { List } from 'immutable';
import { FormBuilder, FormGroup } from '@angular/forms';

@Component({
  selector: 'app-generalsystemparameter',
  templateUrl: './generalsystemparameter.component.html',
  styleUrls: ['./generalsystemparameter.component.scss']
})
export class GeneralsystemparameterComponent implements OnInit {
  section: List<any>;
  constructor(private fb: FormBuilder) { }
  generalsettingForm = this.fb.group({
    name: [''],
  });
  ngOnInit() {
    this.section = List<any>([
      { name: 'amalisetting', title: 'Amali Settings' },
      { name: 'claimsetting', title: 'Claim Settings' },
      { name: 'datacollectionsetting', title: 'Data Collection Settings' },
      { name: 'emailsetting', title: 'E-Mail Settings' },
      { name: 'notesetting', title: 'Enhanced Notes Settings' },
      { name: 'eventsetting', title: 'Event Settings' },
      { name: 'eventsetting', title: 'Executive Summary settings' },
      { name: 'eventsetting', title: 'Financial History Evaluation Date' },
      { name: 'eventsetting', title: 'General Settings' },
      { name: 'eventsetting', title: 'Maintenance Settings' },
      { name: 'eventsetting', title: 'OFAC  Settings' },
      { name: 'eventsetting', title: 'Security Settings' },
      { name: 'eventsetting', title: 'Third Party Interface Settings' },
      { name: 'eventsetting', title: 'Utilities Settings' },
      { name: 'eventsetting', title: 'Viewpost Settings' },
      { name: 'eventsetting', title: 'Xybion MBR' },
      { name: 'eventsetting', title: 'Utilities Settings' }
    ]);


    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
    this.section.push();
  }

  selectedSection = (item) => {
    console.log(item);
  }
  onChange = () => {

  }
}
