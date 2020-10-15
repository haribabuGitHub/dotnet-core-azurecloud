import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { FraudAnalyticsSuiteComponent } from './fraud-analytics-suite.component';

describe('FraudAnalyticsSuiteComponent', () => {
  let component: FraudAnalyticsSuiteComponent;
  let fixture: ComponentFixture<FraudAnalyticsSuiteComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ FraudAnalyticsSuiteComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(FraudAnalyticsSuiteComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
