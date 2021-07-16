import { Component, OnInit, Input } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { Subscription} from 'rxjs'

import { DxcConfirmationDialogService } from '@dxc-technology/halstack-angular';

@Component({
  selector: 'app-void-section',
  templateUrl: './void-section.component.html',
  styleUrls: ['./void-section.component.scss']
})
export class VoidSectionComponent implements OnInit {
  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;

  allowVoidClearedPmtsSubscription:Subscription;
  
  constructor(private confirmationDialogService: DxcConfirmationDialogService) { }

  ngOnInit() {
    this.allowVoidClearedPmtsSubscription = this.parentFormGroup.get('allowVoidClearedPmts').valueChanges.subscribe((val) => {
      if (val) {
        const options = {
          title: this.resources.confirmHeaderText.description,
          message: this.resources.confirmMsg.description,
          cancelText: this.resources.cancelText.description,
          confirmText: this.resources.confirmText.description
        };
        this.confirmationDialogService.confirm(options);
        this.confirmationDialogService.confirmed().subscribe(confirmed => {
          if (confirmed) {
            this.parentFormGroup.get('allowVoidClearedPmts').setValue(true, {onlySelf: true, emitEvent: false});
          }else{
            this.parentFormGroup.get('allowVoidClearedPmts').setValue(false);
          }
        });
      }
    });
  }

  onChange = () => { };

  ngOnDestroy() {
    this.allowVoidClearedPmtsSubscription.unsubscribe();
  }

}
