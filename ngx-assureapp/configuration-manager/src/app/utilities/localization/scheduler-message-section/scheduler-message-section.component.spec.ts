import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SchedulerMessageSectionComponent } from './scheduler-message-section.component';

describe('SchedulerMessageSectionComponent', () => {
  let component: SchedulerMessageSectionComponent;
  let fixture: ComponentFixture<SchedulerMessageSectionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SchedulerMessageSectionComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(SchedulerMessageSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
