import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input, ViewChild } from '@angular/core';
import { LabelComponent } from 'dxc-claims-lib/lib/components/label/label.component';

@Component({
  selector: 'app-claimdesktop-section',
  templateUrl: './claimdesktop-section.component.html',
  styleUrls: ['./claimdesktop-section.component.scss']
})
export class ClaimdesktopSectionComponent implements OnInit {
  @ViewChild('lbl_useCDTIntegration', {static: true}) useCDTIntegration: LabelComponent;
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  constructor() { }

  ngOnInit() {
    if (this.parentFormGroup.get('useCDTIntegration').value) {
      this.parentFormGroup.get('cdtIntegrationURL').enable();
    } else {
      this.parentFormGroup.get('cdtIntegrationURL').disable();
    }

    this.parentFormGroup.get('useCDTIntegration').valueChanges.subscribe((val) => {
      if (val) {
        this.useCDTIntegration.infoShow();
        this.parentFormGroup.get('cdtIntegrationURL').enable();
      } else {
        this.useCDTIntegration.infoHide();
        this.parentFormGroup.get('cdtIntegrationURL').disable();
      }
    });
  }

}
