import { FormGroup } from '@angular/forms';
import { Component, OnInit, Input } from '@angular/core';

@Component({
  selector: 'app-claimdesktop-section',
  templateUrl: './claimdesktop-section.component.html',
  styleUrls: ['./claimdesktop-section.component.scss']
})
export class ClaimdesktopSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: { [key: string]: string };
  constructor() { }

  ngOnInit() {
    if (this.parentFormGroup.get('useCDTIntegration').value) {
      this.parentFormGroup.get('cdtIntegrationURL').enable();
    } else {
      this.parentFormGroup.get('cdtIntegrationURL').disable();
    }

    this.parentFormGroup.get('useCDTIntegration').valueChanges.subscribe((val) => {
      if (val) {
        this.parentFormGroup.get('cdtIntegrationURL').enable();
      } else {
        this.parentFormGroup.get('cdtIntegrationURL').disable();
      }
    });
  }

}
