import { Component, OnInit, Input, ViewChild, OnDestroy } from '@angular/core';
import { FormBuilder, FormGroup } from '@angular/forms';
import { MatTabGroup } from '@angular/material/tabs';
import { OccurenceParameterService } from './helper.service';
import { MessageService, DxcResizeService, ConfigurationsetupService, Button } from '@dxc-technology/halstack-angular';
import { Subject, Subscription} from 'rxjs'
import { List } from 'immutable';
import { delay, takeUntil } from 'rxjs/operators';

enum Tab {
  facilityinformation,
  eventconfiguration
}

@Component({
  selector: 'app-occurenceparameter',
  templateUrl: './occurenceparameter.component.html',
  styleUrls: ['./occurenceparameter.component.scss'],
  providers: [OccurenceParameterService]
})
export class OccurenceparameterComponent implements OnInit,OnDestroy {
  @Input() functionToCall: Function;
  @ViewChild('tabs', {static: false}) tabs: MatTabGroup;

  public claimsForm: FormGroup;
  lblheader: string = '';
  resources: any;
  toolbarList: List<Button>;
  resourceSubscription:Subject<boolean> = new Subject();
  tabList = Tab;
  searchTerm = '';
  searchConfig = { separateWordSearch: false };
  isformValid = true;
  isFormDataLoaded = false;
  SectionList: List<any>;
  currentSelectionSection: any;
  selectedSectionName = '';
  hideSection = false;
  size;
  private options:any;
  private currentSubSection:any;
  constructor(private fb: FormBuilder, private helper: OccurenceParameterService, private messageService: MessageService, private config: ConfigurationsetupService, 
    private resizeSvc: DxcResizeService) { 
      this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.size = x;
        if (x >= 2) {
          this.hideSection = false;
        } else {
          this.hideSection = true;
        }
      });
    }

    changedisplay = () => {
      this.hideSection = !this.hideSection;
    }

  ngOnInit() {
    this.claimsForm = this.helper.createFormBuilder();
    this.helper.getResource().pipe(takeUntil(this.resourceSubscription))
    .subscribe((response) => {
    this.resources = response._embedded.pageResources;
    this.lblheader = response._embedded.pageResources.lblOccurenceParameterHeading.description;
    this.bindControlOptions(this.resources);
    this.options = {
      title: this.config.configservice.Resources.confirmation?.description,
      message: this.config.configservice.Resources.crudGridReloadConfirmationMsg?.description,
      cancelText: this.config.configservice.Resources.cancelButtonText?.description,
      confirmText: this.config.configservice.Resources.okayButtonText?.description?.toUpperCase()
    };
    });
    this.helper.getSettings().pipe(takeUntil(this.resourceSubscription)).
    subscribe((response) => {
      if (response._options && response._options.links) {
        this.toolbarList = List();
        let counter = 1;
        response._options.links.forEach(link => {
          link.hidden = link.rel?.toLowerCase() != 'save'; 
          link.label = this.config.configservice.Resources?.save.description,
          link.iconName = link.rel?.toLowerCase();
          link.order = counter++;
          this.toolbarList = this.toolbarList.push(link);
        });
      }
      this.helper.setFormBuilder(response);
      this.isFormDataLoaded = true
    });

  }


  bindControlOptions = (resource: { [key: string]: string }) => {
    this.SectionList = this.helper.getSectionList(resource);
    this.currentSelectionSection = this.SectionList.get(0);
    this.selectedSectionName = this.currentSelectionSection.name;
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }

  submit = (action) => {
    if (this.claimsForm.dirty) {

        this.postForm();
      }
  }


  private postForm(){
    if (this.claimsForm.invalid) {
      Object.keys(this.claimsForm.controls).forEach((key) => {
        if (this.claimsForm.controls[key].status !== 'VALID' && this.claimsForm.controls[key].errors != null) {
          if (this.claimsForm.controls[key].errors.required) {
            this.isformValid = false;
          }
        }
      });

      if (!this.isformValid) {
        this.messageService.Error(this.config.configservice.Resources.mandatoryFieldValidationUX?.description);
        return false;
      }
    }
    const setting = this.claimsForm.getRawValue();
    this.helper.save(setting).pipe(takeUntil(this.resourceSubscription)).
    subscribe((response) => {
      if (response !== undefined && response !== null && response.errors !== undefined && (response.errors === null || response.errors.length === 0)) 
      {
          this.claimsForm.markAsPristine();
          this.claimsForm.markAsUntouched();
          this.messageService.Success(this.resources.saveSuccessMsg.description);
      }
    });



  }

  setFormBuilder(value) {
    this.claimsForm.setValue(value);
  }

  selectedSection = (item) => {
    this.selectedSectionName = item.name;
    this.currentSubSection = item;
    this.searchTerm = '';
    if (this.size < 2) { this.hideSection = true; }
  }

  ngOnDestroy() {
    this.resourceSubscription.next(true);
    this.resourceSubscription.complete();

  }
}
