import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild } from '@angular/core';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

@Component({
  selector: 'app-maintenancesection',
  templateUrl: './maintenancesection.component.html',
  styleUrls: ['./maintenancesection.component.scss']
})
export class MaintenancesectionComponent implements OnInit, OnChanges {
  @ViewChild('lbl_useMultipleAddresses', {static: true}) useMultipleAddresses: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  orghLevel: any;

  constructor(private helper: GeneralsystemparameterService) { }

  ngOnInit() {

    if(this.parentFormGroup.get('useMultipleAddresses').value){
      this.parentFormGroup.get('addModifyAddress').enable();
    }

    else
    {
      this.parentFormGroup.get('addModifyAddress').setValue(false);
      this.parentFormGroup.get('addModifyAddress').disable();
    }

    this.parentFormGroup.get('useMultipleAddresses').valueChanges.subscribe((val) => {
      if (val !== undefined && val) {
        this.useMultipleAddresses.infoShow();
        this.parentFormGroup.get('addModifyAddress').enable();
      } else {
        this.useMultipleAddresses.infoHide();
        this.parentFormGroup.get('addModifyAddress').setValue(false);
        this.parentFormGroup.get('addModifyAddress').disable();
      }
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.orghLevel = this.helper.orghLevelOptions;
    }
  }

}
