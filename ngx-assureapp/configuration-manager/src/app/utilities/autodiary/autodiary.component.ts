import { Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup } from "@angular/forms";
import { ConfigurationsetupService, DxcConfirmationDialogService, DxcResizeService, MessageService } from '@dxc-technology/halstack-angular';
import { delay, take } from 'rxjs/operators';
import { AutoDiaryService } from './helper.service';
import { AutoDiaryWizardComponent } from './autodiarywizard/autodiarywizard.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-autodiary',
  templateUrl: './autodiary.component.html',
  styleUrls: ['./autodiary.component.scss'],
  providers: [AutoDiaryService]
})
export class AutoDiaryComponent implements OnInit {
  public claimsForm: FormGroup;
  isUpdatePermission: boolean;
  showWizard = false;
  searchTerm = '';
  diaryName = '';
  size;
  resources: any;
  diaryId: any;
  pageData: any;
  popupVisible = false;
  selecteddiaryId: any;
  isEditMode = false;
  confirmDialogSubscription: Subscription;
  searchSubscription: Subscription;
  getResourcesSubscription: Subscription;
  getDiarySubscription: Subscription;
  @ViewChild(AutoDiaryWizardComponent) child: AutoDiaryWizardComponent;
  constructor(public fb: FormBuilder, private autoDiaryService: AutoDiaryService, private resizeSvc: DxcResizeService,
    private config: ConfigurationsetupService,
    private messageService: MessageService, private confirmationDialogService: DxcConfirmationDialogService,
  ) {

  }


  ngAfterViewInit() {

  }

  ngOnInit() {
    this.isUpdatePermission = false;
    this.diaryId = 0;
    this.claimsForm = this.createFormBuilder();

    this.getResourcesSubscription = this.autoDiaryService.getResource(122)
      .pipe(take(1))
      .subscribe((data: any) => {
        this.resources = data._embedded.pageResources;
        this.loadDiaryList();
      });

    this.searchSubscription = this.claimsForm.get('query').valueChanges.subscribe((val) => {

      this.claimsForm.markAsPristine();
      this.claimsForm.markAsUntouched();

    });
  };

  open = (name, id) => {
    this.diaryName = name;
    this.diaryId = id;
    this.showWizard = true;
    this.isEditMode = true;
  }

  searchClick = (value) => {
    this.searchTerm = value;
  }


  backScreen = () => {
    if (this.child && this.child.claimsForm.dirty) {
      const options = {
        title: this.config.configservice.Resources.confirmation?.description,
        message: this.config.configservice.Resources.cancelChanges?.description,
        cancelText: this.config.configservice.Resources.cancelButtonText?.description,
        confirmText: this.config.configservice.Resources.confirmTitle?.description,
        dialogwidth: '60vw'
      };
      this.confirmationDialogService.confirm(options);
      this.confirmationDialogService.confirmed().pipe(take(1)).subscribe((response) => {
        if (response) {
          this.loadSelectedDiary();
        }
      })
    }
    else {
      this.loadSelectedDiary();
    }
  }

  createDiary = () => {
	this.diaryName = '';
    this.diaryId = 0;
    this.showWizard = true;

  }

  createFormBuilder() {
    return this.claimsForm = this.fb.group({
      query: ''

    })
  }



  deleteDiary = (diaryId) => {
    const options = {
      title: this.config.configservice.Resources.confirmation?.description,
      message: this.config.configservice.Resources.confirmDeleteMsg?.description,
      cancelText: this.config.configservice.Resources.cancelButtonText?.description,
      confirmText: this.config.configservice.Resources.okayButtonText?.description,
      dialogwidth: '60vw'
    };
    this.confirmationDialogService.confirm(options);
    this.confirmDialogSubscription = this.confirmationDialogService.confirmed().subscribe((response) => {
      if (response) {
        this.autoDiaryService.deleteDiary(diaryId)
          .pipe(take(1))
          .subscribe(() => {
            this.messageService.Success(this.resources.alertDeleteDiary?.description);
            this.loadDiaryList();
          })
      }
    })
  }

  private loadSelectedDiary() {
    this.loadDiaryList();
    this.showWizard = false;
    this.claimsForm.markAsPristine();
    this.claimsForm.markAsUntouched();
  }



  private loadDiaryList() {
    this.getDiarySubscription = this.autoDiaryService.DiaryList().pipe(take(1)).subscribe((data: any) => {
      
      this.pageData = data._embedded.autoDiaryList;

      if (data._options && data._options.links) {

        const filteredValue = data._options.links.filter((x) => (x.rel.toLowerCase() === "save"));
        if (filteredValue.length > 0) {
          this.isUpdatePermission = true;
        }
      }

    })
  }

  ngOnDestroy() {
    if (this.confirmDialogSubscription != null) {
      this.confirmDialogSubscription.unsubscribe();
    }
    if (this.searchSubscription != null) {
      this.searchSubscription.unsubscribe();
    }
    if (this.getDiarySubscription != null) {
      this.getDiarySubscription.unsubscribe();
    }
    if (this.getResourcesSubscription != null) {
      this.getResourcesSubscription.unsubscribe();
    }
  }

}
