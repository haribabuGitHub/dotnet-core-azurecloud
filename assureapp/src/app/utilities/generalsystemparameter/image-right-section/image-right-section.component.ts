import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-image-right-section',
  templateUrl: './image-right-section.component.html',
  styleUrls: ['./image-right-section.component.scss']
})
export class ImageRightSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
  }

}
