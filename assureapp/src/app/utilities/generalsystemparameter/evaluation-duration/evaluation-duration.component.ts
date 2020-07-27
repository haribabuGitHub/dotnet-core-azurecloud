import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';

@Component({
  selector: 'app-evaluation-duration',
  templateUrl: './evaluation-duration.component.html',
  styleUrls: ['./evaluation-duration.component.scss']
})
export class EvaluationDurationComponent implements OnInit {
  isVisible = false;
  moduleName = '';
  activateValue = false;
  label = '';
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };

  constructor() { }

  ngOnInit() {
  }

}
