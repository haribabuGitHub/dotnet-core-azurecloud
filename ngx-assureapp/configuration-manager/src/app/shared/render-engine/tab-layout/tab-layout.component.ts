import { AfterViewInit, Component, Input, OnChanges, OnDestroy, OnInit, SimpleChanges } from '@angular/core';
import { FormGroup } from '@angular/forms';
import { EventsService } from '../../services/events.service';
import { HookResponse } from '../../models/app-models';

@Component({
  selector: 'app-tab-layout',
  templateUrl: './tab-layout.component.html',
  styleUrls: ['./tab-layout.component.scss']
})
export class TabLayoutComponent implements OnInit, AfterViewInit, OnChanges, OnDestroy {

  @Input() section: any = null;
  @Input('formGroup') formGroup: FormGroup = null;
  @Input('model') model: any = null;
  @Input('mobileView') mobileView: boolean = false;
  constructor(private eventsService: EventsService) {
  }

  ngOnDestroy(): void {
    const response: HookResponse = {
      event: 'ngOnDestroy',
      from: 'layout',
      data: {
        model: this.formGroup.getRawValue(),
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.layoutHookEvent(response);
  }

  ngOnChanges(changes: SimpleChanges): void {
    const response: HookResponse = {
      event: 'ngOnChanges',
      from: 'layout',
      data: {
        model: this.formGroup.getRawValue(),
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.layoutHookEvent(response);
  }

  ngAfterViewInit(): void {
    const response: HookResponse = {
      event: 'ngAfterViewInit',
      from: 'layout',
      data: {
        model: this.formGroup.getRawValue(),
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.layoutHookEvent(response);
  }

  ngOnInit(): void {
    const response: HookResponse = {
      event: 'ngOnInit',
      from: 'layout',
      data: {
        model: this.formGroup.getRawValue(),
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.layoutHookEvent(response);
  }

  tabSelection = ($event) => {
    const response: HookResponse = {
      event: 'tabSelection',
      from: 'layout',
      data: {
        model: this.formGroup.getRawValue(),
        additionalParams: {}
      },
      control: {},
      form: this.formGroup
    };
    this.eventsService.layoutHookEvent(response);
  }

  changedisplay = () => {
    this.mobileView = !this.mobileView;
  }

  trackControls = (index: number, item: any) => {
    return item;
  }

  trackFields = (index: number, item: any) => {
    return item;
  }


}
