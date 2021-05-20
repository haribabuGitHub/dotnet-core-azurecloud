import { Component, OnInit, Input, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { LocalizationService } from './../helper.service';
import { List } from 'immutable';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { MessageService } from 'dxc-claims-lib';


@Component({
  selector: 'app-menu-item-section',
  templateUrl: './menu-item-section.component.html',
  styleUrls: ['./menu-item-section.component.scss']
})
export class MenuItemSectionComponent implements OnInit {

  @Input() parentFormGroup: FormGroup;
  @Input() resources: any;
  @Input() onLoad: boolean;
  @Input() updatePermission: boolean;
  getMenuSubscription: Subject<boolean> = new Subject();
  getMenuSubscriptionSecond: Subject<boolean> = new Subject();
  getMenuSubscriptionThird: Subject<boolean> = new Subject();

  languageList:List<any>;
  menuResourceTypeList:List<any>;
  resourceInstance: any;

  constructor(private helper: LocalizationService,private messageService: MessageService,) { }

  ngOnInit() 
  {
    this.helper.resourceItemOptions = 2;
    this.helper.resourceTypeOptions = 10;
    this.parentFormGroup.get('selectedMenuResourceType').setValue(10);
    this.helper.getMenuResource(this.helper.languageCodeOptions.toString(), 10)
    .pipe(takeUntil(this.getMenuSubscription))
    .subscribe((response) => {
      this.helper.claimsForm.controls.menuResource.patchValue(response);
    });
  }

  ngOnChanges(changes: SimpleChanges) {
    if (changes.onLoad && (changes.onLoad.currentValue !== changes.onLoad.previousValue)) {
      this.languageList = this.helper.languageOptions;
      this.menuResourceTypeList = this.helper.menuTypeListOptions;
    }
  }

  loadLangResource(selectedLanguage)
  {
    this.helper.languageCodeOptions = selectedLanguage;
    this.helper.getMenuResource(selectedLanguage.toString(), this.helper.resourceTypeOptions)
    .pipe(takeUntil(this.getMenuSubscriptionSecond))
    .subscribe((response) => {
      this.helper.claimsForm.controls.menuResource.patchValue(response);
    });
  }

  loadMenuTypeResources(selectedValue){
    this.helper.resourceTypeOptions = selectedValue;
    this.helper.getMenuResource( this.helper.languageCodeOptions.toString(), selectedValue)
    .pipe(takeUntil(this.getMenuSubscriptionThird))
    .subscribe((response) => {
      this.helper.claimsForm.controls.menuResource.patchValue(response);
    });
  }

  saveMenuResource(){
    this.resourceInstance = {};
    this.resourceInstance.languageId = this.helper.languageCodeOptions;
    this.resourceInstance.resourceValue = this.helper.claimsForm.controls.menuResource.value;
    if (this.helper.claimsForm.dirty) {
    this.helper.saveLocalaizationResource(this.helper.languageCodeOptions.toString(), 2, this.helper.resourceTypeOptions, this.resourceInstance)
    .subscribe((response) => {
      if(response !== undefined && response !== null &&
        response.errors !== undefined && (response.errors === null ||
          response.errors.length === 0)){
            this.helper.claimsForm.markAsPristine();
            this.helper.claimsForm.markAsUntouched();
            this.messageService.Success(this.resources.lblSavedSuccessfullyMsg.description);
      }
    });
    }
  }

  ngOnDestroy() {
    this.getMenuSubscription.next(true);
    this.getMenuSubscription.complete();
    this.getMenuSubscriptionSecond.next(true);
    this.getMenuSubscriptionSecond.complete();
    this.getMenuSubscriptionThird.next(true);
    this.getMenuSubscriptionThird.complete();
  }

}
