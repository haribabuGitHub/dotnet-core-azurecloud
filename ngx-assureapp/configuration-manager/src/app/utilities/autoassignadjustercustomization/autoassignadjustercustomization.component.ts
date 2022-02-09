import { Component, Input, OnDestroy, OnInit } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { Button, ConfigurationsetupService, DxcConfirmationDialogService, MessageService } from '@dxc-technology/halstack-angular';
import { List } from 'immutable';
import { Subscription } from 'rxjs';
import { take } from 'rxjs/operators';
import { AutoAssignAdjusterCustomizationService } from './helper.service';

@Component({
  selector: 'app-autoassignadjustercustomization',
  templateUrl: './autoassignadjustercustomization.component.html',
  styleUrls: ['./autoassignadjustercustomization.component.scss'],
  providers: [AutoAssignAdjusterCustomizationService]
})
export class AutoassignadjustercustomizationComponent implements OnInit, OnDestroy {
  @Input() onLoad: boolean;
  public claimsForm: FormGroup;
  toolbarList: List<Button>;
  resources: any;
  pageData: any;
  dataSubscription: Subscription;
  saveSubscription: Subscription;
  resourceSubscription: Subscription;
  lblHeader: string = '';
  lblLOB: string = '';
  lblDepartments: string = '';
  lblClaimType: string = '';
  lblJurisdiction: string = '';
  lblForceWorkItems: string = '';
  lblWorkItems: string = '';
  lblSkipWorkItems: string = '';
  lblCurrentlyAvailable: string = '';
  lblSameCriteria: string = '';
  searchTerm = '';

  constructor(public fb: FormBuilder, private config: ConfigurationsetupService, private messageService: MessageService, private autoAssignAdjusterCustomizationService: AutoAssignAdjusterCustomizationService) {

  }

  ngOnDestroy(): void {
    this.saveSubscription?.unsubscribe();
    this.resourceSubscription?.unsubscribe();
    this.dataSubscription?.unsubscribe();
  }

  ngOnInit() {
    this.claimsForm = this.createFormBuilder();
    this.toolbarList = List([{ rel: 'SAVE', title: 'Save', iconName: 'save', order: 1 }]);

    this.resourceSubscription = this.autoAssignAdjusterCustomizationService.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
    });

    return this.autoAssignAdjusterCustomizationService.autoAssignAdjCustom().subscribe((response: any) => {
      if (response._options && response._options.links) {
        this.toolbarList = List();
        let counter = 1;
        response._options.links.forEach(link => {
          link.hidden = link.rel?.toLowerCase() != 'save'; link.label = this.config.configservice.Resources?.save.description,
          link.iconName = link.rel?.toLowerCase();
          link.order = counter++;
          this.toolbarList = this.toolbarList.push(link);
        });
      };
      if (response._embedded && response._embedded.autoAssignAdjusterCustomization) {
        this.setFormBuilder(response._embedded.autoAssignAdjusterCustomization[0]);
      }
    });
  }

  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      lob: [false],
      departments: [false],
      claimType: [false],
      jurisdiction: [false],
      forceWorkItems: [false],
      workItems: [false],
      skipWorkItems: [false],
      currentlyAvailable: [false],
      separateSameCriteria: [false],
    });
  }

  setFormBuilder(value) {
    this.claimsForm.patchValue(value);
  }

  toolbarClick($event) {
    if ($event?.rel == 'SAVE' && this.claimsForm.dirty) {
      this.saveSubscription = this.autoAssignAdjusterCustomizationService.save(this.claimsForm.getRawValue()).pipe(take(1)).subscribe((data: any) => {
        this.claimsForm.markAsPristine();
        this.claimsForm.markAsUntouched();
        this.messageService.Success(this.resources.lblSaveSuccess?.description);
      });
  }
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }

}
