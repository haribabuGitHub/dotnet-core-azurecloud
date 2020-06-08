import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-maintenancesection',
  templateUrl: './maintenancesection.component.html',
  styleUrls: ['./maintenancesection.component.scss']
})
export class MaintenancesectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  orghLevel: any;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {
    this.orghLevel = this.helper.getOrghLevelOptions();
    this.parentFormGroup.get('useMultipleAddresses').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.parentFormGroup.get('addModifyAddress').enable();
      } else {
        this.parentFormGroup.get('addModifyAddress').setValue(false);
        this.parentFormGroup.get('addModifyAddress').disable();
      }
    });
  }

}
