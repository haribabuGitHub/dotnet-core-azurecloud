import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-free-text-section',
  templateUrl: './free-text-section.component.html',
  styleUrls: ['./free-text-section.component.scss']
})
export class FreeTextSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  orghLevel: any;
  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.orghLevel = this.helper.getOrghLevelOptions();
  }

}
