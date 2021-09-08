import { GeneralsystemparameterService } from './../helper.service';
import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, SimpleChanges, OnChanges, ViewChild, OnDestroy } from '@angular/core';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-maintenancesection',
  templateUrl: './maintenancesection.component.html',
  styleUrls: ['./maintenancesection.component.scss']
})
export class MaintenancesectionComponent implements OnInit, OnChanges, OnDestroy {
  @ViewChild('lbl_useMultipleAddresses', {static: true}) useMultipleAddresses: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  UseMultipleAddresses: Subject<boolean> = new Subject();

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

    this.parentFormGroup.get('useMultipleAddresses').valueChanges.pipe(takeUntil(this.UseMultipleAddresses)).subscribe((val) => {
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
  ngOnDestroy(): void{
    this.UseMultipleAddresses.next();
    this.UseMultipleAddresses.complete();
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.orghLevel = this.helper.orghLevelOptions;
    }
  }

}
