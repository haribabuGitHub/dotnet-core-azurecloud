import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ClueReportingSectionComponent } from './clue-reporting-section.component';

describe('ClueReportingSectionComponent', () => {
  let component: ClueReportingSectionComponent;
  let fixture: ComponentFixture<ClueReportingSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ClueReportingSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ClueReportingSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
