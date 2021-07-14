import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ActivityLogSectionComponent } from './activity-log-section.component';

describe('ActivityLogSectionComponent', () => {
  let component: ActivityLogSectionComponent;
  let fixture: ComponentFixture<ActivityLogSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ActivityLogSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ActivityLogSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
