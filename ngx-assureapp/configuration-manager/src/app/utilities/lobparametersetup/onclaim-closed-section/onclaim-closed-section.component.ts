import { Component, OnInit, Input, OnChanges, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import {LobparametersetupService} from './../helper.service';

@Component({
  selector: 'app-onclaim-closed-section',
  templateUrl: './onclaim-closed-section.component.html',
  styleUrls: ['./onclaim-closed-section.component.scss']
})
export class OnclaimClosedSectionComponent implements OnInit {
  closeReserveOptionsList : any;

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  constructor(private helper: LobparametersetupService) { }

  ngOnInit() {
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.closeReserveOptionsList = this.helper.claimClosedOptions;
    }
  }

}
