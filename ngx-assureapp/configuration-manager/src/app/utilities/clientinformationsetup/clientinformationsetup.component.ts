import { MessageService, DxcResizeService, ConfigurationsetupService, DxcConfirmationDialogService, Button } from '@dxc-technology/halstack-angular';
import { MatTabGroup } from '@angular/material/tabs';
import { Component, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { List } from 'immutable';
import { FormGroup } from '@angular/forms';
import { delay, take } from 'rxjs/operators';
import { ClientInformationSetupService } from './helper.service';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-clientinformationsetup',
  templateUrl: './clientinformationsetup.component.html',
  styleUrls: ['./clientinformationsetup.component.scss'],
  providers: [ClientInformationSetupService]
})

export class ClientinformationsetupComponent implements OnInit, OnDestroy {
  @ViewChild('sectionwithcrudgrid', { static: false }) sectionWithCrudGrid: any;
  @ViewChild('tabs', { static: false }) tabs: MatTabGroup;
  addRequired: boolean;
  resources: any;
  toolbarList: List<Button>;
  isformValid = true;
  isFormDataLoaded = false;
  getInformationSubscription: Subscription;
  saveInformationSubscription: Subscription;
  getResourcesSubscription: Subscription;
  clientInformationList: List<any>;
  tabList;
  currentSelectionTab = '';
  currentSelectionSection;
  selectedSectionName = '';
  visible = false;
  size;
  isUpdatePermission: boolean;
  hideSection = false;
  searchTerm = '';
  searchConfig = { separateWordSearch: false };
  private currentSubSection: any;
  private options: any;
  @ViewChild(MatTabGroup, { static: false }) tabGroup: MatTabGroup;
  public claimsForm: FormGroup;

  constructor(private helper: ClientInformationSetupService,
    private messageService: MessageService,
    private config: ConfigurationsetupService,
    private resizeSvc: DxcResizeService,
    private DxcConfirmationDialogService: DxcConfirmationDialogService
  ) {    
    this.claimsForm = this.helper.createFormBuilder();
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
    this.isUpdatePermission = false;
  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }

  ngOnInit() {
    this.toolbarList = List<Button>([{ rel: 'SAVE', title: 'Save', iconName: 'save', order: 1 }]);
    this.getResourcesSubscription = this.helper.getResource().pipe(take(1)).subscribe((data: any) => {
      this.resources = data._embedded.pageResources;
      this.getInformationSubscription = this.helper.getInformation().pipe(take(1)).subscribe((response: any) => {
        this.bindControlOptions(this.resources);
        this.helper.setFormBuilder(response);
        if (response._options && response._options.links) {
          this.toolbarList = List();
          let counter = 1;
          response._options.links.forEach(link => {
            link.hidden = link.rel?.toLowerCase() != 'save';
            link.iconName = link.rel?.toLowerCase();
            link.label = this.config.configservice.Resources?.save?.description,
            link.order = counter++;
            this.toolbarList = this.toolbarList.push(link);
          });

          const filteredValue = response._options.links.filter((x) => (x.rel.toLowerCase() === "save"));
          if (filteredValue.length > 0) {
            this.isUpdatePermission = true;
          }
        }

        this.isFormDataLoaded = true;
        this.options = {
          title: this.config.configservice.Resources.confirmation?.description,
          message: this.config.configservice.Resources.crudGridReloadConfirmationMsg?.description,
          cancelText: this.config.configservice.Resources.cancelButtonText?.description,
          confirmText: this.config.configservice.Resources.okayButtonText?.description
        };
      });
    });


    this.visible = true;
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }

  submit = (action) => {
    if (this.claimsForm.dirty) {
      if (this.claimsForm.invalid) {
        const controlKeys = Object.keys(this.claimsForm.controls);
        for (let i = 0; i < controlKeys.length; i++) {
          if (this.claimsForm.controls[controlKeys[i]].status !== 'VALID'
            && this.claimsForm.controls[controlKeys[i]].errors != null) {
            console.log(this.claimsForm.controls[controlKeys[i]]['options']);
            if (this.claimsForm.controls[controlKeys[i]].errors.required) {
              this.isformValid = false;
              this.messageService.Error(this.config.configservice.Resources.mandatoryFieldValidationUX?.description, '', controlKeys[i]);
              const currentTabSelection = this.helper.tabSectionFocus(controlKeys[i]);
              setTimeout(() => {
                this.currentSelectionSection = currentTabSelection;
                this.selectedSectionName = currentTabSelection.name;
              }, 100);
              return false;
              break;
            }
          }
        }
      }

      const isValidFormObj: any = this.helper.validateform(this.claimsForm, this.resources, this.tabGroup);
      if (!isValidFormObj.isValidForm) {
        setTimeout(() => {
          this.currentSelectionSection = isValidFormObj.currentSelection;
          this.selectedSectionName = isValidFormObj.currentSelection.name;
        }, 100);
        return false;
      }

      const setting = this.claimsForm.getRawValue();
      this.saveInformationSubscription = this.helper.saveInformation(setting).subscribe((response) => {
        if (response !== undefined && response !== null &&
          response.errors !== undefined && (response.errors === null ||
            response.errors.length === 0)) {
          this.claimsForm.markAsPristine();
          this.claimsForm.markAsUntouched();
          this.messageService.Success(this.resources.msgSavedSuccessfully.description);
        }
      });
    }
  }

  selectedSection = (item) => {
    if (!(this.sectionWithCrudGrid && this.sectionWithCrudGrid.crudGridComponent && this.sectionWithCrudGrid.crudGridComponent.claimsForm.dirty)) {
      this.selectedSectionName = item.name;
      this.currentSubSection = Object.assign({}, item);
    } else {
      this.DxcConfirmationDialogService.confirm(this.options);
      this.DxcConfirmationDialogService.confirmed().subscribe(confirmed => {
        if (confirmed) {
          this.selectedSectionName = item.name;
          this.currentSubSection = Object.assign({}, item);
        } else {
          this.currentSelectionSection = Object.assign({}, this.currentSubSection ? this.currentSubSection : this.currentSelectionSection);
        }
      });
    }
    if (this.size < 2) { this.hideSection = true; }
  }

  bindControlOptions = (resource: { [key: string]: string }) => {
    this.clientInformationList = this.helper.getClientInformationList(resource);
    this.currentSelectionSection = this.clientInformationList.get(0);
    this.selectedSectionName = this.currentSelectionSection.name;
  }

  ngOnDestroy() {
    if (this.getInformationSubscription != null) {
      this.getInformationSubscription.unsubscribe();
    }
    if (this.getResourcesSubscription != null) {
      this.getResourcesSubscription.unsubscribe();
    }
    if (this.saveInformationSubscription != null) {
      this.saveInformationSubscription.unsubscribe();
    }
  }
}

