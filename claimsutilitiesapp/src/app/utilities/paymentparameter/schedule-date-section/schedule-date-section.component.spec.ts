import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ScheduleDateSectionComponent } from './schedule-date-section.component';

describe('ScheduleDateSectionComponent', () => {
  let component: ScheduleDateSectionComponent;
  let fixture: ComponentFixture<ScheduleDateSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ScheduleDateSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ScheduleDateSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
