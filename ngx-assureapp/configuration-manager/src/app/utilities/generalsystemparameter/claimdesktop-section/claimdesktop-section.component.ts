import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild, OnDestroy } from '@angular/core';
import { DxcLabelComponent } from '@dxc-technology/halstack-angular';
import { takeUntil } from 'rxjs/operators';
import { Subject } from 'rxjs';

@Component({
  selector: 'app-claimdesktop-section',
  templateUrl: './claimdesktop-section.component.html',
  styleUrls: ['./claimdesktop-section.component.scss']
})
export class ClaimdesktopSectionComponent implements OnInit, OnDestroy {
  @ViewChild('lbl_useCDTIntegration', {static: true}) useCDTIntegration: DxcLabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  getClaimDesk: Subject<boolean> = new Subject();
  constructor() { }

  ngOnInit() {
    if (this.parentFormGroup.get('useCDTIntegration').value) {
      this.parentFormGroup.get('cdtIntegrationURL').enable();
    } else {
      this.parentFormGroup.get('cdtIntegrationURL').disable();
    }

    this.parentFormGroup.get('useCDTIntegration').valueChanges.pipe(takeUntil(this.getClaimDesk)).subscribe((val) => {
      if (val) {
        this.useCDTIntegration.infoShow();
        this.parentFormGroup.get('cdtIntegrationURL').enable();
      } else {
        this.useCDTIntegration.infoHide();
        this.parentFormGroup.get('cdtIntegrationURL').disable();
      }
    });
  }
  ngOnDestroy(): void{
  this.getClaimDesk.next();
  this.getClaimDesk.complete();
  }

}
