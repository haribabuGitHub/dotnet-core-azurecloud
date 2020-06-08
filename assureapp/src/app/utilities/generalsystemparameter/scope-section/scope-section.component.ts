import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-scope-section',
  templateUrl: './scope-section.component.html',
  styleUrls: ['./scope-section.component.scss']
})
export class ScopeSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  constructor() { }

  ngOnInit() {
  }

}
