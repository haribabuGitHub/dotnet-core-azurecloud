import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-lob-section',
  templateUrl: './lob-section.component.html',
  styleUrls: ['./lob-section.component.scss']
})
export class LobSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  constructor() { }

  ngOnInit() {
  }

}
