import { AfterViewInit, Component, OnInit } from '@angular/core';
import { DxcResizeService } from '@dxc-technology/halstack-angular';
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
export class TaskManagerComponent implements OnInit, AfterViewInit {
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
  intervalStopper = new Subject();
  dataSubscription: Subscription;
  isPermissionEnabled:boolean=false;
  public claimsForm: FormGroup;

  constructor(private resizeSvc: DxcResizeService,
    private helper: TaskManagerHelperService, private fb: FormBuilder) {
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
      this.claimsForm = this.helper.createFormBuilder();
      this.helper.getResource().subscribe((response) => {
        this.resources = response._embedded.pageResources; 
        this.claimsForm.markAsUntouched();
        this.claimsForm.markAsPristine();     
      });
      this.dataSubscription = this.helper.GetjobsPermission().pipe(take(1)).subscribe((response: any) => {
        if (response !=null && response.taskmanager_update && response.taskmanager_update==true) {
        this.isPermissionEnabled=true;
       }
     });
      this.getSectionInfoData();
      this.getSchedulerData();
     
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
          this.jobsMenu.find(job => job.name == 'scheduledtorun').title = this.resources.lblScheduledTask.description;
          if (this.currentSelectionSection == null) {
            this.currentSelectionSection = this.sectionInfo.filter(job => job.name == 'scheduledtorun').length > 0 ? this.sectionInfo.filter(job => job.name == 'scheduledtorun')[0] : null;
          }
          break;
        case this.tabList.dashboard:
          this.jobsMenu.find(job => job.name == 'scheduledtorun').title = this.resources.lblScheduledTaskToday.description;
          break;
        default:
          break;
      }
      this.selectedSectionName = this.currentSelectionSection?.name;
      this.selectedSectionId= this.currentSelectionSection?.id;
    }

    this.getSchedulerData();
  }

  onJobsRowEdit = (currentTab) => {
    this.selectedTabIndex = currentTab.tabIndex;
    this.editJobId = -1;
    setTimeout(() => {
      this.editJobId = currentTab?.data?.scheduleId == null || currentTab?.data?.scheduleId == '' ? -1 : currentTab?.data?.scheduleId;
    }, 100);
    this.isFormDataLoaded = true;
    // this.getEditSchedulerData(currentTab);
  }

  selectedSection = (section, changeTab = false) => {
    if (changeTab == true) {
      this.selectedSectionName = "";
      this.selectedTabIndex = 1;
      this.currentSelectionSection = this.sectionInfo.filter(job => job.name == section.name).length > 0 ? this.sectionInfo.filter(job => job.name == section.name)[0] : null;
    }
    setTimeout(() => {
      this.selectedSectionName = section.name;
      this.selectedSectionId=section.id;
    }, 100);
    if (this.size <= 2) { this.hideSection = true; }
  }

  afterSave = ($event) => {
    this.selectedSection({ name: 'scheduledtorun' }, true);
  }

  private getSectionInfoData = () => {
    this.helper.getSectionInfo().pipe(take(1)).subscribe((data: any) => {
      this.sectionInfo = data;
      this.jobsMenu = data;
      if (this.jobsMenu.find(job => job.name == 'scheduledtorun').length > 0) {
        this.jobsMenu.find(job => job.name == 'scheduledtorun')[0].title = this.resources.lblScheduledTask.description;
      }
      this.claimsForm.markAsUntouched();
      this.claimsForm.markAsPristine();
    });
  }

  private getSchedulerData = () => {
    this.editJobId = -1;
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
