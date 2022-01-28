import { Component, Input, OnInit, OnChanges, SimpleChanges, Output, EventEmitter, OnDestroy } from '@angular/core';
import { TaskManagerHelperService } from '../helper.service';
import { take } from 'rxjs/operators';
import { ChartOptions, ChartType, ChartDataSets } from 'chart.js';
import { Label, Color } from 'ng2-charts';
import { LocalStorageService } from '@dxc-technology/halstack-angular';
import { trigger, state, style, transition, animate } from '@angular/animations';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
  animations: [
    trigger('expandInfo', [
      state('collapsed', style({ height: '0px', visibility: 'hidden', padding: '0px!important', margin: '0px' })),
      state('expanded, void, undefined, null', style({ height: '*', visibility: 'visible' })),
      transition('expanded <=> collapsed, void <=> collapsed, undefined <=> collapsed, null <=> collapsed',
        animate('225ms cubic-bezier(0.4, 0.0, 0.2, 1)')),
    ])
  ]
})
export class DashboardComponent implements OnInit, OnChanges, OnDestroy {

  @Input('sectionInfo') sectionInfo: any = [];
  @Input() resources: any;
  @Input() isFormLoaded: boolean = false;
  @Output() onChartClick = new EventEmitter<any>();

  selectedFilter: { 'value', 'label' } = null;
  filters: { 'value', 'label' }[] = [{ 'value': 'd', 'label': 'Day' }, { 'value': 'w', 'label': 'Week' }, { 'value': 'm', 'label': 'Month' }, { 'value': 'y', 'label': 'Year' }];
  taskList: any = [];
  selectedJob = '1';
  selectedJobLabel = '';
  filteredJobs: any;
  lineChartOptions: ChartOptions = {
    responsive: true,
  };
  lineChartType: ChartType = 'line';
  lineChartLegend = false;
  lineChartPlugins = [];
  pieChartColors: Array < any > = [{
    backgroundColor: ['#99c536', '#fdf57d', '#878585'],
    borderColor: [this.localStorage.get('themecolor'), this.localStorage.get('themecolor'), this.localStorage.get('themecolor')]
  }];
  lineChartColors: Color[] = [
    {
      borderColor: this.localStorage.get('themecolor'),
      backgroundColor: 'rgba(0, 0, 0, 0)',
    },
  ];
  showChart = false;
  pieChartOptions: ChartOptions = {
    responsive: true,
    legend: { position: 'bottom' },
    tooltips: {
      callbacks: {
        'title': function (tooltipItem, data) {
          let label = "";
          try {
            label = data.datasets[tooltipItem[0]['datasetIndex']].label;
          }
          catch (ex) { }
          return label;
        }
      }
    }
  };
  pieChartLabels: Label[];
  pieChartData: ChartDataSets[];
  pieChartType: ChartType = 'pie';
  pieChartLegend = true;
  pieChartPlugins = [];
  timeoutManager = null;

  constructor(private helper: TaskManagerHelperService, private localStorage: LocalStorageService) {
    this.selectedFilter = this.filters[1];
  }

  ngOnDestroy(): void {
    if (this.timeoutManager) {
      clearTimeout(this.timeoutManager);
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes.sectionInfo && (changes.sectionInfo.currentValue !== changes.sectionInfo.previousValue)) {
      this.autoCollapsInfoAfter(10000);
    }
    if (changes.isFormLoaded && (changes.isFormLoaded.currentValue !== changes.isFormLoaded.previousValue) && changes.isFormLoaded.currentValue == true) {
      this.taskList = this.helper.getTaskTypeFilteredList;
      if (this.taskList != null && this.taskList?.length > 0) {
        let fisrtTask = this.taskList[0].value;
        this.onJobTypeChange(fisrtTask);
      }
    }
  }

  ngOnInit(): void {
    // this.helper.getLineChartOptions().pipe(take(1)).subscribe((data: any) => {
    //   this.lineChartOptions = data;
    // });
  }

  onChipClick = (filter) => {
    this.selectedFilter = filter;
    this.getFilteredJobs();
  }

  toggleInfo(item): void {
    item.state = (item.state && item.state == 'expanded') ? 'collapsed' : 'expanded';
    this.autoCollapsInfoAfter(10000, item);
  }

  onJobTypeChange($event): void {
    this.selectedJob = $event;
    let selectedJob = this.taskList.filter(job => { return job.value == $event });
    if (selectedJob.length > 0) {
      this.selectedJobLabel = selectedJob[0].label;
      this.getFilteredJobs();
    }
  }

  onChartClicked($event): void {
    if (this.sectionInfo) {
      let clickedTitle = this.filteredJobs.filteredJobsName[$event?.active[0]?._index];
      this.onChartClick.emit(this.sectionInfo.filter(job => { return (job.title != null && job.title.toLowerCase() == clickedTitle.toLowerCase()) }));
    }
  }

  navigateToJobs(job): void {
    this.onChartClick.emit(job);
  }

  private getFilteredJobs() {
    this.helper.getFilteredJobs(this.selectedJob, this.selectedFilter?.value).pipe(take(1)).subscribe((data: any) => {
      this.filteredJobs = data;
      this.showChart = true;
    });
  }

  private autoCollapsInfoAfter(timeout, item = null) {
    this.timeoutManager = setTimeout(() => {
      if (item != null) {
        this.sectionInfo = this.sectionInfo?.map(items => { items.state = items == item ? 'collapsed' : items.state; return items; });
      } else {
        this.sectionInfo = this.sectionInfo?.map(items => { items.state = 'collapsed'; return items; });
      }
    }, timeout);
  }

}
