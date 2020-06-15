import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-view-post-section',
  templateUrl: './view-post-section.component.html',
  styleUrls: ['./view-post-section.component.scss']
})
export class ViewPostSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
