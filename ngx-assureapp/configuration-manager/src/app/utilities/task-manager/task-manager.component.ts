import { AfterViewInit, Component, OnDestroy, OnInit } from '@angular/core';
import { ConfigurationsetupService, DxcResizeService } from '@dxc-technology/halstack-angular';
import { delay } from 'rxjs/operators';
import { TaskManagerHelperService } from './helper.service';
import { FormBuilder, FormGroup } from '@angular/forms';
import { take, takeUntil } from 'rxjs/operators';
import { interval, Subject, Subscription } from 'rxjs';
enum Tab {
  dashboard,
  jobs,
  scheduler
};

@Component({
  selector: 'app-task-manager',
  templateUrl: './task-manager.component.html',
  styleUrls: ['./task-manager.component.scss']
})
export class TaskManagerComponent implements OnInit, AfterViewInit, OnDestroy {
  size;
  hideSection = false;
  tabList = Tab;
  resources: any;
  selectedSectionName: string = '';
  selectedSectionId: string = '';
  currentSelectionSection;
  sectionInfo: any;
  jobsMenu: any;
  isFormDataLoaded: boolean = false;
  statusHeader: string = "";
  statusContent: string = "";
  showStatus: boolean = false;
  statusInfo: string = "";
  statusDescription: string = "";
  selectedTabIndex: number = 0;
  editJobId: number = -1;
  invSubscription: Subject<boolean> = new Subject();
  intervalTime = 3000;
  taskRefreshDuration = 9000;
  intervalStopper = new Subject();
  periodicStopper = new Subject();
  dataSubscription: Subscription;
  isPermissionEnabled: boolean = false;
  public claimsForm: FormGroup;
  private isAfterEdit = false;

  constructor(private resizeSvc: DxcResizeService,
    private helper: TaskManagerHelperService, private fb: FormBuilder,
    private config: ConfigurationsetupService) {
    this.resizeSvc.onResize$
      .pipe(delay(0))
      .subscribe(x => {
        this.size = x;
        if (x > 2) {
          this.hideSection = false;
        } else {
          this.hideSection = true;
        }
      });
    if (this.config.configservice && this.config.configservice.Settings && this.config.configservice.Settings.taskRefreshDuration) {
      this.taskRefreshDuration = this.config.configservice.Settings.taskRefreshDuration;
    }
    this.claimsForm = this.helper.createFormBuilder();
    this.helper.getResource().pipe(take(1)).subscribe((response) => {
      this.resources = response._embedded.pageResources;
      this.helper.resources = this.resources;
      this.claimsForm.markAsUntouched();
      this.claimsForm.markAsPristine();
    });
    this.dataSubscription = this.helper.GetjobsPermission().pipe(take(1)).subscribe((response: any) => {
      if (response != null && response.taskmanager_update && response.taskmanager_update == true) {
        this.isPermissionEnabled = true;
      }
    });
    this.getSectionInfoData();
    this.getSchedulerData();
    this.getPeriodicDashboardData();
  }

  ngOnDestroy(): void {
    if (this.periodicStopper) {
      this.periodicStopper.next();
      this.periodicStopper.unsubscribe();
    }
  }

  ngAfterViewInit(): void {

  }

  ngOnInit(): void {

  }

  changedisplay = () => {
    this.hideSection = !this.hideSection;
  }

  tabSelection = (currentTab) => {
    if (this.size == 2) { this.hideSection = true; }
    this.selectedTabIndex = currentTab.index;
    if (this.sectionInfo && this.sectionInfo.length > 0) {
      switch (currentTab.index) {
        case this.tabList.jobs:
          if (this.currentSelectionSection == null) {
            this.currentSelectionSection = this.sectionInfo.filter(job => job.name == 'scheduledtorun').length > 0 ? this.sectionInfo.filter(job => job.name == 'scheduledtorun')[0] : null;
          }
          break;
        default:
          break;
      }
      this.selectedSectionName = this.currentSelectionSection?.name;
      this.selectedSectionId = this.currentSelectionSection?.id;
    }
    if (!this.isAfterEdit) {
      this.editJobId = -2;
      setTimeout(() => {
        this.editJobId = -1;
      }, 100);
    }
    this.isAfterEdit = false;
    this.getSchedulerData();
  }

  onJobsRowEdit = (currentTab) => {
    this.selectedTabIndex = currentTab.tabIndex;
    this.editJobId = -1;
    setTimeout(() => {
      this.editJobId = currentTab?.data?.scheduleId == null || currentTab?.data?.scheduleId == '' ? -1 : currentTab?.data?.scheduleId;
    }, 100);
    this.isFormDataLoaded = true;
    this.isAfterEdit = true;
  }

  selectedSection = (section, changeTab = false) => {
    if (changeTab == true) {
      this.selectedSectionName = "";
      this.selectedTabIndex = 1;
      this.currentSelectionSection = this.sectionInfo.filter(job => job.name == section.name).length > 0 ? this.sectionInfo.filter(job => job.name == section.name)[0] : null;
    }
    setTimeout(() => {
      this.selectedSectionName = section.name;
      this.selectedSectionId = section.id;
    }, 100);
    if (this.size <= 2) { this.hideSection = true; }
  }

  afterSave = ($event) => {
    this.selectedSection({ name: 'scheduledtorun' }, true);
  }

  private getSectionInfoData = (enableLoader = false) => {
    this.helper.getSectionInfo(enableLoader).pipe(take(1)).subscribe((data: any) => {
      this.sectionInfo = data;
      this.jobsMenu = data;
      this.claimsForm.markAsUntouched();
      this.claimsForm.markAsPristine();
    });
  }

  private updateSectionInfoData(data) {
    this.jobsMenu.find(job => job.name == 'scheduledtorun')[0].badgeTypeNode = '';
  }

  private getSchedulerData = () => {
    this.helper.getSettings().pipe(take(1)).subscribe((response) => {
      this.helper.setFormBuilder(response);
      this.helper.options = response._options;
      this.isFormDataLoaded = true;
      this.claimsForm.markAsUntouched();
      this.claimsForm.markAsPristine();
    })
  }

  onStatusClose($event) {
    this.showStatus = !$event;
    if (!this.intervalStopper.isStopped) {
      this.intervalStopper.next();
      this.intervalStopper.unsubscribe();
      this.intervalStopper = new Subject();
    }
  }

  getPeriodicDashboardData() {
    const slow$ = interval(this.taskRefreshDuration);
    slow$.pipe(takeUntil(this.periodicStopper)).subscribe(value => {
      this.getSectionInfoData(true);
    }, error => { console.error('error') });
  }

  showStatusClick = (ev) => {
    this.statusHeader = ev.data.taskName + '-' + ev.data.description;
    this.statusInfo = ev.data.taskState;
    this.statusDescription = ev.data.description;
    this.statusContent = "";
    this.showStatus = !this.showStatus;
    if (this.statusInfo === "Running") {
      const slow$ = interval(this.intervalTime);
      slow$.pipe(takeUntil(this.intervalStopper)).subscribe(value => {
        let alreadyPrintedCount = 0;
        this.helper.getJobsStatus(ev.data.jobId).pipe(take(1)).subscribe((response) => {
          this.statusContent = response.slice(alreadyPrintedCount).join('<br/> > ');
          alreadyPrintedCount = response.length - 1;
        });
      }, error => { console.error('error') });
    }
    else {
      this.helper.getJobsStatus(ev.data.jobId).pipe(take(1)).subscribe((response) => {
        this.statusContent = response.join('<br/> > ');
      });
    }
  }
}
