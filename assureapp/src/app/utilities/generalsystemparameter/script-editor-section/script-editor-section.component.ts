import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-script-editor-section',
  templateUrl: './script-editor-section.component.html',
  styleUrls: ['./script-editor-section.component.scss']
})
export class ScriptEditorSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
