import { FormBuilder } from '@angular/forms';
import { FormGroup } from '@angular/forms';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-editor',
  templateUrl: './editor.component.html',
  styleUrls: ['./editor.component.scss']
})
export class EditorComponent implements OnInit {
  value = 'tetstsss';
  public claimsForm: FormGroup;
  disabled = true;
  constructor(private fb: FormBuilder) { }

  ngOnInit() {
    this.claimsForm = this.fb.group({ value: 'himaaa' })
  }

  onchange = () => {
    debugger;
  }


}
