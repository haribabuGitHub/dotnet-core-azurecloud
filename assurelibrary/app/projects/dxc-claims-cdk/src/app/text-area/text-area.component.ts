import { FormBuilder, FormGroup } from '@angular/forms';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-text-area1',
  templateUrl: './text-area.component.html',
  styleUrls: ['./text-area.component.scss']
})
export class TextAreaComponent1 implements OnInit {
  value = 'tetstsss';
  public claimsForm: FormGroup;
  constructor(private fb: FormBuilder) { }

  ngOnInit() {
    this.claimsForm = this.fb.group({ value: 'tets' });
  }

}
